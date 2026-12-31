from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware

from app.api.v1.auth import router as auth_router
from app.api.v1.crawler import router as crawler_router
from app.api.v1.rag import router as rag_router


def create_app() -> FastAPI:
    app = FastAPI(title="FastAPI Demo", version="0.1.0")

    app.add_middleware(
        CORSMiddleware,
        allow_origins=["*"],
        allow_credentials=True,
        allow_methods=["*"],
        allow_headers=["*"],
    )

    app.include_router(auth_router, prefix="/api/v1")
    app.include_router(crawler_router, prefix="/api/v1")
    app.include_router(rag_router, prefix="/api/v1")
    return app


app = create_app()
