"""MallCoo 相关接口代理。"""
from __future__ import annotations

import httpx
from fastapi import APIRouter, Cookie, HTTPException, Request
from typing import Optional

router = APIRouter(prefix="/api", tags=["mallcoo"])

MALLCOO_BASE_URL = "https://mp-t.mallcoo.cn"


@router.post("/account/curr", summary="获取 MallCoo 当前用户信息")
async def get_current_account(
    request: Request,
    mp_session: Optional[str] = Cookie(default=None),
    experimentation_subject_id: Optional[str] = Cookie(default=None),
):
    """
    代理请求 MallCoo 获取当前用户信息接口。
    将客户端的 Cookie 透传给上游，返回上游原始响应。
    """
    # 构造 cookie 字符串
    cookies: dict[str, str] = {}
    if mp_session:
        cookies["mp_session"] = mp_session
    if experimentation_subject_id:
        cookies["experimentation_subject_id"] = experimentation_subject_id

    # 也支持客户端直接带 Cookie header（透传所有 cookie）
    # 优先读标准 cookie header，跨域时浏览器不会自动带，则读 X-Mallcoo-Cookie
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
        async with httpx.AsyncClient(timeout=15.0) as client:
            resp = await client.post(
                f"{MALLCOO_BASE_URL}/api/pmsn/account/get/curr",
                headers=headers,
                cookies=cookies if not raw_cookie else None,
            )
    except httpx.RequestError as exc:
        raise HTTPException(status_code=502, detail=f"上游请求失败: {exc}") from exc

    if resp.status_code != 200:
        raise HTTPException(
            status_code=resp.status_code,
            detail=f"上游返回错误: {resp.text}",
        )

    return resp.json()