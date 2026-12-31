# 券领取撤销（券作废）逻辑（V2）

> 整理范围：券作废（领取撤销）家族 4 个接口的完整逻辑。
> **V2 新版**：基于 `CardVoucherInfoV2` + 组织架构 NodeID，操作方由 mallID 改为 NodeID（按券上 `SendNodeID` 匹配）；`PutInCouponManage` 作废数量统计能力已移除。
> 源码入口：`OperatingV1Controller.cancelByBusinessID()` / `cancelByVCodes()` / `checkCancelByBusinessID()` / `checkCancelByBusinessIDs()`
> 最后更新：2026-07-22

---

## 1. 概述

| 接口 | 路径 | Service 方法 | 用途 |
|------|------|--------------|------|
| **CancelByBusinessID** | `POST /Coupon/Operating/v1/CancelByBusinessID` | `cancelByBusinessID(request)` | 按单个 BussinessID（三级渠道ID）作废该事务下全部券 |
| **CancelByVCodes** | `POST /Coupon/Operating/v1/Cancel/ByVCodes` | `cancelByVCodes(request)` | 按券码集合批量作废（含第三方码补全） |
| **CheckCancelByBusinessID** | `POST /Coupon/Operating/v1/CheckCancelByBusinessID` | `checkCancelByBusinessID(request)` | 单 BussinessID 作废前检查，**不改数据** |
| **CheckCancelByBusinessIDs** | `POST /Coupon/Operating/v1/CheckCancel/ByBusinessIDs` | `checkCancelByBusinessIDs(request)` | 多 BussinessID 作废前检查，**不改数据** |

「作废」= 把券使用状态置为 `GroupbuyCancel`（领取撤销）。4 接口共用同一套私有辅助方法：`cancelForeach` / `cancelSuccess` / `cancelByBusinessIDModelPackage`(两重载) / `checkCB` / `getListForCancel(CancelByVCodesParam)`。

### 1.1 V1 → V2 架构变化（4 接口通用）

| 维度 | V1（已废弃） | V2（当前） |
|------|-------------|-----------|
| 券明细 | `CardVoucherInfo`（含 MallID） | `CardVoucherInfoV2`（无 MallID，VCode 全局唯一） |
| 依赖仓储 | `CardVoucherInfoRepository` | `CardVoucherInfoV2Repository` |
| 操作方入参 | `MallID`（必填） | `NodeID`（必填），`MallID` `@Deprecated` 不再读取 |
| 券查询匹配 | `.eq("MallID", mallID)` | `.eq("SendNodeID", nodeID)`（按券上发放方节点匹配） |
| 作废置态 | `couponGetCancelUpdateState` | 同名 V2 方法（CAS：`UseState → GroupbuyCancel`） |
| 回滚 | `couponGetCancelRoolBack` | 同名 V2 方法 |
| 作废数量统计 | `putInCouponManageRepository.operatingCancelCount` | **移除**（V2 无 PutInCouponManage） |
| 回参 `PICMID` | 券上 `PutInCouponManageID` | **改填 `CardVoucherRuleID`（CVRID）**（V2 无 PutInCouponManageID） |
| 券生命周期操作方 | `MallID/OperatMallID/ShopID` | `OperateNodeType/OperateNodeID/OperateNodeName`（取自券 `SendNode*`） |
| 状态变更通知任务 | `saveCouponUseStateNotifyTask`（V1，写 MallID） | 同名 `saveCouponUseStateNotifyTask(list, changeType)`（V1 已删，方法名去 V2 后缀；NodeID 由 changeType 决定：作废/过期取券 SendNodeID，核销/撤销核销取 UseNodeID） |

---

## 2. 操作方 NodeID

| 入参字段 | 取值 | 空值处理 |
|---------|------|---------|
| `nodeID`（4 个 Param 各自的字段） | 直接读取，不再回退 MallID | 空/&lt;1 → 参数校验失败（`ParamError`） |

- 按 `nodeID` 匹配券上 `SendNodeID`（发放方节点）：只有该发放方节点发放的券才会被查出/作废（对齐 Freeze 语义）。
- 4 个 Param 的 `mallID` 仍保留（`@Deprecated`），本家族不再读取；调用方须直接传 `nodeID`。

---

## 3. 主流程

### 3.1 CancelByBusinessID / CancelByVCodes（真正作废）

1. **参数校验**：`nodeID >= 1`；BusinessID 非空 / VCodes 非空且无空串。
2. **查询券集合** `CardVoucherInfoV2Repository.getListForCancel(nodeID, uid, businessIDs, vCodes)`：
   - `.eq("SendNodeID", nodeID)` + `State != Deleted`；`uid > 0` 附加 `UserID` 过滤；`in BussinessID` 或 `in VCode`；`LIMIT 999`。
   - `cancelByVCodes` 走私有 `getListForCancel(CancelByVCodesParam)`：先按 VCode 查，缺的券码再去 `ThirdPartyVCode` 表反查真实券ID（`getByIDList` 补进），并把结果集券码还原为第三方原始码（去掉 9570X 前缀）。
   - 空 → `DataIsNull`。
3. **逐张作废** `cancelForeach(nodeID, isAllSuccess, ...)`：
   - `State=Deleted` → `HasExecpCoupon`（fail）。
   - `UseState in [Used, Donation]` → `NotCancelCoupon`（fail）。
   - `UseState=GroupbuyCancel`（已作废）→ `CancelCouponAgain`（视为成功，幂等）。
   - 否则 `couponGetCancelUpdateState(id, state)` CAS 置 `GroupbuyCancel`：成功入 successList + cviSuccessList；返回 null → `CouponCancelError`（fail）。
   - `isAllSuccess=true` 且已有失败 → 提前 break。
4. **AllSuccess 回滚**（仅 CancelByBusinessID，`cancelByVCodes` 恒传 `isAllSuccess=false`）：需全成功但有失败时，对 cviSuccessList 逐张 `couponGetCancelRoolBack(id, useState)`，返回 `Failure`。
5. **后续处理** `cancelSuccess(nodeID, ...)`：
   - 写 `CouponLifeCycle`：`ChangeType=ReturnCoupon`，`OperateNodeType/OperateNodeID/OperateNodeName` 取自券 `SendNode*`；不再写 MallID/OperatMallID；不再调 `operatingCancelCount`。
   - `saveCouponUseStateNotifyTask(cviSuccessList, ReturnCoupon)`：任务表 `NodeID` 在方法内按 `changeType` 判定，作废（ReturnCoupon）取券上 `SendNodeID`。
6. 返回 `success + fail` 结果集。

### 3.2 CheckCancelByBusinessID / CheckCancelByBusinessIDs（作废前检查）

1. 参数校验：`nodeID >= 1`；BussinessID(s) 非空。
2. `checkCB(nodeID, uid, businessIDs)`：`getListForCancel` 查券（空 → `DataIsNull`）。
3. 逐张判定（同 3.1 状态规则，但 `Used/Donation/GroupbuyCancel` 均判 `ParamError` 不可撤销），**不改数据**。
4. 返回 `success + fail`。

---

## 4. 回参 CancelByBusinessIDModel（4 接口共用）

| 字段 | 取值 | 废弃 |
|------|------|------|
| `nodeID` | 操作方节点ID（= 入参 nodeID） | |
| `mallID` | | ✅ 改用 nodeID |
| `bussinessID / cviid / cvrid / vCode / useState / code / codeMsg` | 撤销结果 | |
| `picmid` | **= `cardVoucherRuleID`（CVRID）** | 原为 PutInCouponManageID |

---

## 5. 关键返回码

| Code | 枚举 | 含义 |
|------|------|------|
| 1 | Success | 成功 / 可撤销 |
| 7 | ParamError | 参数错误 / 查无券 / 检查态不可撤销 |
| — | HasExecpCoupon | 券已删除 |
| — | NotCancelCoupon | 券处于 Used/Donation 不可撤销 |
| — | CancelCouponAgain | 券已作废（幂等，计成功） |
| — | CouponCancelError | 置态失败 |
| — | DataIsNull | 券数据不存在 |

---

## 6. 涉及源码

| 层 | 文件 |
|----|------|
| Controller | `mc-coupon-api-hostweb/.../controller/OperatingV1Controller.java`（cancelByBusinessID/cancelByVCodes/checkCancelByBusinessID/checkCancelByBusinessIDs） |
| Service | `mc-coupon-api-service/.../operating/OperatingCouponService.java`（上述 4 方法 + cancelForeach/cancelSuccess/cancelByBusinessIDModelPackage/checkCB/getListForCancel） |
| Repository | `mc-coupon-api-repository/.../record/CardVoucherInfoV2Repository.java`（getListForCancel/couponGetCancelUpdateState/couponGetCancelRoolBack/getByIDList） |
| Task | `mc-coupon-api-service/.../taskr/TaskService.java`（saveCouponUseStateNotifyTask(list, changeType)：NodeID 按 changeType 取 SendNodeID/UseNodeID，default 取 SendNodeID） |
| 入参 | `mc-coupon-api-contractmodel/.../operatingcoupon/param/{CancelByBusinessIDParam,CancelByVCodesParam,CheckCancelByBusinessIDParam,CheckCancelByBusinessIDsParam}.java`（nodeID，mallID 废弃） |
| 回参 | `.../operatingcoupon/model/CancelByBusinessIDModel.java`（nodeID，mallID 废弃） |
| 实体 | `mc-cardvoucher-entity/.../info/CardVoucherInfoV2.java`（SendNode*）、`.../info/CouponLifeCycle.java`（OperateNode*） |

---

## 7. 遗留风险与待办

- **调用方须改传 NodeID**：coupon-api 已移除 MallID 回退逻辑，调用方（MP、外部系统）仍传 mallID 不传 nodeID 时 `ParamError`；即使有值也须等于券上 `SendNodeID` 才能命中。
- **按 SendNodeID 匹配语义**：只处理"发放方节点 = 入参 NodeID"的券。跨节点作废（上级作废下级发放的券）需另行设计。
- **PutInCouponManage 移除**：作废领取数量统计（`operatingCancelCount`）在 V2 已去除；`picmid` 回参改用 CVRID 顶替。如需恢复须重设计。
- **通知任务 NodeID 语义**：`saveCouponUseStateNotifyTask(list, changeType)` 内部按变更类型解析 NodeID——作废（ReturnCoupon）/ 过期（Expire）取券 `SendNodeID`，核销（Use）/ 撤销核销（CancelVerification）取券 `UseNodeID`；`default` 兜底取 `SendNodeID`。cancelVerifi 与本家族共用同一方法。另一张过期推送任务表 `CouponExpiredNoticeTask`（`saveExpiredCouponTask`）的 NodeID 同样取券 `SendNodeID`，与状态变更通知表对过期券保持一致。
