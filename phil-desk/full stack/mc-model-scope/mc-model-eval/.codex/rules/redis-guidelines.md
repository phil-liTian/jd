# Redis Guidelines

> Redis key 命名和缓存操作规范。

---

## Key 命名规范

### 必须使用 RedisKeyConstant 常量体系

**类路径**：`com.common.constant.RedisKeyConstant`

所有 Redis key 必须基于该类中的前缀常量构建，**禁止硬编码字符串前缀**。

```java
// ✅ 正确：使用常量体系
String key = RedisKeyConstant.ABNORMAL_AMOUNT_KEY_PREFIX + "whitelist:" + mallId + ":" + shopId;

// ✅ 正确：使用 Convert.toStr() + 模板替换
String key = RedisKeyConstant.SUBMIT_ORDER
    .replace("{mall_id}", Convert.toStr(mallId))
    .replace("{orderNo}", orderNo);

// ❌ 错误：硬编码前缀
String key = "photobonus:abnormal:whitelist:" + mallId + ":" + shopId;
```

### 现有前缀分类

| 常量 | 值 | 用途 |
|------|-----|------|
| `PHOTOBONUS_KEY_PREFIX` | `photobonus:` | 根前缀，所有 key 的起点 |
| `ABNORMAL_AMOUNT_KEY_PREFIX` | `photobonus:abnormal:` | 异常金额风控 |
| `BEHAVIOR_KEY_PREFIX` | `photobonus:behavior:` | 行为风控 |
| `RISK_CONTROL_KEY_PREFIX` | `photobonus:riskControl:` | 风控响应缓存 |

新增 key 分类时先在 `RedisKeyConstant` 中添加对应的前缀常量，再定义具体 key 模板。

---

## 空值防穿透

白名单类缓存（如黑白名单、商户配置）：MongoDB 查询返回空集合时，**也必须写入缓存（空 Set/空 List）**，TTL 与正常命中相同。

```java
// ✅ 正确：空集合也缓存
Set<String> whitelist = repository.getWhitelist(mallId, shopId);
if (whitelist == null) {
    whitelist = Collections.emptySet();
}
redisTemplate.set(key, whitelist, ttl, TimeUnit.SECONDS);  // 空 Set 也写入

// ❌ 错误：空集合跳过缓存 → 高频穿透 MongoDB
if (whitelist != null && !whitelist.isEmpty()) {
    redisTemplate.set(key, whitelist, ttl, TimeUnit.SECONDS);
}
```

---

## Common Mistakes

❌ **Don't** 硬编码 key 字符串前缀
❌ **Don't** 空查询结果不写缓存（白名单类场景）
❌ **Don't** 新增前缀不在 `RedisKeyConstant` 中登记
