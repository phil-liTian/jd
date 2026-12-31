#!/usr/bin/env python3
"""
获取基础业务配置列表
调用 GetBasicDataList 接口，获取所有业务类型（bzTypeID 和 name）
"""

import os
import sys
import json
import argparse
import requests
from typing import Dict, Any, List


# API 配置
BASE_URL = "https://mp.mallcoo.cn"


def get_basic_data_list(mp_session: str) -> List[Dict[str, Any]]:
    """
    获取基础业务配置列表

    参数:
        mp_session: 会话标识

    返回:
        业务类型列表，每个元素包含 bzTypeID 和 name
    """
    # 构建请求 URL 和参数
    url = f"{BASE_URL}/api/bizlog/bizlog/getBasicDataList"
    headers = {
        "Cookie": f"mp_session={mp_session}",
        "Content-Type": "application/json"
    }
    payload = {
        "code": 3
    }

    try:
        # 发起 POST 请求
        response = requests.post(url, headers=headers, json=payload, timeout=30)

        # 检查 HTTP 状态码
        if response.status_code >= 400:
            raise Exception(f"HTTP请求失败: 状态码 {response.status_code}, 响应内容: {response.text}")

        # 解析响应
        result = response.json()

        # 检查业务状态码
        if result.get("m") != 1:
            error_msg = result.get("e", "未知错误")
            raise Exception(f"API调用失败: {error_msg}")

        # 提取数据
        data = result.get("d", {})
        if data.get("bizCode") != 1:
            error_msg = data.get("msg", "未知错误")
            raise Exception(f"业务逻辑错误: {error_msg}")

        # 返回业务类型列表
        business_types = data.get("data", [])
        return business_types

    except requests.exceptions.RequestException as e:
        raise Exception(f"请求异常: {str(e)}")
    except json.JSONDecodeError as e:
        raise Exception(f"JSON解析失败: {str(e)}")


def format_business_types(business_types: List[Dict[str, Any]]) -> str:
    """
    格式���业务类型列表为易读文本

    参数:
        business_types: 业务类型列表

    返回:
        格式化后的文本
    """
    lines = []
    lines.append("=" * 60)
    lines.append("业务类型列表")
    lines.append("=" * 60)

    for item in business_types:
        bz_type_id = item.get("bzTypeID", "")
        name = item.get("name", "")
        lines.append(f"  {bz_type_id}: {name}")

    lines.append("=" * 60)
    lines.append(f"共 {len(business_types)} 个业务类型")
    lines.append("=" * 60)

    return "\n".join(lines)


def main():
    """主函数：解析参数并执行查询"""
    parser = argparse.ArgumentParser(description="获取基础业务配置列表")
    parser.add_argument("--mp_session", required=True, help="会话标识")

    args = parser.parse_args()

    try:
        # 获取业务类型列表
        business_types = get_basic_data_list(args.mp_session)

        # 格式化输出
        output = format_business_types(business_types)
        print(output)

        # 返回成功状��
        sys.exit(0)

    except Exception as e:
        print(f"✗ 查询失败: {str(e)}", file=sys.stderr)
        sys.exit(1)


if __name__ == "__main__":
    main()
