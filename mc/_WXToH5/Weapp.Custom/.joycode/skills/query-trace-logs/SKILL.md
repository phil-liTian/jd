---
name: query-trace-logs
description: Use when user asks to query tracing logs, investigate API call issues, search by system host, interface name, request params, or TraceID on tracing.mallcoo.cn. Triggered by phrases like "查Tracing日志", "查接口日志", "查接口调用", "排查某个接口" or providing a TraceID.
---

# Query Trace Logs（Tracing 日志查询）

## 概述

通过 `tracing.mallcoo.cn` API 分页查询接口调用日志，提取 `TracingLogBoxList` 中每条记录的 `Result` 字段并结构化输出，用于排查接口问题。

## 前置：Cookie 配置

**每次对话开始时必须检查 config.json 是否存在且 Cookie 有效。**

### 首次使用 / Cookie 过期

1. 检查配置文件是否存在：
   ```
   .joycode/skills/query-trace-logs/config.json
   ```
2. **若不存在或 Cookie 为占位值**，向用户说明：
   > "需要提供 tracing.mallcoo.cn 的 Cookie，请打开浏览器 DevTools → Network → 复制任意请求的 Cookie 请求头内容"
3. 用户提供后，创建/更新 `config.json`：
   ```json
   {
     "base_url": "https://tracing.mallcoo.cn",
     "cookie": "<用户提供的完整Cookie>"
   }
   ```
4. 将 `config.json` 加入 `.gitignore`（若未忽略）

### 脚本返回 exit code 2（401/403）

立即提示用户：
> "Cookie 已过期，请重新从浏览器复制最新的 Cookie 并提供给我。"

---

## 查询参数收集

**每次查询前，必须从用户处收集以下信息（至少一种方式）：**

### 方式一：条件查询（推荐）

| 参数 | 说明 | 必须 |
|------|------|------|
| 系统Host | 例如 `m.mallcoo.cn/api/user` | 是 |
| 接口路径（方法名） | 例如 `/user/getmallcardupconditionv2` | 是 |
| 入参关键词 | 例如商场ID `10764` | 否 |
| 请求时间范围 | 例如 `2024-05-01 10:00:00` ~ `2024-05-01 11:00:00` | 否 |
| 仅查错误 | 是/否 | 否 |

### 方式二：TraceID 精确查询

用户直接提供 TraceID，其余参数无需填写。

---

## 执行步骤

1. **确认 Cookie 配置**（见上方前置步骤）
2. **向用户收集查询参数**（每次调用都要求，不可跳过）
3. **运行查询脚本**：

```bash
# 条件查询示例
python3 .joycode/skills/query-trace-logs/query_trace.py \
  --sys-host "m.mallcoo.cn/api/user" \
  --invoke-id "/user/getmallcardupconditionv2" \
  --search-req "10764" \
  --start-date "2024-05-01 10:00:00" \
  --end-date "2024-05-01 11:00:00"

# TraceID 精确查询
python3 .joycode/skills/query-trace-logs/query_trace.py \
  --trace-id "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx"

# 仅查错误日志
python3 .joycode/skills/query-trace-logs/query_trace.py \
  --sys-host "m.mallcoo.cn/api/user" \
  --invoke-id "/user/getmallcardupconditionv2" \
  --is-err
```

4. **解析输出**：从 stdout 展示给用户；JSON 完整数据在 stderr 的 `===== JSON_OUTPUT_BEGIN =====` 与 `===== JSON_OUTPUT_END =====` 之间
5. **汇总分析**：提取 Result 字段内容，总结接口调用情况和异常

---

## 响应数据结构

```
GET /Home/GetTraceLogs?PageIndex=1&PageSize=20&...
```

关键响应字段：

| 字段 | 说明 |
|------|------|
| `TotalCount` | 总条数，用于判断是否还有下一页 |
| `TracingLogBoxList` | 日志列表 |
| `TracingLogBoxList[].TraceId` | 追踪ID |
| `TracingLogBoxList[].InvokeId` | 接口路径 |
| `TracingLogBoxList[].CreateTime` | 请求时间 |
| `TracingLogBoxList[].Timer` | 耗时(ms) |
| `TracingLogBoxList[].IsErr` | 是否错误 |
| `TracingLogBoxList[].Req` | 请求参数（JSON字符串） |
| `TracingLogBoxList[].Result` | 响应内容（JSON字符串，核心字段） |

---

## 常见问题

| 问题 | 原因 | 处理 |
|------|------|------|
| 脚本 exit 2 | Cookie 过期/无权限 | 要求用户重新提供 Cookie |
| `config.json` 不存在 | 首次使用 | 引导用户创建 |
| 返回空列表 | 参数不匹配 | 检查 sys-host 和 invoke-id 是否精确 |
| Result 为非 JSON | 接口返回纯文本 | 直接展示文本内容 |

---

## 目录结构

```
query-trace-logs/
  SKILL.md                  # 本文档
  query_trace.py            # 查询脚本（Python 3，无三方依赖）
  config.template.json      # 配置模板（提交到 git）
  config.json               # 真实配置，含 Cookie（不提交，加入 .gitignore）
```