# 排障参考

## 不在课程代码仓根目录

现象：命令找不到 `agent-course-versions`、`frontend/package.json`、`ecommerce-backend` 或 `docker-compose.infra.yml`。

处理：请学习者提供从云效/Codeup 克隆下来的公开代码仓根目录。在维护环境里，这个目录通常对应 `release-public-latest`。合格的公开代码仓根目录应包含 `agent-course-versions`、`frontend/package.json`、`ecommerce-backend`、`requirements.txt` 和 `docker-compose.infra.yml`。`courses/story`、`courses/basic` 和 `docs/运行手册.md` 不存在是正常的；课程导读与运行指导由小哲课程助手、外部运行手册和代码仓内材料共同提供。

## Docker 后端启动失败

先检查：

```bash
docker --version
docker compose version
docker compose -f docker-compose.infra.yml ps
```

常见处理：

- 确认 Docker Desktop 或 Docker Engine 已启动。
- 重新执行 `docker compose -f docker-compose.infra.yml up -d --build mysql ecommerce-service`。
- 如果 Maven 下载很慢，说明第一次构建可能受网络影响；可提示学习者等网络恢复后重试。

### 前端构建阶段 `npm ci` 报 npm/cli Exit Handler 错误

现象：第一次执行 `docker compose -f docker-compose.infra.yml up -d --build mysql ecommerce-service` 时，构建停在类似下面的位置：

```text
frontend-builder ... RUN npm ci
```

日志里如果出现 npm 自身的 Exit Handler、callback、tracker、signal、internal error 等字样，且不是明确的依赖版本冲突，通常不是课程代码或 `package-lock.json` 写错，而是 Node/npm 镜像环境与 Docker BuildKit 缓存组合触发的 npm/cli 竞态问题。

优先处理：

1. 先让学习者拉取最新课程代码，确认 `ecommerce-backend/Dockerfile` 的前端构建阶段使用 `node:22-bookworm-slim`，并且 `npm ci` 前没有 `--mount=type=cache,target=/root/.npm`。
2. 重新构建电商后端：

```bash
docker compose -f docker-compose.infra.yml build --no-cache ecommerce-service
docker compose -f docker-compose.infra.yml up -d mysql ecommerce-service
```

3. 如果仍然失败，再让学习者贴出从 `frontend-builder` 到 npm 报错结束的完整日志，不要让学习者删除课程文件、改依赖版本或切换离线模式。

维护侧判断：这个问题的规避方向是使用 glibc 系 Node 基础镜像并取消 npm cache mount；不要把它归因成学员没有安装宿主机 Node/npm，也不要要求学员安装 Java/Maven 来修 Docker 构建。

## 基础环境安装必须先征得同意

如果预检提示缺少 Docker、Python 或 Node/npm，不要直接安装。宿主机 Java/Maven 不是课程代码仓启动必需项，因为电商后端通过 Docker Compose 构建和运行；只有学习者明确要做源码级本地验证时，才单独检查或安装 Java/Maven。

先展示安装计划：

```bash
python3 scripts/install_prereqs.py --dry-run
```

Windows 可用：

```powershell
py -3.13 scripts/install_prereqs.py --dry-run
```

把计划展示给学习者，并获得明确同意后，才执行：

```bash
python3 scripts/install_prereqs.py --yes
```

Windows 可用：

```powershell
py -3.13 scripts/install_prereqs.py --yes
```

macOS 下脚本会给出 Homebrew 相关计划；如果没有 Homebrew，先让学习者安装 Homebrew 或按脚本输出手动处理。Windows 下优先使用 winget。Linux 下只给发行版相关的手动建议，因为 Docker、Python 3.13 和 Node.js 的安装来源会随发行版变化。

## Agent 后端启动失败

常见原因：

- 缺少 `course.env`。
- `AGENT_OPENAI_API_KEY` 还是占位值。
- Python 低于 3.13。
- 课程代码仓根目录缺少 `.venv` 虚拟环境，或没有安装 `requirements.txt`。
- 端口 8000 已被上一课或旧进程占用。

常见处理：

- 在公开代码仓根目录下，把 `agent-course-versions/course.env.example` 复制为 `agent-course-versions/course.env`。
- 在本地填写真实模型 API Key。
- 使用 Python 3.13+ 创建课程代码仓根目录的 `.venv`，并执行 `.venv/bin/python -m pip install -r requirements.txt`。Windows 使用 `.venv\Scripts\python -m pip install -r requirements.txt`。
- 启动 Agent 后端时优先使用 `.venv` 里的 Python。进入某课 `backend/` 后，macOS/Linux 通常执行 `PORT=8001 ../../../.venv/bin/python main.py`；Windows 使用 `..\..\..\.venv\Scripts\python main.py`。
- 如果 8000 被占用，可用 `PORT=8001 ../../../.venv/bin/python main.py` 启动 Agent，并在公开代码仓的 `frontend/.env.local` 中设置 `VITE_AGENT_BASE_URL=http://localhost:8001`。

## 调试台打不开

正常启动后，常用访问入口是：

- Agent 调试后台：`http://localhost:5173`
- Agent 健康检查：`http://localhost:8000/health`
- Agent API 文档：`http://localhost:8000/docs`
- 电商后端健康检查：`http://localhost:8081/actuator/health`
- 电商后台页面：`http://localhost:8081/admin/`

如果 Agent 或 Vite 改了端口，访问链接也要同步换成实际端口；如果 `localhost` 受代理影响，把链接里的 `localhost` 换成 `127.0.0.1` 再试。

先检查：

```bash
curl --noproxy '*' -I http://127.0.0.1:5173
```

常见处理：

- 在公开代码仓根目录下执行 `cd frontend && npm install && npm run dev`。
- 如果 Agent 不在 8000 端口，设置 `VITE_AGENT_BASE_URL`。
- 区分 8081 的小哲电商用户/管理站点和 5173 的 Agent 调试台。

## 第 41 课 RAG 或模型链路异常

先看响应里的 `session_state.model`、`session_state.rag.embedding` 和公开 Trace，不要只看最终回答：

- `openai_compatible_embedding:<model>`：真实 Embedding 路径。
- `local_token_embedding_for_explicit_offline_course`：显式离线 token embedding，不是线上语义检索证明。
- `fallback_reason=APITimeoutError`：模型服务超时，路由会在受控超时后回退；先检查模型平台连通性和 `course.env`，不要通过增加无限重试掩盖问题。
- 提示 RAG 需要 `AGENT_OPENAI_API_KEY`：当前是在线 RAG 模式但 Key 缺失。正常学习应配置真实 Key；只有学习者明确要求离线时才设置 `AGENT_COURSE_OFFLINE_RAG=1`。

三个离线开关彼此独立：`AGENT_COURSE_DISABLE_LLM=1` 不会自动启用离线 RAG，也不会授权业务事实镜像；`AGENT_COURSE_OFFLINE_FACTS=1` 只能证明课程种子镜像路径，不能证明 8081 业务接口联调成功。

## 调试台面板为空或置灰

面板为空不一定是故障。早期课程尚未引入后续能力：

- 01-07：RAG、Tool、Workflow、Trace、Eval 通常未启用。
- 08-16：RAG 逐步增强；引用通常在 citations 课程之后才出现。
- 17-24：Tool 信号开始重要。
- 26-31：Workflow/HITL/resume 信号开始重要。
- 37-41：Trace/Eval/Cost 信号成为核心。

## 第 42-44 课综合场景

读取对应 lesson 目录下的场景 JSON。判断时不要只看最终回答，还要看预期信号：

- 42：当前商品价格、活动价、库存应走 `search_products`；平台通用活动规则走 RAG 和 citations，回答还要保留“是否适用于当前商品以商品页和结算页为准”的边界。
- 43：退款应进入 Workflow/HITL，并出现 resume token/checkpoint 相关语义。
- 44：预设 `SERVICE_TIMEOUT` 是显式故障注入，应看到 `explicit_course_fault_injection`；安全场景应看到安全兜底、拒答或公开 Trace 证据。

## 学习者报错时的回答结构

建议按这个顺序回答：

- 当前使用的公开代码仓根目录。
- 课程编号或组件。
- 失败命令。
- 相关端口状态。
- 最可能原因。
- 具体修复步骤。
- 下一条验证命令。
