#!/usr/bin/env python3
"""Read-only Mallcoo API query with complete pagination and no stored credentials."""

import argparse
import getpass
import json
import os
import sys
import urllib.error
import urllib.parse
import urllib.request
from datetime import datetime, timezone, timedelta

BASE = "https://midendpub.mallcoo.cn"
TARGETS = ("交投", "联投", "南充", "南宁", "自贡")
FIELDS = {
    "customers": ("id", "name", "code", "status", "isDel", "namespace"),
    "apps": ("id", "customerId", "customerName", "projectCode", "projectName",
             "sourceAddress", "projFileAddress", "isK8s", "status", "isDel",
             "autoBranchTest", "businessLineName", "businessLineCnName",
             "projectTypeDesc"),
    "releases": ("id", "customerId", "customerName", "projectCode", "projectName",
                 "environmentType", "environmentTypeDesc", "deployStatus",
                 "deployStatusDesc", "branch", "commit", "shortCommit", "isConfigOnly",
                 "createTime", "updateTime", "applyOnlineBeginTime", "gitAddress", "isDel"),
}


class QueryError(Exception):
    pass


class NoRedirect(urllib.request.HTTPRedirectHandler):
    def redirect_request(self, req, fp, code, msg, headers, newurl):
        raise QueryError("接口发生重定向；请检查登录态，不转发 Cookie。")


def fetch_page(path, params, cookie):
    url = BASE + path + "?" + urllib.parse.urlencode(params)
    referer = "/a/app" if path == "/api/app" else "/a/deployapply/deployhistory"
    request = urllib.request.Request(url, headers={
        "Accept": "application/json, text/plain, */*",
        "Cookie": cookie,
        "midend": "false",
        "x-requested-with": "XMLHttpRequest",
        "Referer": BASE + referer,
    })
    try:
        with urllib.request.build_opener(NoRedirect()).open(request, timeout=30) as response:
            if response.headers.get_content_type() != "application/json":
                raise QueryError("接口未返回 JSON；请检查登录态和接口响应。")
            payload = json.load(response)
    except urllib.error.HTTPError as exc:
        raise QueryError("HTTP %s；请检查登录态或接口权限。" % exc.code) from None
    except urllib.error.URLError:
        raise QueryError("网络请求失败；检查网络或沙箱权限后重试。") from None
    except (ValueError, UnicodeError):
        raise QueryError("接口返回的 JSON 无法解析。") from None
    if not isinstance(payload, dict) or payload.get("m") != 1:
        raise QueryError("接口业务状态非成功；请检查登录态或响应结构。")
    data = payload.get("d")
    if not isinstance(data, dict) or not isinstance(data.get("data"), list):
        raise QueryError("缺少 d.data 列表；请核实接口结构。")
    return data


def collect(path, params, cookie, fetcher=fetch_page):
    rows, seen = [], set()
    expected_total = None
    for page in range(1, 10001):
        data = fetcher(path, dict(params, pageIndex=page), cookie)
        returned_page = data.get("pageIndex")
        if returned_page is not None and returned_page != page:
            raise QueryError("接口返回的页码与请求不一致。")
        total = data.get("totalCount")
        if type(total) is not int or total < 0:
            raise QueryError("totalCount 缺失或格式异常。")
        if expected_total is not None and total != expected_total:
            raise QueryError("分页期间 totalCount 变化；重新查询以获取一致结果。")
        expected_total = total
        batch = data["data"]
        if not batch and len(rows) < total:
            raise QueryError("分页提前返回空页，查询不完整。")
        for row in batch:
            if not isinstance(row, dict) or type(row.get("id")) is not int:
                raise QueryError("记录缺少整数 id；请核实接口结构。")
            identity = row["id"]
            if identity in seen:
                raise QueryError("分页出现重复 ID，查询不完整；请重试。")
            seen.add(identity)
            rows.append(row)
        if len(rows) > total:
            raise QueryError("记录数超过 totalCount；请核实分页结构。")
        if len(rows) == total:
            return rows, page
    raise QueryError("超过分页上限，查询不完整。")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("action", choices=FIELDS)
    parser.add_argument("--customer-id", type=int)
    parser.add_argument("--keyword", default="")
    parser.add_argument("--page-size", type=int)
    parser.add_argument("--include-non-k8s", action="store_true")
    parser.add_argument("--all-customers", action="store_true")
    parser.add_argument("--cookie-stdin", action="store_true")
    args = parser.parse_args()
    if args.action != "customers" and (args.customer_id is None or args.customer_id <= 0):
        parser.error("apps/releases 必须提供正整数 --customer-id")
    if args.page_size is not None and not 1 <= args.page_size <= 1000:
        parser.error("--page-size 必须在 1 到 1000 之间")
    cookie = sys.stdin.read().strip() if args.cookie_stdin else os.environ.get("MALLCOO_COOKIE", "").strip()
    if not cookie and sys.stdin.isatty() and not args.cookie_stdin:
        cookie = getpass.getpass("请输入当前 Cookie（隐藏输入）：").strip()
    if not cookie or any(char in cookie for char in ("\r", "\n")):
        raise QueryError("缺少有效的单行 Cookie；通过环境变量、标准输入或隐藏提示提供。")
    action = args.action
    path = {"customers": "/api/customer", "apps": "/api/app", "releases": "/api/deployapply"}[action]
    params = {"pageSize": args.page_size or 1000}
    if action != "customers":
        params.update(isDel="false", customerId=args.customer_id)
        if args.keyword:
            params["keyword"] = args.keyword
    if action == "apps" and not args.include_non_k8s:
        params["isK8s"] = "true"
    rows, pages = collect(path, params, cookie)
    fetched_count = len(rows)
    if action == "customers" and not args.all_customers:
        rows = [row for row in rows if any(name in row.get("name", "") for name in TARGETS)]
    output = {
        "queriedAt": datetime.now(timezone(timedelta(hours=8))).isoformat(timespec="seconds"),
        "endpoint": path, "parameters": params, "pages": pages,
        "paginationComplete": True, "fetchedCount": fetched_count, "returnedCount": len(rows),
        "rows": [{key: row[key] for key in FIELDS[action] if key in row} for row in rows],
    }
    print(json.dumps(output, ensure_ascii=False, indent=2))


if __name__ == "__main__":
    try:
        main()
    except QueryError as exc:
        print("查询失败：" + str(exc), file=sys.stderr)
        sys.exit(1)
