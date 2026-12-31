"""Spike: 验证 GLM 是否支持 OpenAI 兼容的 tools API。

通过标准:连续 3 次调用,LLM 都能在 tool_calls 里返回可解析的 JSON。

用法:
    cd backend
    uv run python -m scripts.test_glm_tools
"""
import asyncio
import json
import os
from dotenv import load_dotenv
from openai import AsyncOpenAI

load_dotenv()

_SYSTEM_PROMPT = """你是一个前端诊断助手。可以调用工具补抓信息。

可用工具:
- capture_console: 抓取页面 console 日志
- capture_network: 补抓网络请求
- read_dom: 读取页面 DOM

当信息足够时,直接输出诊断结论,不要调用工具。"""

_USER_PROMPT = """页面:https://example.com/users
描述:页面加载后白屏

接口请求快照:
- GET /api/users → 500
- GET /api/products → 200

请诊断。"""

_TOOLS = [
    {
        "type": "function",
        "function": {
            "name": "capture_console",
            "description": "抓取页面 console 日志。当诊断涉及 JS 报错、白屏、渲染异常时使用。",
            "parameters": {
                "type": "object",
                "properties": {
                    "level": {
                        "type": "string",
                        "enum": ["error", "warn", "all"],
                        "default": "error",
                    },
                    "limit": {"type": "integer", "default": 50},
                },
            },
        },
    },
    {
        "type": "function",
        "function": {
            "name": "capture_network",
            "description": "按 URL 过滤补抓网络请求(更完整的 headers/body)。",
            "parameters": {
                "type": "object",
                "properties": {
                    "url_filter": {"type": "string"},
                    "limit": {"type": "integer", "default": 10},
                },
            },
        },
    },
    {
        "type": "function",
        "function": {
            "name": "read_dom",
            "description": "读取页面 DOM 片段。",
            "parameters": {
                "type": "object",
                "properties": {
                    "selector": {"type": "string", "default": "body"},
                    "limit": {"type": "integer", "default": 5000},
                },
            },
        },
    },
]


async def call_once(client: AsyncOpenAI, model: str, attempt: int) -> bool:
    print(f"\n=== Attempt {attempt} ===")
    try:
        resp = await client.chat.completions.create(
            model=model,
            messages=[
                {"role": "system", "content": _SYSTEM_PROMPT},
                {"role": "user", "content": _USER_PROMPT},
            ],
            tools=_TOOLS,
            tool_choice="auto",
            max_tokens=1024,
        )
    except Exception as e:
        print(f"  API error: {type(e).__name__}: {e}")
        return False

    msg = resp.choices[0].message
    if not msg.tool_calls:
        print(f"  no tool_calls, content: {(msg.content or '')[:100]}")
        return False

    print(f"  tool_calls count: {len(msg.tool_calls)}")
    for tc in msg.tool_calls:
        print(f"  - id: {tc.id}")
        print(f"    function.name: {tc.function.name}")
        raw_args = tc.function.arguments
        print(f"    function.arguments (raw): {raw_args[:200]}")
        try:
            args = json.loads(raw_args)
            print(f"    parsed args: {args}")
        except json.JSONDecodeError as e:
            print(f"  FAIL: arguments not valid JSON: {e}")
            return False

    return True


async def main() -> None:
    api_key = os.getenv("GLM_API_KEY")
    base_url = os.getenv("GLM_BASE_URL", "https://open.bigmodel.cn/api/paas/v4")
    model = os.getenv("GLM_MODEL", "glm-4.6")
    if not api_key or api_key == "your_glm_api_key_here":
        print("ERROR: GLM_API_KEY not set in env")
        return

    client = AsyncOpenAI(api_key=api_key, base_url=base_url)
    print(f"model={model} base_url={base_url}")

    success = 0
    for i in range(1, 4):
        ok = await call_once(client, model, i)
        if ok:
            success += 1

    print(f"\n=== Result: {success}/3 ===")
    if success == 3:
        print("PASS: GLM tools API stable, can use directly")
    elif success >= 1:
        print("UNSTABLE: needs fallback to manual ReAct prompt")
    else:
        print("FAIL: GLM tools API not usable, must use manual ReAct")


if __name__ == "__main__":
    asyncio.run(main())
