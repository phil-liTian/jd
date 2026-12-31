# 券撤销核销 & 撤销核销前检查逻辑（V2）

> 整理范围：`POST /Coupon/Operating/v1/CancelVerifi`（券撤销核销）与 `POST /Coupon/Operating/v1/CancelVerifiCheck`（撤销核销前检查）两个接口的完整逻辑。
> **V2 新版**：基于 `CardVoucherInfoV2` + 组织架构 NodeID，撤销方由 mallID/shopID 改为 NodeID；商场配置校验与撤销核销统计已去除。
> 源码入口：`OperatingV1Controller.cancelVerifi()` / `OperatingV1Controller.cancelVerifiCheck()`
> 最后更新：2026-07-21

---

## 1. 概述

| 接口 | 用途 |
|------|------|
| **CancelVerifiCheck（撤销核销前检查）** | 逐张校验券是否可撤销核销并回带券信息，**不改数据** |
| **CancelVerifi（撤销核销）** | 真正把已核销的券状态回退（Normal/Expire），写券生命周期、推送过期/状态变更通知任务 |

两接口共享同一套撤销方权限模型：**入参 NodeID 必须等于券上 `UseNodeID`（当初实际核销的节点）**，否则该券返回 `UseShopError(641)`。

> **无用户券**：两接口只按 VCode 查券、按 `nodeID == UseNodeId` 印证撤销方，`userID` 仅被复制进出参/`CouponLifeCycle`（值 0 无害），不参与任何校验或查询。因此免 UserID 渠道发出的无用户券（`UserID=0`）天然可撤销核销，无需改动。

### 1.1 V1 → V2 架构变化（两接口通用）

| 维度 | V1（已废弃） | V2（当前） |
|------|-------------|-----------|
| 券明细 | `CardVoucherInfo`（含 MallID/JoinMallIDList） | `CardVoucherInfoV2`（无 MallID，VCode 全局唯一） |
| 券查询 | `getMallAnVCodeList`（VCode + MallID/JoinMallIDList） | `getListForCancelVerifi(vCodes)`（仅 VCode） |
| 撤销方入参 | `MallID` / `ShopID` | `NodeID`（必传，不再回退 ShopID/MallID） |
| 撤销方印证 | `operatorMallID/operatorShopID` 需等于券上核销方 | `nodeID` 需等于券上 `UseNodeID` |
| 商场配置校验 | `getCouponConfig` + `couponConfigCheck`（撤销时限/次数） | **整体注释移除** |
| 撤销核销统计 | `statisticsService.verifyStatisticsCancelCount` | **移除** |
| 撤销次数累加 | `updateCancelCount`（商场配置分支） | **不再调用**（方法保留） |
| 券生命周期操作方 | `OperationType/OperatMallID/OperatMallName/ShopID` | `OperateNodeType/OperateNodeID/OperateNodeName`（取自券 UseNode*） |
| 通知任务表 MallID | `CouponExpiredNoticeTask.MallID` / `CouponUseStateNotifyTask.MallID` | 新增 `NodeID` 列，值 = 券上 `UseNodeID`；MallID `@Deprecated` |

---

## 2. 撤销方 NodeID

| 入参字段 | 取值 | 空值处理 |
|---------|-----------|---------|
| `CouponInfo_CancelVerifiParam.nodeID`（单值/每张券各带） | 仅取 `nodeID`，不再回退 ShopID/MallID | 空/≤0 → 0（后续 `nodeID != UseNodeID` 判定失败） |

- 逐张券直接读 `item.getNodeID()`（每张券在 `couponInfoList` 里各带自己的 NodeID）。
- 入参 `mallID/shopID` 字段仍保留（`@Deprecated`），但本接口不再读取做回退；调用方须直接传 `nodeID`。

---

## 3. 券撤销核销 CancelVerifi

### 3.1 接口信息

| 项 | 值 |
|----|----|
| 路径 | `POST /Coupon/Operating/v1/CancelVerifi` |
| Service | `OperatingCouponService.cancelVerifi(request, batchAPIMaxCount)` |
| 入参 | `CancelVerifiParam`（含 `List<CouponInfo_CancelVerifiParam>`） |
| 返回 | `APIResponse<CancelVerifiModel>` |

### 3.2 入参 CouponInfo_CancelVerifiParam

| 字段 | 说明 | 废弃 |
|------|------|------|
| `vCode` | 券码 | |
| `nodeID` | 核销方节点ID | |
| `mallID` / `shopID` | 保留（本接口不再读取做回退） | ✅ 改用 NodeID |
| `cancelTypeList` / `cancelDesc` | 撤销原因（可选） | |

### 3.3 出参 CouponInfoCancelVerifi

| 字段 | 说明 | 废弃 |
|------|------|------|
| `nodeID` | 核销方节点ID | |
| `mallID` | | ✅ 改用 nodeID |
| `vCode/cviiD/cvrid/userID/cancelCount/useState/code/msg/isSuccess` | 撤销结果 | |

### 3.4 主流程

1. 参数校验（couponInfoList/changeChannel/changePeopleID/changePeople/changePlatform + batch 上限）。
2. `getListForCancelVerifi(vCodes)` 按 VCode 集合查券（V2 无 MallID）；空 → `ParamError`。
3. `thirdCodeConduct(couponList, request)`：本平台查不到的第三方码 VCode → `ThirdPartyVCode` 表反查真实券ID → `getByIDList` 补进 couponList。
4. 逐张券：
   - `nodeID = item.getNodeID()`；`model.setNodeID(nodeID)`。
   - `useStateCheck`：State=Normal、UseState=Used、**`nodeID == cvi.getUseNodeId()`**，否则 641。
   - `useState` 由 `overdueTime` 判定（Normal/Expire）。
   - `updateUseStateAPI(id, useState)` 原子回退（`UseState=Used & State=Normal`），**同时回滚核销时 `use()` 写入的字段**：`OperatorID/OperatorName/OperatorTime/VerificationSource/UseNodeType/UseNodeID/UseNodeName/UseChannelID1~4` 全部清空（OperatorTime 复位为 `0001-01-01`）。
5. 撤销成功券写 `CouponLifeCycle`：`OperateNodeType/OperateNodeID/OperateNodeName` 取自券 `useNode*`（读内存中撤销前的 `entity`，不受 `updateUseStateAPI` 回滚影响），`ChangeType=CancelVerification`。
6. 通知任务：`saveExpiredCouponTask(cviOKExpireList)`、`saveCouponUseStateNotifyTask(cviOKExpireList, Expire)`、`saveCouponUseStateNotifyTask(cviListSuccess, CancelVerification)`（方法名已去 V2 后缀）。任务表 `NodeID` 按变更类型区分：过期两条（含过期推送任务表）取券 `SendNodeID`，撤销核销取券 `UseNodeID`。

---

## 4. 撤销核销前检查 CancelVerifiCheck

### 4.1 接口信息

| 项 | 值 |
|----|----|
| 路径 | `POST /Coupon/Operating/v1/CancelVerifiCheck` |
| Service | `OperatingCouponService.cancelVerifiCheck(request, batchAPIMaxCount)` |
| 返回 | `APIResponse<CancelVerifiCheckModel>`（`List<CouponInfoCancelVerifiCheck>`） |

- `CouponInfoCancelVerifiCheck extends CouponInfoCancelVerifi`，故 `nodeID`/`mallID` 字段复用父类，`CancelVerifiCheckModel`/`CancelVerifiModel` 无需改动。

### 4.2 主流程

1. 参数校验同 CancelVerifi。
2. `getListForCancelVerifi(vCodes)` 查券（无 UserID）；空 → `DataIsNull`。
3. `thirdCodeConduct` V2 版共用。
4. 逐张券：`nodeID = item.getNodeID()`；`checkItem.setNodeID(nodeID)`；`useStateCheck`（同 641 印证）。
5. 通过后拼结果集（V2 字段）：`type/name/userID/mobile/cviiD/cvrid(=cardVoucherRuleID)/operatorTime/cancelCount/useState`。**不改数据。**

---

## 5. 关键返回码

| Code | 枚举 | 含义 |
|------|------|------|
| 1 | Success | 成功 |
| 7 | ParamError | 参数错误 / 查无券 |
| 641 | **UseShopError** | **入参 NodeID 非该券核销方（≠ UseNodeID）** |
| StateException / StateNotUseException / DataIsNull | | 券状态异常 / 未核销 / 数据不存在 |

---

## 6. 涉及源码

| 层 | 文件 |
|----|------|
| Controller | `mc-coupon-api-hostweb/.../controller/OperatingV1Controller.java`（cancelVerifi/cancelVerifiCheck） |
| Service | `mc-coupon-api-service/.../operating/OperatingCouponService.java`（cancelVerifi/cancelVerifiCheck/useStateCheck/thirdCodeConduct，商场配置块整体注释） |
| Repository | `mc-coupon-api-repository/.../record/CardVoucherInfoV2Repository.java`（getListForCancelVerifi/getByIDList/updateUseStateAPI） |
| Task | `mc-coupon-api-service/.../taskr/TaskService.java`（saveExpiredCouponTask/saveCouponUseStateNotifyTask，写 NodeID：过期取 SendNodeID，撤销核销取 UseNodeID） |
| 入参/出参 | `mc-coupon-api-contractmodel/.../operatingcoupon/param/{CouponInfo_CancelVerifiParam}.java`、`.../entity/{CouponInfoCancelVerifi,CouponInfoCancelVerifiCheck}.java` |
| 实体 | `mc-cardvoucher-entity/.../info/CardVoucherInfoV2.java`、`.../info/CouponLifeCycle.java`、`.../task/{CouponExpiredNoticeTask,CouponUseStateNotifyTask}.java` |

---

## 7. 遗留风险与待办

- **任务表 NodeID 列**：`CouponExpiredNoticeTask` / `CouponUseStateNotifyTask`（含 `CouponExpiredNoticeTask_Keep`）已在 `docs/ddl/coupon_ext.sql` 加 `NodeID` 列，MallID 标注废弃；线上表需据此变更。
- **MP 调用链未传 NodeID**：`mc-cardvoucher-mp-website/.../CancellationController` 走 client 仍传 mallID/shopID 不传 NodeID。coupon-api 已移除回退逻辑，此时 `nodeID` 为 0 → 与券上 `UseNodeID` 不一致必然返回 641（不再回退成商户/商场ID），需调用方改造为直接传 `NodeID`。
- **商场配置能力移除**：撤销时限（AllowRevokeHours）、撤销次数上限（AllowRevokeCount）、撤销次数累加（updateCancelCount）在 V2 已去除；如需恢复须重新设计。
- **撤销核销统计移除**：`verifyStatisticsCancelCount` 不再调用。
