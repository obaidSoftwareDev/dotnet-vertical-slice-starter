"""Exercise the API in an isolated disposable development database."""
import concurrent.futures
import json
import sys
import uuid
from urllib.error import HTTPError
from urllib.parse import quote
from urllib.request import Request, urlopen

BASE = sys.argv[1].rstrip("/") if len(sys.argv) == 2 else "http://localhost:5180"
if not BASE.startswith(("http://localhost:", "http://127.0.0.1:")):
    raise SystemExit("Smoke tests only target an explicitly isolated local API.")
checks = 0

def request(method, path, payload=None):
    data = None if payload is None else json.dumps(payload).encode()
    req = Request(BASE + path, data=data, method=method, headers={"Content-Type":"application/json"})
    try:
        with urlopen(req, timeout=15) as res:
            raw = res.read()
            return res.status, json.loads(raw) if raw and "application/json" in res.headers.get("Content-Type","") else None
    except HTTPError as exc:
        return exc.code, None

def check(name, condition):
    global checks
    if not condition:
        raise AssertionError(name)
    checks += 1
    print("PASS", name)

prefix = "SMOKE-" + uuid.uuid4().hex
item = None
try:
    check("liveness", request("GET","/health/live")[0] == 200)
    check("readiness", request("GET","/health/ready")[0] == 200)
    check("OpenAPI", request("GET","/openapi/v1.json")[0] == 200)
    check("invalid title", request("POST","/api/tasks",{"title":"  "})[0] == 400)
    check("oversized title", request("POST","/api/tasks",{"title":"x"*161})[0] == 400)
    check("missing title", request("POST","/api/tasks",{})[0] == 400)
    status,item = request("POST","/api/tasks",{"title":prefix,"description":"synthetic"})
    check("create",status == 201 and item["title"] == prefix)
    route = "/api/tasks/" + item["id"]
    check("saved record",request("GET",route)[1] == item)
    check("invalid pagination",request("GET","/api/tasks?size=101")[0] == 400)
    code,page = request("GET","/api/tasks?page=1&size=1")
    check("bounded list",code==200 and page["pageSize"]==1 and len(page["items"])<=1 and page["total"]>=1)
    def update(suffix):
        return request("PUT",route,{"title":prefix+suffix,"description":None,"completed":True,"version":item["version"]})
    with concurrent.futures.ThreadPoolExecutor(max_workers=2) as pool:
        results = list(pool.map(update,["-a","-b"]))
    check("concurrent updates exactly one wins",sorted(x[0] for x in results)==[200,409])
    winner = next(x[1] for x in results if x[0] == 200)
    check("new version and persisted winner",winner["version"]!=item["version"] and request("GET",route)[1]==winner)
    check("stale delete",request("DELETE",route+"?version="+quote(item["version"]))[0] == 409)
    check("current delete",request("DELETE",route+"?version="+quote(winner["version"]))[0] == 204)
    check("deleted record absent",request("GET",route)[0] == 404)
    item=None
finally:
    if item:
        route="/api/tasks/"+item["id"]
        code,current=request("GET",route)
        if code==200 and current["title"].startswith(prefix):
            request("DELETE",route+"?version="+quote(current["version"]))
print(f"{checks} checks passed")
