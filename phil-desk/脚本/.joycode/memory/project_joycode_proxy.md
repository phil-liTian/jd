---
name: JoyCode 本地代理的上游契约怪癖
description: >-
  joycode-anthropic-proxy.mjs 对接的 JoyCode LLM 网关违反了两项 Anthropic
  协议契约，排查同类问题时需优先怀疑
type: project
---

JoyCode LLM 网关（`joycode-api-saas.jd.com`）在两个地方不遵守 Anthropic 协议契约，排查代理相关报错时应优先怀疑这两点：

1. **错误响应用 HTTP 200 包装**：模型调用失败时仍返回 `200 + content-type: text/event-stream`，body 只有一行没有 `event:` 前缀的 `data: {"error":{...},"result":null}`。客户端会表现为 `0 stream events` / `JSON but not a Message`，与真实原因完全脱钩。
2. **网关会自行注入 cache_control 断点**：即使客户端只发 4 个（Anthropic 官方上限），上游仍可能判成 5 个而 400。实测可用名额随 tools/system 结构浮动，典型值是 3。
3. **只认较老的 Anthropic 协议子集**：Claude Code 新版本带的顶层字段会被直接 400（`Extra inputs are not permitted`）。已知踩坑：`thinking`、`context_management`。这类字段都是纯优化型，删掉不影响对话内容。

**Why:** 这三点都无法从代码或文档推导，只能靠抓原始响应体实验得出；2026-09-20 一次排查中耗费大量时间才定位，且是逐层暴露的——修好一个才会露出下一个。

**How to apply:** 修改该代理或排查「Claude Code 经代理报错」时，不要信任 HTTP 状态码，直接 curl 代理拿原始 body 判断。代理内已实现三套自愈机制，遇同类问题先看日志确认是否已被自动处理：`effectiveCacheLimit`（缓存断点自适应收紧）、`UNSUPPORTED_TOP_FIELDS` + `parseUnsupportedFieldError`（不支持字段黑名单 + 运行时自动学习）、`stripUnsupportedTools`（内置 server tool 剔除）。