#!/usr/bin/env python3
import re
import sys
import json
import shlex
import urllib.request
import urllib.error

BASE_URL = "https://midendpub.mallcoo.cn/api"

def parse_curl(curl_cmd):
    """从 curl 命令提取 headers dict"""
    curl_cmd = re.sub(r"\\\s*\n", " ", curl_cmd).strip()
    try:
        tokens = shlex.split(curl_cmd)
    except ValueError:
        tokens = curl_cmd.split()

    headers = {}
    i = 0
    while i < len(tokens):
        if tokens[i] in ("-H", "--header") and i + 1 < len(tokens):
            raw = tokens[i + 1]
            if ":" in raw:
                k, v = raw.split(":", 1)
                headers[k.strip()] = v.strip()
            i += 2
        elif tokens[i] in ("-b", "--cookie") and i + 1 < len(tokens):
            headers["Cookie"] = tokens[i + 1]
            i += 2
        else:
            i += 1
    return headers

def request(method, path, headers, body=None):
    url = BASE_URL + path
    data = json.dumps(body).encode("utf-8") if body else None
    req = urllib.request.Request(url, data=data, method=method)
    for k, v in headers.items():
        if k.lower() == "content-length":
            continue
        req.add_header(k, v)
    if body:
        req.add_header("Content-Type", "application/json")
    try:
        with urllib.request.urlopen(req) as resp:
            return json.loads(resp.read().decode("utf-8"))
    except urllib.error.HTTPError as e:
        print(f"  HTTP {e.code}: {e.read().decode('utf-8')[:500]}")
        return None
    except urllib.error.URLError as e:
        print(f"  网络错误: {e.reason}")
        return None

def main():
    print("请粘贴 curl 示例命令（粘贴后按两次回车确认）：")
    lines = []
    while True:
        try:
            line = input()
        except EOFError:
            break
        if line == "" and lines and lines[-1] == "":
            break
        lines.append(line)

    curl_cmd = "\n".join(lines).strip()
    if not curl_cmd:
        print("未输入内容，退出")
        sys.exit(1)

    headers = parse_curl(curl_cmd)
    if not headers:
        print("未能从 curl 命令中提取到任何 header，请确认格式正确")
        sys.exit(1)

    print(f"\n提取到 {len(headers)} 个 header: {', '.join(headers.keys())}")
    for k, v in headers.items():
        print(f"  {k}: {v[:40]}{'...' if len(v) > 40 else ''}")

    print("\n正在获取配置列表...")
    list_resp = request(
        "GET",
        "/appconfig?isDel=false&pageIndex=1&pageSize=50&customerId=40",
        headers,
    )
    if not list_resp:
        print("获取列表失败")
        sys.exit(1)

    print(f"[调试] 列表响应: {json.dumps(list_resp, ensure_ascii=False)[:500]}")

    try:
        items = list_resp["d"]["data"]
    except (KeyError, TypeError):
        print(f"无法解析列表结构: {json.dumps(list_resp, ensure_ascii=False)[:300]}")
        sys.exit(1)

    if not isinstance(items, list):
        print(f"无法解析列表结构: {json.dumps(list_resp)[:300]}")
        sys.exit(1)

    print(f"共找到 {len(items)} 条记录\n")

    for item in items:
        item_id = item.get("id")
        if not item_id:
            print(f"  跳过无 id 记录: {item}")
            continue

        print(f"[{item_id}] 获取详情...")
        detail = request("GET", f"/appconfig/{item_id}", headers)
        if not detail:
            print(f"[{item_id}] 获取详情失败，跳过")
            continue

        record = detail.get("d", detail)

        product_value = record.get("productValue", "")
        if not product_value:
            print(f"[{item_id}] productValue 为空，跳过")
            continue

        new_value = re.sub(r"\.ltzxgl\.com\.cn", ".ltdhy.com", product_value)
        if new_value == product_value:
            print(f"[{item_id}] 无需替换，跳过")
            continue

        print(f"[{item_id}] 替换: .ltzxgl.com.cn → .ltdhy.com")

        version = record.get("version", 0)
        record["productValue"] = new_value
        record["version"] = version + 1

        print(f"[{item_id}] 保存 (version {version} → {version + 1})...")
        save_resp = request("POST", "/appconfig", headers, body=record)
        if save_resp is not None:
            print(f"[{item_id}] 保存成功")
        else:
            print(f"[{item_id}] 保存失败")

    print("\n全部处理完毕")

if __name__ == "__main__":
    main()
