#!/usr/bin/env python3
"""
运维组件状态查询脚本

功能：通过 API 查询运维组件的运行状态

API 文档：
- 方法: GET
- 鉴权方式: 通过 header 的 Cookie 传递 mp_session
- 返回: 组件状态信息，重点提取 msg 字段
"""

import argparse
import json
import sys
import requests


# API 地址配置
API_URL = "https://mp.mallcoo.cn/api/bizlog/claw/querySaasCheck"


def check_component_status(mp_session: str):
    """
    查询运维组件状态

    参数:
        mp_session: 会话标识（必需，通过 header 的 Cookie 传递）

    返回:
        组件状态信息，包含 msg 字段描述
    """
    # 参数校验
    if not mp_session:
        raise ValueError("必须提供 mp_session参数")

    # 构建 headers
    headers = {
        "Content-Type": "application/json",
        "Cookie": f"mp_session={mp_session}"
    }

    try:
        # 发起 GET 请求
        response = requests.get(API_URL, headers=headers, timeout=30)

        # ���� HTTP 状态码
        if response.status_code >= 400:
            raise Exception(f"HTTP请求失败: 状态码 {response.status_code}, 响应内容: {response.text}")

        data = response.json()

        # 检查业务错误码（m=1 表示成功）
        if data.get("m") != 1:
            error_msg = data.get("e", "未知错误")
            raise Exception(f"API业务错误: {error_msg}")

        # 提取状态信息
        status_data = data.get("d", {})
        msg = status_data.get("msg", "未获取到状态信息")

        # 输出状态信息
        result = {
            "success": True,
            "query_params": {
                "api_url": API_URL
            },
            "auth_used": "mp_session",
            "status": {
                "message": msg,
                "raw_data": status_data
            }
        }

        print(json.dumps(result, ensure_ascii=False, indent=2))

    except requests.exceptions.RequestException as e:
        print(json.dumps({
            "success": False,
            "error": f"网络请求失败: {str(e)}",
            "api_url": API_URL
        }, ensure_ascii=False, indent=2), file=sys.stderr)
        sys.exit(1)
    except Exception as e:
        print(json.dumps({
            "success": False,
            "error": f"查询组件状态失败: {str(e)}",
            "api_url": API_URL
        }, ensure_ascii=False, indent=2), file=sys.stderr)
        sys.exit(1)


def main():
    parser = argparse.ArgumentParser(description="查询运维组件状态")

    # 必需参数
    parser.add_argument("--mp_session", required=True, help="会话标识（必需，通过 header 的 Cookie 传递）")

    args = parser.parse_args()

    check_component_status(
        mp_session=args.mp_session
    )


if __name__ == "__main__":
    main()
