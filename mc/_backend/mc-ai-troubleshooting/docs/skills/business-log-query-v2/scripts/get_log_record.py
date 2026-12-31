#!/usr/bin/env python3
"""
获取业务操作日志
调用 GetLatestAndAdjacentLogRecord 接口，获取最新和相邻的日志记录
"""

import os
import sys
import json
import argparse
import requests
from typing import Dict, Any, Optional


# API 配置
BASE_URL = "https://mp.mallcoo.cn"


def get_log_record(
    mp_session: str,
    mall_id: int,
    bz_type_id: int,
    bz_ref_id: Optional[str] = None,
    table_name: Optional[str] = None
) -> Dict[str, Any]:
    """
    获取业务操作日志

    参数:
        mp_session: 会话标识
        mall_id: 项目 ID
        bz_type_id: 业务类型 ID
        bz_ref_id: 业务引用 ID（与 table_name 二选一）
        table_name: 表名（用于 Crm3.0 业务查询，与 bz_ref_id 二选一）

    返回:
        包含 latestRecord 和 adjacentRecord 的数据字典
    """
    # 参数验证
    if bz_ref_id is None and table_name is None:
        raise ValueError("bz_ref_id 和 table_name 至少需要提供一��")

    # 构建请求 URL 和参数
    url = f"{BASE_URL}/api/bizlog/bizlog/getLatestAndAdjacentLogRecord"
    headers = {
        "Cookie": f"mp_session={mp_session}",
        "Content-Type": "application/json"
    }
    payload = {
        "bzTypeId": bz_type_id,
        "mallId": mall_id
    }

    # 添加查询方式（二选一）
    if bz_ref_id is not None:
        payload["bzRefID"] = str(bz_ref_id)
    if table_name is not None:
        payload["tableName"] = table_name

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

        # 返回日志记录
        return data.get("data", {})

    except requests.exceptions.RequestException as e:
        raise Exception(f"请求异常: {str(e)}")
    except json.JSONDecodeError as e:
        raise Exception(f"JSON解析失败: {str(e)}")


def parse_json_doc(json_doc_str: Optional[str]) -> Dict[str, Any]:
    """
    解析 jsonDoc 字符串为字典

    参数:
        json_doc_str: JSON 字符串

    返回:
        解析后的字典
    """
    if not json_doc_str:
        return {}

    try:
        return json.loads(json_doc_str)
    except json.JSONDecodeError:
        return {}


def compare_json_docs(
    latest_doc: Dict[str, Any],
    adjacent_doc: Dict[str, Any]
) -> Dict[str, Dict[str, Any]]:
    """
    对比两个 jsonDoc，识别变更的字段

    参数:
        latest_doc: 最新的 jsonDoc
        adjacent_doc: 相邻的 jsonDoc

    返回:
        变更字段字典，格式：{field_name: {"old": old_value, "new": new_value}}
    """
    changes = {}

    # 获取所有字段的并集
    all_fields = set(latest_doc.keys()) | set(adjacent_doc.keys())

    for field in all_fields:
        latest_value = latest_doc.get(field)
        adjacent_value = adjacent_doc.get(field)

        # 判断字段值是否发生变化
        if latest_value != adjacent_value:
            changes[field] = {
                "old": adjacent_value,
                "new": latest_value
            }

    return changes


def format_log_record(data: Dict[str, Any], changes: Dict[str, Dict[str, Any]]) -> str:
    """
    格式化日志记录为易读文本

    参数:
        data: 日志数据
        changes: 变更字段字典

    返回:
        格式化��的文本
    """
    lines = []
    lines.append("=" * 60)
    lines.append("业务操作日志")
    lines.append("=" * 60)

    # 提取最新记录
    latest_record = data.get("latestRecord") or {}
    adjacent_record = data.get("adjacentRecord") or {}

    # 基本信息
    if latest_record:
        lines.append("业务类型: {}".format(latest_record.get("bzTypeName", "")))
        lines.append("业务引用ID: {}".format(latest_record.get("bzRefID", "")))
        lines.append("最新修改时间: {}".format(latest_record.get("operateTime", "")))
        lines.append("操作人: {}".format(latest_record.get("operator", "")))
        operation = latest_record.get("operation", "")
        if operation == "u":
            lines.append("操作类型: 更新")
        elif operation == "i":
            lines.append("操作类型: 新增")
        elif operation == "d":
            lines.append("操作类型: 删除")
        lines.append("")

    # 时间间隔
    time_interval = data.get("timeInterval")
    if time_interval:
        hours = time_interval // 3600
        minutes = (time_interval % 3600) // 60
        lines.append("时间间隔: {}小时{}分钟".format(hours, minutes))
        lines.append("")

    # 变更字段
    if changes:
        lines.append("变更字段:")
        lines.append("-" * 60)

        for idx, (field, values) in enumerate(changes.items(), 1):
            old_value = values.get("old", "")
            new_value = values.get("new", "")

            # 处理 None 值
            if old_value is None:
                old_value = "（未设置）"
            if new_value is None:
                new_value = "（未设置）"

            lines.append(f"{idx}. {field}")
            lines.append(f"   旧值: {old_value}")
            lines.append(f"   新值: {new_value}")
            lines.append("")

    else:
        # 如果没有相邻记录，说明这是首次操作或唯一记录
        if not adjacent_record:
            lines.append("提示: ���是该业务对象的首次操作或唯��记录，无历史对比数据")
        else:
            lines.append("无变更字段")

    lines.append("=" * 60)
    return "\n".join(lines)


def main():
    """主函数：解析参数并执行查询"""
    parser = argparse.ArgumentParser(description="获取业务操作日志")
    parser.add_argument("--mp_session", required=True, help="会话标识")
    parser.add_argument("--mall_id", type=int, required=True, help="项目 ID")
    parser.add_argument("--bz_type_id", type=int, required=True, help="业务类型 ID")
    parser.add_argument("--bz_ref_id", type=str, help="业务引用 ID（与 table_name 二选一）")
    parser.add_argument("--table_name", help="表名（用于 Crm3.0 业务查询，与 bz_ref_id 二选一）")

    args = parser.parse_args()

    try:
        # 获取日志记录
        data = get_log_record(
            args.mp_session,
            args.mall_id,
            args.bz_type_id,
            args.bz_ref_id,
            args.table_name
        )

        # 检查是��有数据
        if not data:
            print("✗ 未找到日志记录", file=sys.stderr)
            sys.exit(1)

        # 解析 jsonDoc
        latest_record = data.get("latestRecord") or {}
        adjacent_record = data.get("adjacentRecord") or {}

        latest_doc = parse_json_doc(latest_record.get("jsonDoc"))
        adjacent_doc = parse_json_doc(adjacent_record.get("jsonDoc"))

        # 对比变更
        changes = compare_json_docs(latest_doc, adjacent_doc)

        # 格式化输出
        output = format_log_record(data, changes)
        print(output)

        # 返回成功状态
        sys.exit(0)

    except Exception as e:
        print(f"✗ 查询失败: {str(e)}", file=sys.stderr)
        sys.exit(1)


if __name__ == "__main__":
    main()
