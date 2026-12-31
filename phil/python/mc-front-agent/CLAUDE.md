# mc-front-agent

前端纠错 Agent：接收前端代码或错误信息，返回纠正建议或修复后的代码。后端 Python + FastAPI，前端 React + TypeScript + Vite。

## 行为准则

权衡说明：以下准则偏向谨慎而非速度，对简单任务可自行判断。

### 先想后写
- 不清楚 Agent 的分析逻辑或输出格式，停下来问，不要自行发挥。
- 存在多种 API 设计方案时，列出来，不要默默选一个。
- 发现更简单的结构时，说出来，不要过度抽象。

### 简洁优先
- 单次使用的辅助函数不封装成通用工具。
- 没有被要求的缓存、重试、鉴权逻辑不加。
- 后端数据模型保持扁平，非必要不嵌套。

### 外科手术式修改
- 只动涉及需求的模块，不顺手重构其他文件。
- 自己的改动产生了孤儿 import，自己清理。
- 检验标准：每一行改动都能追溯到用户需求。

## Commands

### 后端

```bash
cd backend
uv sync                                              # 安装依赖
uv run uvicorn main:app --reload                     # 启动开发服务器（热重载，端口 8000）
uv run uvicorn main:app --host 0.0.0.0 --port 8000  # 生产启动
uv add <package>                                     # 添加依赖
uv run pytest                                        # 运行测试
```

API 文档（服务启动后）：
- Swagger UI：`http://127.0.0.1:8000/docs`
- ReDoc：`http://127.0.0.1:8000/redoc`

### 后端运行注意

**启动前提**
- PostgreSQL 已运行，`DATABASE_URL` 指向的库可访问（启动时 `db/engine.py` 会自动建表）
- `.env` 必需变量：`DATABASE_URL`、`GLM_API_KEY`/`GLM_BASE_URL`/`GLM_MODEL`、`QDRANT_PATH`
- Embedding 服务依赖 ollama 运行 `bge-m3` 模型（`OLLAMA_BASE_URL` 默认 `http://localhost:11434`）；未启动时 embedding 相关接口会失败

**端口/锁冲突排查**（uvicorn `--reload` 异常退出后常一起出现）
- `Address already in use` → `lsof -nP -iTCP:8000 -sTCP:LISTEN` 找占用进程并 `kill`
- `portalocker.exceptions.AlreadyLocked` → qdrant 本地文件锁未释放，旧 uvicorn 进程残留，需 `kill` 掉
- 注意：lsof 显示 TCP 状态为 `CLOSED` 而非 `LISTEN` 也算占用，端口同样抢不到

**启动验证**
- `curl http://127.0.0.1:8000/health` 应返回 `{"status":"ok"}`

### 前端

```bash
npm run dev          # 启动开发服务器（Vite，端口 5173）
npm run build        # 构建生产产物
npm run typecheck    # TypeScript 类型检查
npm run lint         # ESLint
npm run preview      # 预览构建产物
```

## Tech Stack

| 层 | 选型 |
|---|---|
| 后端语言 | Python 3.12+ |
| 后端框架 | FastAPI + Uvicorn |
| 数据校验 | Pydantic v2 |
| 依赖管理 | uv |
| 前端框架 | React 18 + TypeScript (strict) |
| 构建工具 | Vite |
| 样式 | TailwindCSS 4 |
| 数据获取 | React Query 5（不用 `useEffect + fetch`） |
| UI 组件 | shadcn/ui |

## Project Structure

### 后端（backend/ 目录下）

```
backend/
├── main.py           # FastAPI app 实例 + 路由注册
├── routers/          # 按功能拆分的路由（analyze、health 等）
├── services/         # 业务逻辑：LLM 调用、代码解析、错误定位
├── models/           # Pydantic 请求/响应模型
├── pyproject.toml
└── uv.lock
```

### 前端（frontend/ 目录下）

```
frontend/
└── src/
    ├── components/   # 通用 UI 组件（无业务逻辑）
    ├── features/     # 按功能分组：editor / result / history
    ├── hooks/        # 全局通用 hooks
    ├── api/          # React Query queryFn、接口类型
    └── lib/          # 工具函数、常量、类型定义
```

### Chrome 插件（extension/ 目录下）

```
extension/
├── manifest.json         # MV3 清单：权限、入口、CSP 配置
├── public/               # 静态资源（图标等），直接复制到构建产物
├── src/
│   ├── background/       # Service Worker（background.ts）
│   ├── content/          # Content Scripts，注入目标页面
│   ├── popup/            # Popup 页面（React 入口）
│   ├── options/          # Options 页面（可选）
│   ├── components/       # 插件内共用 UI 组件
│   ├── hooks/            # 插件内共用 hooks
│   ├── api/              # 与后端通信的请求函数
│   └── lib/              # 工具函数、常量、类型定义
├── package.json
├── vite.config.ts        # 多入口构建配置
└── tsconfig.json
```

## Architecture

### 数据流

```
前端（用户输入代码/错误）
  → POST /analyze
  → 后端 service 层（调用 LLM / 静态分析）
  → 返回 { suggestions: [...], fixed_code?: string }
  → 前端展示纠错结果
```

### 关键约定
- 前后端通过 CORS 通信，后端需配置 `CORSMiddleware`
- 所有请求/响应使用 Pydantic 模型定义，前端类型从 OpenAPI 生成或手动对齐
- Agent 分析逻辑集中在 `services/` 层，路由只做参数校验和调用转发
