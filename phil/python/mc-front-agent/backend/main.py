"""后端入口。"""
from __future__ import annotations

import sys
sys.dont_write_bytecode = True

import uvicorn

from api.routes import app  # noqa: F401


if __name__ == "__main__":
    uvicorn.run("main:app", host="0.0.0.0", port=8000, reload=True)