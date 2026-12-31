"""MallCoo 用户身份依赖。

通过透传客户端 cookie 调用 MallCoo 接口，解析出当前登录用户的 userId。
"""
from __future__ import annotations

import httpx
from fastapi import Depends, HTTPException, Request

MALLCOO_BASE_URL = "https://mp-t.mallcoo.cn"


async def get_mallcoo_user_id(request: Request) -> str:
    """FastAPI 依赖：从请求 cookie 中解析 MallCoo 当前用户 ID。

    透传客户端所有 cookie（或 X-Mallcoo-Cookie header）给 MallCoo 接口，
    取返回数据中的 UserId 字段作为用户唯一标识。
    未能解析时抛出 401。
    """
    raw_cookie = (
        request.headers.get("cookie", "")
        or request.headers.get("x-mallcoo-cookie", "")
    )

    headers = {
        "accept": "application/json, text/plain, */*",
        "accept-language": "zh-CN,zh;q=0.9",
        "origin": MALLCOO_BASE_URL,
        "referer": f"{MALLCOO_BASE_URL}/a/home/mall/list/",
        "user-agent": (
            "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) "
            "AppleWebKit/537.36 (KHTML, like Gecko) "
            "Chrome/151.0.0.0 Safari/537.36"
        ),
    }
    if raw_cookie:
        headers["cookie"] = raw_cookie

    try:
        async with httpx.AsyncClient(timeout=10.0) as client:
            resp = await client.post(
                f"{MALLCOO_BASE_URL}/api/pmsn/account/get/curr",
                headers=headers,
            )
    except httpx.RequestError as exc:
        raise HTTPException(status_code=502, detail=f"MallCoo 请求失败: {exc}") from exc

    if resp.status_code != 200:
        raise HTTPException(status_code=401, detail="无法获取 MallCoo 用户信息")

    data = resp.json()
    # MallCoo 响应结构: {"m": 1, "d": {"ID": 26939, "Name": ..., ...}}
    user_info = data.get("d") or {}
    user_id = user_info.get("ID") or user_info.get("UserId") or user_info.get("Name")
    if not user_id:
        raise HTTPException(status_code=401, detail="MallCoo 未登录或 cookie 已过期")

    return str(user_id)