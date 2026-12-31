# Configuration — 环境变量与配置完全清单

## 1. LLM 服务配置（必填）

| 变量 | 必填 | 默认值 | 生效节点 / 模块 | 说明 |
|---|---|---|---|---|
| `WXA_SKILL_EVAL_LLM_BASE_URL` | ✅ | — | `core/llm/client.js`（所有 LLM 节点） | OpenAI 兼容 API 的 BaseURL |
| `WXA_SKILL_EVAL_LLM_API_KEY` | ✅ | — | 同上 | API 鉴权密钥 |
| `WXA_SKILL_EVAL_LLM_MODEL` | ✅ | — | 同上 | 默认模型名（如 `gpt-4o`） |

## 2. LLM 客户端调优（可选）

| 变量 | 必填 | 默认值 | 生效节点 / 模块 | 说明 |
|---|---|---|---|---|
| `WXA_SKILL_EVAL_LLM_TIMEOUT` | ❌ | `60` | `core/llm/client.js` | 单次请求超时（秒） |
| `WXA_SKILL_EVAL_LLM_MAX_RETRIES` | ❌ | `3` | 同上 | 失败重试次数 |
| `WXA_SKILL_EVAL_LLM_CONCURRENCY` | ❌ | `3` | `core/llm/scheduler.js` | LLM 全局并发上限；设为 `1` 等价串行 |
| `WXA_SKILL_EVAL_LLM_STREAM` | ❌ | `0` | `core/llm/client.js` | 是否启用流式（SSE）调用，合法值：`1`/`true` 启用，`0`/`false`/未设置 关闭 |

## 3. 节点行为调优（可选）

| 变量 | 必填 | 默认值 | 生效节点 | 说明 |
|---|---|---|---|---|
| `WXA_SKILL_EVAL_MAX_TRAJECTORY_ROUNDS` | ❌ | `12` | `gen_trajectory` | 单次生成的最大对话轮数 |
| `WXA_SKILL_EVAL_EXPLORE_N_TRAJECTORIES` | ❌ | `3` | `explore` | 每个 skill 探索的轨迹条数 |
| `WXA_SKILL_EVAL_EXPLORE_MAX_STEPS` | ❌ | `10` | `explore` | 每条探索轨迹的最大工具调用次数（≥3 才能通过校验） |

> 这些参数用于在调试期减少 LLM 消耗、加速迭代。生产评测建议保留默认。

## 4. DevTools 适配器（可选）

| 变量 | 必填 | 默认值 | 生效节点 | 说明 |
|---|---|---|---|---|
| `DEVTOOLS_ENV_APP_PATH` | ❌ | macOS 默认 `/Applications/wechatwebdevtools.app` | `start` / `explore` / `gen_trajectory` | 微信开发者工具安装路径 |
| `DEVTOOLS_ENV_PROJECT_PATH` | ⚠️ 二选一 | — | 同上 | 小程序项目绝对路径。**与 CLI `-p / --project-path` 二选一必填**：CLI 显式传入时优先；Web UI 仅将此变量作为表单初值预填（其次回退到上次评测历史），最终以用户提交的表单值为准 |
| `DEVTOOLS_ENV_CALL_TOOL_TIMEOUT` | ❌ | `25` | 同上 | `callTool` 外层进程超时（秒）；CLI 内层 `--timeout` = 该值 - 5s |
| `DEVTOOLS_ENV_CHAT_TIMEOUT` | ❌ | `65` | 同上 | `chat` 外层进程超时（秒）；CLI 内层 `--timeout` = 该值 - 5s |
| `DEVTOOLS_ENV_LAUNCH_TIMEOUT` | ❌ | `15` | 同上 | `auto` 子进程端口就绪等待超时（秒） |
| `DEVTOOLS_ENV_SKIP_AUTO_LAUNCH` | ❌ | unset | 同上 | 设为 `1` 跳过自动启动开发者工具（已自行打开时使用） |

## 5. 调试

| 变量 | 必填 | 默认值 | 说明 |
|---|---|---|---|
| `WXA_SKILL_EVAL_DEBUG` | ❌ | unset | 设为 `1` 输出更详细的运行时日志 |

## 6. 配置加载顺序

```
1. process.env                       （shell/CI 已设置，优先级最高）
2. 产物根 wxa-skills-eval/.env   （skill 标准位置）
3. process.cwd()/.env                （在任意目录运行时的兑底）
```

> `dotenv` 不会覆盖已存在的 `process.env`。CI 环境中通过 secrets 注入 env 即可，无需写 `.env` 文件。
