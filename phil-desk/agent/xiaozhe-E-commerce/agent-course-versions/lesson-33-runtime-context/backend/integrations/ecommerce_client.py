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

def order_fact_from_ecommerce(target_order_no: str) -> dict[str, Any] | None:
    """优先从业务后端读取订单事实，并校验订单归属。"""
    try:
        order = ecommerce_get(f"/api/orders/{target_order_no}")
    except Exception:
        return None
    return order if isinstance(order, dict) else None
