# Task 1 Report: 依赖引入 + 公共常量

**Status:** DONE
**Commits:** 0 (not committed per workflow — changes staged in working tree)

## What Was Done

### Step 1 — Done: 根 pom dependencyManagement 引入 spring-ai-bom

In `pom.xml` `<dependencyManagement><dependencies>`, after `spring-boot-starter-log4j2` (line 121), added:

- `org.springframework.ai:spring-ai-bom:1.1.8` with `<type>pom</type>` and `<scope>import</scope>`

### Step 2 — Done: service pom 新增 spring-ai-openai 依赖

In `mc-model-engine-service/pom.xml`, after `spring-boot-starter-web` block (line ~62), added:

- `org.springframework.ai:spring-ai-openai` (version managed by bom, no `<version>` tag)

### Step 3 — Done: RedisKeyConstant 新增 capability 缓存 key

In `RedisKeyConstant.java`:
- Added `MODEL_CAPABILITY_PREFIX = "model:capability:"` constant after `MODEL_PLAN_ROUTING_PREFIX`
- Added `buildCapabilityKey(String code)` method returning `MODEL_CAPABILITY_PREFIX + Convert.toStr(code)`

### Step 4 — Done: CodeEnum 追加识别域错误码

In `CodeEnum.java`, after `MODEL_STATUS_TRANSITION_INVALID(2115, "状态流转非法")` and before the closing semicolon:
- `MODEL_CAPABILITY_NOT_FOUND(2116, "能力域不存在或已停用")`
- `MODEL_PLAN_ROUTING_EMPTY(2117, "该能力域在方案中无路由模板")`
- `MODEL_RESPONSE_ERROR(2118, "模型调用失败")`
- `MODEL_RESPONSE_PARSE_ERROR(2119, "模型响应解析失败")`

### Step 5 — Done: 全量编译验证

`mvn -T 1C -DskipTests compile`: BUILD SUCCESS, 10.268s wall clock. All 6 modules compiled successfully.

### Step 6 — Done: 触碰源文件 + 重编译

`touch` all 4 modified source files + re-ran `mvn -T 1C -DskipTests compile`: BUILD SUCCESS.

## Files Modified

| File | Change |
|------|--------|
| `pom.xml` | +1 dep: `spring-ai-bom:1.1.8` in `<dependencyManagement>` |
| `mc-model-engine-service/pom.xml` | +1 dep: `spring-ai-openai` |
| `.../common/constant/RedisKeyConstant.java` | +1 constant `MODEL_CAPABILITY_PREFIX` + 1 method `buildCapabilityKey` |
| `.../common/enums/CodeEnum.java` | +4 enum values (2116-2119) |

## Pitfalls / Issues

- None. All 4 source files were in exact expected locations; edits matched the brief exactly.
- Compilation passed on first attempt; spring-ai-bom 1.1.8 resolved from Maven central without issue.

## Self-Assessment vs Spec

All 4 steps completed exactly per brief:
- Versions match: `1.1.8`
- Constant and method names match
- Error code numbers (2116-2119) and descriptions match
- Code placed in correct locations (after MODEL_PLAN_ROUTING_PREFIX, after MODEL_STATUS_TRANSITION_INVALID, before semicolon)
- No `@Slf4j`, no Java 14+ syntax used
- `Convert.toStr()` used for Redis key construction per project conventions