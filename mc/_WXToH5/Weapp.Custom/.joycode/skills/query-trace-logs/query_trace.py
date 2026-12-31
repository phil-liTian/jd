#!/usr/bin/env python3
"""
Tracing 日志查询脚本
用法：由 SKILL.md 中的 Agent 调用，自动分页拉取所有日志并输出结构化结果。

参数（命令行）：
  --sys-host    系统Host，例如 m.mallcoo.cn/api/user
  --invoke-id   接口路径，例如 /user/getmallcardupconditionv2
  --search-req  接口入参关键词（商场ID等），例如 10764
  --start-date  开始时间，例如 2024-01-01 00:00:00（可选）
  --end-date    结束时间，例如 2024-01-02 00:00:00（可选）
  --trace-id    单条TraceID精确查询（与上面参数二选一）
  --is-err      仅查询错误日志（可选，默认false）
  --page-size   每页条数（默认20，最大100）
"""

import sys
import json
import argparse
import urllib.request
import urllib.parse
from pathlib import Path

SCRIPT_DIR = Path(__file__).parent.resolve()
CONFIG_FILE = SCRIPT_DIR / "config.json"


def load_config():
    if not CONFIG_FILE.exists():
        template = SCRIPT_DIR / "config.template.json"
        print(f"错误：配置文件不存在 -> {CONFIG_FILE}")
        print(f"请先复制模板并填写真实 Cookie：")
        print(f"  cp {template} {CONFIG_FILE}")
        print(f"  然后编辑 config.json，将 cookie 字段替换为真实值")
        sys.exit(1)

    with open(CONFIG_FILE, "r", encoding="utf-8") as f:
        cfg = json.load(f)

    cookie = cfg.get("cookie", "")
    if not cookie or cookie == "<your-cookie-here>":
        print("错误：config.json 中的 cookie 尚未填写真实值，请更新后重试。")
        print("Cookie 已过期？请重新从浏览器 DevTools Network 面板复制。")
        sys.exit(1)

    return cfg


def build_params(args, page_index):
    params = {
        "PageIndex": str(page_index),
        "PageSize": str(args.page_size),
        "TraceId": args.trace_id or "",
        "SystemId_host": args.sys_host or "",
        "InvokeId": args.invoke_id or "",
        "IsInvokeIdEqual": "false",
        "Code": "",
        "SysCode": "",
        "TimerMin": "",
        "TimerMax": "",
        "IsErr": "true" if args.is_err else "false",
        "Env": "",
        "Key": "",
        "KeyOperator": "0",
        "StartDate": args.start_date or "",
        "EndDate": args.end_date or "",
        "IsNotEqual": "false",
        "Syscode_isNotEqual": "false",
        "OrdertraceId": "",
        "SearchReq": args.search_req or "",
        "SearchReqOperator": "0",
        "MachineAddr": "",
        "ResponseSizeMin": "",
        "ResponseSizeMax": "",
    }
    return params


def fetch_page(base_url, cookie, params):
    query_string = urllib.parse.urlencode(params)
    url = f"{base_url}/Home/GetTraceLogs?{query_string}"

    req = urllib.request.Request(url)
    req.add_header("Accept", "*/*")
    req.add_header("Accept-Language", "zh-CN,zh;q=0.9")
    req.add_header("Connection", "keep-alive")
    req.add_header("Cookie", cookie)
    req.add_header("X-Requested-With", "XMLHttpRequest")
    req.add_header(
        "User-Agent",
        "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 Chrome/133.0.0.0 Safari/537.36",
    )

    try:
        with urllib.request.urlopen(req, timeout=15) as resp:
            body = resp.read().decode("utf-8")
            return json.loads(body)
    except urllib.error.HTTPError as e:
        if e.code == 401 or e.code == 403:
            print(f"HTTP {e.code}：Cookie 已过期或无权限，请重新从浏览器获取 Cookie 并更新 config.json。")
            sys.exit(2)
        raise


def parse_log_item(item):
    """提取每条日志的关键字段"""
    result_str = item.get("Result", "") or ""
    # 尝试解析 Result 为 JSON
    result_parsed = None
    try:
        result_parsed = json.loads(result_str)
    except Exception:
        result_parsed = result_str

    return {
        "traceId": item.get("TraceId", ""),
        "invokeId": item.get("InvokeId", ""),
        "systemHost": item.get("SystemId_host", ""),
        "createTime": item.get("CreateTime", ""),
        "timer": item.get("Timer", ""),
        "isErr": item.get("IsErr", False),
        "machineAddr": item.get("MachineAddr", ""),
        "request": item.get("Req", ""),
        "result": result_parsed,
    }


def main():
    parser = argparse.ArgumentParser(description="Tracing 日志查询工具")
    parser.add_argument("--sys-host", default="", help="系统Host（例如 m.mallcoo.cn/api/user）")
    parser.add_argument("--invoke-id", default="", help="接口路径（例如 /user/getmallcardupconditionv2）")
    parser.add_argument("--search-req", default="", help="接口入参关键词（例如商场ID）")
    parser.add_argument("--start-date", default="", help="开始时间（例如 2024-01-01 00:00:00）")
    parser.add_argument("--end-date", default="", help="结束时间（例如 2024-01-02 00:00:00）")
    parser.add_argument("--trace-id", default="", help="单条 TraceID 精确查询")
    parser.add_argument("--is-err", action="store_true", help="仅查询错误日志")
    parser.add_argument("--page-size", type=int, default=20, help="每页条数（默认20）")
    parser.add_argument("--max-pages", type=int, default=5, help="最大翻页数（默认5页）")

    args = parser.parse_args()

    cfg = load_config()
    base_url = cfg.get("base_url", "https://tracing.mallcoo.cn").rstrip("/")
    cookie = cfg["cookie"]

    all_logs = []
    page_index = 1
    total_count = None

    print(f"开始查询 Tracing 日志...")
    if args.trace_id:
        print(f"  TraceID: {args.trace_id}")
    else:
        print(f"  系统Host: {args.sys_host}")
        print(f"  接口: {args.invoke_id}")
        print(f"  入参关键词: {args.search_req}")
        if args.start_date:
            print(f"  时间范围: {args.start_date} ~ {args.end_date}")

    while page_index <= args.max_pages:
        params = build_params(args, page_index)
        data = fetch_page(base_url, cookie, params)

        if total_count is None:
            total_count = data.get("TotalCount", 0)
            print(f"  共找到 {total_count} 条日志，开始逐页提取...")

        items = data.get("TracingLogBoxList", []) or []
        if not items:
            break

        for item in items:
            parsed = parse_log_item(item)
            all_logs.append(parsed)

        print(f"  已获取第 {page_index} 页，累计 {len(all_logs)} 条")

        if len(all_logs) >= total_count:
            break
        page_index += 1

    print(f"\n===== 查询结果（共 {len(all_logs)} 条）=====\n")
    for i, log in enumerate(all_logs, 1):
        print(f"[{i}] TraceId: {log['traceId']}")
        print(f"    时间: {log['createTime']}  耗时: {log['timer']}ms  是否错误: {log['isErr']}")
        print(f"    接口: {log['invokeId']}")
        print(f"    请求: {log['request']}")
        result = log["result"]
        if isinstance(result, dict):
            print(f"    响应: {json.dumps(result, ensure_ascii=False, indent=6)}")
        else:
            print(f"    响应: {str(result)[:500]}")
        print()

    # 输出机器可读的 JSON 到 stderr（供 Agent 解析）
    print("===== JSON_OUTPUT_BEGIN =====", file=sys.stderr)
    print(json.dumps(all_logs, ensure_ascii=False, indent=2), file=sys.stderr)
    print("===== JSON_OUTPUT_END =====", file=sys.stderr)


if __name__ == "__main__":
    main()