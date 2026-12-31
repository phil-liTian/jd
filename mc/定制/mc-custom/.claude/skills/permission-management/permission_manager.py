#!/usr/bin/env python3
"""
权限点管理工具
用法:
  python permission_manager.py query   <host> <cookie>
  python permission_manager.py create-group <host> <cookie> <分组名>
  python permission_manager.py create  <host> <cookie> <parent_id> <name> <desc>
  python permission_manager.py update  <host> <cookie> <id> <name> <desc> [parent_id]

示例:
  python permission_manager.py query mp-t.mallcoo.cn "mp_session=xxx"
  python permission_manager.py create-group mp-t.mallcoo.cn "mp_session=xxx" "新嘉中心"
  python permission_manager.py create mp-t.mallcoo.cn "mp_session=xxx" 5821 "XJZX_QRUpgradeConfig" "QR升级配置-列表查看"
  python permission_manager.py update mp-t.mallcoo.cn "mp_session=xxx" 5822 "XJZX_QRUpgradeConfig" "QR升级配置-列表查看" 5821
"""

import sys
import json
import urllib.request


SITE_ID = 76


def _request(host, cookie, path, payload):
    url = f"https://{host}{path}"
    data = json.dumps(payload, ensure_ascii=False).encode("utf-8")
    req = urllib.request.Request(url, data=data, headers={
        "Content-Type": "application/json; charset=utf-8",
        "Cookie": cookie,
    })
    with urllib.request.urlopen(req) as r:
        return json.loads(r.read().decode("utf-8"))


def query(host, cookie):
    result = _request(host, cookie, "/api/pmsn/permission/permissions/structure", {"siteIds": [SITE_ID]})
    for g in result["d"][0]["group"]:
        print(f'Group: {g["id"]} | {g["name"]}')
        for c in g.get("children", []):
            print(f'  {c["id"]} | {c["name"]} | {c["desc"]}')


def create_group(host, cookie, name):
    result = _request(host, cookie, "/api/pmsn/permission/insert", {
        "siteId": SITE_ID, "name": name, "desc": name
    })
    _print_result(result, name)


def create(host, cookie, parent_id, name, desc):
    result = _request(host, cookie, "/api/pmsn/permission/insert", {
        "siteId": SITE_ID, "name": name, "desc": desc, "parentId": int(parent_id)
    })
    _print_result(result, name)


def update(host, cookie, id_, name, desc, parent_id=None):
    payload = {"name": name, "desc": desc}
    if parent_id is not None:
        payload["parentId"] = int(parent_id)
    result = _request(host, cookie, f"/api/pmsn/permission/update/{id_}", payload)
    _print_result(result, name)


def _print_result(result, label):
    m = result.get("m")
    if m == 1:
        print(f"[OK] {label}")
    elif m == 521:
        print(f"[SKIP] {label} 已存在")
    else:
        print(f"[ERR] {label} => {result}")


COMMANDS = {
    "query":        (query,        ["host", "cookie"]),
    "create-group": (create_group, ["host", "cookie", "name"]),
    "create":       (create,       ["host", "cookie", "parent_id", "name", "desc"]),
    "update":       (update,       ["host", "cookie", "id", "name", "desc", "?parent_id"]),
}

if __name__ == "__main__":
    if len(sys.argv) < 2 or sys.argv[1] not in COMMANDS:
        print(__doc__)
        sys.exit(1)
    cmd = sys.argv[1]
    fn, params = COMMANDS[cmd]
    required = [p for p in params if not p.startswith("?")]
    args = sys.argv[2:]
    if len(args) < len(required):
        print(f"用法: python permission_manager.py {cmd} {' '.join(f'<{p}>' for p in params)}")
        sys.exit(1)
    fn(*args)
