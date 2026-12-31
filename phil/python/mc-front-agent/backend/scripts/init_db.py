"""
数据库初始化脚本

表结构说明：

1. diagnosis_sessions（诊断会话）
   - id                 UUID，主键
   - page_url           TEXT，发生问题的页面 URL
   - description        TEXT，用户对问题的补充描述（可为空）
   - requests_snapshot  JSON，诊断时抓取的网络请求快照
   - matched_entries    VARCHAR[]，命中的知识库条目 ID 列表（来自 Dify）
   - diagnosis          JSON，LLM 返回的诊断结果
   - created_at         TIMESTAMP，会话创建时间
   （一个会话对应多条 chat_messages 和 tool_calls）

2. chat_messages（对话消息）
   - id          UUID，主键
   - session_id  UUID，外键 → diagnosis_sessions.id
   - role        ENUM('user', 'assistant')，消息发送方
   - content     TEXT，消息内容
   - created_at  TIMESTAMP，消息时间
   （按 created_at 升序关联到 DiagnosisSession.messages）

3. tool_calls（工具调用记录）
   - id           UUID，主键
   - session_id   UUID，外键 → diagnosis_sessions.id
   - seq          INT，本会话内的调用序号
   - call_id      VARCHAR，工具调用 ID（与插件通信用）
   - tool_name    VARCHAR，工具名
   - args          JSON，调用参数
   - result       JSON，调用结果（status=ok 时有值）
   - status       VARCHAR，'ok' / 'error'
   - duration_ms  INT，耗时
   - error        TEXT，错误信息
   - created_at   TIMESTAMP

4. users（用户表）
   - id            UUID，主键
   - username      VARCHAR(50) unique
   - password_hash VARCHAR(100)
   - role          ENUM('admin','editor','viewer')
   - is_active     BOOLEAN
   - last_login_at TIMESTAMP nullable
   - created_at    TIMESTAMP
   - updated_at    TIMESTAMP

前置条件：
  - PostgreSQL 已运行，DATABASE_URL 已在 .env 配置

用法：
  cd backend
  uv run python scripts/init_db.py
"""

import asyncio
import sys
import os

sys.path.insert(0, os.path.dirname(os.path.dirname(__file__)))

from dotenv import load_dotenv
load_dotenv()

from db.engine import engine, Base
import db.models  # noqa: F401，确保所有模型被注册到 Base.metadata


async def init():
    async with engine.begin() as conn:
        await conn.run_sync(Base.metadata.create_all)
    print("数据库初始化完成，已创建以下表：")
    for table in Base.metadata.sorted_tables:
        print(f"  - {table.name}")
    await engine.dispose()


if __name__ == "__main__":
    asyncio.run(init())
