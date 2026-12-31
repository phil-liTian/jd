"""FastAPI 路由层，负责创建 app、注册中间件和所有路由。"""
from __future__ import annotations

from contextlib import asynccontextmanager

from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware
from db.engine import create_tables

from routers.analyze import router as analyze_router
from routers.chat import router as chat_router
from routers.sessions import router as sessions_router
from routers.auth import router as auth_router
from routers.tool_result import router as tool_result_router
from routers.mallcoo import router as mallcoo_router


@asynccontextmanager
async def lifespan(app: FastAPI):
    await create_tables()
    yield


app = FastAPI(title="Frontend Diagnosis API", lifespan=lifespan)

app.add_middleware(
    CORSMiddleware,
    # NOTE: 生产环境需将 allow_origins 替换为具体域名
    allow_origins=["*"],
    allow_methods=["*"],
    allow_headers=["*"],
)


app.include_router(analyze_router)
app.include_router(chat_router)
app.include_router(sessions_router)
app.include_router(auth_router)
app.include_router(tool_result_router)
app.include_router(mallcoo_router)


@app.get("/health")
async def health():
    return {"status": "ok"}