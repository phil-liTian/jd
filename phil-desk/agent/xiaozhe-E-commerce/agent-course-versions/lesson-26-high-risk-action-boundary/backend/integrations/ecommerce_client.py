"""第 26 课：小哲电商后端只读客户端。业务事实读取集中在集成层。"""

from __future__ import annotations

import os
from typing import Any

import httpx

from config.settings import DEFAULT_ECOMMERCE_BASE_URL
from tools.runtime_context import order_user_id


def ecommerce_base_url() -> str:
    """解析小哲电商后端地址。"""
    return os.getenv("ECOMMERCE_BASE_URL", os.getenv("AGENT_ECOMMERCE_BASE_URL", DEFAULT_ECOMMERCE_BASE_URL)).rstrip("/")

def ecommerce_get(path: str) -> dict[str, Any] | list[Any] | None:
    """调用小哲电商后端只读接口并返回 data。"""
    response = httpx.get(f"{ecommerce_base_url()}{path}", timeout=5)
    response.raise_for_status()
    payload = response.json()
    if not isinstance(payload, dict) or payload.get("success") is not True:
        return None
    return payload.get("data")

def order_fact_from_ecommerce(target_order_no: str, current_user_id: str) -> tuple[dict[str, Any] | None, bool]:
    """优先从运行时上下文或小哲业务后端读取订单事实。"""
    try:
        order = ecommerce_get(f"/api/orders/{target_order_no}")
    except Exception:
        return None, True
    if not isinstance(order, dict):
        return None, True
    owner = order_user_id(order)
    return order, not owner or owner == current_user_id

def logistics_fact_from_ecommerce(target_order_no: str) -> dict[str, Any] | None:
    """优先从订单事实和业务后端读取物流状态。"""
    try:
        logistics = ecommerce_get(f"/api/orders/{target_order_no}/logistics")
    except Exception:
        return None
    return logistics if isinstance(logistics, dict) else None
