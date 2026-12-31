# Redisson 分布式锁 & 看门狗 实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 通过库存扣减场景对比演示"无锁超卖 → JVM 锁 → Redisson 分布式锁 + 看门狗"，直观展示分布式锁的必要性和看门狗自动续期行为。

**Architecture:** 新增独立的 Service/Controller/Test 三层，复用现有 `Product` 实体和 `ProductMapper`。依赖从 `spring-boot-starter-data-redis` 替换为 `redisson-spring-boot-starter`，Redisson 自动读取 `application.yml` 中的 Redis 配置。

**Tech Stack:** Spring Boot 3.2, Redisson 3.x (redisson-spring-boot-starter), MyBatis, MySQL, JUnit 5 + @SpringBootTest

---

## 文件结构

| 动作 | 文件路径 |
|---|---|
| Modify | `pom.xml` — 替换 Redis 依赖为 Redisson starter |
| Create | `src/main/java/com/example/demo/service/RedissonLockDemoService.java` |
| Create | `src/main/java/com/example/demo/service/impl/RedissonLockDemoServiceImpl.java` |
| Create | `src/main/java/com/example/demo/controller/RedissonLockDemoController.java` |
| Create | `src/test/java/com/example/demo/service/RedissonLockDemoServiceTest.java` |

---

## Task 1: 替换 pom.xml Redis 依赖

**Files:**
- Modify: `pom.xml`

- [ ] **Step 1: 替换依赖**

将 `pom.xml` 中以下两个依赖：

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

替换为：

```xml
<dependency>
    <groupId>org.redisson</groupId>
    <artifactId>redisson-spring-boot-starter</artifactId>
    <version>3.27.2</version>
</dependency>
```

> `redisson-spring-boot-starter` 已内置连接池，不再需要 `commons-pool2`。它同时提供 `RedissonClient` 和兼容原有 `StringRedisTemplate`（通过内置的 `spring-data-redis` 桥接）。

- [ ] **Step 2: 验证编译通过**

```bash
mvn compile -q
```

预期：`BUILD SUCCESS`，无编译错误。

- [ ] **Step 3: Commit**

```bash
git add pom.xml
git commit -m "chore: replace spring-data-redis with redisson-spring-boot-starter"
```

---

## Task 2: 定义 Service 接口

**Files:**
- Create: `src/main/java/com/example/demo/service/RedissonLockDemoService.java`

- [ ] **Step 1: 创建接口文件**

```java
package com.example.demo.service;

public interface RedissonLockDemoService {
    int deductNoLock(Long id, int qty);
    int deductJvmLock(Long id, int qty);
    int deductRedissonLock(Long id, int qty);
}
```

- [ ] **Step 2: 编译验证**

```bash
mvn compile -q
```

预期：`BUILD SUCCESS`

- [ ] **Step 3: Commit**

```bash
git add src/main/java/com/example/demo/service/RedissonLockDemoService.java
git commit -m "feat: add RedissonLockDemoService interface"
```

---

## Task 3: 实现 Service

**Files:**
- Create: `src/main/java/com/example/demo/service/impl/RedissonLockDemoServiceImpl.java`

- [ ] **Step 1: 创建实现类**

```java
package com.example.demo.service.impl;

import com.example.demo.entity.Product;
import com.example.demo.mapper.ProductMapper;
import com.example.demo.service.RedissonLockDemoService;
import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.concurrent.locks.ReentrantLock;

@Service
public class RedissonLockDemoServiceImpl implements RedissonLockDemoService {

    @Autowired
    private ProductMapper productMapper;

    @Autowired
    private RedissonClient redissonClient;

    private final ReentrantLock jvmLock = new ReentrantLock();

    @Override
    public int deductNoLock(Long id, int qty) {
        Product p = productMapper.findById(id)
                .orElseThrow(() -> new RuntimeException("商品不存在: " + id));
        System.out.printf("[NoLock][%s] 扣减前 stock=%d%n",
                Thread.currentThread().getName(), p.getStock());
        if (p.getStock() < qty) {
            throw new RuntimeException("库存不足");
        }
        int newStock = p.getStock() - qty;
        productMapper.updateStock(id, newStock);
        System.out.printf("[NoLock][%s] 扣减后 stock=%d%n",
                Thread.currentThread().getName(), newStock);
        return newStock;
    }

    @Override
    public int deductJvmLock(Long id, int qty) {
        jvmLock.lock();
        try {
            Product p = productMapper.findById(id)
                    .orElseThrow(() -> new RuntimeException("商品不存在: " + id));
            System.out.printf("[JvmLock][%s] 扣减前 stock=%d%n",
                    Thread.currentThread().getName(), p.getStock());
            if (p.getStock() < qty) {
                throw new RuntimeException("库存不足");
            }
            int newStock = p.getStock() - qty;
            productMapper.updateStock(id, newStock);
            System.out.printf("[JvmLock][%s] 扣减后 stock=%d%n",
                    Thread.currentThread().getName(), newStock);
            return newStock;
        } finally {
            jvmLock.unlock();
        }
    }

    @Override
    public int deductRedissonLock(Long id, int qty) {
        RLock lock = redissonClient.getLock("redisson_stock_lock:" + id);
        lock.lock();
        try {
            Product p = productMapper.findById(id)
                    .orElseThrow(() -> new RuntimeException("商品不存在: " + id));
            System.out.printf("[RedissonLock][%s] 扣减前 stock=%d, lockTtl=%dms%n",
                    Thread.currentThread().getName(), p.getStock(),
                    lock.remainTimeToLive());
            if (p.getStock() < qty) {
                throw new RuntimeException("库存不足");
            }
            // 模拟耗时业务，看门狗在后台自动续期 TTL
            try { Thread.sleep(2000); } catch (InterruptedException e) { Thread.currentThread().interrupt(); }
            int newStock = p.getStock() - qty;
            productMapper.updateStock(id, newStock);
            System.out.printf("[RedissonLock][%s] 扣减后 stock=%d, lockTtl=%dms%n",
                    Thread.currentThread().getName(), newStock,
                    lock.remainTimeToLive());
            return newStock;
        } finally {
            lock.unlock();
        }
    }
}
```

- [ ] **Step 2: 编译验证**

```bash
mvn compile -q
```

预期：`BUILD SUCCESS`

- [ ] **Step 3: Commit**

```bash
git add src/main/java/com/example/demo/service/impl/RedissonLockDemoServiceImpl.java
git commit -m "feat: implement RedissonLockDemoService with no-lock/jvm-lock/redisson-lock"
```

---

## Task 4: 实现 Controller

**Files:**
- Create: `src/main/java/com/example/demo/controller/RedissonLockDemoController.java`

- [ ] **Step 1: 创建 Controller**

```java
package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.service.RedissonLockDemoService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

@RestController
@RequestMapping("/redisson")
public class RedissonLockDemoController {

    @Autowired
    private RedissonLockDemoService redissonLockDemoService;

    @PostMapping("/deduct-no-lock")
    public Result<Integer> deductNoLock(@RequestParam Long id, @RequestParam int qty) {
        return Result.success(redissonLockDemoService.deductNoLock(id, qty));
    }

    @PostMapping("/deduct-jvm-lock")
    public Result<Integer> deductJvmLock(@RequestParam Long id, @RequestParam int qty) {
        return Result.success(redissonLockDemoService.deductJvmLock(id, qty));
    }

    @PostMapping("/deduct-redisson-lock")
    public Result<Integer> deductRedissonLock(@RequestParam Long id, @RequestParam int qty) {
        return Result.success(redissonLockDemoService.deductRedissonLock(id, qty));
    }
}
```

- [ ] **Step 2: 编译验证**

```bash
mvn compile -q
```

预期：`BUILD SUCCESS`

- [ ] **Step 3: 手动冒烟测试**

先重置 stock（在 MySQL 执行）：
```sql
UPDATE product SET stock = 10 WHERE id = 1;
```

启动应用后分别调用：
```bash
curl -X POST "http://localhost:8080/redisson/deduct-no-lock?id=1&qty=1"
# 预期: {"code":200,"message":"success","data":9}

curl -X POST "http://localhost:8080/redisson/deduct-jvm-lock?id=1&qty=1"
# 预期: {"code":200,"message":"success","data":8}

curl -X POST "http://localhost:8080/redisson/deduct-redisson-lock?id=1&qty=1"
# 预期: {"code":200,"message":"success","data":7}
# 观察日志中 lockTtl 在 sleep(2000) 前后均在 20000~30000ms 之间（看门狗续期中）
```

- [ ] **Step 4: Commit**

```bash
git add src/main/java/com/example/demo/controller/RedissonLockDemoController.java
git commit -m "feat: add RedissonLockDemoController with three deduct endpoints"
```

---

## Task 5: 编写集成测试

**Files:**
- Create: `src/test/java/com/example/demo/service/RedissonLockDemoServiceTest.java`

> **前提**：测试需要真实运行的 MySQL 和 Redis（localhost:3306 / localhost:6379），与现有集成测试要求一致。

- [ ] **Step 1: 创建测试类**

```java
package com.example.demo.service;

import com.example.demo.mapper.ProductMapper;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;

import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.*;

import static org.junit.jupiter.api.Assertions.*;

@SpringBootTest
class RedissonLockDemoServiceTest {

    @Autowired
    private RedissonLockDemoService redissonLockDemoService;

    @Autowired
    private ProductMapper productMapper;

    private static final Long PRODUCT_ID = 1L;
    private static final int INITIAL_STOCK = 100;
    private static final int THREAD_COUNT = 10;

    @BeforeEach
    void resetStock() {
        productMapper.updateStock(PRODUCT_ID, INITIAL_STOCK);
    }

    @Test
    void testNoLockOversell() throws InterruptedException {
        ExecutorService executor = Executors.newFixedThreadPool(THREAD_COUNT);
        CountDownLatch startGate = new CountDownLatch(1);
        CountDownLatch doneLatch = new CountDownLatch(THREAD_COUNT);
        List<Exception> errors = new CopyOnWriteArrayList<>();

        for (int i = 0; i < THREAD_COUNT; i++) {
            executor.submit(() -> {
                try {
                    startGate.await();
                    redissonLockDemoService.deductNoLock(PRODUCT_ID, 1);
                } catch (Exception e) {
                    errors.add(e);
                } finally {
                    doneLatch.countDown();
                }
            });
        }

        startGate.countDown();
        assertTrue(doneLatch.await(10, TimeUnit.SECONDS));
        executor.shutdown();

        int finalStock = productMapper.findById(PRODUCT_ID).get().getStock();
        // 无锁下并发扣减，最终 stock 不等于 INITIAL_STOCK - THREAD_COUNT（超卖或丢失更新）
        // 注：极小概率下恰好正确，但通常不等于 90
        System.out.println("[NoLock] 最终 stock=" + finalStock + "（预期超卖，即不为90）");
        // 不做 assertTrue 断言超卖（因概率问题），只记录观察结果
    }

    @Test
    void testJvmLockCorrect() throws InterruptedException {
        ExecutorService executor = Executors.newFixedThreadPool(THREAD_COUNT);
        CountDownLatch startGate = new CountDownLatch(1);
        CountDownLatch doneLatch = new CountDownLatch(THREAD_COUNT);

        for (int i = 0; i < THREAD_COUNT; i++) {
            executor.submit(() -> {
                try {
                    startGate.await();
                    redissonLockDemoService.deductJvmLock(PRODUCT_ID, 1);
                } catch (Exception e) {
                    // 忽略异常（库存不足时）
                } finally {
                    doneLatch.countDown();
                }
            });
        }

        startGate.countDown();
        assertTrue(doneLatch.await(10, TimeUnit.SECONDS));
        executor.shutdown();

        int finalStock = productMapper.findById(PRODUCT_ID).get().getStock();
        assertEquals(INITIAL_STOCK - THREAD_COUNT, finalStock,
                "JVM 锁单机并发：最终 stock 应精确等于 " + (INITIAL_STOCK - THREAD_COUNT));
    }

    @Test
    void testRedissonLockCorrect() throws InterruptedException {
        ExecutorService executor = Executors.newFixedThreadPool(THREAD_COUNT);
        CountDownLatch startGate = new CountDownLatch(1);
        CountDownLatch doneLatch = new CountDownLatch(THREAD_COUNT);

        for (int i = 0; i < THREAD_COUNT; i++) {
            executor.submit(() -> {
                try {
                    startGate.await();
                    redissonLockDemoService.deductRedissonLock(PRODUCT_ID, 1);
                } catch (Exception e) {
                    // 忽略异常（库存不足时）
                } finally {
                    doneLatch.countDown();
                }
            });
        }

        startGate.countDown();
        // deductRedissonLock 每次 sleep 2s，10 个线程串行约需 20s
        assertTrue(doneLatch.await(60, TimeUnit.SECONDS));
        executor.shutdown();

        int finalStock = productMapper.findById(PRODUCT_ID).get().getStock();
        assertEquals(INITIAL_STOCK - THREAD_COUNT, finalStock,
                "Redisson 分布式锁：最终 stock 应精确等于 " + (INITIAL_STOCK - THREAD_COUNT));
    }
}
```

- [ ] **Step 2: 运行测试（需 MySQL + Redis 在线）**

```bash
mvn test -Dtest=RedissonLockDemoServiceTest -q
```

预期：
- `testNoLockOversell`：PASS（只打印日志，不做严格断言）
- `testJvmLockCorrect`：PASS，finalStock = 90
- `testRedissonLockCorrect`：PASS，finalStock = 90

> `testRedissonLockCorrect` 因每次 sleep 2s 串行执行，总耗时约 20s，属正常现象。

- [ ] **Step 3: Commit**

```bash
git add src/test/java/com/example/demo/service/RedissonLockDemoServiceTest.java
git commit -m "test: add RedissonLockDemoServiceTest with concurrent deduct integration tests"
```
