#!/usr/bin/env python3
"""
查询支付中心业务日志
调用 queryAll/list 接口，查询支付订单、缴费记录、支付失败等业务日志，支持时间范围筛选
"""

import os
import sys
import json
import argparse
import requests
from typing import Dict, Any, Optional, List
from datetime import datetime, timedelta
import re


# 测试环境配置
BASE_URL = "https://mp.mallcoo.cn"
INDEX_CONFIG = "prod-biz-log-*paycenter*"


def parse_iso_datetime(time_str: str) -> Optional[datetime]:
    """
    解析 ISO 8601 时间字符串为 datetime 对象（兼容 Python 3.6）
    
    参数:
        time_str: ISO 8601 格式时间字符串
        
    返回:
        datetime 对象，解析失败返回 None
    """
    if not time_str:
        return None
    
    try:
        # 处理时区信息
        time_str = time_str.replace("Z", "+00:00")
        
        # 尝试多种格式
        formats = [
            "%Y-%m-%dT%H:%M:%S.%f%z",
            "%Y-%m-%dT%H:%M:%S%z",
            "%Y-%m-%dT%H:%M:%S.%f",
            "%Y-%m-%dT%H:%M:%S",
        ]
        
        for fmt in formats:
            try:
                return datetime.strptime(time_str[:26], fmt[:26])
            except ValueError:
                continue
        
        # 如果都失败，尝试手动解析
        # 格式：2026-03-31T19:52:27.1876696+08:00
        match = re.match(r'(\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2})(?:\.(\d+))?(?:([+-]\d{2}:\d{2}))?', time_str)
        if match:
            base_time = match.group(1)
            return datetime.strptime(base_time, "%Y-%m-%dT%H:%M:%S")
        
        return None
    except (ValueError, TypeError):
        return None


def parse_time(time_str: str) -> Optional[datetime]:
    """
    解析时间字符串为 datetime 对象

    参数:
        time_str: 时间字符串，支持多种格式

    返回:
        datetime 对象，解析失败返回 None
    """
    formats = [
        "%Y-%m-%d %H:%M:%S",
        "%Y-%m-%d",
        "%Y/%m/%d %H:%M:%S",
        "%Y/%m/%d",
    ]

    for fmt in formats:
        try:
            return datetime.strptime(time_str.strip(), fmt)
        except ValueError:
            continue

    return None


def validate_time_format(time_str: str) -> bool:
    """
    验证时间格式是否正确

    参数:
        time_str: 时间字符串

    返回:
        是否合法
    """
    return parse_time(time_str) is not None


def get_default_time_range() -> tuple:
    """
    获取默认时间范围（最近一个月）

    返回:
        (create_time_start, create_time_end) 元组
    """
    end_time = datetime.now()
    start_time = end_time - timedelta(days=30)

    # 格式化时间
    start_str = start_time.strftime("%Y-%m-%d %H:%M:%S")
    end_str = end_time.strftime("%Y-%m-%d %H:%M:%S")

    return start_str, end_str


def parse_time_range(
    create_time_start: Optional[str],
    create_time_end: Optional[str]
) -> tuple:
    """
    解析并验证时间范围参数

    参数:
        create_time_start: 开始时间字符串
        create_time_end: 结束时间字符串

    返回:
        (create_time_start, create_time_end) 元组

    异常:
        ValueError: 时间格式不正确或时间范围不合理
    """
    # 如果都未指定，返回默认值（最近一个月）
    if not create_time_start and not create_time_end:
        return get_default_time_range()

    # 解析开始时间
    if create_time_start:
        start_dt = parse_time(create_time_start)
        if start_dt is None:
            raise ValueError(f"开始时间格式不正确：{create_time_start}，请使用 YYYY-MM-DD 或 YYYY-MM-DD HH:mm:ss 格式")
        start_str = start_dt.strftime("%Y-%m-%d %H:%M:%S")
    else:
        # 如果只指定了结束时间，开始时间往前推 30 天
        end_dt = parse_time(create_time_end)
        if end_dt is None:
            raise ValueError(f"结束时间格式不正确：{create_time_end}，请使用 YYYY-MM-DD 或 YYYY-MM-DD HH:mm:ss 格式")
        start_dt = end_dt - timedelta(days=30)
        start_str = start_dt.strftime("%Y-%m-%d %H:%M:%S")
        end_str = end_dt.strftime("%Y-%m-%d %H:%M:%S")
        return start_str, end_str

    # 解析结束时间
    if create_time_end:
        end_dt = parse_time(create_time_end)
        if end_dt is None:
            raise ValueError(f"结束时间格式不正确：{create_time_end}，请使用 YYYY-MM-DD 或 YYYY-MM-DD HH:mm:ss 格式")
        end_str = end_dt.strftime("%Y-%m-%d %H:%M:%S")
    else:
        # 如果只指定了开始时间，结束时间设为当天 23:59:59
        start_dt = parse_time(create_time_start)
        end_dt = datetime(start_dt.year, start_dt.month, start_dt.day, 23, 59, 59)
        end_str = end_dt.strftime("%Y-%m-%d %H:%M:%S")

    # 验证时间范围
    start_dt = parse_time(start_str)
    end_dt = parse_time(end_str)

    if start_dt > end_dt:
        raise ValueError("开始时间不能晚于结束时间")

    # 限制最大时间范围为 1 个月
    if (end_dt - start_dt).days > 30:
        raise ValueError("时间范围不能超过 1 个月")

    return start_str, end_str


def query_paycenter_log(
    mp_session: str,
    mall_id: int,
    biz_name: str,
    pay_order_id: Optional[str] = None,
    pay_order_no: Optional[str] = None,
    create_time_start: Optional[str] = None,
    create_time_end: Optional[str] = None
) -> tuple:
    """
    查询支付中心业务日志

    参数:
        mp_session: 会话标识
        mall_id: 项目 ID
        biz_name: 业务名称（paycenter）
        pay_order_id: 支付订单编号（与 pay_order_no 至少提供一个）
        pay_order_no: 业务订单号（与 pay_order_id 至少提供一个）
        create_time_start: 查询开始时间
        create_time_end: 查询结束时间

    返回:
        (日志列表，时间范围字符串) 元组
    """
    # 参数验证
    if pay_order_id is None and pay_order_no is None:
        raise ValueError("pay_order_id 和 pay_order_no 至少需要提供一个")

    # 解析时间范围
    time_start, time_end = parse_time_range(create_time_start, create_time_end)

    # 构建请求 URL（测试环境）
    url = f"{BASE_URL}/api/mkassist/queryAll/list"

    # 构建请求头
    headers = {
        "Cookie": f"mp_session={mp_session}",
        "Content-Type": "application/json"
    }

    # 构建请求体
    payload = {
        "bizName": biz_name,
        "mallId": str(mall_id),
        "noPaging": True,
        "paging": {
            "availCnt": 0,
            "availPage": 0,
            "index": 0,
            "size": 10
        },
        "plateNo": "",
        "tracingId": "",
        "index": INDEX_CONFIG,
        "createTimeStart": time_start,
        "createTimeEnd": time_end
    }

    # 添加订单标识
    if pay_order_id is not None:
        payload["payOrderId"] = pay_order_id
    if pay_order_no is not None:
        payload["payOrderNo"] = pay_order_no

    try:
        # 发起 POST 请求
        response = requests.post(url, headers=headers, json=payload, timeout=30)

        # 检查 HTTP 状态码
        if response.status_code >= 400:
            raise Exception(f"HTTP 请求失败：状态码 {response.status_code}, 响应内容：{response.text}")

        # 解析响应
        result = response.json()

        # 检查业务状态码
        if result.get("m") != 1:
            error_msg = result.get("e", "未知错误")
            raise Exception(f"API 调用失败：{error_msg}")

        # 提取数据
        data = result.get("d", {})
        log_list = data.get("data", [])

        # 按 entity.body.createTime 倒序排序
        sorted_logs = sort_logs_by_time(log_list)

        # 生成时间范围描述
        time_range_desc = f"{time_start} ~ {time_end}"

        return sorted_logs, time_range_desc

    except requests.exceptions.RequestException as e:
        raise Exception(f"请求异常：{str(e)}")
    except json.JSONDecodeError as e:
        raise Exception(f"JSON 解析失败：{str(e)}")


def sort_logs_by_time(logs: List[Dict[str, Any]]) -> List[Dict[str, Any]]:
    """
    按时间倒序排列日志

    参数:
        logs: 日志列表

    返回:
        按时间倒序排列的日志列表
    """
    def extract_create_time(log: Dict[str, Any]) -> Optional[datetime]:
        """提取日志的创建时间"""
        try:
            entity = log.get("entity", {})
            body = entity.get("body", {})
            create_time_str = body.get("createTime")

            if not create_time_str:
                return None

            # 使用兼容 Python 3.6 的方法解析 ISO 8601 时间
            return parse_iso_datetime(create_time_str)

        except (ValueError, TypeError):
            return None

    # 按 createTime 倒序排序（最新的在前）
    sorted_logs = sorted(
        logs,
        key=lambda x: extract_create_time(x) or datetime.min,
        reverse=True
    )

    return sorted_logs


def format_logs(logs: List[Dict[str, Any]], biz_name: str, time_range: str) -> str:
    """
    格��化日志为易读文本

    参数:
        logs: 日志列表
        biz_name: 业务名称
        time_range: 时间范围描述

    返回:
        格式化后的文本
    """
    lines = []
    lines.append("=" * 80)
    lines.append(f"支付中心业务日志 - {biz_name}")
    lines.append("=" * 80)
    lines.append(f"时间范围：{time_range}")
    lines.append(f"找到 {len(logs)} 条日志记录")
    lines.append("")

    if not logs:
        lines.append("无日志记录")
        lines.append("=" * 80)
        return "\n".join(lines)

    for idx, log in enumerate(logs, 1):
        entity = log.get("entity", {})
        body = entity.get("body", {})
        header = entity.get("header", {})

        desc = body.get("desc", "")
        create_time = body.get("createTime", "")

        # 提取基本信息
        pay_order_id = header.get("payOrderId", "")
        pay_order_no = header.get("payOrderNo", "")
        mall_id = header.get("mallID", "")
        tracing_id = header.get("tracingId", "")

        # 格式化时间（兼容 Python 3.6）
        formatted_time = ""
        if create_time:
            time_obj = parse_iso_datetime(create_time)
            if time_obj:
                formatted_time = time_obj.strftime("%Y-%m-%d %H:%M:%S")
            else:
                formatted_time = create_time

        lines.append(f"{idx}. [{formatted_time}]")
        lines.append(f"   描述：{desc}")
        if pay_order_id:
            lines.append(f"   支付订单编号：{pay_order_id}")
        if pay_order_no:
            lines.append(f"   业务订单号：{pay_order_no}")
        lines.append(f"   项目 ID: {mall_id}")
        lines.append(f"   追踪 ID: {tracing_id}")
        lines.append("")

    lines.append("=" * 80)
    return "\n".join(lines)


def main():
    """主函数：解析参数并执行查询"""
    parser = argparse.ArgumentParser(description="查询支付中心业务日志")
    parser.add_argument("--mp_session", required=True, help="会话标识")
    parser.add_argument("--mall_id", type=int, required=True, help="项目 ID")
    parser.add_argument("--biz_name", required=True, help="业务名称")
    parser.add_argument("--pay_order_id", help="支付订单编号（与 pay_order_no 至少提供一个）")
    parser.add_argument("--pay_order_no", help="业务订单号（与 pay_order_id 至少提供一个）")
    parser.add_argument("--create_time_start", help="查询开始时间（格式：YYYY-MM-DD 或 YYYY-MM-DD HH:mm:ss）")
    parser.add_argument("--create_time_end", help="查询结束时间（格式：YYYY-MM-DD 或 YYYY-MM-DD HH:mm:ss）")

    args = parser.parse_args()

    try:
        # 查询日志
        logs, time_range = query_paycenter_log(
            args.mp_session,
            args.mall_id,
            args.biz_name,
            args.pay_order_id,
            args.pay_order_no,
            args.create_time_start,
            args.create_time_end
        )

        # 格式化输出
        output = format_logs(logs, args.biz_name, time_range)
        print(output)

        # 返回成功状态
        sys.exit(0)

    except ValueError as e:
        print(f"✗ 参数错误：{str(e)}", file=sys.stderr)
        sys.exit(1)
    except Exception as e:
        print(f"✗ 查询失败：{str(e)}", file=sys.stderr)
        sys.exit(1)


if __name__ == "__main__":
    main()
