#!/usr/bin/env python3
"""
车场业务日志获取脚本

功能：通过 API 获取用户相关订单信息（车场缴费记录）

API 文档：
- 端点: {BASE_URL}/UserQuery/GetUserParkingRecord
- 方法: POST
- 必需参数: MallID（项目ID）、PlateNo（车牌号）、UID 或 Mobile（二选一）
- 可选参数: StartTime、EndTime（查询时间范围）
- 鉴权方式: 当提供 mp_session 时，通过 header 的 cookie 传递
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
DEFAULT_API_URL = f"{BASE_URL}/UserQuery/GetUserParkingRecord"


def get_business_log(mall_id: int, plate_no: str, uid: str = None,
                     mobile: str = None, start_time: str = None,
                     end_time: str = None, mp_session: str = None,
                     api_url: str = DEFAULT_API_URL):
    """
    �������取车场业务日志（用户订单记录）

    参数:
        mall_id: 项目ID（必需）
        plate_no: 车牌号（必需）
        uid: 用户ID（与 mobile 二选一）
        mobile: 用户手机号（与 uid 二选一）
        start_time: 查询开始时间（格式: YYYY-MM-DD HH:MM:SS）
        end_time: 查询结束时间（格式: YYYY-MM-DD HH:MM:SS）
        mp_session: 会话标识（通过 cookie 传递）
        api_url: API 地址（默认基于 BASE_URL 拼接）

    返回:
        业务日志内容（订单记录列表）
    """
    # 参数校验
    if not uid and not mobile:
        raise ValueError("必须提供 UID 或 Mobile 其中之一")

    # 构建请求体
    payload = {
        "MallID": mall_id,
        "PlateNo": plate_no,
        "UID": uid if uid else "",
        "Mobile": mobile if mobile else "",
        "StartTime": start_time,
        "EndTime": end_time
    }

    # 构建 headers
    headers = {
        "Content-Type": "application/json"
    }

    # 如果提供了 mp_session，添加到 cookie
    if mp_session:
        headers["Cookie"] = f"mp_session={mp_session}"

    try:
        response = requests.post(api_url, json=payload, headers=headers, timeout=30)

        # 检查HTTP状态码
        if response.status_code >= 400:
            raise Exception(f"HTTP请求失败: 状态码 {response.status_code}, 响应内容: {response.text}")

        data = response.json()

        # 输出原始响应内容
        result = {
            "success": True,
            "mall_id": mall_id,
            "plate_no": plate_no,
            "query_time_range": f"{start_time} - {end_time}" if start_time and end_time else "未指定时间范围",
            "auth_used": "mp_session" if mp_session else "无",
            "response": data
        }

        print(json.dumps(result, ensure_ascii=False, indent=2))

    except requests.exceptions.RequestException as e:
        print(json.dumps({
            "success": False,
            "error": f"网�����������失败: {str(e)}"
        }, ensure_ascii=False, indent=2), file=sys.stderr)
        sys.exit(1)
    except Exception as e:
        print(json.dumps({
            "success": False,
            "error": f"获取业务日志失败: {str(e)}"
        }, ensure_ascii=False, indent=2), file=sys.stderr)
        sys.exit(1)


def main():
    parser = argparse.ArgumentParser(description="获取车场用户订单记录（业务日志）")

    # 必需参数
    parser.add_argument("--mall_id", required=True, type=int, help="项目ID（必需）")
    parser.add_argument("--plate_no", required=True, help="车牌号（必需）")

    # 二选一参数
    parser.add_argument("--uid", type=str, help="用户ID（与 mobile 二选一）")
    parser.add_argument("--mobile", type=str, help="用户手机号（与 uid 二选一）")

    # 可选参数
    parser.add_argument("--start_time", help="查询开始时间 (格式: YYYY-MM-DD HH:MM:SS)")
    parser.add_argument("--end_time", help="查��结束���间 (格式: YYYY-MM-DD HH:MM:SS)")
    parser.add_argument("--mp_session", help="会话标识（通过 header 的 cookie 传递）")

    # API 地址（可选，有默认值）
    parser.add_argument("--api_url", default=DEFAULT_API_URL,
                        help=f"API 地址（默认: {DEFAULT_API_URL}）")

    args = parser.parse_args()

    get_business_log(
        mall_id=args.mall_id,
        plate_no=args.plate_no,
        uid=args.uid,
        mobile=args.mobile,
        start_time=args.start_time,
        end_time=args.end_time,
        mp_session=args.mp_session,
        api_url=args.api_url
    )


if __name__ == "__main__":
    main()
