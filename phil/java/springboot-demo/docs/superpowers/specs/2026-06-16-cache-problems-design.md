# 缓存三大问题演示设计

**日期**：2026-06-16  
**状态**：已审核

## 目标

在 Spring Boot + MyBatis + MySQL 项目中，用真实 Redis 演示缓存穿透、缓存击穿、缓存雪崩三大问题，每个问题提供"有问题的版本"与"解决方案版本"对比。

## 新增依赖

```xml
<!-- pom.xml -->
<dependency>
    <groupId>org.springframework.boot</groupId>
    <artifactId>spring-boot-starter-data-redis</artifactId>
</dependency>
<dependency>
    <groupId>org.apache.commons</groupId>
    <artifactId>commons-pool2</artifactId>
</dependency>
```

## 配置

```yaml
# application.yml 追加
spring:
  data:
    redis:
      host: localhost
      port: 6379
```

## 文件结构

```
controller/CacheProblemDemoController.java
service/CacheProblemDemoService.java
service/impl/CacheProblemDemoServiceImpl.java
```

数据库复用已有 `product` 表（id, name, stock, version）。

## Redis Key 规范

| Key | 说明 |
|-----|------|
| `cache:product:{id}` | 正常缓存，存 JSON |
| `cache:product:null:{id}` | 空值标记，防穿透，TTL 2分钟 |
| `cache:lock:{id}` | 互斥锁，防击穿，TTL 10秒 |

## 接口设计（9个）

### 缓存穿透 Penetration

| 方法 | 路径 | 说明 |
|------|------|------|
| GET | `/api/cache-demo/penetration/bad?id={id}` | 无防护，不存在的 id 每次查 DB |
| GET | `/api/cache-demo/penetration/good?id={id}` | 空值缓存，null 结果写入 Redis（TTL 2分钟） |

### 缓存击穿 Breakdown

| 方法 | 路径 | 说明 |
|------|------|------|
| GET | `/api/cache-demo/breakdown/bad?id={id}` | 无防护，key 过期后并发全部打 DB |
| GET | `/api/cache-demo/breakdown/mutex?id={id}` | SETNX 互斥锁，只有一个线程重建缓存 |
| GET | `/api/cache-demo/breakdown/logical-expire?id={id}` | 逻辑过期，缓存不设 TTL，异步重建，返回旧值 |

### 缓存雪崩 Avalanche

| 方法 | 路径 | 说明 |
|------|------|------|
| GET | `/api/cache-demo/avalanche/bad?id={id}` | 固定 TTL（30秒），批量同时过期 |
| GET | `/api/cache-demo/avalanche/good?id={id}` | 随机 TTL（30s + random 0~10s），错开过期 |
| POST | `/api/cache-demo/preload` | 预热，批量加载所有 Product 到 Redis |
| GET | `/api/cache-demo/stats` | 查看 Redis 中 cache:product:* 的 key 状态 |

## 实现逻辑

### 缓存穿透

**Bad**：Redis miss → 查 DB → DB 也不存在 → 返回 null。下次请求重复同样流程，持续打穿 DB。

**Good（空值缓存）**：Redis miss → 查 DB → DB 不存在 → 写 `"NULL"` 到 `cache:product:null:{id}`（TTL 2分钟）→ 下次命中直接返回 null，不查 DB。

### 缓存击穿

**Bad**：Redis miss → 查 DB → 写缓存。并发时多个线程同时 miss，同时查 DB。

**Good · 互斥锁**：Redis miss → `SETNX cache:lock:{id}` 抢锁（TTL 10s）→ 抢到则查 DB + 写缓存 + 释放锁；未抢到则 sleep 50ms 后重试（最多重试 3 次）。

**Good · 逻辑过期**：缓存 value 为 `{data: {...}, expireTime: 时间戳}` JSON。Redis key 不设 TTL。读取后判断 expireTime：未过期直接返回；已过期则用线程池异步重建（`SETNX` 防重复），当前请求返回旧值。

### 缓存雪崩

**Bad**：写缓存固定 TTL = 30秒，所有同批次 key 同时失效。

**Good（随机 TTL）**：TTL = 30秒 + `random(0, 10)` 秒，错开过期时间。

**预热**：`preload` 接口批量查所有 Product 写入 Redis，模拟系统启动时预热。

## 验证方式

| 场景 | 验证方法 |
|------|------|
| 穿透 Bad | 用不存在 id 多次调用，MyBatis 日志每次打印 SQL |
| 穿透 Good | 第二次调用后 SQL 日志不再打印 |
| 击穿 Bad | key 过期后并发调用，SQL 日志出现多次 |
| 击穿 Mutex | 同上，SQL 日志只出现一次 |
| 击穿逻辑过期 | 过期后调用立即返回旧值，后台打印重建日志 |
| 雪崩 Bad | 批量写固定 TTL，30秒后同时失效 |
| 雪崩 Good | 批量写随机 TTL，/stats 接口可观察 TTL 分布 |
