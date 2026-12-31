#!/usr/bin/env python3
"""
运维组件状态查询脚本

功能：通过 API 查询运维组件的运行状态

API 文档：
- 方法: GET
- 环境支持: prod（正式）、test（测试）
- 鉴权方式: 通过 header 的 Cookie 传递 mpsession
- 返回: 组件状态信息，重点提取 msg 字段
"""

import argparse
import json
import sys
import requests


# API 地址配置
API_URLS = {
    "prod": "https://mp-t.mallcoo.cn/api/bizlog/claw/querySaasCheck",
    "test": "https://mp-t.mallcoo.cn/api/bizlog/claw/querySaasCheck"
}


def check_component_status(mpsession: str, env: str = "prod"):
    """
    查询运维组件状态

    参数:
        mpsession: 会话标识（必需，通过 header 的 Cookie 传递）
        env: 环境选择（默认: prod，可选值: prod, test）

    返回:
        组件状态信息，包含 msg 字段描述
    """
    # 参数校验
    if not mpsession:
        raise ValueError("必须提供 mpsession 参数")

    if env not in API_URLS:
        raise ValueError(f"无效的环境参数: {env}，可选值: {', '.join(API_URLS.keys())}")

    # 获取对应环境的 API 地址
    api_url = API_URLS[env]

    # 构建 headers
    headers = {
        "Content-Type": "application/json",
        "Cookie": f"mp_session={mpsession}"
    }

    try:
        # 发起 GET 请求
        response = requests.get(api_url, headers=headers, timeout=30)

        # 检查 HTTP 状态码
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
                "env": env,
                "api_url": api_url
            },
            "auth_used": "mpsession",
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
            "env": env,
            "api_url": api_url
        }, ensure_ascii=False, indent=2), file=sys.stderr)
        sys.exit(1)
    except Exception as e:
        print(json.dumps({
            "success": False,
            "error": f"查询组件状态失败: {str(e)}",
            "env": env,
            "api_url": api_url
        }, ensure_ascii=False, indent=2), file=sys.stderr)
        sys.exit(1)


def main():
    parser = argparse.ArgumentParser(description="查询运维组件状态")

    # 必需参数
    parser.add_argument("--mpsession", required=True, help="会话标识（必需，通过 header 的 Cookie 传递）")

    # 环境选择参数
    parser.add_argument("--env",
                        default="prod",
                        choices=["prod", "test"],
                        help="环境选择（默认: prod，可选值: prod=正式环境, test=测试环境）")

    args = parser.parse_args()

    check_component_status(
        mpsession=args.mpsession,
        env=args.env
    )


if __name__ == "__main__":
    main()
