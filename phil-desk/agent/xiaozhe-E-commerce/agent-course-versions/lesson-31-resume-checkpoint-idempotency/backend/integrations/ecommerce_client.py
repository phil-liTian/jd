"""小哲电商业务后端访问层。课程快照优先用运行时上下文，必要时再查业务 API。"""

from __future__ import annotations

import json
import os
import re
from datetime import date
from pathlib import Path
from typing import Any, Literal, TypedDict

import httpx
from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware
from langgraph.graph import END, StateGraph
from pydantic import BaseModel, Field

from config.settings import ecommerce_base_url
from tools.runtime_context import *

def ecommerce_get(path: str) -> dict[str, Any] | list[Any] | None:
    """访问小哲电商业务后端，调用失败时返回空结果而不是阻断课程演示。"""
    response = httpx.get(f"{ecommerce_base_url()}{path}", timeout=5)
    response.raise_for_status()
    payload = response.json()
    if not isinstance(payload, dict) or payload.get("success") is not True:
        return None
    return payload.get("data")

def order_fact_from_ecommerce(target_order_no: str, current_user_id: str | None = None) -> tuple[dict[str, Any] | None, bool]:
    """优先从业务后端读取订单事实，并校验订单归属。"""
    try:
        order = ecommerce_get(f"/api/orders/{target_order_no}")
    except Exception:
        return None, True
    if not isinstance(order, dict):
        return None, True
    owner = order_user_id(order)
    allowed = True if current_user_id is None else (not owner or owner == current_user_id)
    return order, allowed

def logistics_fact_from_ecommerce(target_order_no: str) -> dict[str, Any] | None:
    """读取订单物流事实，用于售后资格和物流回答。"""
    try:
        logistics = ecommerce_get(f"/api/orders/{target_order_no}/logistics")
    except Exception:
        return None
    return logistics if isinstance(logistics, dict) else None

def business_order_snapshot(order_id: str) -> dict[str, Any] | None:
    """恢复审批前重新读取订单快照，避免沿用过期 checkpoint。"""
    order, _allowed = order_fact_from_ecommerce(order_id)
    if order is None:
        return None
    logistics = logistics_fact_from_ecommerce(order_id)
    if logistics is not None:
        order = {**order, "_logistics": logistics}
    return order
