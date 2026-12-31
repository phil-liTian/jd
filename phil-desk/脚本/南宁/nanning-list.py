"""
南宁商场（mallcoo.cn）项目列表抓取脚本

接口需要登录态，curl 直接请求会返回 401。本脚本优先直接请求；失败时回退到
本地 CDP Proxy（web-access skill），在已登录的用户浏览器内执行 fetch 取数。

用法：
    python3 nanning-list.py

输出：nanning-list.md（仅保留 projectCode 以 ".a.mp" 结尾的项目）
"""

import json
import subprocess
import urllib.request
from pathlib import Path

API_URL = "https://midendpub.mallcoo.cn/api/app?isDel=false&pageIndex=1&pageSize=100&customerId=38&vsVersion=Vue"
PAGE_URL = "https://midendpub.mallcoo.cn/a/app"

HEADERS = {
    "sec-ch-ua-platform": '"macOS"',
    "Referer": PAGE_URL,
    "sec-ch-ua": '"Not=A?Brand";v="99", "Google Chrome";v="151", "Chromium";v="151"',
    "sec-ch-ua-mobile": "?0",
    "Midend": "false",
    "X-Requested-With": "XMLHttpRequest",
    "User-Agent": "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/151.0.0.0 Safari/537.36",
    "Accept": "application/json, text/plain, */*",
}

OUTPUT_MD = Path(__file__).with_name("nanning-list.md")
SUFFIX = ".a.mp"
CDP_PROXY = "http://localhost:3456"


def fetch_direct():
    req = urllib.request.Request(API_URL, headers=HEADERS, method="GET")
    with urllib.request.urlopen(req, timeout=30) as resp:
        return json.loads(resp.read().decode("utf-8"))


def fetch_via_cdp():
    """通过本地 CDP Proxy 在已登录浏览器内执行 fetch 取回接口数据。"""
    import urllib.parse

    # 列出已有 tab，优先复用来源页（已带登录态）；找不到则新建
    targets = json.loads(subprocess.check_output(["curl", "-s", f"{CDP_PROXY}/targets"]))
    target_id = None
    if isinstance(targets, list):
        for t in targets:
            url = t.get("url") or t.get("webSocketDebuggerUrl") or ""
            if "midendpub.mallcoo.cn" in url and t.get("id"):
                target_id = t["id"]
                break
    if not target_id:
        r = subprocess.check_output(
            ["curl", "-s", "-X", "POST", "--data-raw", PAGE_URL, f"{CDP_PROXY}/new"]
        )
        target_id = json.loads(r).get("targetId")
        if not target_id:
            raise RuntimeError("CDP Proxy 无法创建 tab，请确认 web-access skill 已就绪")

    js = (
        "(async function(){"
        f'const r=await fetch({json.dumps(API_URL)},{{method:"GET",headers:{{"Midend":"false","X-Requested-With":"XMLHttpRequest","Accept":"application/json, text/plain, */*"}},credentials:"include"}});'
        "const j=await r.json();"
        "return JSON.stringify(j);"
        "})()"
    )
    res = subprocess.check_output(
        ["curl", "-s", "-X", "POST", f"{CDP_PROXY}/eval?target={target_id}", "--data-raw", js]
    )
    parsed = json.loads(res)
    val = parsed.get("value") if isinstance(parsed, dict) else None
    if not isinstance(val, str):
        raise RuntimeError(f"CDP eval 返回异常：{res[:300]}")
    return json.loads(val)


def fetch_apps():
    try:
        return fetch_direct(), "direct"
    except Exception as e_direct:
        print(f"[warn] 直接请求失败（{e_direct}），回退到 CDP Proxy…")
        return fetch_via_cdp(), "cdp"


def extract_rows(payload):
    body = payload.get("d") if isinstance(payload.get("d"), dict) else payload
    rows = (
        body.get("data")
        or body.get("rows")
        or body.get("list")
        or payload.get("rows")
        or payload.get("list")
        or []
    )
    total = body.get("totalCount") if isinstance(body, dict) else None
    return rows, total


def filter_by_project_code(items):
    return [it for it in items if str(it.get("projectCode", "")).endswith(SUFFIX)]


def render_md(payload, rows, filtered, source):
    _, total = extract_rows(payload)
    lines = []
    lines.append("# 南宁商场项目列表（mallcoo.cn）")
    lines.append("")
    lines.append(f"- 接口：`{API_URL}`")
    lines.append(f"- 来源页：`{PAGE_URL}`")
    lines.append(f"- 抓取方式：`{source}`（direct=直连，cdp=浏览器内 fetch）")
    lines.append(f"- 接口 totalCount：{total}；本次返回条数：{len(rows)}")
    lines.append(f"- 筛选条件：`projectCode` 以 `{SUFFIX}` 结尾")
    lines.append(f"- 命中条数：{len(filtered)}")
    lines.append("")
    if not filtered:
        lines.append("_无命中数据_")
        return "\n".join(lines) + "\n"

    lines.append("## 命中项目一览")
    lines.append("")
    lines.append(
        "| # | projectCode | customerName | businessLineCnName | projectManager | projectTypeDesc | projectGradeDesc | isK8sDesc | vsVersion | createTime |"
    )
    lines.append(
        "|---|-------------|--------------|-------------------|----------------|-----------------|-------------------|-----------|-----------|------------|"
    )
    for i, it in enumerate(filtered, 1):
        lines.append(
            "| {idx} | {pc} | {cn} | {bn} | {pm} | {pt} | {pg} | {k8s} | {vs} | {ct} |".format(
                idx=i,
                pc=it.get("projectCode", ""),
                cn=it.get("customerName", ""),
                bn=it.get("businessLineCnName", ""),
                pm=it.get("projectManager", ""),
                pt=it.get("projectTypeDesc", ""),
                pg=it.get("projectGradeDesc", ""),
                k8s=it.get("isK8sDesc", ""),
                vs=it.get("vsVersion", ""),
                ct=it.get("createTime", "") or it.get("updateTime", ""),
            )
        )
    lines.append("")
    lines.append("## 命中项目详情")
    lines.append("")
    for i, it in enumerate(filtered, 1):
        lines.append(f"### {i}. {it.get('projectCode','')}")
        lines.append("")
        lines.append("| 字段 | 值 |")
        lines.append("|------|----|")
        for key in [
            "id", "projectCode", "projectName", "serviceName", "uniServiceName",
            "customerName", "customerId", "businessLineName", "businessLineCnName",
            "businessLineID", "namespace", "replicas", "projectType", "projectTypeDesc",
            "projectGrade", "projectGradeDesc", "isK8s", "isK8sDesc", "vsVersion",
            "devLangVersion", "sourceAddress", "autoBranchTest", "isNeedComplie",
            "testUrl", "simulationUrl", "productUrl",
            "testUrlAgent", "simulationUrlAgent", "productUrlAgent",
            "urlPath", "projectManager", "projectGroupNames",
            "testK8SCluster", "productK8SCluster", "status", "isDel",
            "createTime", "updateTime", "updator", "remark",
        ]:
            if key in it:
                lines.append(f"| {key} | {it.get(key)} |")
        lines.append("")
    lines.append("## 字段说明")
    lines.append("")
    lines.append("- `projectCode` / `projectName`：项目编码与名称（南宁产融环境下二者一致）")
    lines.append("- `customerName`：客户名称，本批数据均为「南宁产融开发环境」（customerId=38）")
    lines.append("- `businessLineCnName`：业务线中文名")
    lines.append("- `namespace`：K8s 命名空间")
    lines.append("- `replicas`：副本数")
    lines.append("- `projectTypeDesc`：项目类型（Web / 后端 等）")
    lines.append("- `projectGradeDesc`：项目等级")
    lines.append("- `isK8sDesc`：是否 k8s 部署")
    lines.append("- `vsVersion`：前端框架版本")
    lines.append("- `sourceAddress`：源码仓库地址")
    lines.append("- `testUrl` / `simulationUrl` / `productUrl`：测试 / 预发 / 生产 域名")
    lines.append("- `*Agent`：以 Agent 方式访问时的域名")
    lines.append("- `urlPath`：站点内路径")
    lines.append("- `projectManager`：项目负责人")
    lines.append("- `projectGroupNames`：所属项目组")
    lines.append("- `status` / `isDel`：状态与软删标记")
    lines.append("- `createTime` / `updateTime`：创建与最后修改时间")
    return "\n".join(lines) + "\n"


def main():
    payload, source = fetch_apps()
    rows, _ = extract_rows(payload)
    filtered = filter_by_project_code(rows)
    md = render_md(payload, rows, filtered, source)
    OUTPUT_MD.write_text(md, encoding="utf-8")
    print(f"[OK] 抓取方式={source}，返回 {len(rows)} 条，命中 {len(filtered)} 条，已写入 {OUTPUT_MD}")


if __name__ == "__main__":
    main()
