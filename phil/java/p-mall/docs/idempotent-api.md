# 幂等方案测试接口

基础地址：`http://localhost:8089`（前端经 Vite 代理 `http://localhost:5173/test/*`）

## 场景

高 QPS 下用户重复点击 / 网络重试 / 第三方系统重复回调，导致同一业务被处理多次（重复下单、重复扣款）。幂等保证「同一业务键的多次请求只生效一次」。

本接口提供 3 个对照组，演示三种方案的区别。

---

## 接口

### 1. `POST /test/order/no-idempotent` （无幂等对照组）

每次请求都创建新订单，不做任何去重。

**请求**

- Query（可选）: `businessKey` - 业务键，仅原样返回，不参与去重

**响应**

```json
{
  "code": 200,
  "data": {
    "orderId": "ORD-abc12345",
    "businessKey": "order-2026-001",
    "created": true,
    "first": true
  }
}
```

连续调 3 次 → 生成 3 个不同的 `orderId`。

---

### 2. `POST /test/order/apply-token` （申请幂等 token）

服务端生成 UUID 作为 token，存入内存，TTL 60 秒。

**请求**

- Query（可选）: `businessKey` - 与 token 绑定，submit 时可校验

**响应**

```json
{
  "code": 200,
  "data": {
    "token": "a1b2c3d4e5f6...",
    "expireAt": 1715000060000,
    "ttlMs": 60000
  }
}
```

---

### 3. `POST /test/order/submit` （带 token 提交订单）

**请求**

- Header: `X-Idempotency-Token: <token>` （必填）
- Body (JSON, 可选): `{ "businessKey": "order-2026-001" }`

**处理逻辑**

1. token 不存在 / 已过期 → 返回 404 错误
2. token 已被使用过 → 直接返回上次的结果，`first=false`, `reason="duplicate token"`
3. token 未使用 + businessKey 已存在 → 返回 businessKey 对应的已有订单，`first=false`, `reason="duplicate businessKey"`
4. token 未使用 + businessKey 不存在 → 创建新订单，存 token → result 映射 + businessKey → result 映射，`first=true`

**响应（首次）**

```json
{
  "code": 200,
  "data": {
    "orderId": "ORD-xyz12345",
    "businessKey": "order-2026-001",
    "created": true,
    "first": true,
    "token": "a1b2c3d4e5f6..."
  }
}
```

**响应（重复提交）**

```json
{
  "code": 200,
  "data": {
    "orderId": "ORD-xyz12345",
    "businessKey": "order-2026-001",
    "created": true,
    "first": false,
    "token": "a1b2c3d4e5f6...",
    "reason": "duplicate token"
  }
}
```

---

### 4. `GET /test/order/reset` （清空存储）

清空服务端所有 token 和 businessKey 映射，方便重新测试。

**响应**

```json
{ "code": 200, "data": null }
```

---

## 幂等方案原理

### 方案 A：Token 机制（防御性幂等）

**适用场景**：防用户重复点击、防前端重试

```
前端                       后端
  │                         │
  │── apply-token ─────────▶│ 生成 token 存内存
  │◀─ token ────────────────│
  │                         │
  │── submit + token ──────▶│ 查 token
  │                         │   未使用 → 处理 + 标记已使用
  │◀─ result ───────────────│
  │                         │
  │   [网络中断，前端重试]   │
  │── submit + 同一 token ─▶│ 查 token
  │                         │   已使用 → 返回上次结果
  │◀─ 同样的 result ────────│
```

**关键点**：token 一次性，用过即标记。第二次请求返回**上次的结果**（不是错误）。

### 方案 B：业务键幂等（外部幂等）

**适用场景**：防第三方系统重复回调、防消息队列重复消费

```
第三方                     后端
  │                         │
  │── submit + bizKey=A ───▶│ 查 bizKey=A
  │                         │   不存在 → 处理 + 存 bizKey → result
  │◀─ result ───────────────│
  │                         │
  │   [第三方重试]          │
  │── submit + bizKey=A ───▶│ 查 bizKey=A
  │   (可能 token 不同)     │   已存在 → 返回已有结果
  │◀─ 同样的 result ────────│
```

**关键点**：用业务键（订单号、流水号、消息 ID）去重，与 token 无关。

### 两种方案对比

| 维度 | Token 机制 | 业务键幂等 |
|---|---|---|
| 适用场景 | 前端表单提交、防重复点击 | 外部系统重试、消息消费 |
| 去重维度 | 服务端生成的 token | 业务方提供的 businessKey |
| 防伪造 | 强（token 是服务端发的） | 弱（businessKey 是业务方传的） |
| 跨服务重启 | 失效（token 在内存） | 失效（映射在内存） |
| 生产实现 | Redis 存 token + 过期 | Redis 存 businessKey + 过期 + 分布式锁 |

### 方案 C：两者结合（本接口实现）

`submit` 同时校验 token 和 businessKey：
- token 用过 → 返回上次结果（防重复提交）
- token 没用过但 businessKey 已存在 → 返回已有订单（防外部重试）
- 两者都不匹配 → 创建新订单

---

## 本仓库前端测试页

访问 `http://localhost:5173` → 切到「幂等方案测试」Tab。

### 三个测试按钮

| 按钮 | 行为 | 预期结果 |
|---|---|---|
| 无幂等（对照组） | 同一 businessKey 并发 5 次 | 生成 5 个不同订单 |
| Token 幂等 | 申请 1 个 token，并发 5 次 | 生成 1 个订单，4 次返回去重 |
| 业务键幂等 | 申请 5 个不同 token，相同 businessKey | 生成 1 个订单，4 次返回去重 |

### 测试步骤

1. 填 businessKey（如 `order-2026-001`）
2. 并发数设 5
3. 点「无幂等」→ 看 5 个订单号都不同
4. 点「重置存储」
5. 点「Token 幂等」→ 看 1 个订单号 + 4 个 `duplicate token`
6. 点「重置存储」
7. 点「业务键幂等」→ 看 1 个订单号 + 4 个 `duplicate businessKey`

---

## 后端实现要点

`TestController.java`:

```java
// token 存储：token -> TokenEntry(expireAt, businessKey, result, consumed)
private final ConcurrentHashMap<String, TokenEntry> tokenStore = new ConcurrentHashMap<>();

// businessKey 存储：businessKey -> result
private final ConcurrentHashMap<String, Map<String, Object>> businessKeyStore = new ConcurrentHashMap<>();

// submit 逻辑
synchronized (entry) {
    if (entry.consumed) return entry.result;     // token 已用，返回上次结果
    if (businessKeyStore.containsKey(bizKey)) {  // 业务键已存在
        entry.consumed = true;
        entry.result = businessKeyStore.get(bizKey);
        return entry.result;
    }
    // 创建新订单
    Map<String, Object> result = createOrder();
    entry.consumed = true;
    entry.result = result;
    businessKeyStore.put(bizKey, result);
    return result;
}
```

### 关键点

- **`synchronized(entry)`**：防止并发请求同时进入「未使用」分支导致重复创建。生产环境用 Redis 分布式锁。
- **`ConcurrentHashMap`**：保证并发读写安全。
- **TTL 60s**：测试用，生产环境 token 一般 5-30 分钟。
- **`Thread.sleep(200)`**：模拟业务处理耗时，放大并发问题。

---

## 生产环境实现建议

### Redis 方案

```java
// 申请 token
String token = UUID.randomUUID().toString();
redis.setex("idem:token:" + token, 300, businessKey);

// submit
String lockKey = "idem:lock:" + businessKey;
try {
    if (!redis.setnx(lockKey, "1", 30)) {  // 加锁
        return redis.get("idem:result:" + businessKey);  // 别人在处理，等结果
    }
    String existing = redis.get("idem:result:" + businessKey);
    if (existing != null) return JSON.parse(existing);
    // 处理业务
    Object result = process();
    redis.setex("idem:result:" + businessKey, 86400, JSON.stringify(result));
    return result;
} finally {
    redis.del(lockKey);
}
```

### 数据库唯一索引方案

```sql
CREATE TABLE idempotent_record (
    business_key VARCHAR(64) PRIMARY KEY,
    result TEXT,
    created_at TIMESTAMP
);
```

插入时用 `INSERT ... ON CONFLICT DO NOTHING`，如果没插入成功说明已存在，查询返回已有结果。

---

## 通用响应格式

```json
{ "code": 200, "message": "操作成功", "data": ... }
```

| code | 含义 |
|---|---|
| 200 | 成功 |
| 404 | 参数验证失败（缺 token、token 过期等） |
| 500 | 系统失败 |
