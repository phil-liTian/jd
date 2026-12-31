# 小票判重逻辑优化（纳入交易流水号）实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 小票判重时，有交易流水号则加入查询条件和 dataHash 计算，无流水号则保持原有逻辑不变。

**Architecture:** 改动集中在 Repository 层（扩展查询参数）和 Service 层（透传参数 + 条件拼接 + hash 生成），不涉及 DTO / Controller / pojo 变更。

**Tech Stack:** Java 8+、Spring Data MongoDB、Spring Util DigestUtils（MD5）

## Global Constraints

- 不修改 `SaveReceiptRequest`、`ConsumptionReceipt` pojo、Controller 层
- `null` 与空字符串均视为"未录入流水号"，走原有逻辑
- 互斥校验（`validateActivityMutualExclusion`）与判重校验（`validateReceiptDuplication`）须使用相同的查询范围
- dataHash 变更仅对新录入记录生效，历史记录不回溯

---

### Task 1：扩展 Repository 查询方法，支持可选流水号过滤

**Files:**
- Modify: `source/mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/repository/mongo/receipt/ConsumptionReceiptRepository.java:140-149`

**Interfaces:**
- Produces: `findAllReceiptsByBasicFields(Long mallID, LocalDateTime consumptionTime, BigDecimal consumptionAmount, Long consumptionStoreId, String transactionSerialNumber): List<ConsumptionReceipt>`

- [ ] **Step 1: 修改方法签名，新增 `transactionSerialNumber` 参数，并在非空时追加查询条件**

将第 140-149 行替换为：

```java
/**
 * 根据小票基本信息查询所有相关记录（用于一次性校验重复性）
 * 基于：消费时间+消费金额+店铺ID 查询所有相关小票；若流水号非空则同时匹配流水号
 */
public List<ConsumptionReceipt> findAllReceiptsByBasicFields(
        Long mallID, LocalDateTime consumptionTime,
        BigDecimal consumptionAmount, Long consumptionStoreId,
        String transactionSerialNumber) {
    Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
            .and("consumptionTime").is(consumptionTime)
            .and("consumptionAmount").is(consumptionAmount)
            .and("consumptionStoreId").is(consumptionStoreId);
    if (transactionSerialNumber != null && !transactionSerialNumber.isEmpty()) {
        criteria.and("transactionSerialNumber").is(transactionSerialNumber);
    }
    return query(criteria, true);
}
```

- [ ] **Step 2: 确认编译（此时 Service 层调用方签名不匹配，预期报错）**

```bash
cd /d/JavaCode/mc-custom/source
mvn compile -pl mc-custom-mpcore -am -DskipTests -q 2>&1 | tail -20
```

预期：编译失败，错误信息包含 `findAllReceiptsByBasicFields` 参数不匹配——这是正常的，Task 2 修复。

---

### Task 2：Service 层透传流水号 + 修复编译错误

**Files:**
- Modify: `source/mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/service/custom/ReceiptService.java`
  - `validateReceiptDuplication()` 第 581-586 行
  - `validateActivityMutualExclusion()` 第 647-652 行
  - `generateDataHash()` 第 1292-1296 行

**Interfaces:**
- Consumes: `findAllReceiptsByBasicFields(mallID, time, amount, storeId, transactionSerialNumber)` — Task 1 产出

- [ ] **Step 1: 修改 `validateReceiptDuplication()` — 透传流水号**

将第 581-586 行替换为：

```java
List<ConsumptionReceipt> existingReceipts = consumptionReceiptRepository.findAllReceiptsByBasicFields(
    request.getMallID(),
    request.getConsumptionTime(),
    request.getConsumptionAmount(),
    request.getConsumptionStoreId(),
    request.getTransactionSerialNumber()
);
```

- [ ] **Step 2: 修改 `validateActivityMutualExclusion()` — 透传流水号**

将第 647-652 行替换为：

```java
List<ConsumptionReceipt> existingReceipts = consumptionReceiptRepository.findAllReceiptsByBasicFields(
    request.getMallID(),
    request.getConsumptionTime(),
    request.getConsumptionAmount(),
    request.getConsumptionStoreId(),
    request.getTransactionSerialNumber()
);
```

- [ ] **Step 3: 修改 `generateDataHash()` — 有流水号时纳入 hash 计算**

将第 1288-1296 行替换为：

```java
/**
 * 生成消费小票的数据哈希值
 * 有流水号：消费时间+消费金额+消费店铺ID+活动ID+交易流水号
 * 无流水号：消费时间+消费金额+消费店铺ID+活动ID（原逻辑不变）
 */
private String generateDataHash(ConsumptionReceipt receipt) {
    String hashString = receipt.getConsumptionTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"))
            + receipt.getConsumptionAmount().toString()
            + receipt.getConsumptionStoreId().toString()
            + receipt.getReceiptActivityId().toString();
    if (receipt.getTransactionSerialNumber() != null && !receipt.getTransactionSerialNumber().isEmpty()) {
        hashString += receipt.getTransactionSerialNumber();
    }
    return DigestUtils.md5DigestAsHex(hashString.getBytes());
}
```

- [ ] **Step 4: 确认编译通过**

```bash
cd /d/JavaCode/mc-custom/source
mvn compile -pl mc-custom-mpcore -am -DskipTests -q 2>&1 | tail -20
```

预期：`BUILD SUCCESS`，无编译错误。

- [ ] **Step 5: 提交**

```bash
cd /d/JavaCode/mc-custom
git add source/mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/repository/mongo/receipt/ConsumptionReceiptRepository.java
git add source/mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/service/custom/ReceiptService.java
git commit -m "feat(ifs-receipt): 小票判重及dataHash纳入交易流水号

有流水号时：判重查询和dataHash计算均加入transactionSerialNumber
无流水号时：保持原有逻辑不变"
```

---

## 验收检查

改动完成后，通过以下场景手动验证：

| 场景 | 操作 | 预期 |
|------|------|------|
| 有流水号 - 重复录入 | 录入流水号相同的两张小票（时间/金额/店铺一致） | 第二次报"保存失败！该小票已参与过该小票活动" |
| 有流水号 - 不同流水号 | 相同时间/金额/店铺但流水号不同的两张小票 | 两张均允许录入，无报错 |
| 无流水号 - 重复录入 | 不填流水号，录入时间/金额/店铺完全相同的小票 | 第二次报重复错误（与原逻辑一致） |
| dataHash 区分 | 录入有流水号的小票，查看 MongoDB `dataHash` 字段 | hash 值与同参数无流水号时不同 |
