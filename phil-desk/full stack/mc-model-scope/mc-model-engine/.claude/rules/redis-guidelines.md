# Redis Guidelines

> Redis key 命名和缓存操作规范。

---

## Key 命名规范

### 必须使用 RedisKeyConstant 常量体系

**类路径**：`com.jd.mallcoo.common.constant.RedisKeyConstant`

所有 Redis key 必须基于该类中的前缀常量或 `build*Key` 方法构建，**禁止硬编码字符串前缀**。

```java
// ✅ 正确：使用 build 方法构建动态 key
String key = RedisKeyConstant.buildMallPlanKey(mallId);
String key = RedisKeyConstant.buildCapabilityKey(code);

// ✅ 正确：前缀常量 + Convert.toStr() 拼接
String key = RedisKeyConstant.MODEL_CAPABILITY_PREFIX + Convert.toStr(code);

// ❌ 错误：硬编码前缀
String key = "model:capability:" + code;
```

### 现有前缀与构建方法

| 常量 / 方法 | 值 / 签名 | 用途 |
|------|-----|------|
| `MODEL_KEY_PREFIX` | `model:` | 根前缀，所有 key 的起点 |
| `MODEL_MALL_PLAN_PREFIX` | `model:mall_plan:` | 商场-方案映射缓存前缀 |
| `MODEL_PLAN_ROUTING_PREFIX` | `model:plan_routing:` | 方案-路由映射缓存前缀 |
| `MODEL_CAPABILITY_PREFIX` | `model:capability:` | 能力域 code 缓存前缀 |
| `buildMallPlanKey(Long mallId)` | `model:mall_plan:{mallId}` | 构建商场-方案映射 key |
| `buildPlanRoutingKey(Long planId)` | `model:plan_routing:{planId}` | 构建方案-路由映射 key |
| `buildCapabilityKey(String code)` | `model:capability:{code}` | 构建能力域 code 缓存 key |

新增 key 分类时先在 `RedisKeyConstant` 中添加对应的前缀常量 + `build*Key` 方法，再在业务代码中引用，禁止散落硬编码字符串。

---

## 空值防穿透

配置类缓存（如能力域 code → ID、方案路由）：MongoDB 查询返回空时，**也必须写入缓存（空值/null）**，TTL 与正常命中相同，防止高频穿透。

```java
// ✅ 正确：空值也缓存
ModelEngineCapability cap = capabilityRepository.getByCode(code);
redisTemplate.opsForValue().set(key, cap != null ? cap.getId() : null, ttl, TimeUnit.SECONDS);

// ❌ 错误：空结果跳过缓存 → 高频穿透 MongoDB
if (cap != null) {
    redisTemplate.opsForValue().set(key, cap.getId(), ttl, TimeUnit.SECONDS);
}
```

---

## ❌ 禁止

- 硬编码 key 字符串前缀（如 `"model:capability:"`）
- 空查询结果不写缓存（配置类场景）
- 新增前缀不在 `RedisKeyConstant` 中登记
- 用 `String` 拼接构建动态 key 时不用 `Convert.toStr()`（防 null）
