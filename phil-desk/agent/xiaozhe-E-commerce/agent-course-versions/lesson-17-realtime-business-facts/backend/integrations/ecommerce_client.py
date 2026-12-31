"""第 17 课：小哲电商后端只读客户端。实时订单、物流和商品事实必须从业务系统读取。"""

from __future__ import annotations

import os
from typing import Any

import httpx

from config.settings import DEFAULT_ECOMMERCE_BASE_URL


def ecommerce_base_url() -> str:
    """解析小哲电商业务后端地址。"""
    return os.getenv("ECOMMERCE_BASE_URL", os.getenv("AGENT_ECOMMERCE_BASE_URL", DEFAULT_ECOMMERCE_BASE_URL)).rstrip("/")

def ecommerce_get(path: str) -> dict[str, Any] | list[Any] | None:
    """调用小哲电商后端只读接口并返回 data 字段。"""
    response = httpx.get(f"{ecommerce_base_url()}{path}", timeout=5)
    response.raise_for_status()
    payload = response.json()
    if not isinstance(payload, dict) or payload.get("success") is not True:
        return None
    return payload.get("data")

def order_fact_from_ecommerce(target_order_no: str, current_user_id: str) -> tuple[dict[str, Any] | None, bool]:
    """查询订单事实，并返回它是否属于当前登录用户。"""
    try:
        order = ecommerce_get(f"/api/orders/{target_order_no}")
    except Exception:
        return None, True
    if not isinstance(order, dict):
        return None, True
    return order, str(order.get("userId") or "") == current_user_id

def logistics_fact_from_ecommerce(target_order_no: str) -> dict[str, Any] | None:
    """查询订单物流事实。"""
    try:
        logistics = ecommerce_get(f"/api/orders/{target_order_no}/logistics")
    except Exception:
        return None
    return logistics if isinstance(logistics, dict) else None

def product_catalog_from_ecommerce() -> list[dict[str, Any]]:
    """读取商品目录，用于把用户提到的商品名映射到 SKU。"""
    try:
        products = ecommerce_get("/api/products")
    except Exception:
        return []
    if not isinstance(products, list):
        return []
    return [product for product in products if isinstance(product, dict)]

def product_fact_from_ecommerce(sku: str) -> dict[str, Any] | None:
    """按 SKU 查询单个商品事实。"""
    for product in product_catalog_from_ecommerce():
        if str(product.get("code") or "").upper() == sku.upper():
            return product
    return None
