# Troubleshooting — 常见报错排查

> 当评测中出现异常时，先在本文档检索关键字；命中即按步骤排查，否则再读对应节点源码。

## 1. `检测到旧版 workdir 布局：<workdir>/start.json`

**含义**：multi-skill-eval-support 变更后，产物必须放在 `<workdir>/skills/<skill>/` 子目录下，不再支持把 `start.json` 放在 workdir 根。

**排查**：

1. 检查 `<workdir>` 根目录是否有 `start.json` —— 若存在即为旧布局。
2. 解决方案二选一：
   - **新建空 workdir**：换一个全新目录，重新评测。
   - **手动迁移**：把 `<workdir>/*.json` 移动到 `<workdir>/skills/<skill>/`，并把 per-case 产物放进 `cases/<idx>/`。
3. 不要直接删除旧目录中的 `eval_report.html`、`llm.json`、`timing.json`，这些保留在 workdir 根。

## 2. DevTools 连接失败 / `连接微信开发者工具失败`

**典型表现**：

- `start` 节点报错；进度卡在 `[1/N] ▶ start`
- 日志含 `connect ECONNREFUSED` 或 `服务端口未开启`

**排查清单**：

| 检查项 | 操作 |
|---|---|
| 开发者工具是否已安装且在 `DEVTOOLS_ENV_APP_PATH` 路径 | macOS 默认 `/Applications/wechatwebdevtools.app`；若安装在自定义路径，必须配置该环境变量 |
| 服务端口是否开启 | 开发者工具 → 设置 → 安全 → 勾选"服务端口" |
| 是否自动启动失败 | 手动打开开发者工具后，配置 `DEVTOOLS_ENV_SKIP_AUTO_LAUNCH=1` 跳过自动启动 |
| 项目路径是否绝对 | `-p` 参数必须是绝对路径，且目录中含 `app.json` 与 `mcp.json` |
| 是否信任了项目 | 首次连接时弹窗会要求"信任并打开"，须人工确认 |
| 是否被防火墙拦截 | macOS 系统设置 → 网络 → 防火墙，确认未阻止 wechatwebdevtools |

## 3. LLM 鉴权失败 / `401 Unauthorized` / `Invalid API Key`

**排查**：

1. 确认 `.env` 中三项都已填：`WXA_SKILL_EVAL_LLM_BASE_URL`、`WXA_SKILL_EVAL_LLM_API_KEY`、`WXA_SKILL_EVAL_LLM_MODEL`。
2. 用 `curl` 直接打目标 BaseURL 的 `/v1/models`，验证 key 在该网关下有效。
3. 公司内网网关常常要求 BaseURL 包含完整路径（如 `https://gateway/v1`），不要漏掉 `/v1`。
4. 若使用 OpenAI 官方，确认所选模型名（`WXA_SKILL_EVAL_LLM_MODEL`）账号有权限访问。
5. 端口/网关需要代理时，按目标 SDK 文档设置 `HTTPS_PROXY`，不要在源码里硬编码。

## 4. 节点输出 schema 校验失败 / `[<node>] schema 校验失败`

**典型表现**：续跑时打印 `⚠ 节点 X 输出无效，将被重跑`；或依赖加载抛错。

**排查**：

1. 找到该 `<node>` 对应的产物 JSON 文件（路径见 [`pipeline.md`](pipeline.md) 第 4 节）。
2. 手动检查产物的必填字段是否缺失或类型错误。
3. 删除该文件让节点重跑，或用 `--from <node>` 强制从该节点重启。

## 5. 节点跳过却找不到产物 / 续跑没复用

**症状**：上次明明跑过 `explore`，再次运行却没看到 `♻️ explore (已复用)`。

**排查**：

1. 复用条件三关：产物文件存在 ∧ JSON 可解析 ∧ 字段完整。任意一关失败都不会复用。
2. 检查文件是否在正确的 skill 子目录下（`<workdir>/skills/<skill>/explore.json`），不要放在 workdir 根（旧布局）。
3. 若 schema 升级后老产物不兼容，可手动 `rm -rf <workdir>/skills/<skill>/` 后重跑。

## 6. 端口 3200 被占用

**行为**：UI 模式默认端口 3200；若被占用会复用已有 server 实例（同一台机上运行第二个 `run` 时常见）。

**手动指定端口**：`run --port 3201` 或 `serve --port 3201`。

## 7. DevTools CLI 调用问题排查（首选 `cli_trace.jsonl`）

**含义**：`gen_trajectory` / `explore` 节点执行慢、超时、报错时，第一现场不是节点产物，而是 DevTools adapter 落盘的 CLI 调用 trace：

```
data/runs/<runId>/cli_trace.jsonl
```

每行一条 JSON，记录一次 `callTool` / `chat` / 控制信令的完整调用现场（含 `stdout` / `stderr` / `exitCode` / `durationMs`）。

**排查清单**：

| 症状 | 排查命令 |
|---|---|
| 某次 chat 卡住超时 | `jq 'select(.type=="chat" and .success==false)' .../cli_trace.jsonl` 看 `error / partial / peekSummary` |
| 怀疑 CLI 内部超时 | `jq 'select(.killedByTimeout==true or (.error|test("timeout after")))' .../cli_trace.jsonl` |
| 想看 tool 调用的耗时分布 | `jq -s 'group_by(.name) | map({name:.[0].name, calls:length, avg:(map(.durationMs)|add/length)})' .../cli_trace.jsonl` |
| chat partial 但 agent 实际完成 | `jq 'select(.recoveredFromTimeout==true)' .../cli_trace.jsonl` 确认是否被升级为 success |
| fatal 终止评测 | `jq 'select(.fatal==true)' .../cli_trace.jsonl` 看终止前最后一条记录 |

**注意事项**：

- 该文件**完整保留** stdout/stderr 不截断；长会话单文件可能上百 MB，排查后可手动清理
- `cli_trace.jsonl` 只记 adapter 与 CLI 之间的调用，不替代 `progress.jsonl`（节点级进度）和 `eval_report.html`（评测结论）
