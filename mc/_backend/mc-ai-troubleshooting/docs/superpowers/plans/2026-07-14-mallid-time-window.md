# MallID 对话识别与时间窗口 ±15 分钟 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** `query_data_sources` 的 mallId 仅来自对话工具入参（缺失则引导 ask_user）；标准日志查询强制用户时间，并对窗口两端各扩 15 分钟。

**Architecture:** 在 `DataSourceTools` 硬校验 mallId/时间并做 ±15 扩窗；解析后的 `Long mallId` 传给既有 `ParallelQueryDispatcher.dispatch`；同步改工具 description 与 `master_system_prompt.txt`。不改 dispatcher 方法签名。

**Tech Stack:** Java 17、Spring Boot 3.3、AgentScope `@Tool`/`@ToolParam`、ISO-8601 `Instant`

**Spec:** `docs/superpowers/specs/2026-07-14-mallid-time-window-design.md`

---

## File map

| 文件 | 职责 |
|---|---|
| `mc-agent/.../DataSourceTools.java` | mallId 参数、硬校验、扩窗、clamp、description、ask_user 文案 |
| `mc-agent/.../ParallelQueryDispatcher.java` | 仅改注释（mallId 以工具入参为准） |
| `mc-agent/.../prompts/master_system_prompt.txt` | mallId/时间收集规则 |
| （可选）`mc-agent/.../DataSourceToolsTimeWindowTest.java` | 纯静态辅助方法单测：扩窗与 clamp |

---

### Task 1: 常量与纯函数（扩窗 / 解析 / 标准源判定）

**Files:**
- Modify: `mc-agent/src/main/java/cn/mallcoo/ai/agent/tools/DataSourceTools.java`

- [ ] **Step 1: 替换时间相关常量**

删除 `SOURCE_TRACE` 整天扩窗语义、`BIZ_LOG_MAX_MINUTES`。保留/新增：

```java
private static final ZoneId SH_ZONE = ZoneId.of("Asia/Shanghai");
private static final String SOURCE_BIZ_LOG = "biz_log";
private static final String SOURCE_TRACE = "trace";
private static final String SOURCE_CENTRAL_LOG = "central_log";
private static final String SOURCE_OPERATE_LOG = "operate_log";
private static final long OPERATE_LOG_MAX_DAYS = 90L;
private static final int NORMAL_MAX_HOURS = 2;
/** 用户给定时间窗口两端各扩展的分钟数 */
private static final long TIME_PAD_MINUTES = 15L;
private static final Set<String> STANDARD_LOG_SOURCES = Set.of(
        SOURCE_BIZ_LOG, SOURCE_TRACE, SOURCE_CENTRAL_LOG, SOURCE_OPERATE_LOG);
private static final String ERR_MISSING_MALL_ID =
        "{\"error\":\"missing_mallId\",\"message\":\"请先调用 ask_user 向运营确认商场 MallID\"}";
private static final String ERR_MISSING_TIME =
        "{\"error\":\"missing_time\",\"message\":\"请先调用 ask_user 向运营确认故障发生时间\"}";
```

- [ ] **Step 2: 实现辅助方法**

```java
/** sources 是否包含需强制时间的标准日志源（plugin:/dify 不算） */
static boolean requiresUserTime(List<String> sources) {
    if (sources == null) return false;
    return sources.stream()
            .filter(Objects::nonNull)
            .map(String::trim)
            .anyMatch(STANDARD_LOG_SOURCES::contains);
}

/** 解析商场 ID；空/非数字返回 empty */
static OptionalLong parseMallId(String mallIdRaw) {
    if (mallIdRaw == null || mallIdRaw.isBlank()) return OptionalLong.empty();
    try {
        return OptionalLong.of(Long.parseLong(mallIdRaw.trim()));
    } catch (NumberFormatException e) {
        return OptionalLong.empty();
    }
}

/** 解析 ISO-8601；失败或空白返回 null（不用默认值） */
private Instant parseInstantOrNull(String value) {
    if (value == null || value.isBlank()) return null;
    try {
        return Instant.parse(value.trim());
    } catch (DateTimeParseException e) {
        log.debug("Cannot parse timeStart/End '{}'", value);
        return null;
    }
}

/**
 * 单端补全后两端各扩 TIME_PAD_MINUTES。
 * 两侧皆 null → empty；仅一侧有值 → 以该时刻为起止再扩窗。
 */
static Optional<Instant[]> resolvePaddedWindow(Instant start, Instant end) {
    if (start == null && end == null) return Optional.empty();
    Instant s = start != null ? start : end;
    Instant e = end != null ? end : start;
    if (e.isBefore(s)) {
        Instant tmp = s;
        s = e;
        e = tmp;
    }
    return Optional.of(new Instant[]{
            s.minus(Duration.ofMinutes(TIME_PAD_MINUTES)),
            e.plus(Duration.ofMinutes(TIME_PAD_MINUTES))
    });
}

/**
 * 扩窗后的安全上限（废除 trace 整天、biz_log 15 分钟锚）：
 * operate_log → 90 天；其余标准日志 → 2h；plugin/dify 不收束。
 */
static Instant clampStart(String source, Instant start, Instant end) {
    if (SOURCE_OPERATE_LOG.equals(source)) {
        return Duration.between(start, end).toDays() > OPERATE_LOG_MAX_DAYS
                ? end.minus(Duration.ofDays(OPERATE_LOG_MAX_DAYS))
                : start;
    }
    if (STANDARD_LOG_SOURCES.contains(source)) {
        return Duration.between(start, end).toHours() >= NORMAL_MAX_HOURS
                ? end.minus(Duration.ofHours(NORMAL_MAX_HOURS))
                : start;
    }
    return start;
}
```

---

### Task 2: 改造 `queryDataSources` 入参与主流程

**Files:**
- Modify: `mc-agent/src/main/java/cn/mallcoo/ai/agent/tools/DataSourceTools.java`

- [ ] **Step 1: 更新 `@Tool` description 中调用规则第 3、5 条**

替换为：

```
"3. mallId 必须从用户对话中识别并传入（对话里可能写作 MallID/mallId/MallId）；"
+ "缺失或无法解析时先调 ask_user，禁止用登录会话商场 ID 代替\n" +
"4. 如需检查整个 SaaS 系统是否存在故障，使用独立工具 check_server_health\n" +
"5. 时间窗口：查 biz_log/trace/central_log/operate_log 时必须传入 timeStart 或 timeEnd（故障发生时间）；"
+ "系统会在解析后的窗口两端各扩展 15 分钟；仅查 plugin/dify 可不传时间；"
+ "扩窗后仍受下游上限约束（标准日志≤2h，operate_log≤90天），超限以 end 为锚收束\n\n" +
```

（原第 4 条顺延编号已合并进上文）

- [ ] **Step 2: 方法签名增加 mallId 参数**（放在 businessTag 之后）

```java
@ToolParam(name = "mallId", required = false,
           description = "商场/项目 ID。从对话识别，用户可能写作 MallID、mallId、MallId 等；传数字字符串，如 \"10008\"")
String mallIdRaw,
```

- [ ] **Step 3: 主流程开头硬校验（sources 非空之后）**

```java
OptionalLong mallIdOpt = parseMallId(mallIdRaw);
if (mallIdOpt.isEmpty()) {
    return ERR_MISSING_MALL_ID;
}
long mallId = mallIdOpt.getAsLong();

Instant startOrNull = parseInstantOrNull(timeStart);
Instant endOrNull = parseInstantOrNull(timeEnd);
boolean needTime = requiresUserTime(sources);
if (needTime) {
    Optional<Instant[]> window = resolvePaddedWindow(startOrNull, endOrNull);
    if (window.isEmpty()) {
        return ERR_MISSING_TIME;
    }
    // 使用 window.get()[0]/[1] 作为 rawStart/rawEnd
} else {
    // 插件/dify：若有时间则同样扩窗；皆无则用最近 2h 默认（仅非强制场景）
    Optional<Instant[]> window = resolvePaddedWindow(startOrNull, endOrNull);
    Instant rawStart = window.map(w -> w[0]).orElse(Instant.now().minus(Duration.ofHours(NORMAL_MAX_HOURS)));
    Instant rawEnd = window.map(w -> w[1]).orElse(Instant.now());
}
```

- [ ] **Step 4: dispatch 使用工具 mallId，不再 `tc.getMallId()`**

```java
List<ParallelQueryDispatcher.QueryResult> results = dispatcher.dispatch(
        specs, sessionId, channelId, requestId, mpSession, mallId, operatorId, operatorName, tc);
```

- [ ] **Step 5: 更新 `ask_user` description**

```java
description = "向运营提问，获取排障所需的信息（如 MallID、故障发生时间、userId/mobile/plateNo）。\n" +
    "仅当无法从已有信息推断，且该信息是继续排障的必要条件时调用。\n" +
    "将所有缺失参数合并为一个问题一次性提问，不要多次调用。"
```

- [ ] **Step 6: 删除未再使用的 `parseInstant(String, Instant)` 默认值重载**（若已无引用）

---

### Task 3: ParallelQueryDispatcher 注释

**Files:**
- Modify: `mc-agent/src/main/java/cn/mallcoo/ai/agent/tools/ParallelQueryDispatcher.java`（约 214 行）

- [ ] **Step 1: 改注释**

```java
// mallId 由 DataSourceTools 从对话工具入参解析后传入，不再使用登录会话 mallId
Long resolvedMallId = sessionMallId;
```

（参数名可保留 `sessionMallId`，避免无谓改签名；语义已变为「调用方解析后的 mallId」。）

---

### Task 4: 系统提示词

**Files:**
- Modify: `mc-agent/src/main/resources/prompts/master_system_prompt.txt`

- [ ] **Step 1: 替换 mallId 说明与 Step 1**

将第 41 行：

```
**mallId 说明**：已从运营登录会话自动注入，禁止向用户询问。
```

改为：

```
**mallId 说明**：必须从用户对话中识别（可能写作 MallID / mallId / MallId），经 `query_data_sources` 的 `mallId` 参数传入；缺失时先 `ask_user`，禁止用登录会话商场 ID 代替。

**时间说明**：查 biz_log / trace / central_log / operate_log 时必须提供故障发生时间（`timeStart`/`timeEnd`，ISO-8601）；系统会在窗口两端各扩展 15 分钟。未提供时间时先 `ask_user`。仅查业务插件时可暂不传时间。
```

将 Step 1 段首改为：

```
若 mallId、故障发生时间，或 biz_log/trace 所需的 userId/mobile/plateNo 在用户描述中未提供：
- 调 `ask_user` 一次性问齐所有缺失参数
```

- [ ] **Step 2: 提醒运维**（实现后口头说明即可）

生产若 `mc_prompt_template.customized=true`，需 UI「恢复默认」或 `POST /api/system/prompt/reset` 才会灌入新文案。

---

### Task 5: 编译验证

- [ ] **Step 1: 编译**

```bash
mvn -pl mc-agent -am compile -DskipTests
```

Expected: `BUILD SUCCESS`

- [ ] **Step 2:（可选）手工场景核对**

| 场景 | 期望 |
|---|---|
| 无 mallId | `missing_mallId`，无外部请求 |
| 有 mallId、标准源无时间 | `missing_time` |
| mallId=10008，timeStart=timeEnd=某点 | 窗口为该点 ±15 分钟 |
| 区间 10:00–11:00 | 09:45–11:15 |
| 仅 plugin | 可不传时间；仍需 mallId |

---

## Spec coverage

| Spec 项 | Task |
|---|---|
| mallId 工具入参 / 解析 / 缺失错误 | Task 2 |
| 不用 session mallId | Task 2 Step 4、Task 3 |
| 标准源强制时间 | Task 1 `requiresUserTime`、Task 2 |
| ±15 扩窗 / 单端补全 | Task 1 `resolvePaddedWindow` |
| 废除 trace 整天 / biz_log 15 分锚 | Task 1 `clampStart` |
| 2h / 90d 安全上限 | Task 1 `clampStart` |
| 提示词 + ask_user 文案 | Task 2 Step 5、Task 4 |
| check_server_health 不变 | 不改其 mallId 逻辑（仍可用 session，与业务无关） |
