# 券转赠接口（Donation）知识库

> 适用任务：改、新建、评审或排查券转赠相关功能（创建转赠、查询转赠信息、领取转赠）前必读。

---

## §1 业务概述

券转赠允许用户将自己持有的优惠券转赠给其他用户。转赠流程分三步：

1. **创建转赠**（`createDonation`）：赠与人发起转赠，生成转赠记录，券仍属于赠与人但标记为"转赠中"
2. **查询转赠信息**（`getDonationInfoByNo`）：受赠人查看转赠详情（券信息、赠与人信息等）
3. **领取转赠**（`receiveDonation`）：受赠人领取券，券的持有人原子变更为受赠人

---

## §2 接口清单

| 接口 | 路由 | Service 方法 | 说明 |
|------|------|-------------|------|
| 创建转赠 | `POST Coupon/Operating/v1/Donation/Create` | `DonationService.createDonation` | 赠与人发起转赠 |
| 查询转赠信息 | `POST Coupon/Query/v1/Donation/GetInfo/ByNo` | `DonationService.getDonationInfoByNo` | 按转赠号查转赠详情 |
| 领取转赠 | `POST Coupon/Operating/v1/Donation/Receive` | `DonationService.receiveDonation` | 受赠人领取券 |

### Controller 入口

- `OperatingV1Controller`（`Coupon/Operating/v1/`）：`createDonation`、`receiveDonation`
- `QueryController`（`Coupon/Query/v1`）：`getDonationInfoByNo`

---

## §3 入参/回参

### 3.1 入参

#### CreateDonationRequest（创建转赠）

| 字段 | 类型 | 说明 |
|------|------|------|
| `NodeID` | long | 组织架构节点ID（可核销方节点，必填） |
| `CouponID` | long | 券ID（与 VCode 二选一） |
| `VCode` | String | 券码（与 CouponID 二选一） |
| `UserID` | long | 赠与人用户ID（必填） |

#### GetDonationInfoByNoRequest（查询转赠信息）

| 字段 | 类型 | 说明 |
|------|------|------|
| `NodeID` | long | 组织架构节点ID（可核销方节点，必填） |
| `DonationNo` | String | 转赠标识号（必填） |

#### ReceiveDonationRequest（领取转赠）

| 字段 | 类型 | 说明 |
|------|------|------|
| `NodeID` | long | 组织架构节点ID（可核销方节点，必填） |
| `UserID` | long | 领取人用户ID（必填） |
| `DonationNo` | String | 转赠标识号（必填） |

### 3.2 回参

#### CreateDonationModel（创建转赠）

| 字段 | 类型 | 说明 |
|------|------|------|
| `DonationNo` | String | 转赠标识号（GUID，全表唯一） |

#### GetDonationInfoByNoModel（查询转赠信息）

| 字段 | 类型 | 说明 |
|------|------|------|
| `DonationNo` | String | 转赠标识号 |
| `BestowUserID` | long | 赠与人UID |
| `BestowName` | String | 赠与人姓名 |
| `BestowMobile` | String | 赠与人手机号 |
| `BestowLogo` | String | 赠与人头像（调用用户服务获取） |
| `AcceptUserID` | long | 受赠人UID |
| `AcceptName` | String | 受赠人姓名 |
| `AcceptMobile` | String | 受赠人手机号 |
| `AcceptTime` | LocalDateTime | 受赠领取时间 |
| `DonationState` | Integer | 转赠状态（DonationState 枚举） |
| `NodeID` | long | 组织架构节点ID |
| `NodeName` | String | 组织架构节点名 |
| `DonationCouponInfo` | DonationCouponInfoModel | 券相关信息（见下） |

**DonationCouponInfoModel**（券相关信息）：

| 字段 | 类型 | 说明 |
|------|------|------|
| `CouponID` | long | 券ID |
| `Name` | String | 券名称 |
| `RuleNo` | String | 券模板编号 |
| `Type` | Integer | 卡券类型 |
| `EnableTime` | LocalDateTime | 启用时间 |
| `OverdueTime` | LocalDateTime | 过期时间 |
| `ValidityPeriodDesc` | String | 有效期描述 |
| `VCode` | String | 券码 |
| `UseState` | Integer | 使用状态 |
| `JoinShopList` | List\<JoinShop\> | 核销商户集合（来自 VerificationRule） |
| `Verification` | Integer | 核销方（V2 无此字段，留默认值） |

#### receiveDonation

回参为 `APIResponse<Void>`，无业务数据。

---

## §4 核心数据表与字段

### 4.1 CouponDonationInfo（券转赠记录表）

数据源：`coupon_ext`（`ExtCardVoucherBaseRepository`）

| 字段 | 类型 | 说明 |
|------|------|------|
| `id` | String | 主键（UUID） |
| `DonationNo` | String | 转赠标识号（GUID，全表唯一） |
| `NodeID` | Long | 组织架构节点ID（可核销方节点） |
| `MallID` | long | 商场ID（**已废弃**） |
| `CVRID` | long | 券模板ID |
| `CVIID` | long | 券ID |
| `Type` | int | 卡券类型 |
| `BestowUserID` | long | 赠与人UID |
| `BestowName` | String | 赠与人姓名 |
| `BestowMobile` | String | 赠与人手机号 |
| `AcceptUserID` | long | 受赠人UID |
| `AcceptName` | String | 受赠人姓名 |
| `AcceptMobile` | String | 受赠人手机号 |
| `AcceptTime` | LocalDateTime | 受赠领取时间 |
| `DonationState` | int | 转赠状态（1:待领取 2:已领取） |
| `State` | int | 数据状态（State 枚举） |
| `CreateTime` | LocalDateTime | 创建时间 |
| `UpdateTime` | LocalDateTime | 最后修改时间 |

### 4.2 CardVoucherInfoV2（券明细V2）

数据源：`coupon_ext`（`ExtCardVoucherBaseRepository`）

转赠相关关键字段：

| 字段 | 说明 |
|------|------|
| `id` | 券ID |
| `UserID` | 当前持有人ID |
| `CardVoucherRuleID` | 券模板ID（CVRID） |
| `CouponCenterRuleID` | 券中心模板ID |
| `Name` | 券名称 |
| `NickName` | 持有人昵称 |
| `Mobile` | 持有人手机号 |
| `VCode` | 券码 |
| `State` | 数据状态 |
| `UseState` | 使用状态 |
| `ReceiveState` | 领取状态 |
| `OverdueTime` | 过期时间 |
| `VerifiRuleVersionID` | 核销规则版本ID（用于关联 CardVoucherRuleOrg） |
| `IsDonation` | 是否支持转赠 |
| `EnableTime` | 启用时间 |

### 4.3 CardVoucherRuleOrg（券模板组织架构）

数据源：`coupon`（`CardVoucherBaseRepository`）

| 字段 | 说明 |
|------|------|
| `NodeID` | 组织架构节点ID |
| `NodeName` | 节点名 |
| `NodeType` | 节点类型（OrgNodeType） |
| `OrgType` | 组织架构方类型（1:可发放方 2:可核销方） |
| `CCRuleID` | 券模板ID（关联 CardVoucherRuleV2.id） |
| `VrID` | 核销规则版本ID（仅可核销方有值） |
| `Selected` | 是否用户真实选择的节点（true=选中） |
| `RuleID` | CardVoucherRuleV2 表ID |

### 4.4 CouponLifeCycle（券生命周期记录）

数据源：`coupon_ext`

转赠相关字段：

| 字段 | 说明 |
|------|------|
| `CVIID` | 券ID |
| `CVRID` | 券模板ID |
| `UserID` | 当前持有人ID |
| `ChangeType` | 变更类型（Donation=8） |
| `ChangeChannel` | 变更渠道（ClientUser=8） |
| `ChangePlatform` | 变更平台（Web） |
| `ChangePeopleID` | 操作人ID（赠与人） |
| `ChangePeople` | 操作人名 |
| `ChangeTime` | 变更时间 |
| `OperateNodeType` | 操作方节点类型（从 CardVoucherRuleOrg 赋值） |
| `OperateNodeID` | 操作方节点ID |
| `OperateNodeName` | 操作方节点名 |
| `MallID` | 商场ID（**已废弃**，不再赋值） |
| `OperatMallID` | 操作商场ID（**已废弃**，不再赋值） |
| `OperatMallName` | 操作商场名（**已废弃**，不再赋值） |

### 4.5 CouponAffiliateV2（券附属模板）

数据源：`coupon_ext`

转赠相关关键字段：

| 字段 | 说明 |
|------|------|
| `CouponID` | 券ID |
| `CouponCenterRuleNo` | 券中心模板编号 |
| `Name` | 券名称 |
| `ShowType` | 展示类型（控制 VCode 显示） |
| `DonationCount` | 可转赠次数 |

---

## §5 三个接口完整逻辑

### 5.1 createDonation（创建转赠）

**入口**：`DonationService.createDonation(CreateDonationRequest request)`

**流程**：

```
1. 参数校验
   - request != null
   - NodeID > 0 && UserID > 0
   - CouponID > 0 或 VCode 非空（二选一）

2. 如果 CouponID <= 0（通过 VCode 查券）
   a. cviV2Rep.getIDByVCode(VCode) 获取 CouponID
   b. 校验 NodeID 权限：
      - cviV2Rep.getByUserAndIdOrVCode(UserID, CouponID, null) 获取 CardVoucherInfoV2
      - orgRep.getVerifyNodeByNodeID(NodeID, info.verifiRuleVersionID) 校验可核销方节点
      - org == null → DataError

3. Redis 分布式锁（防并发）
   - couponDonationInfoRedis.lockTake(UserID, CouponID)
   - 失败 → DataProcessing

4. 调用 create(request)
   a. 查已有转赠中记录
      - donationRep.getProcessingByCouponID(NodeID, UserID, CouponID)
      - 已存在 → 直接返回 DonationNo（幂等）
   b. checkDonationCreate(request)（校验券状态 + 转赠次数）
      - cviV2Rep.getByUserAndIdOrVCode(UserID, CouponID, VCode) 查 CardVoucherInfoV2
      - checkCoupon(coupon) 校验券状态（State/IsDonation/UseState）
      - donationRep.getReceiveCountByCouponID(NodeID, UserID, CouponID) 查已转赠次数
      - cviAffiliateV2Rep.getByCouponID(CouponID) 查可转赠次数
      - 已转赠次数 >= 可转赠次数 → DonationCountToMax
   c. 构建 CouponDonationInfo 实体
      - MapStruct toInfo(coupon) 自动映射 type 等字段
      - 手动赋值：cviid / cvrid / bestowUserID / bestowName / bestowMobile / nodeId
   d. donationRep.add(donationInfo)
      - 失败 → "创建转赠失败[99]"
   e. 返回 DonationNo

5. finally：释放分布式锁 lockRelease(UserID, CouponID)
```

**关键设计**：
- **幂等**：同一用户同一券的转赠中记录已存在时，直接返回已有 DonationNo
- **分布式锁**：防止同一用户同一券并发创建多个转赠
- **NodeID 权限校验**（仅 VCode 入参时）：通过 CardVoucherRuleOrg 可核销方校验调用方是否有权操作此券

---

### 5.2 getDonationInfoByNo（查询转赠信息）

**入口**：`DonationService.getDonationInfoByNo(GetDonationInfoByNoRequest request)`

**流程**：

```
1. 参数校验
   - request != null
   - DonationNo 非空
   - NodeID > 0

2. 查转赠记录 + 状态校验
   - checkDonationByReceive(DonationNo)
     - donationRep.getByDonationNo(DonationNo)（DonationNo 全表唯一，不按 MallID 过滤）
     - donation == null → DataIsNull
     - donation.donationState == Receive → DonationReceived
   - 返回 CouponDonationInfo

3. 查 CardVoucherInfoV2（只查一次）
   - cviV2Rep.getByUserAndIdOrVCode(donation.bestowUserID, donation.cviid, null)

4. 校验券状态
   - checkCoupon(coupon)
     - coupon == null 或 State != Normal → DataError
     - !coupon.isDonation → DoNotSupportDonation
     - UseState != Normal → Used / Expire / UseStateException

5. 查 org + 节点权限校验（只查一次）
   - orgRep.getVerifyNodeByNodeID(NodeID, coupon.verifiRuleVersionID)
   - org == null → DataIsNull（节点无权访问此转赠）

6. 拼装结果 packageGetInfoResponse(donation, coupon, NodeID, org)
   a. CouponDonationInfoMapping.toModel(donation) → GetDonationInfoByNoModel 基础字段
   b. cviAffiliateV2Rep.getByCouponID(donation.cviid) 查 CouponAffiliateV2
   c. CouponAffiliateMapping.toModel(affiliate) → DonationCouponInfoModel
   d. 手动赋值券信息：CouponID / Name / RuleNo / EnableTime / OverdueTime / ValidityPeriodDesc / VCode / UseState
   e. vrRep.getByVersionID(coupon.verifiRuleVersionID) 查 VerificationRule
      - 有 JoinShopList → JoinShopMapping.toModelList
   f. NodeID / NodeName 赋值（NodeName 来自 org.nodeName）
   g. packageUserInfo(model, NodeID, bestowUserID)
      - clientUserClient.getUser(NodeID, bestowUserID) 获取赠与人头像
```

**关键设计**：
- **CardVoucherInfoV2 只查一次**：查到后传给 `checkCoupon` 做纯校验，避免重复查询
- **org 只查一次**：权限校验 + 结果传给 `packageGetInfoResponse` 获取 NodeName

---

### 5.3 receiveDonation（领取转赠）

**入口**：`DonationService.receiveDonation(ReceiveDonationRequest request, String hangfireAppID, String hangfireRoute)`

**流程**：

```
1. 参数校验
   - request != null
   - NodeID > 0 && UserID > 0
   - DonationNo 非空

2. 校验转赠记录
   - checkDonationByReceive(DonationNo)
     - donationRep.getByDonationNo(DonationNo)
     - donation == null → DataIsNull
     - donation.donationState == Receive → DonationReceived
   - 返回 CouponDonationInfo

3. 查 CardVoucherInfoV2 + 校验券状态
   - cviV2Rep.getByUserAndIdOrVCode(donation.bestowUserID, donation.cviid, null)
   - checkCoupon(coupon)（同 createDonation 中的校验逻辑）

4. 查 org（权限校验 + 供 lifecycle 赋值）
   - orgRep.getVerifyNodeByNodeID(NodeID, coupon.verifiRuleVersionID)
   - org == null → DataIsNull（节点无权领取此转赠）

5. 领取转赠（原子更新转赠记录状态）
   - donationRep.receive(DonationNo, UserID)
     - 条件：DonationNo + State=Normal + DonationState=UnReceive
     - 更新：AcceptUserID / AcceptTime / DonationState=Receive
   - result == null → DonationReceived（已被领取）

6. 券转赠（原子更新券持有人）
   - cviV2Rep.donation(donation.cviid, UserID)
     - 条件：id + State=Normal + ReceiveState=Receive + UseState=Normal + OverdueTime>now
     - 更新：UserID=新持有人 / UserName=null / NickName=null / Mobile=null / CardNo=null
     - 含 handleCoupon 惰性过期处理
   - updatedCoupon == null → 回滚转赠记录（receiveDonationRollback）→ Failure

7. 生命周期记录
   - addLifeCycleForDonation(updatedCoupon, donation, org)
     - ChangeType = Donation
     - ChangeChannel = ClientUser
     - ChangePlatform = Web
     - 操作方节点信息从 org 赋值：OperateNodeType / OperateNodeID / OperateNodeName
     - 废弃字段 MallID / OperatMallID / OperatMallName 不再赋值

8. 推送 Hangfire 后续任务
   - putInHangfire(donation.id, hangfireAppID, hangfireRoute)
   - 异常仅记录日志，不影响主流程
```

**关键设计**：
- **两步原子操作**：先更新转赠记录状态（step 5），再更新券持有人（step 6）；券更新失败则回滚转赠记录
- **CardVoucherInfoV2 只查一次**：查到后传给 `checkCoupon` 做纯校验
- **org 只查一次**：权限校验 + 结果传给 `addLifeCycleForDonation` 赋值节点信息
- **惰性过期**：`donation` 方法内部含 `handleCoupon`，UseState=Normal 但已过期则置为 Expire

---

## §6 公共方法

### 6.1 checkDonationByReceive(String donationNo)

校验转赠记录存在性 + 状态。

- 查询：`donationRep.getByDonationNo(donationNo)`（不按 MallID 过滤，DonationNo 全表唯一）
- 校验：`donation == null` → DataIsNull；`donationState == Receive` → DonationReceived
- **不校验节点权限**：节点权限由调用方通过 `orgRep.getVerifyNodeByNodeID` 完成

### 6.2 checkCoupon(CardVoucherInfoV2 coupon)

校验券状态（纯校验，不查库，接收已查询好的 coupon）。

- `coupon == null || State != Normal` → DataError
- `!isDonation` → DoNotSupportDonation
- `UseState != Normal`：
  - `Used` → Used（"券已被使用，无法转赠"）
  - `Expire` → Expire（"券已过期，无法转赠"）
  - 其他 → UseStateException（"券使用状态异常，无法转赠"）

### 6.3 checkDonationCreate(CreateDonationRequest request)

校验转赠创建条件（仅 `createDonation` 使用）。

- 查 CardVoucherInfoV2 → `checkCoupon` 校验券状态
- 查已转赠次数 → 查可转赠次数 → 超限则 DonationCountToMax

---

## §7 涉及的 Repository

| Repository | 数据源 | 用途 |
|-----------|--------|------|
| `CardVoucherInfoV2Repository` | coupon_ext | 券明细V2 查询/原子更新持有人 |
| `CouponDonationInfoRepository` | coupon_ext | 转赠记录 CRUD |
| `CardVoucherRuleOrgRepository` | coupon | 组织架构查询（可核销方节点校验） |
| `CouponAffiliateV2Repository` | coupon_ext | 券附属模板查询（可转赠次数等） |
| `VerificationRuleRepository` | coupon_center | 核销规则查询（JoinShopList） |
| `CouponLifeCycleRepository` | coupon_ext | 生命周期记录写入 |
| `CouponDonationInfoRedis` | Redis | 分布式锁（防并发创建转赠） |

### 关键 Repository 方法

| 方法 | 说明 |
|------|------|
| `CardVoucherInfoV2Repository.getByUserAndIdOrVCode(userID, couponID, vcode)` | 按用户+券ID/VCode查询，含惰性过期 handleCoupon |
| `CardVoucherInfoV2Repository.getIDByVCode(vCode)` | 按券码查券ID |
| `CardVoucherInfoV2Repository.donation(couponID, userID)` | 原子更新券持有人（转赠专用） |
| `CouponDonationInfoRepository.getByDonationNo(donationNo)` | 按转赠号查（不带 MallID） |
| `CouponDonationInfoRepository.getProcessingByCouponID(nodeID, userID, couponID)` | 查转赠中的记录 |
| `CouponDonationInfoRepository.getReceiveCountByCouponID(nodeID, userID, couponID)` | 查已转赠次数 |
| `CouponDonationInfoRepository.receive(donationNo, acceptUserID)` | 领取转赠（不带 MallID） |
| `CouponDonationInfoRepository.add(donationInfo)` | 新增转赠记录 |
| `CouponDonationInfoRepository.receiveRollBack(donationNo)` | 回滚领取 |
| `CardVoucherRuleOrgRepository.getVerifyNodeByNodeID(nodeID, vrID)` | 按节点ID+VrID查可核销方组织节点 |

---

## §8 涉及的 MapStruct Mapping

| Mapping | 方法 | 说明 |
|---------|------|------|
| `CouponDonationInfoMapping` | `toModel(CouponDonationInfo)` → `GetDonationInfoByNoModel` | ignore: nodeID/nodeName/mallID/mallName/mallLogo/bestowLogo/donationCouponInfo |
| `CouponDonationInfoMapping` | `toInfo(CardVoucherInfoV2)` → `CouponDonationInfo` | 仅 type 等同名字段自动映射，其余手动赋值 |
| `CouponAffiliateMapping` | `toModel(CouponAffiliateV2)` → `DonationCouponInfoModel` | 券附属模板 → 转赠券信息 |
| `JoinShopMapping` | `toModelList(List<JoinShop>)` | 核销商户列表映射 |

---

## §9 隐性约束与 AI 易错点

### 约束 1：核销方统一用 NodeID

三个接口的入参只保留 `NodeID`（可核销方节点），已移除 `MallID` 及回退逻辑；`NodeID <= 0` 直接 `ParamError`。
- clientapp 层（`DonationApiController`）把自身 `MallID` 映射进 coupon-api 的 `NodeID`。

### 约束 2：DonationNo 全表唯一，不按 MallID/NodeID 过滤

`donationRep.getByDonationNo(donationNo)` 和 `donationRep.receive(donationNo, userID)` 都不按 MallID 过滤。
节点权限校验通过 `CardVoucherRuleOrg` 在 service 层完成，不在 SQL 层过滤。

### 约束 3：CardVoucherInfoV2 和 org 只查一次

三个接口中都遵循「查一次、传参复用」原则：
- `CardVoucherInfoV2` 查到后传给 `checkCoupon(coupon)` 做纯校验
- `org` 查到后既用于权限校验，又用于 `packageGetInfoResponse` / `addLifeCycleForDonation` 赋值

### 约束 4：checkCoupon 是纯校验方法，不查库

`checkCoupon(CardVoucherInfoV2 coupon)` 接收已查询好的 coupon 做状态校验，内部不调任何 repository。

### 约束 5：领取转赠是两步原子操作，失败需回滚

1. `donationRep.receive` 更新转赠记录状态
2. `cviV2Rep.donation` 更新券持有人

step 2 失败时，调用 `receiveDonationRollback` 回滚 step 1。

### 约束 6：CardVoucherRuleOrg 权限校验条件

`orgRep.getVerifyNodeByNodeID(nodeID, vrID)` 匹配条件：
- `NodeID` = 入参节点ID
- `OrgType` = 2（可核销方）
- `Selected` = true
- `VrID` = coupon.verifiRuleVersionID（当前核销版本）

### 约束 7：donation 方法含惰性过期

`cviV2Rep.donation(couponID, userID)` 内部调用 `handleCoupon`：
如果 `UseState == Normal` 但 `OverdueTime` 已过，则置为 `Expire`。
这意味着 `donation` 返回的 coupon 的 UseState 可能与数据库不一致（已被惰性修正）。

### 约束 8：废弃字段处理

- `GetDonationInfoByNoModel` 已移除 `MallID / MallName / MallLogo`，回参只保留 `NodeID / NodeName`
- `CouponLifeCycle.MallID / OperatMallID / OperatMallName` 不再赋值（留默认）
- `CouponLifeCycle.OperateNodeType / OperateNodeID / OperateNodeName` ← org 赋值

### 约束 9：VCode 查券时不带 MallID

`CardVoucherInfoV2Repository.getIDByVCode(vCode)` 和 `getByUserAndIdOrVCode` 中 VCode 查询不带 MallID 条件（V2 无 MallID 字段，VCode 全局唯一）。

---

## §10 外部服务依赖

| 服务 | 用途 | 调用方法 |
|------|------|---------|
| `ClientUserClient` | 获取用户头像 | `getUser(NodeID, UserID)` → `BestowLogo` |
| `TSPService`（Hangfire） | 推送转赠后续任务 | `enqueue(donationID)` — 异常仅记录日志 |

---

## §11 错误码汇总

| Code | 枚举 | 触发场景 |
|------|------|---------|
| 1 | ParamError | 参数校验失败 |
| 3 | DataError | 券不存在 / 券状态异常 / VCode 查券失败 / NodeID 权限校验失败 |
| 6 | DataProcessing | 分布式锁获取失败（并发创建转赠） |
| 7 | Failure | 创建转赠失败 / 券转赠失败 |
| 626 | DataIsNull | 转赠记录不存在 / 节点无权访问 |
| 642 | DonationReceived | 转赠已被领取 |
| 643 | DoNotSupportDonation | 券不支持转赠 |
| 644 | DonationCountToMax | 转赠次数已达上限 |
| 645 | Used | 券已被使用 |
| 646 | Expire | 券已过期 |
| 647 | UseStateException | 券使用状态异常 |
