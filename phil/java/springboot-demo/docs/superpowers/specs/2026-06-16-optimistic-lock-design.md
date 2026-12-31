# 乐观锁示例设计文档

## 背景

项目已有悲观锁（`FOR UPDATE`）和死锁演示。本模块新增乐观锁示例，场景为多线程并发扣库存（秒杀），通过 `version` 字段实现 CAS 更新，与悲观锁形成对比。

## 数据库层

新增 `product` 表，追加到 `src/main/resources/sql/init.sql`：

```sql
CREATE TABLE IF NOT EXISTS product (
    id      BIGINT      NOT NULL AUTO_INCREMENT COMMENT '主键',
    name    VARCHAR(50) NOT NULL                COMMENT '商品名',
    stock   INT         NOT NULL DEFAULT 0      COMMENT '库存',
    version INT         NOT NULL DEFAULT 0      COMMENT '乐观锁版本号',
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='商品表（乐观锁演示）';
```

核心 SQL（扣库存）：

```sql
UPDATE product
SET stock = stock - 1, version = version + 1
WHERE id = #{id} AND version = #{version} AND stock > 0
```

affected rows == 0 表示 version 已被其他事务修改（或库存已为 0），本次操作失败。

## 代码层

遵循项目现有三层架构，新增以下文件：

| 层 | 文件 | 职责 |
|---|---|---|
| entity | `Product.java` | id, name, stock, version 字段及 getter/setter |
| mapper | `ProductMapper.java` | `findById`、`updateStockByVersion` |
| service | `OptimisticLockService.java` | 接口定义 `deductStock(Long id)` |
| service/impl | `OptimisticLockServiceImpl.java` | 实现：读 → 校验 → CAS 更新 → 失败抛异常 |
| controller | `OptimisticLockDemoController.java` | REST 端点，与其他 Demo 保持一致 |

`deductStock` 核心流程：

1. `SELECT` 读商品（含 version）
2. 校验 stock > 0，不足则抛"库存不足"
3. `UPDATE ... WHERE version = #{version}` 执行 CAS
4. affected rows == 0 → 抛 `RuntimeException("库存竞争失败，请重试")`

**注意**：本示例不做重试，失败直接抛异常，目的是清晰展示乐观锁竞争失败的核心机制。

## 测试层

`OptimisticLockTest.java`（`@SpringBootTest`，真实数据库，风格与 `PessimisticLockTest` 一致）：

### 测试用例

**`deductStock_concurrent_someSucceedSomeFail`**

- 初始化：插入一个商品，stock = 10
- 并发：50 个线程同时调用 `deductStock`
- 断言：
  - 成功次数 == 10
  - 失败次数 == 40
  - 最终库存 == 0（无超卖）
- 清理：`@AfterEach` 删除测试数据

## 不在范围内

- 重试逻辑（属于扩展，本示例不实现）
- 分布式乐观锁（Redis CAS 等）
- Controller 层的集成测试（`@WebMvcTest`）
