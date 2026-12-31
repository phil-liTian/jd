# 小票判重逻辑优化设计文档

**日期：** 2026-06-18  
**项目：** 长沙IFS — 消费满额赠送储值卡活动  
**模块：** mc-custom-mpcore / ConsumptionReceipt

---

## 背景

长沙IFS前期定制的消费满额赠送储值卡活动中，客服人员在后台（MP端）手动录入消费小票。原判重逻辑基于 `时间 + 金额 + 消费店铺` 三个字段组合识别同一张小票，存在以下问题：

- 同一消费时间、金额、店铺可能有不同的真实交易（如同一顾客在同一店铺同一时刻的多次POS刷卡），导致误判重复。
- 录入交易流水号后，可以精确区分不同交易，降低误判率。

## 需求变更

**变更前：** 判重逻辑固定为 `时间 + 金额 + 消费店铺`

**变更后：**

| 场景 | 判重条件 |
|------|----------|
| 录入了交易流水号 | `时间 + 金额 + 消费店铺 + 交易流水号` |
| 未录入交易流水号 | `时间 + 金额 + 消费店铺`（保持现状） |

## 影响范围

### dataHash 同步变更

`dataHash` 字段由消费时间+消费金额+消费店铺ID+活动ID 进行 MD5 生成，作为 `TradeSerialNo` 传给上游积分系统防重。

**变更后的 dataHash 计算规则：**

| 场景 | dataHash 计算原料 |
|------|-----------------|
| 有流水号 | `时间 + 金额 + 店铺ID + 活动ID + 交易流水号` |
| 无流水号 | `时间 + 金额 + 店铺ID + 活动ID`（不变） |

> 注意：历史已存储的 dataHash 不会回溯更新，此变更仅对新录入的小票生效。

## 改动文件

### 1. `ConsumptionReceiptRepository.java`

**方法：** `findAllReceiptsByBasicFields`

新增 `transactionSerialNumber` 参数：
- 非空时：查询条件增加 `transactionSerialNumber` 精确匹配
- 为空时：查询条件不变（仅 时间+金额+店铺）

```
findAllReceiptsByBasicFields(mallID, consumptionTime, consumptionAmount, consumptionStoreId, transactionSerialNumber)
```

### 2. `ReceiptService.java`

**改动点 1：** `validateReceiptDuplication()` — 调用 `findAllReceiptsByBasicFields` 时透传 `request.getTransactionSerialNumber()`

**改动点 2：** `validateActivityMutualExclusion()` — 同上，保持互斥校验与判重校验使用一致的查询范围

**改动点 3：** `generateDataHash()` — 有流水号时，在拼接字符串末尾追加 `transactionSerialNumber`

## 不涉及改动的内容

- `SaveReceiptRequest` — `transactionSerialNumber` 字段已存在，无需修改
- `ConsumptionReceipt` (pojo) — `transactionSerialNumber` 字段已存在，无需修改
- Controller 层 — 无需修改
- 其他 Repository 方法 — `findBonusReceiptByBasicFields` 用于积分查询，不涉及判重，不修改

## 边界说明

- 交易流水号以 `null` 或空字符串均视为"未录入"，走原有逻辑
- 互斥活动校验（`validateActivityMutualExclusion`）与判重校验使用同一查询方法，需同步传入流水号，保证语义一致
