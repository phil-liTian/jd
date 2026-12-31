"""ChatOpenAI 实例工厂。GLM 走 OpenAI 兼容协议,直接用 langchain-openai。"""
import os

from langchain_openai import ChatOpenAI


def build_llm() -> ChatOpenAI:
    return ChatOpenAI(
        model=os.getenv("GLM_MODEL", "glm-4.6"),
        api_key=os.getenv("GLM_API_KEY") or "not-set",
        base_url=os.getenv("GLM_BASE_URL") or "https://open.bigmodel.cn/api/paas/v4",
        streaming=True,
        max_tokens=1024,
        temperature=0.7,
    )
