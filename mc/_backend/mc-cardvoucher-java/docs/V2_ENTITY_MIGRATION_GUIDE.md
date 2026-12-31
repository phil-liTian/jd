# V2 实体迁移指南

> 改、评审或排查接口入参、券信息查询、券附属信息查询、核销规则查询前必读。

本文档记录券中心从旧版实体（CardVoucherInfo / CouponAffiliate / VerificationRule）迁移到 V2 版实体（CardVoucherInfoV2 / CouponAffiliateV2 / CardVoucherRuleOrg）的规则。涉及组织架构节点（NodeID）改造，所有新代码必须遵循以下规则。

---

## 1. 接口入参：GroupID / MallID / ShopID 废弃，改用 NodeID

### 规则

- 接口入参中凡是有 `GroupID`、`MallID`、`ShopID`、`Verification` 字段的，一律标记 `@Deprecated`，并在 `@ApiModelProperty` 的 value 中注明"已废弃，请使用 NodeID"或"已废弃，请使用 NodeIDList"（`Verification` 注明"已废弃"）。
- 按照业务需求新增 `NodeID`（单个节点）或 `NodeIDList`（节点集合）字段。
- 旧字段保留不删，做向后兼容：Service 层中如果 `NodeID` 有值则用 `NodeID`，否则将旧字段值当作 `NodeID` 使用。

### 示例

```java
@ApiModelProperty(value = "商场ID（已废弃，请使用NodeID）")
@Deprecated
private long MallID;

@ApiModelProperty(value = "组织架构节点ID")
private long NodeID;
```

Service 层兼容写法：

```java
long nodeID = request.getNodeID() > 0 ? request.getNodeID() : request.getMallID();
```

### 参考实现

- 入参：`GetUserAppointCouponList_LappParam`
- Service：`CouponInfoService.getUserAppointCouponList_Lapp`
- `buildNodeIDList` 工具方法（`CouponBusiness`）：将 groupID / mallID / shopID 收集为节点 ID 集合，如果调用方已传 nodeIDList 则直接使用。

---

## 1.1 返回值：JoinMallList / JoinShopList 废弃，改用 NodeList

### 规则

- 接口返回值中凡是有 `JoinMallList`、`JoinShopList`（或 `JoinShopIDList`）、`Verification` 字段的，一律标记 `@Deprecated`，并在 `@ApiModelProperty` 的 value 中注明"已废弃，改用NodeList字段"（`Verification` 注明"已废弃"）。
- 新增 `NodeList`（`List<NodeDto>`）字段，`@ApiModelProperty` 备注说明用途。
- Service 层通过 `CardVoucherRuleOrg` 查询组织架构节点后，映射为 `NodeDto` 列表填充 `NodeList`，不再填充旧字段。

### 示例

```java
@ApiModelProperty(value = "参与商场列表（已废弃，改用NodeList字段）")
@Deprecated
private List<JoinMallDto> JoinMallList;

@ApiModelProperty(value = "参与门店列表（已废弃，改用NodeList字段）")
@Deprecated
private List<JoinShopDto> JoinShopList;

@ApiModelProperty(value = "组织架构节点列表")
private List<NodeDto> NodeList;
```

### 参考实现

- 返回值：`GetUserAppointCouponList_Lapp_Out`、`InnerRuleInfoModel`
- Service：`CouponInfoService.getUserAppointCouponList_Lapp` — `mapNodeDtos` 方法将 `CardVoucherRuleOrg` 列表映射为 `NodeDto` 列表

---

## 1.2 废弃字段兼容填充：JoinMallList / JoinShopList 赋值与 NodeIDList 入参取值

> 旧字段虽已 `@Deprecated`，但在过渡期内仍需填充以保证调用方不破。本节定义两个具体的兼容填充规则。

### 1.2.1 JoinMallList / JoinShopList 赋值逻辑

### 规则

- 数据来源：**可核销方**组织节点集合（`CardVoucherRuleOrg`，`OrgType = 2`、`Selected = 1`，且已按 `VrID` 精确匹配当前版本）。
- **JoinMallList**：过滤 `NodeType = OrgNodeType.Project(3)`，每条映射为 `JoinMall { id = NodeID, name = NodeName }`。
- **JoinShopList**：过滤 `NodeType = OrgNodeType.ProjectSubNode(4)`，每条映射为 `JoinShop { mallID = ParentID, id = NodeID, name = NodeName }`。
- 两类 DTO 字段均为包装类型 `Long`（contractmodel 中的 DTO），而 `CouponBusiness` 中同名工具方法返回的是 entity 模块的 `JoinMall` / `JoinShop`（基本类型 `long` 字段），Service 层需做一次 entity→DTO 拷贝。
  - 原因：`mc-cardvoucher-repository` 只依赖 `mc-cardvoucher-entity`，不依赖 `mc-coupon-api-contractmodel`，无法直接返回 DTO 版本。

### 调用链

```
CardVoucherRuleService.getRules / getListByIDs
  └─ 按 VrID 过滤 verifyOrgs 得到 matched
  ├─ toOrgDTOList(matched)                    → UseNodeList / SendNodeList
  ├─ toDTOJoinMallList(matched)
  │    └─ CouponBusiness.toJoinMallList(matched)   (entity.JoinMall)
  │    └─ entity → dto 字段拷贝                    (dto.JoinMall)
  └─ toDTOJoinShopList(matched)
       └─ CouponBusiness.toJoinShopList(matched)   (entity.JoinShop)
       └─ entity → dto 字段拷贝                    (dto.JoinShop)
```

### 关键代码

```java
// mc-cardvoucher-repository / CouponBusiness.java
public static List<JoinMall> toJoinMallList(List<CardVoucherRuleOrg> verifyOrgs) {
    // 过滤 OrgNodeType.Project(3)，映射 id=NodeID, name=NodeName
}
public static List<JoinShop> toJoinShopList(List<CardVoucherRuleOrg> verifyOrgs) {
    // 过滤 OrgNodeType.ProjectSubNode(4)，映射 mallID=ParentID, id=NodeID, name=NodeName
}
```

```java
// mc-coupon-api-service / CardVoucherRuleService.java
List<CardVoucherRuleOrg> matched = ruleVerifyOrgs.stream()
        .filter(o -> Objects.equals(o.getVrID(), rule.getVerifiRuleVersionID()))
        .toList();
outData.setUseNodeList(toOrgDTOList(matched));
outData.setJoinMallList(toDTOJoinMallList(matched));   // 兼容旧字段
outData.setJoinShopList(toDTOJoinShopList(matched));   // 兼容旧字段
```

### 参考实现

- Service：`CardVoucherRuleService.getRules`、`CardVoucherRuleService.getListByIDs`
- 工具方法：`CouponBusiness.toJoinMallList` / `CouponBusiness.toJoinShopList`（entity 版本）
- Service 私有方法：`CardVoucherRuleService.toDTOJoinMallList` / `toDTOJoinShopList`（entity→DTO 拷贝包装）

### 1.2.2 入参 NodeIDList 取值逻辑

### 规则

- 入参同时存在 `NodeIDList`（新）与 `ShopID` / `MallID` / `GroupID`（旧，已 `@Deprecated`）时，按以下优先级取值，**只取第一个非空/非零来源**：
  1. `NodeIDList` 非空 → 直接使用；
  2. `ShopID > 0` → `[ShopID]`；
  3. `MallID > 0` → `[MallID]`；
  4. `GroupID > 0` → `[GroupID]`；
  5. 都没有 → 空集合（Service 层据此决定是否带 NodeID 过滤条件）。
- **不合并多来源**：`ShopID` / `MallID` / `GroupID` 本质是同一节点树的细粒度→粗粒度层级，调用方传参时只需按最细粒度向上取值即可（传了 ShopID 就不再要 MallID/GroupID），没必要把多个层级合并进同一个 NodeIDList。

### 关键代码

```java
// mc-cardvoucher-repository / CouponBusiness.java
public static List<Long> buildNodeIDList(List<Long> nodeIDList, long shopID, long mallID, long groupID) {
    if (nodeIDList != null && !nodeIDList.isEmpty()) return nodeIDList;
    if (shopID > 0) return List.of(shopID);
    if (mallID > 0) return List.of(mallID);
    if (groupID > 0) return List.of(groupID);
    return new ArrayList<>();
}
```

### 参考实现

- 工具方法：`CouponBusiness.buildNodeIDList`
- 调用方：`CardVoucherRuleService.getRules`（将 `buildNodeIDList` 结果作为 NodeIDList 传入 XML mapper 的 EXISTS 子查询过滤条件）

---

## 2. 表迁移：旧表 → V2 表对照

查询数据时一律使用 V2 版实体和仓储，旧版仓储不再新增方法。

| 旧实体 | 旧仓储 | V2 实体 | V2 仓储 | 说明 |
|--------|--------|---------|---------|------|
| `CardVoucherInfo` | `CardVoucherInfoRepository` | `CardVoucherInfoV2` | `CardVoucherInfoV2Repository` | 券主表，V2 增加节点冗余字段 |
| `CouponAffiliate` | `CouponAffiliateRepository` | `CouponAffiliateV2` | `CouponAffiliateV2Repository` | 券附属模板表，表名相同但实体类不同 |
| `VerificationRule` | `VerificationRuleRepository` | `CardVoucherRuleOrg` | `CardVoucherRuleOrgRepository` | 核销方规则从独立表改为组织架构节点表 |

### 改造要点

- **仓储方法签名**：V2 仓储方法入参中的 `mallID` 一律替换为 `nodeID` 或 `nodeIDList`。
- **Service 层调用**：注入 V2 仓储（如 `couponV2Repo`、`couponAffiliateV2Repo`、`cardVoucherRuleOrgRepo`），不再调用旧仓储。
- **MapStruct 映射**：如果 `CouponMapping` 中已有旧实体的映射方法，需新增 V2 实体的重载方法（方法名相同，参数类型不同）。
- **字段差异**：V2 实体可能缺少旧实体的部分字段（如 `CardVoucherInfoV2` 无 `mallID`、`verification`、`operatorMallName` 等），Service 层赋值时需移除 V2 中不存在的字段。

### 参考实现

- `CouponInfoService.getCouponInfo` — 使用 `couponV2Repo.getInfo` + `couponAffiliateV2Repo.getByCouponID` + `cardVoucherRuleOrgRepo.getListByVrID`
- `CouponInfoService.getUserAppointCouponList_Lapp` — 使用 `couponV2Repo.getListByUserAndIDs` + `couponAffiliateV2Repo.getListByCouponIDs` + `cardVoucherRuleOrgRepo.getListByVrIDs`

---

## 3. NodeID 查询：必须关联 CardVoucherRuleOrg 表

### 规则

- `CardVoucherInfoV2` 表按 NodeID 查询时，一律通过 `EXISTS` 子查询关联 `coupon.CardVoucherRuleOrg` 表，不能直接用 `mallID` 过滤。
- 关联条件：`CardVoucherRuleOrg.VrID = CardVoucherInfoV2.VerifiRuleVersionID` AND `OrgType = 2`（可核销方）AND `Selected = 1`（用户真实选择的节点）AND `NodeID = ?`。
- 涉及多表关联的查询一律写到 XML mapper 中（`src/main/resources/mapper/*.xml`），不在 Java default 方法中拼接 SQL。

### XML mapper 示例

```xml
<select id="getListByUserAndIDsByNodeID" resultMap="mybatis-plus_CardVoucherInfoV2">
    SELECT cvi.ID, cvi.CVRID, cvi.CouponCenterRuleID,
           cvi.BussinessID, cvi.Name, cvi.VCode,
           cvi.EnableTime, cvi.OverdueTime,
           cvi.Type, cvi.UseState, cvi.State,
           cvi.OperatorTime, cvi.PlatformType,
           cvi.VerifiRuleVersionID
    FROM CardVoucherInfoV2 cvi
    WHERE cvi.UserID = #{userID}
      AND cvi.ID IN
      <foreach collection="ids" item="id" open="(" separator="," close=")">
          #{id}
      </foreach>
      AND EXISTS (
          SELECT 1 FROM coupon.CardVoucherRuleOrg cvro
          WHERE cvro.VrID = cvi.VerifiRuleVersionID
            AND cvro.OrgType = 2
            AND cvro.Selected = 1
            AND cvro.NodeID = #{nodeID}
      )
</select>
```

### XML mapper 返回字段规范

- XML mapper 中的 `SELECT` 语句**不能写 `SELECT *`**，必须根据原版仓储方法（`CardVoucherInfoRepository`）中对应方法的 `.select()` 字段列表，逐字段映射到 V2 表的列名。
- V2 表与旧表的列名差异需注意替换，例如旧表 `CardVoucherRuleID` 在 V2 表中列名为 `CVRID`。
- 同时移除 V2 表中不存在的字段（如 `Verification`、`IsCompensation`、`IsCompenScale`、`PutInCouponManageID` 等）。

### 仓储层写法

- 仓储接口中声明 XML mapper 方法（带 `@Param`）。
- `default` 方法包装：做参数校验 + 调用 XML mapper 方法 + 处理券过期状态（`handleCoupon` / `handleCouponList`）。
- `default` 方法中的普通单参数不需要 `@Param`，只有 XML mapper 方法需要。

### 参考实现

- `CardVoucherInfoV2Repository.getListByUserAndIDs` — 单个 nodeID，XML mapper 实现
- `CardVoucherInfoV2Repository.getInfo` / `getInfoByNodeIDs` — nodeIDList，XML mapper 实现
- XML mapper：`src/main/resources/mapper/CardVoucherInfoMapper.xml`（namespace 指向 `CardVoucherInfoV2Repository`）

---

## 4. CardVoucherRuleOrg 查询规范

### 规则

- 查询可核销方组织架构节点时，必须带 `OrgType = 2` 和 `Selected = true` 两个条件。
- 批量查询方法 `getListByVrIDs` 与单条查询方法 `getListByVrID` 都遵循此规则。

### 参考实现

- `CardVoucherRuleOrgRepository.getListByVrID` — 单个 vrID 查询
- `CardVoucherRuleOrgRepository.getListByVrIDs` — 批量 vrID 查询

---

## 5. PutInCouponManage 表废弃：PICMID 实际使用 CVRID

### 规则

- `PutInCouponManage` 表（投放管理表）已废弃，不再查询该表。
- 所有入参和回参中的 `PICMID` 或 `PICMIDList` 字段，其实际含义变为 `CVRID`（券模板ID）的值，不再代表投放ID。
- **入参字段**：在 `@ApiModelProperty` 的 value 中注明"原投放ID已废弃，实际传入券模板ID（CVRID）的值"。
- **回参字段**：在 `@ApiModelProperty` 的 value 中注明"原投放ID已废弃，实际返回券模板ID（CVRID）的值"。
- **入参处理**：Service 层接收 `PICMID` / `PICMIDList` 后，直接当作 `CVRID` / `CVRIDList` 使用，不再通过 `PutInCouponManage` 表做 ID 转换。
- **回参赋值**：Service 层不再从 `PutInCouponManage` 实体取值赋给 `PICMID`，改为直接使用 `CVRID` 的值赋给 `PICMID`。
- **仓储调用**：不再注入和调用 `PutInCouponManageRepository`，所有投放相关的库存、领取数量等逻辑已移除或迁移。
- **强关联表同步废弃**：与 `PutInCouponManage` 强关联的以下表也一并废弃，不再查询和注入对应仓储：
  - `EDGetCouponRecord`（每日领取记录）
  - `UserEDGetCouponRecord`（用户每日领取记录）
  - `UserGetCouponRecord`（用户领取记录）

### 参考实现

- `GetRuleInfoService.getCouponRuleList` — 已移除 `PutInCouponManage` 表查询逻辑（picmIDList/picmList 和 stock info backfill）
