# Cache-Aside 双写一致性演示 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 演示 Cache-Aside 模式下写操作顺序对一致性的影响：先写缓存再写 DB（Bad）vs 先写 DB 再删缓存（Good）。

**Architecture:** 新建独立的 `CacheConsistencyDemo` 三件套（Controller/Service/Impl），复用 `Product` 实体和 `ProductMapper`；向 `ProductMapper` 添加 `updateStock` 方法；Redis Key 前缀 `demo:cs:`。

**Tech Stack:** Spring Boot 3, MyBatis（注解 SQL），Redis（StringRedisTemplate），JUnit 5 + Mockito

---

## 文件清单

| 操作 | 文件 |
|------|------|
| 修改 | `src/main/java/com/example/demo/mapper/ProductMapper.java` |
| 新建 | `src/main/java/com/example/demo/service/CacheConsistencyDemoService.java` |
| 新建 | `src/main/java/com/example/demo/service/impl/CacheConsistencyDemoServiceImpl.java` |
| 新建 | `src/main/java/com/example/demo/controller/CacheConsistencyDemoController.java` |
| 新建 | `src/test/java/com/example/demo/service/CacheConsistencyDemoServiceTest.java` |

---

### Task 1: 向 ProductMapper 添加 updateStock 方法

**Files:**
- Modify: `src/main/java/com/example/demo/mapper/ProductMapper.java`

- [ ] **Step 1: 在 ProductMapper 中添加 updateStock 方法**

在文件末尾（`}` 前）追加：

```java
@Update("UPDATE product SET stock = #{stock} WHERE id = #{id}")
int updateStock(@Param("id") Long id, @Param("stock") Integer stock);
```

完整文件最终内容：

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

    @Update("UPDATE product SET stock = #{stock} WHERE id = #{id}")
    int updateStock(@Param("id") Long id, @Param("stock") Integer stock);
}
```

- [ ] **Step 2: 编译确认无报错**

```bash
mvn compile -q
```

预期：无输出（编译成功）。

- [ ] **Step 3: 提交**

```bash
git add src/main/java/com/example/demo/mapper/ProductMapper.java
git commit -m "feat: add updateStock method to ProductMapper"
```

---

### Task 2: 创建 CacheConsistencyDemoService 接口

**Files:**
- Create: `src/main/java/com/example/demo/service/CacheConsistencyDemoService.java`

- [ ] **Step 1: 创建接口文件**

```java
package com.example.demo.service;

import com.example.demo.entity.Product;

public interface CacheConsistencyDemoService {

    Product getProduct(Long id);

    Product updateBad(Long id, Integer stock, boolean failDb);

    Product updateGood(Long id, Integer stock, boolean failDb);

    void evict(Long id);
}
```

- [ ] **Step 2: 编译确认无报错**

```bash
mvn compile -q
```

预期：无输出。

- [ ] **Step 3: 提交**

```bash
git add src/main/java/com/example/demo/service/CacheConsistencyDemoService.java
git commit -m "feat: add CacheConsistencyDemoService interface"
```

---

### Task 3: 实现 CacheConsistencyDemoServiceImpl（TDD）

**Files:**
- Create: `src/test/java/com/example/demo/service/CacheConsistencyDemoServiceTest.java`
- Create: `src/main/java/com/example/demo/service/impl/CacheConsistencyDemoServiceImpl.java`

- [ ] **Step 1: 创建测试文件（先写测试）**

```java
package com.example.demo.service;

import com.example.demo.entity.Product;
import com.example.demo.mapper.ProductMapper;
import com.example.demo.service.impl.CacheConsistencyDemoServiceImpl;
import com.fasterxml.jackson.databind.ObjectMapper;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;
import org.springframework.data.redis.core.StringRedisTemplate;
import org.springframework.data.redis.core.ValueOperations;

import java.util.Optional;
import java.util.concurrent.TimeUnit;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.ArgumentMatchers.*;
import static org.mockito.Mockito.*;

@ExtendWith(MockitoExtension.class)
class CacheConsistencyDemoServiceTest {

    @Mock
    private StringRedisTemplate redis;

    @Mock
    private ValueOperations<String, String> valueOps;

    @Mock
    private ProductMapper productMapper;

    @InjectMocks
    private CacheConsistencyDemoServiceImpl service;

    private final ObjectMapper objectMapper = new ObjectMapper();

    @BeforeEach
    void setUp() {
        when(redis.opsForValue()).thenReturn(valueOps);
        // 将真实 ObjectMapper 注入 service（绕过 @InjectMocks 不注入非 @Mock 对象的限制）
        service.objectMapper = objectMapper;
    }

    // ===== getProduct =====

    @Test
    void getProduct_cacheHit_returnsFromRedis() throws Exception {
        Product p = product(1L, "商品A", 10);
        when(valueOps.get("demo:cs:1")).thenReturn(objectMapper.writeValueAsString(p));

        Product result = service.getProduct(1L);

        assertEquals(10, result.getStock());
        verify(productMapper, never()).findById(anyLong());
    }

    @Test
    void getProduct_cacheMiss_queriesDbAndStoresCache() throws Exception {
        Product p = product(1L, "商品A", 10);
        when(valueOps.get("demo:cs:1")).thenReturn(null);
        when(productMapper.findById(1L)).thenReturn(Optional.of(p));

        Product result = service.getProduct(1L);

        assertEquals(10, result.getStock());
        verify(valueOps).set(eq("demo:cs:1"), anyString(), eq(60L), eq(TimeUnit.SECONDS));
    }

    // ===== updateBad =====

    @Test
    void updateBad_failDb_true_cacheIsPolluted() throws Exception {
        Product p = product(1L, "商品A", 10);
        when(productMapper.findById(1L)).thenReturn(Optional.of(p));

        assertThrows(RuntimeException.class, () -> service.updateBad(1L, 999, true));

        // 缓存已被写入（脏数据）
        verify(valueOps).set(eq("demo:cs:1"), anyString(), eq(60L), eq(TimeUnit.SECONDS));
        // DB 未被更新
        verify(productMapper, never()).updateStock(anyLong(), anyInt());
    }

    @Test
    void updateBad_failDb_false_cacheAndDbBothUpdated() throws Exception {
        Product p = product(1L, "商品A", 10);
        when(productMapper.findById(1L)).thenReturn(Optional.of(p));
        when(productMapper.updateStock(1L, 999)).thenReturn(1);

        Product result = service.updateBad(1L, 999, false);

        assertEquals(999, result.getStock());
        verify(valueOps).set(eq("demo:cs:1"), anyString(), eq(60L), eq(TimeUnit.SECONDS));
        verify(productMapper).updateStock(1L, 999);
    }

    // ===== updateGood =====

    @Test
    void updateGood_failDb_true_cacheUntouched() {
        assertThrows(RuntimeException.class, () -> service.updateGood(1L, 999, true));

        // 缓存未被修改（也未被删除）
        verify(valueOps, never()).set(anyString(), anyString(), anyLong(), any());
        verify(redis, never()).delete(anyString());
        verify(productMapper, never()).updateStock(anyLong(), anyInt());
    }

    @Test
    void updateGood_failDb_false_dbWrittenAndCacheEvicted() throws Exception {
        Product p = product(1L, "商品A", 999);
        when(productMapper.updateStock(1L, 999)).thenReturn(1);
        when(productMapper.findById(1L)).thenReturn(Optional.of(p));

        Product result = service.updateGood(1L, 999, false);

        assertEquals(999, result.getStock());
        verify(productMapper).updateStock(1L, 999);
        verify(redis).delete("demo:cs:1");
    }

    // ===== evict =====

    @Test
    void evict_deletesRedisKey() {
        service.evict(1L);
        verify(redis).delete("demo:cs:1");
    }

    // ===== 工具方法 =====

    private Product product(Long id, String name, int stock) {
        Product p = new Product();
        p.setId(id);
        p.setName(name);
        p.setStock(stock);
        p.setVersion(1);
        return p;
    }
}
```

- [ ] **Step 2: 运行测试，确认编译失败（Impl 未创建）**

```bash
mvn test -Dtest=CacheConsistencyDemoServiceTest -q 2>&1 | tail -5
```

预期：编译错误，`CacheConsistencyDemoServiceImpl` 不存在。

- [ ] **Step 3: 创建 CacheConsistencyDemoServiceImpl**

```java
package com.example.demo.service.impl;

import com.example.demo.entity.Product;
import com.example.demo.mapper.ProductMapper;
import com.example.demo.service.CacheConsistencyDemoService;
import com.fasterxml.jackson.databind.ObjectMapper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.redis.core.StringRedisTemplate;
import org.springframework.stereotype.Service;

import java.util.concurrent.TimeUnit;

@Service
public class CacheConsistencyDemoServiceImpl implements CacheConsistencyDemoService {

    @Autowired
    private StringRedisTemplate redis;

    @Autowired
    private ProductMapper productMapper;

    @Autowired
    public ObjectMapper objectMapper;

    private static final String KEY_PREFIX = "demo:cs:";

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

    /**
     * Cache-Aside 读操作：先查缓存，miss 则查 DB 并回填缓存。
     */
    @Override
    public Product getProduct(Long id) {
        String key = KEY_PREFIX + id;
        String json = redis.opsForValue().get(key);
        if (json != null) {
            return parseProduct(json);
        }
        Product product = productMapper.findById(id).orElse(null);
        if (product != null) {
            redis.opsForValue().set(key, toJson(product), 60, TimeUnit.SECONDS);
        }
        return product;
    }

    /**
     * 【Bad】先更新缓存，再写 DB。
     * failDb=true 时 DB 写入失败，但缓存已被污染（脏数据）。
     */
    @Override
    public Product updateBad(Long id, Integer stock, boolean failDb) {
        Product product = productMapper.findById(id)
                .orElseThrow(() -> new RuntimeException("商品不存在: " + id));
        product.setStock(stock);
        // 先写缓存（错误做法）
        redis.opsForValue().set(KEY_PREFIX + id, toJson(product), 60, TimeUnit.SECONDS);
        // 模拟 DB 失败
        if (failDb) {
            throw new RuntimeException("模拟 DB 写入失败");
        }
        productMapper.updateStock(id, stock);
        return product;
    }

    /**
     * 【Good】先写 DB，成功后再删缓存。
     * failDb=true 时 DB 写入失败，缓存未被触碰，读取仍返回真实值。
     */
    @Override
    public Product updateGood(Long id, Integer stock, boolean failDb) {
        // 模拟 DB 失败（缓存未动）
        if (failDb) {
            throw new RuntimeException("模拟 DB 写入失败");
        }
        productMapper.updateStock(id, stock);
        redis.delete(KEY_PREFIX + id);
        return productMapper.findById(id).orElse(null);
    }

    /**
     * 手动清除缓存，用于重置演示状态。
     */
    @Override
    public void evict(Long id) {
        redis.delete(KEY_PREFIX + id);
    }
}
```

- [ ] **Step 4: 运行测试，确认全部通过**

```bash
mvn test -Dtest=CacheConsistencyDemoServiceTest
```

预期：`Tests run: 7, Failures: 0, Errors: 0, Skipped: 0`

- [ ] **Step 5: 提交**

```bash
git add src/test/java/com/example/demo/service/CacheConsistencyDemoServiceTest.java \
        src/main/java/com/example/demo/service/impl/CacheConsistencyDemoServiceImpl.java
git commit -m "feat: implement CacheConsistencyDemoService with TDD"
```

---

### Task 4: 创建 CacheConsistencyDemoController

**Files:**
- Create: `src/main/java/com/example/demo/controller/CacheConsistencyDemoController.java`

- [ ] **Step 1: 创建 Controller 文件**

```java
package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.entity.Product;
import com.example.demo.service.CacheConsistencyDemoService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

@RestController
@RequestMapping("/api/cache-consistency")
public class CacheConsistencyDemoController {

    @Autowired
    private CacheConsistencyDemoService cacheConsistencyDemoService;

    /**
     * Cache-Aside 读取（两个写版本共用）。
     * 示例：GET /api/cache-consistency/product?id=1
     */
    @GetMapping("/product")
    public Result<Product> getProduct(@RequestParam Long id) {
        return Result.success(cacheConsistencyDemoService.getProduct(id));
    }

    /**
     * 【Bad】先写缓存，再写 DB。failDb=true 时 DB 失败但缓存已污染。
     * 示例：PUT /api/cache-consistency/bad?id=1&stock=999&failDb=true
     */
    @PutMapping("/bad")
    public Result<Product> updateBad(
            @RequestParam Long id,
            @RequestParam Integer stock,
            @RequestParam(defaultValue = "false") boolean failDb) {
        return Result.success(cacheConsistencyDemoService.updateBad(id, stock, failDb));
    }

    /**
     * 【Good】先写 DB，再删缓存。failDb=true 时 DB 失败，缓存不受影响。
     * 示例：PUT /api/cache-consistency/good?id=1&stock=999&failDb=true
     */
    @PutMapping("/good")
    public Result<Product> updateGood(
            @RequestParam Long id,
            @RequestParam Integer stock,
            @RequestParam(defaultValue = "false") boolean failDb) {
        return Result.success(cacheConsistencyDemoService.updateGood(id, stock, failDb));
    }

    /**
     * 手动清除缓存，重置演示状态。
     * 示例：DELETE /api/cache-consistency/cache?id=1
     */
    @DeleteMapping("/cache")
    public Result<String> evict(@RequestParam Long id) {
        cacheConsistencyDemoService.evict(id);
        return Result.success("缓存已清除: demo:cs:" + id);
    }
}
```

- [ ] **Step 2: 编译并运行全部测试**

```bash
mvn test
```

预期：所有测试通过，无编译报错。

- [ ] **Step 3: 提交**

```bash
git add src/main/java/com/example/demo/controller/CacheConsistencyDemoController.java
git commit -m "feat: add CacheConsistencyDemoController"
```

---

### Task 5: 手动验证演示流程

- [ ] **Step 1: 确认 MySQL 和 Redis 已启动，然后启动应用**

```bash
mvn spring-boot:run
```

确认日志中出现 `Started DemoApplication`。

- [ ] **Step 2: 演示 Bad 场景（先写缓存 → DB 失败 → 脏数据）**

```bash
# 预热缓存（id=1 的商品必须存在）
curl -s "http://localhost:8080/api/cache-consistency/product?id=1" | python3 -m json.tool

# 触发 Bad 写入（DB 失败，但缓存已更新为 stock=999）
curl -s -X PUT "http://localhost:8080/api/cache-consistency/bad?id=1&stock=999&failDb=true"

# 再次读取 → 预期 stock=999（脏缓存，DB 实际未变）
curl -s "http://localhost:8080/api/cache-consistency/product?id=1" | python3 -m json.tool
```

预期第三个命令返回 `"stock": 999`（脏数据）。

- [ ] **Step 3: 清除缓存，演示 Good 场景**

```bash
# 清除缓存，恢复干净状态
curl -s -X DELETE "http://localhost:8080/api/cache-consistency/cache?id=1"

# 触发 Good 写入（DB 失败，缓存未动）
curl -s -X PUT "http://localhost:8080/api/cache-consistency/good?id=1&stock=999&failDb=true"

# 再次读取 → 预期返回 DB 真实值（stock 未变）
curl -s "http://localhost:8080/api/cache-consistency/product?id=1" | python3 -m json.tool
```

预期第三个命令返回原始 stock 值（DB 真实值，未被污染）。
