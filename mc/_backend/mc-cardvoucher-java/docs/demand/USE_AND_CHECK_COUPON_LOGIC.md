# 券核销 & 券核销前检查逻辑（V2）

> 整理范围：`POST /Coupon/Operating/v1/Use`（券核销）与 `POST /Coupon/Operating/v1/CheckVCode`（券核销前检查）两个接口的完整逻辑。
> **V2 新版**：基于 `CardVoucherInfoV2` + `CouponAffiliateV2` + `CardVoucherRuleOrg`（组织架构），核销方由 mallID/shopID 改为组织架构 NodeID，新增四级核销渠道 ID。
> 源码入口：`OperatingV1Controller.useCoupon()` / `OperatingV1Controller.checkVCode()`
> 最后更新：2026-08-14

---

## 1. 概述

| 接口 | 用途 |
|------|------|
| **CheckVCode（核销前检查）** | 收银端输入券码后，先校验券是否可核销、返回券信息 + 同一用户同模板下其它可一起核销的券 + 可核销方节点集合，供前端展示与勾选，**不改数据** |
| **Use（核销）** | 真正执行核销，扣券、写核销方/渠道信息、置 `UseState=Used`，支持批量与「全部成功否则全部回滚」 |

两个接口共享同一套核销方权限模型：**入参 NodeID(List) 必须命中券当前核销版本(`VerifiRuleVersionID`)对应的可核销方组织节点(`CardVoucherRuleOrg`, OrgType=2, Selected=true)**。

> **无用户券核销**：发券时免 UserID 渠道（见 `SEND_COUPON_LOGIC.md §2.4`）发出的券 `UserID=0`。Use 接口按每张券的 `cvi.getUserID()` 判定：`UserID<=0` 的券跳过用户状态校验（不查用户中心、`checkUseRestrict` 不拦），核销方权限仍走 NodeID+org，与用户无关。CheckVCode 对无用户券只返回被扫描券自身（不做同用户批量分组）。CancelVerifi/CancelVerifiCheck 不读 UserID，天然支持。

### 1.1 V1 → V2 架构变化（两接口通用）

| 维度 | V1（已废弃） | V2（当前） |
|------|-------------|-----------|
| 券明细 | `CardVoucherInfo`（含 MallID/JoinMallIDList） | `CardVoucherInfoV2`（无 MallID，VCode 全局唯一） |
| 附属模板 | `CouponAffiliate` | `CouponAffiliateV2`（无 `Verification` 字段） |
| 核销方模型 | `VerificationRule` + `JoinShop` + `Shop`（商场/商户核销） | `CardVoucherRuleOrg` 组织架构节点（OrgType=2 可核销方，按 VrID 分版本） |
| 核销方入参 | `MallID` / `ShopID` / `UseShopID` | `NodeID`（Use）/ `NodeIDList`（CheckVCode），必传无回退，见 §2 |
| 核销方落库 | `OperatorMallID / OperatorShopID / OperatorShopName` | `UseNodeType / UseNodeID / UseNodeName` |
| 核销渠道 | `POSID/TradeSerialNo/OrderNo/ThirdOperator`（已废弃） | `UseChannelID1~4`（四级核销渠道ID） |
| 商户补差 | `ShopCompenScale` / `compenScale` | **已移除** |
| 券可核销方类型 | `affiliate.Verification`（1不核销/2商场/3商家） | 由 `CardVoucherRuleOrg.NodeType` 表达，`Verification` 出参废弃 |
| 门槛校验字段 | `OrderAmount` | 逻辑保留（Use 内仍做门槛校验），字段 `@Deprecated` |

> V2 中 `CardVoucherInfoV2` 无 `IsCompensation/IsCompenScale` 字段，CheckVCode 返回的 `CouponInfoCheckVCode` 不再回填这两项。

### 1.2 核销方组织架构（CardVoucherRuleOrg）关键点

- 一条券模板的可核销方（OrgType=2）会随核销规则升级产生**多个版本**，每个版本由 `VrID` 区分，需用券的 `VerifiRuleVersionID` 精确匹配当前版本。
- `Selected=true` 才是用户真实勾选的节点；一次勾选一个三级节点会落一级/二级/三级共 3 条，前两条 `Selected=false` 仅用于层级展示。
- 匹配条件恒为：`NodeID(IN) + OrgType=2 + Selected=true + VrID`。

---

## 2. 核销方 NodeID / NodeIDList

| 接口 | 入参字段 | 取值 | 空值处理 |
|------|---------|-----------|---------|
| Use | `NodeID`（单值） | 仅取 `NodeID`，不再回退 UseShopID/MallID | ≤0 → `ParamError` |
| CheckVCode | `NodeIDList`（集合） | 仅取 `NodeIDList`（过滤 ≤0、去重），不再回退 ShopID/MallID | 空集 → `ParamError` |

- Use：`useCoupon()` 直接读 `param.getNodeID()`，全程用它写库与匹配，`getUseCouponOperatorInfo` 直接用该值写 `UseNodeID`。
- CheckVCode：`resolveNodeIDList()` 仅取入参 `NodeIDList`，过滤掉 ≤0、去重后返回集合；与可核销方求**交集**，交集非空即视为有权限，交集本身作为回参 `NodeList`。
- 入参 `MallID/ShopID/UseShopID/MallName/UseShopName` 等字段仍保留（`@Deprecated`），但 coupon-api 本接口层不再读取做回退；调用方须直接传 `NodeID/NodeIDList`。

---

## 3. 券核销前检查 CheckVCode

### 3.1 接口信息

| 项 | 值 |
|----|----|
| 路径 | `POST /Coupon/Operating/v1/CheckVCode` |
| Controller | `OperatingV1Controller.checkVCode()` |
| Service | `CheckVCodeService.checkVCode(request, checkVCodeMaxData)` |
| 入参 | `CheckVCodeParam` |
| 返回 | `APIResponse<CheckVCodeModel>` |
| 配置 | `${check_vcode_api_maxdata}` 最大返回券数 |
| 可能返回 Code | 1、3、7、616、617、626、641、642、7500~7503 |

### 3.2 入参 CheckVCodeParam

| 字段 | 类型 | 说明 | 废弃 |
|------|------|------|------|
| `vCode` | String | 券码 | |
| `nodeIDList` | List\<Long\> | 核销方节点ID集合，任一命中即通过 | |
| `changeChannel` | Integer | 核销来源 | |
| `mallID` | Long | 商场ID（保留，本接口不再读取） | ✅ 改用 NodeIDList |
| `shopID` | Long | 商户ID（保留，本接口不再读取） | ✅ 改用 NodeIDList |

### 3.3 出参 CheckVCodeModel

| 字段 | 类型 | 说明 | 废弃 |
|------|------|------|------|
| `name/subtitle/desc/usePartTime/consumerHotline/useDesc` | | 券模板展示信息（取自 `CouponAffiliateV2`） | |
| `cardVoucherRuleID` | Long | 平台券模板ID（`affiliate.platformRuleID`） | |
| `couponInfos` | List\<CouponInfoCheckVCode\> | 可一起核销的券集合 | |
| `nodeList` | List\<CardVoucherRuleOrgDTO\> | **可核销方节点集合（券可核销方 ∩ 入参 NodeIDList）** | |
| `verification` | Integer | 核销方类型 | ✅ 改用 NodeList/NodeType |
| `shopInfo` | List\<ShopInfo_CheckVCode\> | 可用店铺集合 | ✅ 改用 NodeList |

> `nodeList` 复用通用 DTO `CardVoucherRuleOrgDTO`（`NodeID/NodeName/NodeType/ParentID`）。

### 3.4 主流程

1. `resolveNodeIDList(request)` 解析 NodeIDList；VCode 为空或 NodeIDList 为空 → `ParamError`。
2. `cardVoucherInfoV2Repository.getForCheckVCode(vcode)` 按 VCode 取券（惰性过期）；为空 → `MallAndCouponNotMatched(626)`。
3. `couponAffiliateV2Repository.getTopForCheckVCode(cvi.id)` 取券模板附属信息；为空 → `DataError(3)`。
4. **核销方交集**：`cardVoucherRuleOrgRepository.getVerifyNodesByNodeIDs(nodeIDList, cvi.verifiRuleVersionID)`；交集为空 → **`UseShopError(641)`**。此结果即回参 `NodeList` 数据源。
5. `checkCoupon(cvi)` 校验券状态（领取/已用/过期/删除/冻结/有效期）。
6. `checkRule(request, affiliateTop)` 校验使用时段 / 核销渠道(`UseChannelList`) / 每日时段。
7. `getCouponListForCheckVCode()` 查同一 `UserID + CVRID + VerifiRuleVersionID + PlatformType + 正常状态 + 未过期` 的券（**需求点4：查询带 VrID 条件**，保证返回券共享同一批可核销方），把入参 VCode 券置顶，上限 `checkVCodeMaxData`。**无用户券（`UserID<=0`）不做同用户批量分组，仅返回被扫描的这张券自身**（否则会把同模板下互不相关的无用户券误聚为一批）。
8. 批量取 `getListForCheckVCode(couponIDs)` 附属信息，逐张 `checkCoupon + checkRule` 通过后拼 `CouponInfoCheckVCode` 加入 `couponInfos`。
9. 返回 `CheckVCodeModel`（含 nodeList + couponInfos）。

> **需求点4 落地方式**：VrID 一致性不在内存过滤，而是直接作为 `getListForCheckVCode` 的 SQL 查询条件（`eq("VerifiRuleVersionID", cvi.verifiRuleVersionID)`）。

---

## 4. 券核销 Use

### 4.1 接口信息

| 项 | 值 |
|----|----|
| 路径 | `POST /Coupon/Operating/v1/Use` |
| Controller | `OperatingV1Controller.useCoupon()` |
| Service | `UseCouponService.useCoupon(param)` |
| 入参 | `UseCouponParam` |
| 返回 | `APIResponse<UseCouponModel>` |
| 可能返回 Code | 1、3、7、615、616、617、626、641、7002~7004 |

### 4.2 入参 UseCouponParam（关键字段）

| 字段 | 类型 | 必填 | 说明 | 废弃 |
|------|------|------|------|------|
| `nodeID` | Long | 是 | 核销方节点ID（必传，不再回退 UseShopID/MallID） | |
| `useInfoList` | List\<UseCoupon_Input\> | 是 | 核销券码集合 | |
| `changeChannel` | int | 是 | 核销来源（CouponChangeChannelV2） | |
| `changePlatform` | int | 是 | 变更平台（CouponChangePlatformV2） | |
| `operatorID` / `operatorName` | Long/String | 是 | 核销人 | |
| `isAllSuccess` | Boolean | 是 | true：有一张失败则全部回滚 | |
| `useChannelID1~4` | String | 否 | 一~四级核销渠道ID | |
| `orderAmount` | Double | 否 | 门槛金额（仍参与门槛校验） | ✅ |
| `mallID/mallName/useShopID/useShopName` | | | 保留（本接口不再读取做回退） | ✅ 改用 NodeID |
| `posID/tradeSerialNo/orderNo/thirdOperator` | String | | | ✅ V2 无对应列 |

### 4.3 出参落库映射（CardVoucherInfoV2.use）

写入列：`OperatorID/OperatorName/OperatorTime/VerificationSource/UseNodeType/UseNodeID/UseNodeName/UseChannelID1~4/UseState=Used`。
乐观条件：`State=Normal & ReceiveState=Receive & UseState=Normal & OverdueTime>now`（`findOneAndUpdate`）。

### 4.4 主流程

1. `resolveNodeID(param)`；nodeID≤0 / changeChannel=None / operator 缺失 / useInfoList 空 / changePlatform=None / orderAmount<0 → `ParamError`。
2. `getListForUse(vCodes)` 按券码集合查券（V2 无 MallID）；数量不等于入参数 → `ParamError_Use`。
3. `getListForUse(couponIDs)` 取附属模板；数量不符 → `DataError`。
4. `getUsersByUseCoupons(cviList, nodeID)` 批量取用户（受 `COUPON_USE_CHECK_USER_SWITCH` 开关控制）；异常 → `UseUserStatusError`。**无用户券（`UserID<=0`）不参与用户查询**；仅当本批存在有用户券（`UserID>0`）且用户查询结果为空时才返回 `UseUserStatusError`，全为无用户券时空映射属正常。
5. **一次性查核销方**：`getVerifyNodesByNodeID(nodeID, vrIDs)` 查出 NodeID 在各核销版本下的可核销方，构建 `Map<vrID, CardVoucherRuleOrg>`（循环外，避免 N 次查库）。
6. 循环每张券：
   - `isAllSuccess && 已有失败` → break。
   - `checkUseRestrict(orderAmount, changeChannel, cvi, affiliate, user)` 校验用户/门槛/核销渠道(`UseChannelList`)/状态/有效期/时段。**用户状态校验仅对 `cvi.getUserID()>0` 的券生效，无用户券跳过（user 传 null 也不拦截）**，按每张券各自判定，支持有用户/无用户券混批。
   - `verifyOrgMap.get(cvi.verifiRuleVersionID)` 为 null → 该券 `UseShopError(641)`（NodeID 非可核销方）。
   - `getUseCouponOperatorInfo(cvi, param, org, nodeID)` 填充核销信息（`UseNodeID = nodeID`，`UseNodeType/UseNodeName` 取自 org）→ `cardVoucherInfoV2Repository.use(cvi)`。
7. `isAllSuccess && 有失败` → `cancelUse(成功券ID)` 回滚（清空 `UseNodeType/UseNodeID/UseNodeName`），返回 `PartOfTheSuccessOfTheFailure`。
8. 成功后 `savenUseFollowUp()` 写 `ChangeCouponFollowUpTask`（后续通知/补全），并从本批成功券复制核销方节点到任务 `NodeType/NodeID/NodeName`（同一次 Use 共用同一核销方节点）。ts `useCouponFollowUp` 补全时将该快照写入 `CouponLifeCycle.OperateNodeType/OperateNodeID/OperateNodeName`。
9. 返回 `UseCouponModel`（成功列表 + 非全量模式下的失败列表）。

### 4.5 已废弃 / 移除

- 口令核销 `passwordUse` 及其 4 个辅助方法（`checkMallUse/checkShopUse/checkPasswordUseRestrict/saveUseFollowUp`）整体注释。
- 半岛酒店定制、结算补全任务、商户补差（`ShopCompenScale/compenScale`）已彻底去除。
- `checkUseRestrict` 去掉了 VerificationRule / ShopVerification / JoinShopList 商户校验，核销方校验完全交给 `CardVoucherRuleOrg`。

---

## 5. 关键返回码

| Code | 枚举 | 含义 |
|------|------|------|
| 1 | Success | 成功 |
| 3 | DataError | 数据异常（附属/模板缺失） |
| 7 | ParamError | 参数错误 |
| 615 | UseFailure | 核销失败（乐观更新未命中） |
| 616 | Used | 已核销 |
| 617 | Expire | 已过期 |
| 626 | MallAndCouponNotMatched | 券码查无对应券 |
| 641 | **UseShopError** | **NodeID(List) 非该券可核销方** |
| 642 | ShopIsNull（V1 遗留） | 商户为空 |

---

## 6. 涉及源码

| 层 | 文件 |
|----|------|
| Controller | `mc-coupon-api-hostweb/.../controller/OperatingV1Controller.java` |
| Service | `mc-coupon-api-service/.../service/operating/UseCouponService.java`、`.../operating/CheckVCodeService.java` |
| Repository | `mc-coupon-api-repository/.../record/CardVoucherInfoV2Repository.java`（getForCheckVCode/getListForCheckVCode/getListForUse/use/cancelUse）、`.../couponcenter/CouponAffiliateV2Repository.java`（getTopForCheckVCode/getListForCheckVCode/getListForUse）、`.../rule/CardVoucherRuleOrgRepository.java`（getVerifyNodeByNodeID/getVerifyNodesByNodeID/getVerifyNodesByNodeIDs） |
| 入参/出参 | `mc-coupon-api-contractmodel/.../operatingcoupon/param/{UseCouponParam,CheckVCodeParam}.java`、`.../model/{UseCouponModel,CheckVCodeModel}.java`、`.../entity/{UseCoupon_Out,CouponInfoCheckVCode,ShopInfo_CheckVCode}.java`、`mc-cardvoucher-contractmodel/.../dto/mp/rule/CardVoucherRuleOrgDTO.java` |
| 实体 | `mc-cardvoucher-entity/.../info/CardVoucherInfoV2.java`、`.../couponcenter/CouponAffiliateV2.java`、`.../rule/CardVoucherRuleOrg.java`、`.../task/ChangeCouponFollowUpTask.java`（核销方节点快照 NodeType/NodeID/NodeName） |
| 后续补全 | `mc-cardvoucher-ts-hostweb/.../controller/CouponController.useCouponFollowUp`、`mc-cardvoucher-ts-service/.../UseCouponService.followUp`（任务 NodeType/NodeID/NodeName → CouponLifeCycle.OperateNode*） |

---

## 7. 遗留风险

- **MP 核销链路未传 NodeID**：`mc-cardvoucher-mp-service/.../use/UseCouponService.getUseRequest` 仍只传 mallID/useShopID 不传 NodeID。coupon-api 已移除回退逻辑，此时 `NodeID` 为空 → 直接 `ParamError`（不再回退成商户/商场ID去匹配 org），调用方须改造为直接传 `NodeID`。
- **mp-website CheckVCode 调用**：`CardVoucherController` 仍用 `setMallID`（走 client），未传 `NodeIDList`。coupon-api 移除回退后，`NodeIDList` 为空 → 直接 `ParamError`；且其回参过滤仍读 `getVerification()/getShopInfo()`（deprecated），若要走 NodeList 需调用方改造。
