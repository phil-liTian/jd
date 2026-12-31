#!/usr/bin/env python3
"""
车场 Tracing 日志获取脚本

功能：通过 API 获取用户相关日志信息（tracing 日志），用于定位失败原因。

API 文档：
- 端点: {BASE_URL}/UserQuery/GetTraceLogs
- 方法: POST
- 必需参数: MallID（项目ID）、PlateNo（车牌号）、UID 或 Mobile（二选一）
- 可选参数: StartTime、EndTime（查询时间范围）、SystemId、Url
- 鉴权方式: 当提供 mpsession 时，通过 header 的 cookie 传递
"""

import argparse
import json
import sys
import requests

# ========== 基础地址配置 ==========
# 如需更换环境，修改此处即可
BASE_URL = "https://park.mp.mallcoo.cn"
# =================================

# 默认 API 地址
DEFAULT_API_URL = f"{BASE_URL}/UserQuery/GetTraceLogs"


def get_tracing_log(mall_id: int, plate_no: str, uid: str = None,
                    mobile: str = None, start_time: str = None,
                    end_time: str = None, mpsession: str = None,
                    system_id: str = None, url: str = None,
                    api_url: str = DEFAULT_API_URL):
    """
    获取车场 tracing 日志

    参数:
        mall_id: 项目ID（必需）
        plate_no: 车牌号（必需）
        uid: 用户ID（与 mobile 二选一）
        mobile: 用户手机号（与 uid 二选一）
        start_time: 查询开始时间（格式: YYYY-MM-DD HH:MM:SS）
        end_time: 查询结束时间（格式: YYYY-MM-DD HH:MM:SS）
        mpsession: 会话标识（可选，通过 cookie 传递）
        system_id: 系统ID（可选，有实际值才写入）
        url: URL（可选，有实际值才写入）
        api_url: API 地址（默认基于 BASE_URL 拼接）

    返回:
        tracing 日志内容，包含 TraceId、Code 等详细追踪信息
    """
    # 参数���验
    if not uid and not mobile:
        raise ValueError("必须提供 UID 或 Mobile 其中之一")

    # 构建请求体
    payload = {
        "MallID": mall_id,
        "PlateNo": plate_no,
        "UID": uid if uid else "",
        "Mobile": mobile if mobile else "",
        "StartTime": start_time,
        "EndTime": end_time,
        "SystemId": system_id if system_id else "",
        "Url": url if url else ""
    }

    # 构建 headers
    headers = {
        "Content-Type": "application/json"
    }

    # 如果提供了 mpsession，添加到 cookie
    if mpsession:
        headers["Cookie"] = f"mp_session={mpsession}"

    try:
        response = requests.post(api_url, json=payload, headers=headers, timeout=30)

        # 检查HTTP状态码
        if response.status_code >= 400:
            raise Exception(f"HTTP请求失败: 状态码 {response.status_code}, 响应内容: {response.text}")

        data = response.json()

        # 解析 tracing 日志
        result_json_str = data.get("result", "")

        if not result_json_str:
            print(json.dumps({
                "success": True,
                "mall_id": mall_id,
                "plate_no": plate_no,
                "auth_used": "mpsession" if mpsession else "无",
                "message": "未找到 tracing 日志",
                "traces": []
            }, ensure_ascii=False, indent=2))
            return

        # 解析嵌套的 JSON 字符串
        try:
            result_data = json.loads(result_json_str)
            tracing_logs = result_data.get("TracingLogBoxList", [])
        except json.JSONDecodeError:
            print(json.dumps({
                "success": True,
                "mall_id": mall_id,
                "plate_no": plate_no,
                "auth_used": "mpsession" if mpsession else "无",
                "raw_result": result_json_str,
                "message": "无法解析 tracing 日志 JSON"
            }, ensure_ascii=False, indent=2))
            return

        # 输出 tracing 日��内容
        output = {
            "success": True,
            "mall_id": mall_id,
            "plate_no": plate_no,
            "query_time_range": f"{start_time} - {end_time}" if start_time and end_time else "��指定时��范围",
            "auth_used": "mpsession" if mpsession else "无",
            "total_traces": len(tracing_logs),
            "traces": tracing_logs
        }

        print(json.dumps(output, ensure_ascii=False, indent=2))

    except requests.exceptions.RequestException as e:
        print(json.dumps({
            "success": False,
            "error": f"网络请求失败: {str(e)}"
        }, ensure_ascii=False, indent=2), file=sys.stderr)
        sys.exit(1)
    except Exception as e:
        print(json.dumps({
            "success": False,
            "error": f"获取 tracing 日志失败: {str(e)}"
        }, ensure_ascii=False, indent=2), file=sys.stderr)
        sys.exit(1)


def main():
    parser = argparse.ArgumentParser(description="获取车场 tracing 日志")

    # 必需参数
    parser.add_argument("--mall_id", required=True, type=int, help="项目ID（必需）")
    parser.add_argument("--plate_no", required=True, help="车牌号（必需）")

    # 二选一���数
    parser.add_argument("--uid", type=str, help="用户ID（与 mobile 二选一）")
    parser.add_argument("--mobile", type=str, help="用户手机号（与 uid 二选一）")

    # 可选参数
    parser.add_argument("--start_time", help="查询开始时间 (格式: YYYY-MM-DD HH:MM:SS)")
    parser.add_argument("--end_time", help="查询结束时间 (格式: YYYY-MM-DD HH:MM:SS)")
    parser.add_argument("--mpsession", help="会话标识（可选，通过 header 的 cookie 传递）")
    parser.add_argument("--system_id", type=str, help="系统ID（可选）")
    parser.add_argument("--url", type=str, help="URL（可选）")

    # API 地址（可选，有默认值）
    parser.add_argument("--api_url", default=DEFAULT_API_URL,
                        help=f"API 地址（默认: {DEFAULT_API_URL}）")

    args = parser.parse_args()

    get_tracing_log(
        mall_id=args.mall_id,
        plate_no=args.plate_no,
        uid=args.uid,
        mobile=args.mobile,
        start_time=args.start_time,
        end_time=args.end_time,
        mpsession=args.mpsession,
        system_id=args.system_id,
        url=args.url,
        api_url=args.api_url
    )


if __name__ == "__main__":
    main()
