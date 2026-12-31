# Task 10 报告 — capabilityId 解析 CapabilityIdResolver

## 概述

实现 `CapabilityIdResolver`：能力域 code → id 解析，Redis 5min 缓存 + MongoDB 回源，停用守卫。暴露 6 个能力域 code 常量供 Controller 引用。

## 交付文件

| 文件 | 说明 |
|------|------|
| `mc-model-engine-service/.../service/capability/CapabilityIdResolver.java` | 能力域解析服务 |

## 核心实现

### `resolveId(String capabilityCode) -> BizResult<Long>`
1. **Redis 缓存命中**：`buildCapabilityKey(code)` → `redisTemplate.opsForValue().get(key)`；命中用 `Convert.toLong(cached)`（Jackson Integer 反序列化陷阱防护）
2. **回源查询 + 停用守卫**：`capabilityRepository.getByCode(code)`；null 或 status != ENABLED(1) → `MODEL_CAPABILITY_NOT_FOUND(2116)`
3. **回填缓存**：`TryUtil.runQuietly` 回填 5min TTL，失败不阻断

### 能力域 code 常量（6 个，public static final）
- `ABILITY_CODE_RECEIPT` = receipt_recognition
- `ABILITY_CODE_CATEGORY` = category_recognition
- `ABILITY_CODE_CHECK` = check_recognition
- `ABILITY_CODE_SCANNER` = scanner_recognition
- `ABILITY_CODE_SIMILARITY` = similarity_recognition
- `ABILITY_CODE_EMBEDDING` = embedding_recognition

## 依赖验证（实测）

- `ModelEngineCapabilityRepository.getByCode(String)` ✅（Task 4）
- `RedisKeyConstant.buildCapabilityKey(String)` ✅（Task 1）
- `CapabilityStatusEnum` 包名 `com.jd.mallcoo.common.enums.model`，ENABLED(1) ✅
- `ModelEngineCapability.getStatus()`(Integer) / `getId()`(BaseEntity) ✅
- `CodeEnum.MODEL_CAPABILITY_NOT_FOUND(2116)` ✅
- `Convert.toLong`、`TryUtil.runQuietly`、`BizResultUtil.success/fail` ✅
- `RedisTemplate<String,Object>` bean ✅

## 与计划代码的差异

- `CapabilityStatusEnum` import 改为顶层 import（计划用全限定名内联），功能等价、更简洁

## 编译验证

```
mvn -pl mc-model-engine-service -am -T 1C -DskipTests compile
→ BUILD SUCCESS（36 源文件）
```

## 测试说明

本任务无独立单测（计划明确说明）：resolveId 依赖 Redis + MongoDB，缓存命中/回填语义已由 Task 5 PlanRoutingCacheService 相同模式覆盖，集成冒烟归 Task 12。

## 关键设计决策落地

- ✅ 能力域 code 常量硬编码（代码常量非配置注入，本期内固定 6 个）
- ✅ Redis value 为 Long，读回 `Convert.toLong`（Jackson Integer 陷阱防护）
- ✅ 停用守卫（status != ENABLED → 2116）
- ✅ 回源成功回填 5min TTL，失败不写缓存（防脏）
