# 缓存三大问题演示 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 在 Spring Boot + MyBatis + MySQL 项目中，用真实 Redis 演示缓存穿透、击穿、雪崩三大问题，每个问题提供问题版和解决方案版对比。

**Architecture:** 一个 Controller（`CacheProblemDemoController`）统一入口，一个 Service 接口（`CacheProblemDemoService`）+ 一个 ServiceImpl 实现，复用现有 `Product` 表和 `ProductMapper`，用 `StringRedisTemplate` 操作 Redis，JSON 序列化用 Jackson `ObjectMapper`。

**Tech Stack:** Spring Boot 3.2, spring-boot-starter-data-redis (Lettuce), commons-pool2, Jackson ObjectMapper, MyBatis, MySQL

> ⚠️ **注意**：本计划不包含 git commit 步骤，由用户自行决定提交时机。

---

## 文件清单

| 操作 | 文件 |
|------|------|
| Modify | `pom.xml` |
| Modify | `src/main/resources/application.yml` |
| Modify | `src/main/java/com/example/demo/mapper/ProductMapper.java` |
| Create | `src/main/java/com/example/demo/service/CacheProblemDemoService.java` |
| Create | `src/main/java/com/example/demo/service/impl/CacheProblemDemoServiceImpl.java` |
| Create | `src/main/java/com/example/demo/controller/CacheProblemDemoController.java` |

---

## Task 1: 添加 Redis 依赖并配置

**Files:**
- Modify: `pom.xml`
- Modify: `src/main/resources/application.yml`

- [ ] **Step 1: 在 pom.xml 的 `<dependencies>` 中添加 Redis 和连接池依赖**

在 `spring-boot-starter-test` 依赖之前插入：

```xml
<dependency>
    <groupId>org.springframework.boot</groupId>
    <artifactId>spring-boot-starter-data-redis</artifactId>
</dependency>
<dependency>
    <groupId>org.apache.commons</groupId>
    <artifactId>commons-pool2</artifactId>
</dependency>
```

- [ ] **Step 2: 在 application.yml 末尾追加 Redis 配置**

```yaml
  data:
    redis:
      host: localhost
      port: 6379
```

注意缩进：`data` 与已有的 `datasource` 同级，都在 `spring:` 下。最终 `spring:` 块如下：

```yaml
spring:
  datasource:
    url: jdbc:mysql://localhost:3306/springboot_demo?useSSL=false&serverTimezone=Asia/Shanghai&allowPublicKeyRetrieval=true
    username: root
    password: Phil@1123
    driver-class-name: com.mysql.cj.jdbc.Driver
  data:
    redis:
      host: localhost
      port: 6379
```

- [ ] **Step 3: 验证依赖可以下载**

```bash
mvn dependency:resolve -q
```

期望：BUILD SUCCESS，无报错。

---

## Task 2: 给 ProductMapper 添加 findAll

**Files:**
- Modify: `src/main/java/com/example/demo/mapper/ProductMapper.java`

- [ ] **Step 1: 在 ProductMapper 接口中添加 findAll 方法**

在现有 `findById` 方法后追加：

```java
@Select("SELECT * FROM product")
List<Product> findAll();
```

同时在文件顶部 import 补全：

```java
import java.util.List;
```

完整文件如下：

```java
package com.example.demo.mapper;

import com.example.demo.entity.Product;
import org.apache.ibatis.annotations.*;

import java.util.List;
import java.util.Optional;

@Mapper
public interface ProductMapper {

    @Select("SELECT * FROM product WHERE id = #{id}")
    Optional<Product> findById(Long id);

    @Update("UPDATE product SET stock = stock - 1, version = version + 1 " +
            "WHERE id = #{id} AND version = #{version} AND stock > 0")
    int updateStockByVersion(@Param("id") Long id, @Param("version") Integer version);

    @Select("SELECT * FROM product")
    List<Product> findAll();
}
```

---

## Task 3: 创建 CacheProblemDemoService 接口

**Files:**
- Create: `src/main/java/com/example/demo/service/CacheProblemDemoService.java`

- [ ] **Step 1: 创建 Service 接口，声明 9 个方法**

```java
package com.example.demo.service;

import com.example.demo.entity.Product;

import java.util.List;
import java.util.Map;

public interface CacheProblemDemoService {

    // 缓存穿透
    Product penetrationBad(Long id);
    Product penetrationGood(Long id);

    // 缓存击穿
    Product breakdownBad(Long id);
    Product breakdownMutex(Long id);
    Product breakdownLogicalExpire(Long id);

    // 缓存雪崩
    Product avalancheBad(Long id);
    Product avalancheGood(Long id);

    // 预热 + 状态查看
    int preload();
    List<Map<String, Object>> stats();
}
```

---

## Task 4: 实现穿透相关方法

**Files:**
- Create: `src/main/java/com/example/demo/service/impl/CacheProblemDemoServiceImpl.java`

- [ ] **Step 1: 创建 ServiceImpl 骨架，注入依赖，写 JSON 工具方法**

```java
package com.example.demo.service.impl;

import com.example.demo.entity.Product;
import com.example.demo.mapper.ProductMapper;
import com.example.demo.service.CacheProblemDemoService;
import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.ObjectMapper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.redis.core.StringRedisTemplate;
import org.springframework.stereotype.Service;

import java.util.*;
import java.util.concurrent.*;

@Service
public class CacheProblemDemoServiceImpl implements CacheProblemDemoService {

    @Autowired
    private StringRedisTemplate redis;

    @Autowired
    private ProductMapper productMapper;

    @Autowired
    private ObjectMapper objectMapper;

    // 用于逻辑过期的异步重建线程池
    private final ExecutorService executor = Executors.newFixedThreadPool(4);

    private String toJson(Object obj) {
        try {
            return objectMapper.writeValueAsString(obj);
        } catch (Exception e) {
            throw new RuntimeException("JSON 序列化失败", e);
        }
    }

    private Product parseProduct(String json) {
        try {
            return objectMapper.readValue(json, Product.class);
        } catch (Exception e) {
            throw new RuntimeException("JSON 反序列化失败", e);
        }
    }

    private Map<String, Object> parseWrapper(String json) {
        try {
            return objectMapper.readValue(json, new TypeReference<Map<String, Object>>() {});
        } catch (Exception e) {
            throw new RuntimeException("JSON 反序列化失败", e);
        }
    }
}
```

- [ ] **Step 2: 实现穿透 Bad 方法**

在 `parseWrapper` 方法后追加：

```java
    // ===== 缓存穿透 =====

    /**
     * 【穿透 Bad】不存在的 key 每次都查 DB。
     * 验证：用不存在的 id 多次调用，观察 MyBatis 日志每次都打印 SELECT SQL。
     */
    @Override
    public Product penetrationBad(Long id) {
        String key = "cache:product:" + id;
        String json = redis.opsForValue().get(key);
        if (json != null) {
            return parseProduct(json);
        }
        Product product = productMapper.findById(id).orElse(null);
        if (product != null) {
            redis.opsForValue().set(key, toJson(product), 30, TimeUnit.SECONDS);
        }
        // 不存在时不缓存任何东西，下次请求依然穿透到 DB
        return product;
    }
```

- [ ] **Step 3: 实现穿透 Good 方法（空值缓存）**

紧接 `penetrationBad` 后追加：

```java
    /**
     * 【穿透 Good】空值缓存：DB 不存在时缓存 "NULL" 标记（TTL 2分钟）。
     * 验证：用不存在的 id 调用两次，第二次 MyBatis 日志不再打印 SELECT SQL。
     */
    @Override
    public Product penetrationGood(Long id) {
        String nullKey = "cache:product:null:" + id;
        if (Boolean.TRUE.equals(redis.hasKey(nullKey))) {
            return null;
        }
        String key = "cache:product:" + id;
        String json = redis.opsForValue().get(key);
        if (json != null) {
            return parseProduct(json);
        }
        Product product = productMapper.findById(id).orElse(null);
        if (product != null) {
            redis.opsForValue().set(key, toJson(product), 30, TimeUnit.SECONDS);
        } else {
            redis.opsForValue().set(nullKey, "NULL", 2, TimeUnit.MINUTES);
        }
        return product;
    }
```

---

## Task 5: 实现击穿相关方法

**Files:**
- Modify: `src/main/java/com/example/demo/service/impl/CacheProblemDemoServiceImpl.java`

- [ ] **Step 1: 实现击穿 Bad 方法**

在 `penetrationGood` 后追加：

```java
    // ===== 缓存击穿 =====

    /**
     * 【击穿 Bad】热点 key 过期后，并发请求全部穿透到 DB。
     * 验证：调用 /breakdown/bad?id=1，等 30 秒 key 过期后并发调用，
     *       MyBatis 日志出现多条 SELECT SQL。
     */
    @Override
    public Product breakdownBad(Long id) {
        String key = "cache:product:" + id;
        String json = redis.opsForValue().get(key);
        if (json != null) {
            return parseProduct(json);
        }
        Product product = productMapper.findById(id).orElse(null);
        if (product != null) {
            redis.opsForValue().set(key, toJson(product), 30, TimeUnit.SECONDS);
        }
        return product;
    }
```

- [ ] **Step 2: 实现击穿 Good - 互斥锁方法**

在 `breakdownBad` 后追加：

```java
    /**
     * 【击穿 Good - 互斥锁】SETNX 抢锁，只有一个线程重建缓存，其余线程等待重试。
     * 验证：key 过期后并发调用，MyBatis 日志只出现一条 SELECT SQL。
     */
    @Override
    public Product breakdownMutex(Long id) {
        String key = "cache:product:" + id;
        String json = redis.opsForValue().get(key);
        if (json != null) {
            return parseProduct(json);
        }
        String lockKey = "cache:lock:" + id;
        for (int i = 0; i < 3; i++) {
            Boolean locked = redis.opsForValue().setIfAbsent(lockKey, "1", 10, TimeUnit.SECONDS);
            if (Boolean.TRUE.equals(locked)) {
                try {
                    Product product = productMapper.findById(id).orElse(null);
                    if (product != null) {
                        redis.opsForValue().set(key, toJson(product), 30, TimeUnit.SECONDS);
                    }
                    return product;
                } finally {
                    redis.delete(lockKey);
                }
            }
            try {
                Thread.sleep(50);
            } catch (InterruptedException e) {
                Thread.currentThread().interrupt();
            }
            json = redis.opsForValue().get(key);
            if (json != null) {
                return parseProduct(json);
            }
        }
        return null;
    }
```

- [ ] **Step 3: 实现击穿 Good - 逻辑过期方法**

在 `breakdownMutex` 后追加：

```java
    /**
     * 【击穿 Good - 逻辑过期】缓存 key 永不过期，value 内嵌 expireTime 字段。
     * 过期后异步重建，当前请求直接返回旧值（不阻塞）。
     * 使用前需先调用 /preload 预热数据。
     * 验证：preload 后等 30 秒，再调用此接口，立即返回旧值，后台日志打印"异步重建"。
     */
    @Override
    public Product breakdownLogicalExpire(Long id) {
        String key = "cache:product:" + id;
        String json = redis.opsForValue().get(key);
        if (json == null) {
            // 未预热，直接查 DB 返回（实际生产会返回降级数据）
            return productMapper.findById(id).orElse(null);
        }
        Map<String, Object> wrapper = parseWrapper(json);
        long expireTime = ((Number) wrapper.get("expireTime")).longValue();
        // wrapper 中 data 字段是一个 LinkedHashMap，需要转回 Product
        Product staleData = objectMapper.convertValue(wrapper.get("data"), Product.class);

        if (System.currentTimeMillis() < expireTime) {
            return staleData;
        }

        // 已过期：尝试获取重建锁，异步重建
        String lockKey = "cache:lock:" + id;
        Boolean locked = redis.opsForValue().setIfAbsent(lockKey, "1", 10, TimeUnit.SECONDS);
        if (Boolean.TRUE.equals(locked)) {
            executor.submit(() -> {
                try {
                    System.out.println("【逻辑过期】异步重建 product:" + id);
                    Product fresh = productMapper.findById(id).orElse(null);
                    if (fresh != null) {
                        Map<String, Object> newWrapper = new HashMap<>();
                        newWrapper.put("data", fresh);
                        newWrapper.put("expireTime", System.currentTimeMillis() + 30_000L);
                        // 不设 Redis TTL，逻辑过期靠 expireTime 字段控制
                        redis.opsForValue().set(key, toJson(newWrapper));
                    }
                } finally {
                    redis.delete(lockKey);
                }
            });
        }
        return staleData;
    }
```

---

## Task 6: 实现雪崩、预热、Stats 方法

**Files:**
- Modify: `src/main/java/com/example/demo/service/impl/CacheProblemDemoServiceImpl.java`

- [ ] **Step 1: 实现雪崩 Bad 方法（固定 TTL）**

在 `breakdownLogicalExpire` 后追加：

```java
    // ===== 缓存雪崩 =====

    /**
     * 【雪崩 Bad】固定 TTL 30 秒，批量写入的 key 同时过期，同时打 DB。
     * 验证：preload 后 30 秒，批量调用此接口，DB 瞬间压力剧增。
     */
    @Override
    public Product avalancheBad(Long id) {
        String key = "cache:product:" + id;
        String json = redis.opsForValue().get(key);
        if (json != null) {
            return parseProduct(json);
        }
        Product product = productMapper.findById(id).orElse(null);
        if (product != null) {
            redis.opsForValue().set(key, toJson(product), 30, TimeUnit.SECONDS);
        }
        return product;
    }
```

- [ ] **Step 2: 实现雪崩 Good 方法（随机 TTL）**

在 `avalancheBad` 后追加：

```java
    /**
     * 【雪崩 Good】随机 TTL = 30s + random(0, 10s)，错开过期时间。
     * 验证：调用 /stats，观察各 key 的 TTL 分布不同。
     */
    @Override
    public Product avalancheGood(Long id) {
        String key = "cache:product:" + id;
        String json = redis.opsForValue().get(key);
        if (json != null) {
            return parseProduct(json);
        }
        Product product = productMapper.findById(id).orElse(null);
        if (product != null) {
            long ttl = 30 + new Random().nextInt(11);
            redis.opsForValue().set(key, toJson(product), ttl, TimeUnit.SECONDS);
        }
        return product;
    }
```

- [ ] **Step 3: 实现 preload 方法**

在 `avalancheGood` 后追加：

```java
    /**
     * 批量预热：将所有 Product 以逻辑过期格式写入 Redis（不设 TTL，expireTime = now + 30s）。
     * 供 breakdownLogicalExpire 和雪崩演示使用。
     * 返回预热的商品数量。
     */
    @Override
    public int preload() {
        List<Product> products = productMapper.findAll();
        for (Product p : products) {
            String key = "cache:product:" + p.getId();
            Map<String, Object> wrapper = new HashMap<>();
            wrapper.put("data", p);
            wrapper.put("expireTime", System.currentTimeMillis() + 30_000L);
            redis.opsForValue().set(key, toJson(wrapper));
        }
        System.out.println("【预热完成】共写入 " + products.size() + " 个商品到 Redis");
        return products.size();
    }
```

- [ ] **Step 4: 实现 stats 方法**

在 `preload` 后追加：

```java
    /**
     * 查看 Redis 中所有 cache:product:* key 的状态（key 名、TTL、value 摘要）。
     */
    @Override
    public List<Map<String, Object>> stats() {
        Set<String> keys = redis.keys("cache:product:*");
        List<Map<String, Object>> result = new ArrayList<>();
        if (keys != null) {
            for (String key : keys) {
                Map<String, Object> info = new LinkedHashMap<>();
                info.put("key", key);
                info.put("ttl_seconds", redis.getExpire(key, TimeUnit.SECONDS));
                String val = redis.opsForValue().get(key);
                // 只返回 value 的前 100 个字符，避免返回太长
                info.put("value_preview", val != null && val.length() > 100 ? val.substring(0, 100) + "..." : val);
                result.add(info);
            }
        }
        result.sort(Comparator.comparing(m -> (String) m.get("key")));
        return result;
    }
```

---

## Task 7: 创建 CacheProblemDemoController

**Files:**
- Create: `src/main/java/com/example/demo/controller/CacheProblemDemoController.java`

- [ ] **Step 1: 创建 Controller 文件**

```java
package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.entity.Product;
import com.example.demo.service.CacheProblemDemoService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;
import java.util.Map;

@RestController
@RequestMapping("/api/cache-demo")
public class CacheProblemDemoController {

    @Autowired
    private CacheProblemDemoService cacheProblemDemoService;

    // ===== 缓存穿透 =====

    /**
     * 【穿透 Bad】用不存在的 id 多次调用，观察 MyBatis 日志每次打印 SQL。
     * 示例：GET /api/cache-demo/penetration/bad?id=999
     */
    @GetMapping("/penetration/bad")
    public Result<Product> penetrationBad(@RequestParam Long id) {
        return Result.success(cacheProblemDemoService.penetrationBad(id));
    }

    /**
     * 【穿透 Good】空值缓存。第二次调用后 SQL 日志不再打印。
     * 示例：GET /api/cache-demo/penetration/good?id=999
     */
    @GetMapping("/penetration/good")
    public Result<Product> penetrationGood(@RequestParam Long id) {
        return Result.success(cacheProblemDemoService.penetrationGood(id));
    }

    // ===== 缓存击穿 =====

    /**
     * 【击穿 Bad】key 过期后并发请求全部打 DB。
     * 示例：GET /api/cache-demo/breakdown/bad?id=1
     */
    @GetMapping("/breakdown/bad")
    public Result<Product> breakdownBad(@RequestParam Long id) {
        return Result.success(cacheProblemDemoService.breakdownBad(id));
    }

    /**
     * 【击穿 Good - 互斥锁】SETNX 抢锁，只有一个线程重建缓存。
     * 示例：GET /api/cache-demo/breakdown/mutex?id=1
     */
    @GetMapping("/breakdown/mutex")
    public Result<Product> breakdownMutex(@RequestParam Long id) {
        return Result.success(cacheProblemDemoService.breakdownMutex(id));
    }

    /**
     * 【击穿 Good - 逻辑过期】缓存不设 TTL，异步重建，立即返回旧值。
     * 使用前先调用 POST /api/cache-demo/preload 预热。
     * 示例：GET /api/cache-demo/breakdown/logical-expire?id=1
     */
    @GetMapping("/breakdown/logical-expire")
    public Result<Product> breakdownLogicalExpire(@RequestParam Long id) {
        return Result.success(cacheProblemDemoService.breakdownLogicalExpire(id));
    }

    // ===== 缓存雪崩 =====

    /**
     * 【雪崩 Bad】固定 TTL 30 秒，同批次 key 同时过期。
     * 示例：GET /api/cache-demo/avalanche/bad?id=1
     */
    @GetMapping("/avalanche/bad")
    public Result<Product> avalancheBad(@RequestParam Long id) {
        return Result.success(cacheProblemDemoService.avalancheBad(id));
    }

    /**
     * 【雪崩 Good】随机 TTL（30-40 秒），错开过期时间。
     * 示例：GET /api/cache-demo/avalanche/good?id=1
     */
    @GetMapping("/avalanche/good")
    public Result<Product> avalancheGood(@RequestParam Long id) {
        return Result.success(cacheProblemDemoService.avalancheGood(id));
    }

    /**
     * 批量预热：将所有 Product 写入 Redis。
     * 示例：POST /api/cache-demo/preload
     */
    @PostMapping("/preload")
    public Result<String> preload() {
        int count = cacheProblemDemoService.preload();
        return Result.success("预热完成，共 " + count + " 个商品");
    }

    /**
     * 查看 Redis 中 cache:product:* 的 key 状态（key 名、TTL、value 摘要）。
     * 示例：GET /api/cache-demo/stats
     */
    @GetMapping("/stats")
    public Result<List<Map<String, Object>>> stats() {
        return Result.success(cacheProblemDemoService.stats());
    }
}
```

---

## Task 8: 验证启动和接口

**Files:** 无修改

- [ ] **Step 1: 确认 Redis 在本地运行**

```bash
redis-cli ping
```

期望输出：`PONG`

- [ ] **Step 2: 编译项目确认无编译错误**

```bash
mvn compile
```

期望：`BUILD SUCCESS`

- [ ] **Step 3: 验证缓存穿透（Bad）**

启动应用后执行（id=999 在数据库中不存在）：

```bash
curl "http://localhost:8080/api/cache-demo/penetration/bad?id=999"
curl "http://localhost:8080/api/cache-demo/penetration/bad?id=999"
```

期望：两次调用控制台都打印 `Preparing: SELECT * FROM product WHERE id = ?`（每次都查 DB）。

- [ ] **Step 4: 验证缓存穿透（Good）**

```bash
curl "http://localhost:8080/api/cache-demo/penetration/good?id=999"
curl "http://localhost:8080/api/cache-demo/penetration/good?id=999"
```

期望：第一次打印 SQL，第二次不打印 SQL（命中空值缓存）。

- [ ] **Step 5: 验证逻辑过期击穿方案**

```bash
# 先预热
curl -X POST "http://localhost:8080/api/cache-demo/preload"
# 立即查询（未过期，正常返回）
curl "http://localhost:8080/api/cache-demo/breakdown/logical-expire?id=1"
# 等待 30 秒后再查（已过期），观察控制台打印"异步重建"日志，接口立即返回旧值
curl "http://localhost:8080/api/cache-demo/breakdown/logical-expire?id=1"
```

- [ ] **Step 6: 验证雪崩 Good 的随机 TTL**

```bash
# 分别写入几个 id 的缓存
curl "http://localhost:8080/api/cache-demo/avalanche/good?id=1"
curl "http://localhost:8080/api/cache-demo/avalanche/good?id=2"
curl "http://localhost:8080/api/cache-demo/avalanche/good?id=3"
# 查看 TTL 分布，应各不相同
curl "http://localhost:8080/api/cache-demo/stats"
```

期望：`/stats` 返回的各 key `ttl_seconds` 值在 30-40 范围内且各不同。
