# 券冻结与解冻逻辑（V2）

> 整理范围：`POST /Coupon/Operating/v1/FreezeAndThaw`（券冻结/解冻，AllSuccess 模式）与 `POST /Coupon/Operating/v2/FreezeAndThaw`（支持部分成功/全部成功）两个接口的完整逻辑。
> **V2 新版**：基于 `CardVoucherInfoV2` + 组织架构 NodeID，操作方由 mallID 改为 NodeID（按券上 `SendNodeID` 匹配）。
> 源码入口：`OperatingV1Controller.freezeAndThaw()` / `OperatingV2Controller.freezeAndThaw()`
> 最后更新：2026-07-22

---

## 1. 概述

| 接口 | 路径 | Service 方法 | isAllSuccess |
|------|------|--------------|--------------|
| **V1 FreezeAndThaw** | `POST /Coupon/Operating/v1/FreezeAndThaw` | `FreezeAndThawService.freezeAndThawAllSuccess(param)` | 恒为 `true`（要么全成功要么全失败） |
| **V2 FreezeAndThaw** | `POST /Coupon/Operating/v2/FreezeAndThaw` | `FreezeAndThawService.freezeAndThaw(param)` | 取入参 `isAllSuccess`（支持部分成功） |

两入口共用私有方法 `freezeAndThawConduct(...)`，仅 `isAllSuccess` 与入参类型不同。

- 入参 `FreezeAndThawV2Param extends FreezeAndThawParam`，故 `nodeID` 等字段复用父类；V2 仅多一个 `isAllSuccess`。
- 冻结：`State Normal → Freezed`；解冻：`State Freezed → Normal`。只处理 `UseState in [Normal, Expire]` 的券。

### 1.1 V1 → V2 架构变化

| 维度 | V1（已废弃） | V2（当前） |
|------|-------------|-----------|
| 券明细 | `CardVoucherInfo`（含 MallID） | `CardVoucherInfoV2`（无 MallID，VCode 全局唯一） |
| 依赖仓储 | `coupon.api...record.CardVoucherInfoRepository` | `coupon.api...record.CardVoucherInfoV2Repository` |
| 操作方入参 | `MallID`（必填） | `NodeID`（必填），`MallID` `@Deprecated` 不再读取 |
| 券查询匹配 | `.eq("MallID", mallID)` | `.eq("SendNodeID", nodeID)`（按券上发放方节点匹配） |
| 单张状态变更 | `CardVoucherInfoRepository.singleFreezeAndThaw(mallID,...)` | `CardVoucherInfoV2Repository.singleFreezeAndThaw(nodeID,...)`（`.eq("SendNodeID", nodeID)`） |
| 券生命周期操作方 | `MallID/OperatMallID` | `OperateNodeType/OperateNodeID/OperateNodeName`（取自券 `SendNode*`） |

---

## 2. 操作方 NodeID

| 入参字段 | 取值 | 空值处理 |
|---------|------|---------|
| `FreezeAndThawParam.nodeID` | 直接读取，不再回退 MallID | 空/&lt;1 → 参数校验失败（`ParamError`） |

- 按 `nodeID` 匹配券上 `SendNodeID`（发放方节点），只有该发放方节点下的券才会被冻结/解冻。
- 入参 `mallID` 仍保留（`@Deprecated`），本接口不再读取；调用方须直接传 `nodeID`。

---

## 3. 主流程（freezeAndThawConduct）

1. **参数校验**：`changeChannel > 0`、`nodeID >= 1`、`changePlatform > 0`、`changePeopleID >= 1`，且 `businessID` 与 `couponID` 至少有一个有值；否则 `ParamError`。
2. **查询券集合**（`CardVoucherInfoV2Repository.getListForFreezeAndThaw(nodeID, userID, businessID, couponID)`，查询条件封装在仓储层）：
   - `.eq("SendNodeID", nodeID)` + `State notIn [Deleted, None]`。
   - `userID > 0` 时附加 `UserID` 过滤。
   - `couponID > 0` 按 `_id` 查（优先级最高）；否则按 `BussinessID`（三级渠道ID，命中则该事务下的券全部处理）。
   - 空 → `DataIsNull`（"券数据不存在"）。
3. **逐张判定**：
   - `UseState` 不在 `[Normal, Expire]` → `HasExecpCoupon`（进 failList）。
   - 已是目标态（冻结时已 Freezed / 解冻时已 Normal）→ `CouponIsFreezeAndThaw`（进 limboList，视为幂等提示，不算失败）。
   - 否则调 `singleFreezeAndThaw(nodeID, couponID, freeze)` 原子变更：命中 `SendNodeID=nodeID & UseState in [Normal,Expire] & State=源态` 才更新为目标态。成功进 successList，失败 `Failure` 进 failList。
4. **AllSuccess 回滚**：`isAllSuccess && failList 非空` 时，把已成功的券逐张反向 `singleFreezeAndThaw(nodeID, id, !freeze)` 回滚，返回 `PartOfTheSuccessOfTheFailure`。
5. **写券生命周期**：successList 非空时批量 `couponLifeCycleRepository.insertBatchAsync`，`ChangeType = Freezed/Restore`，操作方 `OperateNodeType/OperateNodeID/OperateNodeName` 取自券自身 `SendNode*`。
6. **返回**：`limbo + success`（+ 非 AllSuccess 时的 fail），`isSuccess=true`。

---

## 4. 券生命周期落库（getFAAddLifeCycleEntity）

| CouponLifeCycle 字段 | 取值 |
|---------------------|------|
| `cardVoucherInfoID / cardVoucherRuleID / userID` | 取自券 |
| `changeChannel / changePlatform / changePeopleID / changePeople` | 取自入参 |
| `changeType` | 冻结 `Freezed` / 解冻 `Restore` |
| `changeTime` | now |
| `operateNodeType` | `coupon.getSendNodeType()` |
| `operateNodeId` | `coupon.getSendNodeId()` |
| `operateNodeName` | `coupon.getSendNodeName()` |

> 已移除废弃字段 `mallID / operatMallID` 的赋值。操作方三字段统一取自券自身发放方节点（SendNode*）。

---

## 5. 关键返回码

| Code | 枚举 | 含义 |
|------|------|------|
| 1 | Success | 成功 |
| 2/3/6 | | 参数/数据/系统类 |
| 7 | ParamError | 参数错误 |
| 649 | CouponIsFreezeAndThaw | 券已处于目标态（幂等提示） |
| 677 | PartOfTheSuccessOfTheFailure | AllSuccess 模式下有券失败导致整体失败并回滚 |
| — | HasExecpCoupon | 券使用状态异常（非 Normal/Expire） |
| — | DataIsNull | 券数据不存在 |

---

## 6. 涉及源码

| 层 | 文件 |
|----|------|
| Controller | `mc-coupon-api-hostweb/.../controller/OperatingV1Controller.java`（freezeAndThaw）、`OperatingV2Controller.java`（freezeAndThaw） |
| Service | `mc-coupon-api-service/.../operating/FreezeAndThawService.java`（freezeAndThawAllSuccess/freezeAndThaw/freezeAndThawConduct/singleFreezeAndThaw/getFAAddLifeCycleEntity） |
| Repository | `mc-coupon-api-repository/.../record/CardVoucherInfoV2Repository.java`（getListForFreezeAndThaw、singleFreezeAndThaw）、`.../record/CouponLifeCycleRepository.java`（insertBatchAsync） |
| 入参 | `mc-coupon-api-contractmodel/.../operatingcoupon/param/FreezeAndThawParam.java`（nodeID，mallID 废弃）、`FreezeAndThawV2Param.java`（isAllSuccess，继承 nodeID） |
| 出参 | `.../dto/v2/operatingcoupon/model/FreezeAndThawV2Model.java`、`.../entity/FreezeAndThawV2Out.java` |
| 实体 | `mc-cardvoucher-entity/.../info/CardVoucherInfoV2.java`（SendNode*）、`.../info/CouponLifeCycle.java`（OperateNode*） |

---

## 7. 遗留风险与待办

- **调用方须改传 NodeID**：coupon-api 已移除 MallID 回退逻辑，调用方（如 MP、外部系统）仍传 mallID 不传 nodeID 时，`nodeID` 为空触发 `ParamError`；即使有值，也须保证等于券上 `SendNodeID` 才能命中。
- **按 SendNodeID 匹配的语义**：只处理"发放方节点 = 入参 NodeID"的券。若业务需要跨节点冻结（如上级节点冻结下级发放的券），需另行设计匹配规则。
