# SendCoupon 重新引入 PutInCouponManage 投放表 — 设计文档

> 范围：`POST /Coupon/Operating/v1/Send` 发券接口重新引入投放表（PutInCouponManage）与领取数量限制。
> 入口：`OperatingV1Controller.sendCoupon()` → `SendCouponService.sendCoupon()`
> 日期：2026-08-12
> 背景：V2 曾移除 PutInCouponManage 与 3 张领取统计表；本次按业务需要把「投放」概念加回来。**PICMID 语义改回投放ID**（`PutInCouponManage.id`），不再是券模板ID。

---

## 1. 需求要点

1. 入参 `userList` 元素的 `ThirdPartyID/ThirdPartyName/ThirdPartyItemID`：
   - 传 **PICMID（投放ID）** 时不用传（从投放表取）。
   - 传 **RuleNo（券模板编号）** 时必传（从入参取）。
2. `PICMID` 语义改回**投放ID（PutInCouponManage 表 ID）**，不再表示券模板ID；入参、回参的 `PICMID` 都去掉废弃标记。
3. 投放接口加回；发券支持传 PICMID 或 RuleNo：
   - **库存仍从 `CardVoucherRuleV2` 扣减**（不走投放表库存）。
   - **用户领取数量限制在 `PutInCouponManage`**（EP/ED/EPED），仅 PICMID 场景生效。

---

## 2. 已确认决策

| # | 决策 |
|---|------|
| D1 | `PutInCouponManage` = MySQL 表（`coupon` 库，`PutInCouponManageRepository extends CardVoucherBaseRepository`，已存在）。库存字段 `StoreCount/StoreOverGount/CancelCount` 全部废弃，库存仍在 `CardVoucherRuleV2` 扣减。 |
| D2 | 传 PICMID：查投放表得 CVRID → 查模板；`NodeID/PICID/ThirdPartyID/ThirdPartyName/TPIID` 从投放表取（覆盖入参）。传 RuleNo：直接查模板，三方渠道 ID 从 `userList` 取（必传），PICID 按 `changeChannel` 换 `PutInChannel`。 |
| D3 | 领取数量限制（EP/ED/EPED）**仅 PICMID 场景生效**；RuleNo 不做限制。 |
| D4 | 3 张统计表（EDGetCouponRecord/UserGetCouponRecord/UserEDGetCouponRecord）**不加 NodeID**；`MallID` 列保留并废弃；统计维度仅按 **PICMID**（PICMID 全局唯一），唯一索引改为 `(PICMID,GetTimeCount)`/`(PICMID,UID)`/`(PICMID,UID,GetTimeCount)`。 |
| D5 | 领取数量增减**原子**：上限条件入 `UPDATE ... WHERE Count < maxGet`（无限领取去掉该条件），靠 `affectedRows` 判成败，消除 read-then-check 竞态。 |
| D6 | 统计 +1 后若后续步骤失败必须回滚（-1）；**仅 PICMID 回滚，RuleNo 不涉及**。 |
| D7 | 回参 `SendCouponModel.picmid`：走 PICMID 填投放ID；走 RuleNo 填 0。 |
| D8 | 入参/回参 PICMID 去 `@Deprecated`，语义注释改回「投放ID（PutInCouponManage 表 ID）」。 |

---

## 3. 当前代码状态（重要）

`SendCouponService` 目前处于**半回退、不可编译**状态，本次需完整重建：
- `maxGetInfiniteCheck(param.getMallID(), picm, ...)`：`picm` 为未定义变量。
- `restoreGetCount(param.getMallID(), item.getUserID(), item.getPicmid(), ...)`：语义已错（picmid 现为投放ID，但当作模板ID/统计key混用）。
- `failBack` 调用 `cviSuccess.getPutInCouponManageID()`：`CardVoucherInfoV2` 无该字段。
- `matchCVR` / `getCVRListBySend` 仍把 `picmid` 当 CVRID 用。

`CardVoucherInfoV2` 有 `putInChannelID`（`@TableField("PICID")`），**无** PICMID 列。

---

## 4. 实体 / DDL 改动

### 4.1 PutInCouponManage.java（`mc-cardvoucher-entity/.../entity/rule/`）
按新结构调整：
- `id` 改 `Long`，`@TableId(type = IdType.AUTO)`。
- 常量 `PICMID="PICMID"`、`TPIID="TPIID"`。
- `CVRID`→`cardVoucherRuleID`、`CouponCenterRuleID`、`Type`、新增 `NodeID`（`@TableField("NodeID") private long nodeID;`）、`PICID`(`putInChannelID`)、`PutInChannelNo`、`PutInChannelName`、`ThirdPartyID`、`ThirdPartyName`、`TPIID`(`thirdPartyItemID`)、`EPMaxGet`、`IsEPMaxGetInfinite`、`EDMaxGet`、`IsEDMaxGetInfinite`、`EPEDMaxGet`、`IsEPEDMaxGetInfinite`(Boolean)、`PlatformType`、创建/修改信息、`State`。
- 废弃列（保留字段+`@Deprecated`）：`StoreCount`、`StoreOverGount`、`CancelCount`、`MallID`、`MallName`、`GroupID`、`GroupRuleID`、`LevelType`、`CreateLevelType`、`PutInLevelType`、`ShopID`、`ShopRuleID`。

> 注：现有 `PutInCouponManageRepository`（coupon-api）中操作废弃列的方法（库存/撤销/MallID 查询）保留但发券链路不再调用；如编译受影响再局部处理。

### 4.2 coupon.sql
新增 `PutInCouponManage` 建表 DDL（`coupon` 库）。含正式列 + 废弃列（兼容存量）。

### 4.3 3 张统计表实体（`mc-cardvoucher-entity/.../entity/info/`）
- **不加 NodeID**。
- `MallID` 加 `@Deprecated` 注释标注废弃（字段保留）。

### 4.4 coupon_ext.sql
- 3 张表 `MallID` 列注释改为「已废弃」（列保留）。
- 唯一索引重建：
  - `EDGetCouponRecord`: `uk_picmid_gettimecount (PICMID, GetTimeCount)`
  - `UserGetCouponRecord`: `uk_picmid_uid (PICMID, UID)`
  - `UserEDGetCouponRecord`: `uk_picmid_uid_gettimecount (PICMID, UID, GetTimeCount)`

### 4.5 契约模型
- `SendCoupon_UserInfo.picmid`：去 `@Deprecated`，注释「投放ID（PutInCouponManage 表 ID）【与 RuleNo 二选一】」。
- `SendCoupon_UserInfo.thirdPartyID/thirdPartyName/thirdPartyItemID`：注释改「传 PICMID 时不用传，传 RuleNo 时必传」，去掉 `requiredMode=REQUIRED`。
- `SendCouponModel.picmid`：去 `@Deprecated`，注释「投放ID」。

---

## 5. 统计仓储原子化（coupon-api 3 个 Repository）

`EDGetCouponRecordRepository.updateGetCount` / `UserGetCouponRecordRepository.updateUserGetCount` / `UserEDGetCouponRecordRepository.addGetCount`：

- **去 mallID 参数**，查询键仅 PICMID（+UID/+GetTimeCount）。
- 保证行存在：`INSERT IGNORE`（或 upsert，起始 Count=0/1 视实现）。
- 原子 +1：
  - 有限领取：`UPDATE ... SET Count=Count+1 WHERE PICMID=? [AND UID=?][AND GetTimeCount=?] AND Count < maxGet`
  - 无限领取：去掉 `AND Count < maxGet`。
  - `affectedRows==1` → 成功；`==0` → 超限失败，返回 null。
- 回滚 `restoreCount`/`reduceGetCount`：去 mallID，仅按 PICMID `-1`。

> 消除现有 `get()` 后再 `findOneAndUpdate()` 的 read-then-check 竞态。

---

## 6. SendCouponService 流程重建

### 6.1 getCVRListBySend
- RuleNo 列表 → `getListByRuleNoList` 查模板。
- PICMID 列表 → `putInCouponManageRepository.getListForSend(picmidList)`（State=Normal）→ 收集 CVRID → `getListForSend(cvridList)` 查模板。
- PICMID 查不到投放 / 投放状态异常 → `DataError`。
- 产出：模板列表（去重）、`Map<Long picmid, PutInCouponManage>`。

### 6.2 matchCVR
- RuleNo 优先匹模板；否则 PICMID → 投放记录 → CVRID → 模板。

### 6.3 循环发券（每个 item）
1. **渠道/节点解析**：
   - 走 PICMID：`ThirdPartyID/Name/TPIID`、`PICID`、`NodeID` 从投放记录取（覆盖入参）。
   - 走 RuleNo：从 `userList` 取三方渠道；`PICID` = `putInChannelRepository.getByChannelEnumValue(changeChannel)`。
2. **领取限制**（仅 PICMID）：`maxGetInfiniteCheck` 按投放记录 EP/ED/EPED 原子 +1；任一层失败 → 回滚已加层（仅 PICMID）→ 记 failure、continue。
3. 第三方券码（模板 isThirdVCode）。
4. **库存扣减**：`cardVoucherRuleV2Repository.operatingStoreCount(cvrId,-1)`。
5. 失败还原顺序（单券）：库存 +1 → 第三方券码还原 → 统计回滚（仅 PICMID）。
6. `getCouponEntity`：`putInChannelID` 写 PICID。
7. **PICMID 关联**：service 内维护 `Map<CardVoucherInfoV2, Long picmid>`（IdentityHashMap，不落库），供失败/退券回滚统计用；RuleNo 券不入 map。

### 6.4 failBack（allSuccess 退券）
- 库存按 CVRID 分组还原 + 第三方券码还原 + **统计按 PICMID 回滚**（遍历 map，RuleNo 券跳过）。

### 6.5 回参
- 成功/领取/失败 model 的 `picmid`：走 PICMID 填投放ID；走 RuleNo 填 0。

---

## 7. 文档更新

- `docs/demand/SEND_COUPON_LOGIC.md`：PICMID 语义改回投放ID、投放表回归、领取限制机制（仅 PICMID）、统计原子化与 PICMID 回滚、库存仍在 CardVoucherRuleV2。
- 根 `AGENTS.md` 该条导航描述同步。

---

## 8. 影响面 / 风险

- `SendCouponService` 无覆盖测试；改动大，需自测发券主流程（PICMID 路径、RuleNo 路径、allSuccess 退券、领取超限）。
- 统计表唯一索引变更需 DDL 迁移（存量数据若含重复 (PICMID,...) 组合需先清理）。
- `PutInCouponManage` 库存列废弃但 coupon-api 现有 Repository 仍有库存操作方法——发券链路不调用即可，其它调用方（若有）另议。
