# 乐观锁示例 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 新增基于 `version` 字段的乐观锁库存扣减示例，演示并发场景下"部分成功、部分因版本冲突失败"的核心机制。

**Architecture:** 新增 `product` 表（含 `version` 字段），通过 `UPDATE ... WHERE version = #{version}` 实现 CAS 更新；Service 层读取商品 → 校验库存 → 执行 CAS，affected rows == 0 直接抛异常，不做重试。测试用 50 线程并发扣初始库存 10 的商品，断言成功 10 次、无超卖。

**Tech Stack:** Spring Boot 3, MyBatis（注解 SQL），MySQL，JUnit 5，`@SpringBootTest`（真实数据库）

---

## 文件清单

| 操作 | 文件路径 |
|---|---|
| 修改 | `src/main/resources/sql/init.sql` |
| 新增 | `src/main/java/com/example/demo/entity/Product.java` |
| 新增 | `src/main/java/com/example/demo/mapper/ProductMapper.java` |
| 新增 | `src/main/java/com/example/demo/service/OptimisticLockService.java` |
| 新增 | `src/main/java/com/example/demo/service/impl/OptimisticLockServiceImpl.java` |
| 新增 | `src/main/java/com/example/demo/controller/OptimisticLockDemoController.java` |
| 新增 | `src/test/java/com/example/demo/service/OptimisticLockTest.java` |

---

## Task 1: 数据库建表

**Files:**
- Modify: `src/main/resources/sql/init.sql`

- [ ] **Step 1: 追加 product 表 DDL**

在 `init.sql` 末尾追加：

```sql
-- 乐观锁演示：商品表
CREATE TABLE IF NOT EXISTS product (
    id      BIGINT      NOT NULL AUTO_INCREMENT COMMENT '主键',
    name    VARCHAR(50) NOT NULL                COMMENT '商品名',
    stock   INT         NOT NULL DEFAULT 0      COMMENT '库存',
    version INT         NOT NULL DEFAULT 0      COMMENT '乐观锁版本号',
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='商品表（乐观锁演示）';
```

- [ ] **Step 2: 在数据库执行建表语句**

```bash
mysql -u root -p springboot_demo -e "
CREATE TABLE IF NOT EXISTS product (
    id      BIGINT      NOT NULL AUTO_INCREMENT,
    name    VARCHAR(50) NOT NULL,
    stock   INT         NOT NULL DEFAULT 0,
    version INT         NOT NULL DEFAULT 0,
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
"
```

预期：无报错，`SHOW TABLES` 中出现 `product`。

- [ ] **Step 3: 提交**

```bash
git add src/main/resources/sql/init.sql
git commit -m "feat: add product table for optimistic lock demo"
```

---

## Task 2: Product 实体 + Mapper

**Files:**
- Create: `src/main/java/com/example/demo/entity/Product.java`
- Create: `src/main/java/com/example/demo/mapper/ProductMapper.java`

- [ ] **Step 1: 创建 Product 实体**

```java
// src/main/java/com/example/demo/entity/Product.java
package com.example.demo.entity;

public class Product {
    private Long id;
    private String name;
    private Integer stock;
    private Integer version;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Integer getStock() { return stock; }
    public void setStock(Integer stock) { this.stock = stock; }
    public Integer getVersion() { return version; }
    public void setVersion(Integer version) { this.version = version; }
}
```

- [ ] **Step 2: 创建 ProductMapper**

```java
// src/main/java/com/example/demo/mapper/ProductMapper.java
package com.example.demo.mapper;

import com.example.demo.entity.Product;
import org.apache.ibatis.annotations.*;

import java.util.Optional;

@Mapper
public interface ProductMapper {

    @Select("SELECT * FROM product WHERE id = #{id}")
    Optional<Product> findById(Long id);

    // CAS 更新：version 匹配且库存 > 0 才更新，同时 version+1
    @Update("UPDATE product SET stock = stock - 1, version = version + 1 " +
            "WHERE id = #{id} AND version = #{version} AND stock > 0")
    int updateStockByVersion(@Param("id") Long id, @Param("version") Integer version);
}
```

- [ ] **Step 3: 编译验证**

```bash
mvn compile -q
```

预期：BUILD SUCCESS，无编译错误。

- [ ] **Step 4: 提交**

```bash
git add src/main/java/com/example/demo/entity/Product.java \
        src/main/java/com/example/demo/mapper/ProductMapper.java
git commit -m "feat: add Product entity and ProductMapper for optimistic lock"
```

---

## Task 3: OptimisticLockService 接口 + 实现

**Files:**
- Create: `src/main/java/com/example/demo/service/OptimisticLockService.java`
- Create: `src/main/java/com/example/demo/service/impl/OptimisticLockServiceImpl.java`

- [ ] **Step 1: 写失败测试（单元测试，mock Mapper）**

```java
// src/test/java/com/example/demo/service/OptimisticLockServiceTest.java
package com.example.demo.service;

import com.example.demo.entity.Product;
import com.example.demo.mapper.ProductMapper;
import com.example.demo.service.impl.OptimisticLockServiceImpl;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;

import java.util.Optional;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.Mockito.*;

@ExtendWith(MockitoExtension.class)
class OptimisticLockServiceTest {

    @Mock
    private ProductMapper productMapper;

    @InjectMocks
    private OptimisticLockServiceImpl optimisticLockService;

    @Test
    void deductStock_whenVersionMatches_succeeds() {
        Product p = new Product();
        p.setId(1L); p.setStock(5); p.setVersion(3);
        when(productMapper.findById(1L)).thenReturn(Optional.of(p));
        when(productMapper.updateStockByVersion(1L, 3)).thenReturn(1);

        assertDoesNotThrow(() -> optimisticLockService.deductStock(1L));
        verify(productMapper).updateStockByVersion(1L, 3);
    }

    @Test
    void deductStock_whenVersionMismatch_throwsException() {
        Product p = new Product();
        p.setId(1L); p.setStock(5); p.setVersion(3);
        when(productMapper.findById(1L)).thenReturn(Optional.of(p));
        when(productMapper.updateStockByVersion(1L, 3)).thenReturn(0); // 版本已变

        RuntimeException ex = assertThrows(RuntimeException.class,
                () -> optimisticLockService.deductStock(1L));
        assertTrue(ex.getMessage().contains("库存竞争失败"));
    }

    @Test
    void deductStock_whenStockIsZero_throwsException() {
        Product p = new Product();
        p.setId(1L); p.setStock(0); p.setVersion(3);
        when(productMapper.findById(1L)).thenReturn(Optional.of(p));

        RuntimeException ex = assertThrows(RuntimeException.class,
                () -> optimisticLockService.deductStock(1L));
        assertTrue(ex.getMessage().contains("库存不足"));
    }
}
```

- [ ] **Step 2: 运行测试，确认失败**

```bash
mvn test -Dtest=OptimisticLockServiceTest -q
```

预期：FAIL，错误信息类似 `OptimisticLockServiceImpl` 不存在。

- [ ] **Step 3: 创建 Service 接口**

```java
// src/main/java/com/example/demo/service/OptimisticLockService.java
package com.example.demo.service;

public interface OptimisticLockService {
    /**
     * 乐观锁扣库存。version 不匹配（被其他线程抢先修改）则抛异常，不重试。
     */
    void deductStock(Long productId);
}
```

- [ ] **Step 4: 创建 Service 实现**

```java
// src/main/java/com/example/demo/service/impl/OptimisticLockServiceImpl.java
package com.example.demo.service.impl;

import com.example.demo.entity.Product;
import com.example.demo.mapper.ProductMapper;
import com.example.demo.service.OptimisticLockService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

@Service
public class OptimisticLockServiceImpl implements OptimisticLockService {

    @Autowired
    private ProductMapper productMapper;

    @Override
    @Transactional
    public void deductStock(Long productId) {
        Product product = productMapper.findById(productId)
                .orElseThrow(() -> new RuntimeException("商品不存在: " + productId));

        if (product.getStock() <= 0) {
            throw new RuntimeException("库存不足");
        }

        int affected = productMapper.updateStockByVersion(productId, product.getVersion());
        if (affected == 0) {
            throw new RuntimeException("库存竞争失败，请重试");
        }
    }
}
```

- [ ] **Step 5: 运行测试，确认通过**

```bash
mvn test -Dtest=OptimisticLockServiceTest -q
```

预期：BUILD SUCCESS，3 个测试全部 PASS。

- [ ] **Step 6: 提交**

```bash
git add src/main/java/com/example/demo/service/OptimisticLockService.java \
        src/main/java/com/example/demo/service/impl/OptimisticLockServiceImpl.java \
        src/test/java/com/example/demo/service/OptimisticLockServiceTest.java
git commit -m "feat: add OptimisticLockService with version-based CAS stock deduction"
```

---

## Task 4: Controller

**Files:**
- Create: `src/main/java/com/example/demo/controller/OptimisticLockDemoController.java`

- [ ] **Step 1: 创建 Controller**

```java
// src/main/java/com/example/demo/controller/OptimisticLockDemoController.java
package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.service.OptimisticLockService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.Map;

@RestController
@RequestMapping("/api/optimistic-lock-demo")
public class OptimisticLockDemoController {

    @Autowired
    private OptimisticLockService optimisticLockService;

    /**
     * 乐观锁扣库存。version 冲突时返回 400。
     * POST /api/optimistic-lock-demo/deduct
     * Body: { "productId": "1" }
     */
    @PostMapping("/deduct")
    public Result<Void> deductStock(@RequestBody Map<String, String> body) {
        Long productId = Long.parseLong(body.get("productId"));
        optimisticLockService.deductStock(productId);
        return Result.success(null);
    }
}
```

- [ ] **Step 2: 编译验证**

```bash
mvn compile -q
```

预期：BUILD SUCCESS。

- [ ] **Step 3: 提交**

```bash
git add src/main/java/com/example/demo/controller/OptimisticLockDemoController.java
git commit -m "feat: add OptimisticLockDemoController"
```

---

## Task 5: 并发集成测试

**Files:**
- Create: `src/test/java/com/example/demo/service/OptimisticLockTest.java`

> 此测试需要真实数据库连接（`@SpringBootTest`），风格与 `PessimisticLockTest` 一致。

- [ ] **Step 1: 创建集成测试**

```java
// src/test/java/com/example/demo/service/OptimisticLockTest.java
package com.example.demo.service;

import org.junit.jupiter.api.AfterEach;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;

import javax.sql.DataSource;
import java.sql.*;
import java.util.concurrent.CountDownLatch;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.atomic.AtomicInteger;

import static org.junit.jupiter.api.Assertions.assertEquals;

@SpringBootTest
class OptimisticLockTest {

    @Autowired
    private OptimisticLockService optimisticLockService;

    @Autowired
    private DataSource dataSource;

    private static final long PRODUCT_ID = 999L;
    private static final int INITIAL_STOCK = 10;
    private static final int THREAD_COUNT = 50;

    @BeforeEach
    void setUp() throws Exception {
        try (Connection conn = dataSource.getConnection();
             Statement stmt = conn.createStatement()) {
            stmt.execute("DELETE FROM product WHERE id = " + PRODUCT_ID);
            stmt.execute("INSERT INTO product(id, name, stock, version) VALUES("
                    + PRODUCT_ID + ", 'TestItem', " + INITIAL_STOCK + ", 0)");
        }
    }

    @AfterEach
    void tearDown() throws Exception {
        try (Connection conn = dataSource.getConnection();
             Statement stmt = conn.createStatement()) {
            stmt.execute("DELETE FROM product WHERE id = " + PRODUCT_ID);
        }
    }

    /**
     * 50 个线程并发扣同一商品库存（初始 10）。
     * 乐观锁保证：成功 10 次，失败 40 次，最终库存 0，无超卖。
     */
    @Test
    void deductStock_concurrent_exactlyInitialStockSucceed() throws InterruptedException {
        ExecutorService executor = Executors.newFixedThreadPool(THREAD_COUNT);
        CountDownLatch startGate = new CountDownLatch(1);
        CountDownLatch doneLatch = new CountDownLatch(THREAD_COUNT);
        AtomicInteger successCount = new AtomicInteger(0);
        AtomicInteger failCount = new AtomicInteger(0);

        for (int i = 0; i < THREAD_COUNT; i++) {
            executor.submit(() -> {
                try {
                    startGate.await();
                    optimisticLockService.deductStock(PRODUCT_ID);
                    successCount.incrementAndGet();
                } catch (RuntimeException e) {
                    failCount.incrementAndGet();
                } catch (InterruptedException e) {
                    Thread.currentThread().interrupt();
                } finally {
                    doneLatch.countDown();
                }
            });
        }

        startGate.countDown();
        doneLatch.await(30, TimeUnit.SECONDS);
        executor.shutdown();

        assertEquals(INITIAL_STOCK, successCount.get(), "成功次数应等于初始库存");
        assertEquals(THREAD_COUNT - INITIAL_STOCK, failCount.get(), "失败次数应为总线程数减去初始库存");
        assertEquals(0, queryStock(), "最终库存应为 0，无超卖");
    }

    private int queryStock() throws Exception {
        try (Connection conn = dataSource.getConnection();
             PreparedStatement ps = conn.prepareStatement(
                     "SELECT stock FROM product WHERE id = ?")) {
            ps.setLong(1, PRODUCT_ID);
            try (ResultSet rs = ps.executeQuery()) {
                if (rs.next()) return rs.getInt("stock");
                throw new RuntimeException("商品不存在: " + PRODUCT_ID);
            }
        }
    }
}
```

- [ ] **Step 2: 运行集成测试**

```bash
mvn test -Dtest=OptimisticLockTest -q
```

预期：BUILD SUCCESS，1 个测试 PASS。若失败，检查数据库连接和 `product` 表是否存在。

- [ ] **Step 3: 运行全量测试，确认无回归**

```bash
mvn test -q
```

预期：BUILD SUCCESS，所有测试通过。

- [ ] **Step 4: 提交**

```bash
git add src/test/java/com/example/demo/service/OptimisticLockTest.java
git commit -m "test: add concurrent integration test for optimistic lock stock deduction"
```
