"""冒烟测试:Dify 知识库检索 + agent RAG 上下文构造。

用法:
    uv run python scripts/test_dify_retrieve.py "前端白屏"

会打印检索到的条目和 _build_kb_context 拼出的上下文片段。
"""
import asyncio
import os
import sys
from pathlib import Path

# 让脚本能在不启动 uvicorn 的情况下 import backend 模块
sys.path.insert(0, str(Path(__file__).resolve().parent.parent))

from dotenv import load_dotenv
load_dotenv()

from services import dify_knowledge
from services.agent_service import _build_kb_context, _retrieve_for_chat


async def main(query: str) -> None:
    print(f"[1] dify_knowledge.search(query={query!r})")
    hits = await dify_knowledge.search(query)
    print(f"    命中 {len(hits)} 条")
    for i, h in enumerate(hits, 1):
        print(f"    {i}. {h['document_name']} (score={h['score']:.4f})")
        print(f"       {h['content'][:120]}")

    print("\n[2] _retrieve_for_chat (agent 内部入口)")
    top = await _retrieve_for_chat(query)
    print(f"    返回 {len(top)} 条")

    print("\n[3] _build_kb_context 拼接结果:")
    ctx = _build_kb_context(top)
    print(ctx or "(空)")


if __name__ == "__main__":
    q = sys.argv[1] if len(sys.argv) > 1 else "前端白屏"
    asyncio.run(main(q))
