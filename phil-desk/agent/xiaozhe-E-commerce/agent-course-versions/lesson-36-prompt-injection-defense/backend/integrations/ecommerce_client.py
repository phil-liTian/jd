"""小哲电商业务后端访问层。"""

from __future__ import annotations

import json
import os
import re
from pathlib import Path
from typing import Any, Literal

import httpx
import yaml
from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware
from pydantic import BaseModel, Field

from config.settings import ecommerce_base_url
from tools.runtime_context import *

def ecommerce_get(path: str) -> dict[str, Any] | list[Any] | None:
    """封装小哲电商业务后端 GET 调用，统一处理超时、异常和离线降级。"""
    response = httpx.get(f"{ecommerce_base_url()}{path}", timeout=5)
    response.raise_for_status()
    payload = response.json()
    if not isinstance(payload, dict) or payload.get("success") is not True:
        return None
    return payload.get("data")

def order_fact_from_ecommerce(target_order_no: str) -> dict[str, Any] | None:
    """把业务接口返回值整理成工具事实，避免 Agent 直接消费松散 HTTP 响应。"""
    try:
        order = ecommerce_get(f"/api/orders/{target_order_no}")
    except Exception:
        return None
    return order if isinstance(order, dict) else None
