# 券模板领域知识库（COUPON_TEMPLATE_KNOWLEDGE_BASE）

> 主称谓：券模板（CardVoucherRule，代码内亦称 Rule/CVR）、集团券模板（GroupRule）、券中心（CouponCenter，公司级券平台冗余存储）。
> 文档定位：券模板域的领域知识、代码入口、表结构、业务规则与隐性约束的权威源。
> 覆盖范围：商场层券模板、集团层券模板、集团券模板分配至商场、券模板审核、券模板批量导入导出、选用模板库、券中心冗余模板同步、商户适用与领券规则中与模板配置相关的部分。
> 不覆盖范围：发券执行流程（发券域 `docs/COUPON_SEND_KNOWLEDGE_BASE.md`）、券明细存储与查询（券明细域 `docs/COUPON_INFO_KNOWLEDGE_BASE.md`）、核销（核销域 `docs/COUPON_VERIFICATION_KNOWLEDGE_BASE.md`）、导出下载中心（导出域）。
> 遗留代码提示：`Mc.CardVoucher.Service`（旧内部API）与 `*.HostWins`（.NET 4.5 Windows服务）已废弃，不是活跃入口。

---

## §0 目录索引表

| 章节 | 内容 |
|---|---|
| §1 | 业务背景与核心概念 |
| §1.5 | 架构概览（mermaid 分层调用链） |
| §2 | 核心流程/状态机（创建、审核、激活、停用、删除、投放锁定） |
| §2.5 | 物理路径速查 |
| §3 | 代码入口索引（Controller / Service / Repository / Business / 实体枚举） |
| §4 | 表与字段入口索引（CardVoucherRule 主表逐字段 + 券中心关联表） |
| §5 | 流程/组件/任务/MQ 入口索引 |
| §6 | 核心业务规则与隐性约束 |
| §7 | 常见易忽略条件与验证路径 |
| §8 | 关联文档 |
| §9 | 覆盖度与待补充项 |

---

## §1 业务背景与核心概念

Mallcoo 商场系统的「券」体系由**券模板**（配置态）和**券明细**（发放态）组成。券模板是券的配置模板，定义了券的类型（代金/折扣/兑换/优惠/停车/团购/入场）、面额规则、有效期规则、库存、核销方（商场核销/商户核销）、适用商户、展示样式、跳转按钮等全部配置。发券、核销等运行时流程均读取券模板配置来执行。

### 1.1 层级模型（LevelType）

券模板分三层，同一张 Mongo `CardVoucherRule` 表通过 `LevelType` 区分：

| 层级 | 枚举值 | MallID / GroupID / ShopID 语义 | 创建入口 |
|---|---|---|---|
| 商场券 | LevelType.Mall = 1 | MallID 有值 | `CardVoucherController.CardVoucherAdd()` |
| 集团券 | LevelType.Group = 2 | GroupID 有值 | `GroupRuleController.CardVoucherAdd()` |
| 商户券 | LevelType.Shop = 3 | ShopID 有值 | API `ShopRuleController.AddRule()` |

集团券模板可**分配（Distribution）**到旗下商场，在商场侧生成一条新模板（`CreateLevelType = Distribution`），通过 `GroupRuleID`/`GroupRuleNo` 关联回集团模板；商户券模板可**赠与（Bestowal）**给商场，生成模板的 `ShopRuleID`/`ShopRuleNo` 关联商户模板。

### 1.2 双库模型（本库 + 券中心冗余）

- 本库：Mongo `Coupon` 库（连接串键 `MongoDB_MP_Coupon`），存 `CardVoucherRule` 主表。
- 券中心：Mongo `CouponCenter` 库（连接串键 `MongoDB_CouponCenter`），公司级券平台。模板保存时会冗余写一张 `CouponRule` 表（`SaveCCCouponRule()`，注释原话「部分线上业务还未改成使用新版投放接口」），并同步 `VerificationRule`（核销商户版本）、`CouponAffiliateV2`（附属信息，发券时用）。模板删除时物理删除券中心 `CouponRule` 冗余（`CouponRuleRepository.DeleteByPlatformID()`）。

### 1.3 核心概念速查

- **RuleNo（券模板编号）**：按主体前缀 + 主体ID + 自增序号生成（`CouponBusiness.GetCouponRuleNo()`），商场/集团/商户三种前缀互不相同，可由编号前缀反查层级（`CouponBusiness` 中按 `RULE_NO_PREFIX_*` 判断）。
- **库存双字段**：`StoreCount` 总库存、`StoreOverCount` 剩余可用库存。**两者相等视为未投放**，是整个域判断「已投放」的隐式约定（见 §6）。
- **核销方（VerificationType）**：不用核销 / 商场核销 / 商户核销；商户核销时需配置 `JoinShopList`（适用/核销商户集合，上限 1300）。
- **激活状态（ActiveStatus）**：草稿 → 已激活/已停用/已驳回，由审核流驱动（§2）。
- **V2 切换**：券明细读写已全部走 V2 表（`CouponAffiliateV2`），V1 `CouponAffiliate` 写入已去除（来源：用户补充，含【裁定】2026-09-15）。模板保存仍会写 V2 附属数据以提升发券性能。

---

## §1.5 架构概览

```mermaid
graph TD
    subgraph WebSite[MP.WebSite 表现层]
        CV[CardVoucherController<br/>商场层券模板]
        GR[GroupRuleController<br/>集团层券模板]
        GB[GroupBelongController<br/>集团券分配]
        IC[ImportController<br/>批量导入]
        SC[ShopRuleController MP<br/>商户模板查看]
        AR[AuditRuleController API<br/>模板审核]
        SR[ShopRuleController API<br/>商户模板CRUD]
        SB[ShopBestowalController API<br/>商户券赠与商场]
        SEL[SelCVRuleController<br/>选用模板库]
    end

    subgraph Service[MP.Service 服务层]
        CRS[CardVoucherRuleService<br/>模板核心服务]
        GRS[GroupRuleService<br/>集团模板校验/任务]
        GBS[GroupBelongService<br/>分配/库存调拨]
        AIS[AuditRuleService<br/>审核状态机]
        BIS[CVRBatchImportService<br/>Excel导入]
        CMS[CMSService<br/>商场/商户数据+冗余刷写]
    end

    subgraph Repository[Repository 仓储层]
        CVR[(CardVoucherRuleRepositoryAsync<br/>Coupon库 CardVoucherRule)]
        CCR[(CouponRuleRepository<br/>券中心 CouponRule)]
        VRR[(VerificationRuleRepository<br/>券中心 VerificationRule)]
        CAV2[(CouponAffiliateV2Repository<br/>券中心 CouponAffiliateV2)]
        RCNT[(RuleChangeNotifyTaskRepository<br/>券中心 RuleChangeNotifyTask)]
        SRT[(ShopRelationTaskRepository<br/>券中心 ShopRelationTask)]
        TPV[(ThirdPartyVCodeRepository<br/>第三方券码)]
    end

    CV --> CRS
    GR --> CRS
    GR --> GRS
    GB --> GBS
    IC --> BIS
    SC --> CRS
    AR --> AIS
    SR --> CRS
    SB --> CRS
    SEL --> CRS
    BIS --> CRS
    GBS --> CRS
    GBS --> CVR
    AIS --> CVR
    CRS --> CVR
    CRS --> CCR
    CRS --> VRR
    CRS --> CAV2
    CRS --> RCNT
    CRS --> SRT
    CRS --> CMS
    CRS --> TPV
```

模板保存的横向联动（`CardVoucherRuleService.Add()` / `Modify()`）：本库 `CardVoucherRule` 落库 → 券中心 `CouponRule` 冗余 Add/UpdateRedundance → `VerificationRule` 核销商户版本 → `CouponAffiliateV2` 附属信息 → （仅 Modify）`RuleChangeNotifyTask` 变更通知 + `ShopRelationTask` 商户关系任务 + `OperatingLog` 操作日志（BzLog AOP）。

---

## §2 核心流程/状态机

### 2.1 状态字段体系（真实枚举值）

模板生命周期由三组正交状态描述，**不要混用**：

| 字段 | 枚举 | 值 |
|---|---|---|
| State（数据状态） | `Mc.CardVoucher.Enum.State` | None=0, Deleted=1(删除), Freezed=2(冻结), Normal=3(正常) |
| ActiveStatus（激活状态） | `Mc.CardVoucher.Enum.ActiveStatus` | None=0, Draft=1(草稿), Activated=2(已激活), Disabled=3(已停用), Reject=4(已驳回) |
| CheckState（微信审核，实体字段已标 Obsolete） | `Mc.CardVoucher.Enum.CheckState` | None=0, Pending=1, Success=2, Failure=3, DaiTouFang=4, YiTouFang=5, WeiGuiXiaJia=6, ShenHeZhong=7, AddWXFailure=8, UpdateWXFailure=9, InventoryWXSyncFailure=10 |

注意：`Add()` 会强制 `State = State.Normal`、`WXCheckState = CheckState.Success`；`CardVoucherPage()` 查询强制 `State = State.Normal`（已删数据不出列表）。

### 2.2 创建流转

```
新增（Add，addType：1商场/2集团/3集团分配/4商家/5商家赠与）
  → State=Normal, WXCheckState=Success
  → ActiveStatus 未传(None)时默认 Activated
  → Redis 分布式锁（按主体ID）防 RuleNo 并发重复
  → RuleNo = 主体前缀+ID+自增（CouponBusiness.GetCouponRuleNo()）
  → 集团自建券回写 GroupRuleID=自身ID
  → 券中心 CouponRule 冗余 + VerificationRule + CouponAffiliateV2
```

审核开启的商场（`CouponConfigService.IsAuditShopRule()`）走草稿态：模板以 Draft 落库，等审核通过后激活。

### 2.3 审核状态机（AuditRuleService.ChangeRuleActive()）

```mermaid
stateDiagram-v2
    [*] --> Draft : 新增(审核商场)
    Draft --> Activated : 审核通过
    Draft --> Reject : 审核驳回
    Activated --> Disabled : 停用
    Disabled --> Activated : 重新激活
    Reject --> Activated : 驳回后重新提交通过
```

- 驳回前置条件：当前必须是 Draft（`rule.ActiveStatus != ActiveStatus.Draft` 则拒绝）。
- 激活前置条件：Draft 或 Disabled。
- 停用前置条件：Activated。
- 存在待处理驳回记录（`AuditRuleRecordRep.GetPending()`）时不能再次审核操作（提示「已经驳回过，无法再次操作」）。
- 每次审核写一条 `AuditRuleRecord`（仅驳回的 `IsProcessed=false` 需要后续处理）。

### 2.4 编辑与删除的投放锁定（隐式状态转移）

- **「已投放」判定**：`StoreCount != StoreOverCount`（库存被消耗）或 `picmRep.IsPutIn()`（存在投放记录）——`CardVoucherRuleService.IsPutIn()` / `CheckDeleteCVRPutIn()`。
- 已投放模板不可改 Name、StoreCount（第三方券除外）、Verification（核销方）、适用商场（集团券），由 `CheckCardVoucherRuleData()` 强制（错误码 `UpdateCommonFiledFailure`）；仓储层 `CardVoucherRuleRepository.Modify()` 同样只在未投放时才 Set Name/Verification。
- 删除前置：未投放 且（集团券）未分配过（`GetAllDistribIDByGroupRuleID()` 有值则拒绝，错误码 `DeleteCommonFiledFailure`）。删除 = 本库逻辑删（`State=Deleted`）+ 券中心 `CouponRule` **物理删**（`CouponRuleRepository.DeleteByPlatformID()`）；第三方券先逻辑删第三方券码表再删模板。
- 分配出去的模板禁止编辑：`LevelType in (Group, Shop) && CreateLevelType == Distribution` 时 `Modify()` 直接拒绝（「分配的券禁止编辑」）。

### 2.5 集团分配流程（GroupBelongService）

1. `RuleDistribSave()` → `CheckMallAddStore()` 校验分配商场合法/去重 → `CheckGroupRuleStore()` 校验集团模板状态 Normal 且剩余库存充足。
2. `AddDistrib()`：先扣集团模板可用库存（`OperatingStoreOverGount()` 负数），再逐商场：未分配过则复制模板调 `CardVoucherRuleService.Add(addType=3)`；已分配过则加库存（`OperatingStoreCount()`）。
3. 分配后的商场模板编辑走集团侧 `GroupModify()`：先 `JoinMallUpdateCheck()`（适用商场变更需已发券数量 ≤ `Max_GroupRule_Edit_JoinMall_SendCoupon_Count` 配置），再改集团模板自身，最后 `DistribModify()` 循环同步到所有分配出去的模板（并按各商场 `GetMallByID()` 重取 `MallLogo`——修复过「分配保存后 MallLogo 变 null」的 bug）。

---

## §2.5 物理路径速查

| 内容 | 路径 |
|---|---|
| 商场层券模板 Controller | `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.WebSite/Controllers/CardVoucherController.cs` |
| 集团层券模板 Controller | `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.WebSite/Controllers/GroupRuleController.cs` |
| 集团券分配 Controller | `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.WebSite/Controllers/GroupBelongController.cs` |
| 批量导入 Controller | `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.WebSite/Controllers/ImportController.cs` |
| 券模板核心 Service | `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.Service/Basic/CardVoucherRuleService.cs` |
| 集团模板 Service | `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.Service/Group/GroupRuleService.cs` |
| 集团分配 Service | `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.Service/Group/GroupBelongService.cs` |
| 审核 Service | `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.Service/Audit/AuditRuleService.cs` |
| 批量导入 Service | `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.Service/Basic/CVRBatchImportService.cs` |
| 模板主仓储 | `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.Repository/Rule/CardVoucherRuleRepository.cs` |
| 券中心模板冗余仓储 | `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.Repository/CouponCenter/CouponRuleRepository.cs` |
| 模板变更通知任务仓储 | `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.Repository/CouponCenter/RuleChangeNotifyTaskRepository.cs` |
| 券中心商户关系任务仓储 | `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.Repository/CouponCenter/ShopRelationTaskRepository.cs` |
| V2 附属表仓储 | `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.Repository/CouponCenter/CouponAffiliateV2Repository.cs` |
| 券模板实体 | `source/Mc.CardVoucher.Shared/Mc.CardVoucher.Entity/Rule/CardVoucherRule.cs` |
| 公共业务逻辑（编号/UniqueID） | `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.Business/CouponBusiness.cs` |
| MP 解决方案 | `source/Mc.CardVoucher.MP.sln` |

---

## §3 代码入口索引

### 3.1 Controller（表现层，均在 `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.WebSite/` 下）

| 入口 | 说明 |
|---|---|
| `Controllers/CardVoucherController.cs` | 商场层券模板全功能：`CardVoucherList()` 列表页、`CardVoucherEdit()` 编辑页、`CardVoucherAdd()/CardVoucherCopy()/CardVoucherModify()/CardVoucherDelete()` 增删改、`CardVoucherPage()` 分页、`OperatingCouponRuleStoreCount()/LessenStoreCount()` 库存、`JoinShopExport()` 导出适用商户、`BatchImportCVRule()` 批量导入。混有投放渠道/核销等非本域方法（属发券/核销域）。 |
| `Controllers/GroupRuleController.cs` | 集团层券模板：`CardVoucherPage()/CardVoucherAdd()/CardVoucherModify()/CardVoucherDelete()/CardVoucherCopy()`，修改走 `GroupModify()`，`IsJoinMallCanUpdate()` 查已发券数量限制。复用商场层视图 `Views/CardVoucher/CardVoucherEdit.cshtml`。 |
| `Controllers/GroupBelongController.cs` | 集团券分配管理：`ListView()` 分配列表、`RuleDistribView()/RuleDistribSave()` 分配保存、`OperatingBelongStore()` 分配库存调整。 |
| `Controllers/ImportController.cs` | 批量导入：`ImportThirdVCode()` 第三方券码导入（每批 200 条调券API）、`ImportVerifyShop()` 核销商户导入、`ImportMPPutInCouponUserInfo()`（属发券域）。 |
| `Controllers/ShopRuleController.cs` | 商户券模板只读查看页 `CardVoucherView()`，复用商场层编辑视图。 |
| `Areas/CVRuleTemp/Controllers/SelCVRuleController.cs` | 选用券模板库（选券控件）：`List()/ListMultiple()` 单/多选模板列表，支持 iframe 嵌入。 |
| `Areas/API/Controllers/AuditRuleController.cs` | 券模板审核 API：`Audit()`、`GetAuditRuleInfo()`。 |
| `Areas/API/Controllers/ShopRuleController.cs` | 商家券模板 API：`CardVoucherPage()/AddRule()/ModifyRule()/OperatingRuleStore()/GetRuleDetail()`。 |
| `Areas/API/Controllers/ShopBestowalController.cs` | 商家券赠与商场 API：`BestowalRulePage()/Bestowal()/BestowalStoreUpdate()`。 |
| `Areas/API/Controllers/RuleInfoController.cs` | 可用券模板分页 API，透传券中心 `CouponAPIClient.GetRulesAsync()`。 |

### 3.2 Service（服务层，`source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.Service/` 下）

| 入口 | 说明 |
|---|---|
| `Basic/CardVoucherRuleService.cs` | 模板域核心：`Add()`（校验+Redis锁+编号+五表联动）、`Modify()`（投放锁定校验+联动+变更通知）、`GroupModify()/DistribModify()/JoinMallUpdateCheck()`（集团侧）、`DeleteCouponRule()/DeleteGroupCouponRule()/RuleDataDelete()`（删除）、`OperatingStoreCount()/LessenStoreCount()`（库存）、`GetPageList3()`（列表分页）、私有 `SaveCCCouponRule()/UpdateCCCouponRule()/SaveJoinShopRule()/AddCouponAffiliateV2()/CheckJoinShop()/UpdateShopHasBusiness()/CheckCardVoucherRuleData()/IsPutIn()`。 |
| `Group/GroupRuleService.cs` | 单例：`IsJoinMallCanUpdate()`（已发券数量 vs 限制）、`AddJoinUpdateTask()`（适用商场变更异步任务 `RuleEditJoinPartTask`，幂等：任务存在则不再加）。 |
| `Group/GroupBelongService.cs` | 单例：`GetBelongListPage()/GetRuleDistribPage()/RuleDistribSave()/AddDistrib()/OperatingBelongStore()/BelongStoreAdd()/BelongStoreReduce()/CheckGroupRuleStore()/CheckMallAddStore()`。 |
| `Audit/AuditRuleService.cs` | 单例：`Audit()`、`ChangeRuleActive()`（状态机）、`GetAuditRuleInfo()`、`RuleCanEdit()`。 |
| `Basic/CVRBatchImportService.cs` | `BatchImport()`：Excel 两阶段导入（先全量校验后插库），行数上限 50，商户核销商户列表懒加载。 |
| `CMS/CMSService.cs` | 商场/商户数据聚合：`GetShopBaseListByIDsNormal()`（模板保存时过滤状态异常的适用商户）、`GetMallBaseInfoList()/GetMallByID()/GetGroupIDByMall()/UpdateShopHasPromotion()/UpdateShopHasGroupon()/UpdateShopHasActivity()`。 |
| `Shop/ShopRuleService.cs`、`Shop/ShopBestowalService.cs` | 商户侧模板 CRUD 与赠与（本域边缘，商户模板配置）。 |

### 3.3 Repository（仓储层，`source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.Repository/` 下）

| 入口 | 库/表 | 说明 |
|---|---|---|
| `Rule/CardVoucherRuleRepository.cs`（`CardVoucherRuleRepositoryAsync`） | Coupon / CardVoucherRule | 模板主仓储：`Add()/Modify()/GetPageList3()/GetByCVRIDAndMallID()/GetByMaxRuleNo_*/OperatingStoreCount()/OperatingStoreOverGount()/ChangeActive()/DeleteByID()/GetAllDistribByGroupRuleID()/GetBelongListPage()/GetDistribStoreByMalls()/UpdateGroupRuleIDByAdd()/UpdateToDraft()/GetBestowalPage()`。写操作均带 `BzLogAdviceAsync` AOP 操作日志。 |
| `CouponCenter/CouponRuleRepository.cs` | CouponCenter / CouponRule | 券中心冗余：`Add()/UpdateRedundance(platformID, name)/GetByPlatformID()/DeleteByPlatformID()/AutoCompleteSuggest()`。过滤条件固定 `PlatformType == 1`（猫酷券平台）。 |
| `CouponCenter/VerificationRuleRepository.cs` | CouponCenter / VerificationRule | 核销商户版本：`SaveRule()/GetByVersionID()/GetJoinMallListByIDs()`。 |
| `CouponCenter/CouponAffiliateV2Repository.cs` | CouponCenter / CouponAffiliateV2 | `CreateNewID()/Add()/GetByUniqueID()/GetPageList()/GetRuleNoList()/GetDetailByCAV2ID()`。V1 版 `CouponAffiliateRepository.cs` 内方法已全部注释（写入已去除）。 |
| `CouponCenter/RuleChangeNotifyTaskRepository.cs` | CouponCenter / RuleChangeNotifyTask | `Add(groupID, mallID, cvrID, cvrNo)`：模板变更通知任务，`TaskStatus=1` 待处理。 |
| `CouponCenter/ShopRelationTaskRepository.cs` | CouponCenter / ShopRelationTask | `Add(...)`：商户关系任务（模板适用商户变更后刷券中心投放数据的商户关系）。 |
| `Rule/ThirdPartyVCodeRepository.cs`、`Rule/PutInCouponManageRepository.cs` | Coupon / ThirdPartyVCode、PutInCouponManage | 第三方券码逻辑删（`LogicalDelete()`）；投放记录判定（`IsPutIn()`）。 |
| `Shared/ShopRepository.cs` | 商场库 / Shop | 商户基础数据。 |

### 3.4 Business / 实体 / 枚举

| 入口 | 说明 |
|---|---|
| `Mc.CardVoucher.MP.Business/CouponBusiness.cs` | `GetCouponRuleNo()` 编号生成、`PLATFORMTYPE_VALUE = 1`（猫酷券平台标识）、`GetCAEntityForSend()/GetCA2EntityForSend()/ConvertV1ToV2()/BuildUniqueId()/ComputeMD5()`（V2 唯一键）、`GetUseSpanDsc()` 有效期文案。 |
| `Mc.CardVoucher.MP.Service/Common/FieldHandle.cs` | `EntranceVoucherConvert()`：入场券强制清空有效期与时段字段；`XSSReplace()`。 |
| `Mc.CardVoucher.MP.WebSite/ControllerPublic/RuleHandle.cs` | `XSSValidate()` 模板 XSS 校验、`IsPutIn()`、`RuleInfoToShow()` 确认页转换。 |
| `Mc.CardVoucher.Shared/Mc.CardVoucher.Entity/Rule/CardVoucherRule.cs` | 模板实体（§4）。 |
| `Mc.CardVoucher.Enum`：`State.cs`、`Basic/ActiveStatus.cs`、`Basic/CheckState.cs`、`Basic/LevelType.cs`、`Basic/CreateLevelType.cs`、`Basic/CardVoucherType.cs`、`Basic/IndateType.cs`、`Basic/VerificationType.cs` | 状态与类型枚举（§2.1）。 |
| 前端辅助证据 | `MP.WebSite/Views/CardVoucher/CardVoucherList.cshtml`、`Views/CardVoucher/CardVoucherEdit.cshtml`、`Views/GroupRule/CardVoucherList.cshtml`、`wwwroot/assets/scripts/CardVoucher/CardVoucherEdit.js`、`CardVoucherList.js`、`RuleAudit.js`。 |

---

## §4 表与字段入口索引

### 4.1 主表 CardVoucherRule（Mongo `Coupon` 库，实体 `Mc.CardVoucher.Entity.Rule.CardVoucherRule`）

主键 `ID`（long 自增，`IAutoIncr<long>`，`[BsonId]`）。分组逐字段：

**标识与层级**

| 字段 | 类型 | 语义 / 改动注意 |
|---|---|---|
| ID | long | 模板ID；券中心冗余表以 `PlatformID = 模板ID` + `PlatformType=1` 关联 |
| RuleNo | string | 模板编号；前缀标识层级；**修改时强制沿用旧值**（`Modify()` 中 `cvr.RuleNo = contentAfter.RuleNo`） |
| LevelType | enum | Mall=1/Group=2/Shop=3（§1.1） |
| CreateLevelType | enum | OneSelf=1 自建 / Distribution=2 分配；分配来的模板禁止编辑 |
| GroupID / GroupRuleID / GroupRuleNo | long/string | 集团信息；仅集团券 GroupID 有值、分配至商场的券 GroupRuleID/No 有值；集团自建券 Add 后回写 `GroupRuleID = 自身ID` |
| MallID / MallName / MallLogo | long/string | 商场券或集团分配券有值；集团券 MallID=0（查询时以此区分层级，如 `GetByCVRIDAndMallID(id, 0, groupID)`） |
| ShopID / ShopRuleID / ShopRuleNo | long/string | 商户信息；商家券 ShopID 有值、商户赠与商场的券 ShopRuleID/No 有值 |

**类型与面额（按 CardVoucherType 条件生效）**

| 字段 | 类型 | 语义 / 改动注意 |
|---|---|---|
| Type | enum CardVoucherType | Vouchers=1 代金 / DiscountCoupon=2 折扣 / ExchangeVoucher=3 兑换 / Coupon=4 优惠 / ParkingTicket=5 停车 / BuyCoupons=6 团购 / EntranceVoucher=7 入场 |
| ReduceMoney | double? | 代金券减免金额【元】；代金券必填（NULL 语义 = 非代金券） |
| Deductible | double? | 代金券抵扣条件（满X元可用）；`Add()` 中 0 会转 NULL |
| DiscountAmount | double? | 折扣券折扣额度，校验 [1, 9.9] |
| InsteadMoney / InsteadTime | double / long | 停车券抵用金额【元】/抵扣时长【分钟】；至少一项 >0；金额最多 2 位小数 |
| ExchangeInfo / YouHuiInfo | string | 兑换券兑换说明 / 优惠说明 |

**展示与配置**

| 字段 | 类型 | 语义 / 改动注意 |
|---|---|---|
| Name / Subtitle / Desc | string | 名称（保存时 Trim 空格）/副标题/简介；同名字段注意券中心冗余只同步 Name |
| CoverImage / ShowType | string / enum | 封面 / 展示类型（第三方条码/二维码要求 `IsThirdVCode=true`） |
| UseDesc / OperationTips / ConsumerHotline | string | 使用须知 / 操作提示 / 客服电话；UseDesc 必填，导入时支持换行与空格 |
| JumpButton | class | 跳转按钮 `{Show, Name, SysResID}`；**每次修改都新建系统资源配置**（`HandleJumpButton()` 强制 `sysResInfo.ID=0`），避免影响已发券 |
| Color / GraphicDescList / BusineServiceList / EntranceList / IsShareLQLink / IsDonationUser / IsAllTime / WXCheckState / WXCardID / WXDeleteErrorCount / TimeBegin / TimeEnd | — | 均已 `[Obsolete]`（微信卡券体系废弃遗留），**勿在新代码使用**；Mongo 中老数据仍存在，反序列化靠 `[BsonIgnoreExtraElements]` 容错 |
| SingleCosts / Subsidy / IsCompensation / IsCompenScale | double/bool | 成本/补贴/补差开关/按比例补差 |

**有效期（三选一，IndateType 驱动）**

| 字段 | 类型 | 语义 |
|---|---|---|
| IndateType | enum | Empty 无有效期 / Fixed 固定日期 / RelativeDays 相对天数 / RelativeCycle 相对周期 |
| FixedDateBegin / FixedDateEnd | DateTime | Fixed 时用，`[BsonDateTimeOptions(Local)]` 本地时间序列化 |
| DelayEffectiveDays / DelayEffectiveTime / EffectiveDays / EffectiveTime | int/TimeSpan | RelativeDays：领取后延后 N 天生效 + 有效 N 天 |
| DateCycleType | enum | RelativeCycle：按年/月/周 |
| IsEmptyValidityDate / IsFixedDate | bool | 已 Obsolete，老数据迁移语义见注释（Empty/Fixed/RelativeDays） |
| PartTimeList / DPTList | List | 部分时段（周几）/每日可用时段 `{Week, TimeBegin, TimeEnd}`；**入场券强制清空**（`FieldHandle.EntranceVoucherConvert()`） |

**库存与核销**

| 字段 | 类型 | 语义 / 改动注意 |
|---|---|---|
| StoreCount / StoreOverCount | int | 总库存/剩余库存；`Add()` 时 `StoreOverCount=StoreCount`（第三方券 StoreCount 强制 0）；两者不等 = 已投放（隐式约定，见 §6）；库存上限 21 亿 |
| Verification | enum VerificationType | 1 不用核销 / 2 商场 / 3 商户；已投放不可改 |
| JoinMallList / JoinShopList | List | 核销商场 `{ID,Name,Logo}` / 核销商户 `{MallID,ID,Name,Logo,CompenScale,IsCompenScaleSet}`；商户上限 1300；保存时过滤状态异常商户 |
| IsPwdForVerify | bool | 核销口令验证 |
| VerifiRuleVersionID | long | 券中心核销商户版本ID（`VerificationRule` 的版本键）；分配/赠与来的模板与源模板共用版本 |
| IsAllApplyBusiness / ApplyChannelList | bool/List | 适用业务（全部 or 指定核销业务渠道） |
| IsThirdVCode | bool | 第三方自定义券码；为 true 时 StoreCount=0、可用第三方条码/二维码展示 |

**运营配置**

| 字段 | 类型 | 语义 |
|---|---|---|
| IsDonation / DonationCount | bool/int | 转赠开关/次数（开启必须 >0） |
| IsUseDist / DistKM | bool/double | 使用范围限制（距商场 X 千米内可用） |
| ActiveStatus | enum | §2.2 状态机 |
| IsExpireMsg / ExpireMsgTime | bool/class | 过期提醒 `{Ahead, NoticeTime}` |
| State | enum | 数据状态（§2.1） |
| CreateID/Name/Time、UpdateID/Name/Time | — | 审计四件套；`[BsonDateTimeOptions(Local)]`；**Modify 时 CreateID/Name 被赋值为当前操作人**（代码注释：专供操作日志使用，非真实创建人） |

### 4.2 券中心关联表（Mongo `CouponCenter` 库）

| 表 | 实体 | 用途 |
|---|---|---|
| CouponRule | `Mc.CardVoucher.Entity.CouponRule` | 模板冗余（`PlatformID`=模板ID、`PlatformType`=1 猫酷券、`ID` 直接用模板ID）；仅冗余基础字段，Name 修改时同步（`UpdateRedundance()`），删除时物理删 |
| VerificationRule | `Mc.CardVoucher.Entity.VerificationRule` | 核销商户/商场版本化存储（`SaveRule()`），`VerifiRuleVersionID` 指向其 `ID` |
| CouponAffiliateV2 | `Mc.CardVoucher.Entity.CouponAffiliateV2` | 券附属信息快照（发券用）；模板保存时按 `UniqueID`（内容 MD5，排除易变字段）幂等写入；V1 `CouponAffiliate` 已停写（来源：用户补充 + 提交 a70552a8f） |
| RuleChangeNotifyTask | `Mc.CardVoucher.Entity.RuleChangeNotifyTask` | 模板变更通知任务（`Modify()` 落一条，TaskStatus=1 待下游消费） |
| ShopRelationTask | `Mc.CardVoucher.Entity.ShopRelationTask` | 模板适用商户变更后刷投放数据商户关系的任务 |

### 4.3 其他关联表

| 表 | 说明 |
|---|---|
| ThirdPartyVCode（Coupon 库） | 第三方券码；模板删除时先逻辑删（`ThirdPartyVCodeService.LogicalDelete()`） |
| PutInCouponManage（Coupon 库） | 券投放记录；`IsPutIn()` 参与删除/编辑的投放判定 |
| AuditRuleRecord / RuleAuditModifyRecord | 审核记录 / 审核对应修改记录 |
| RuleEditJoinPartTask | 集团券适用商场变更异步刷数任务 |
| OperatingLog（BzLog） | 全部模板写操作的业务日志（AOP 自动落） |

---

## §5 流程/组件/任务/MQ 入口索引

| 类型 | 入口 | 触发时机 |
|---|---|---|
| 异步任务 | `RuleChangeNotifyTaskRepository.Add()` | 模板 `Modify()` 后落券中心通知任务，供各渠道感知模板变更 |
| 异步任务 | `ShopRelationTaskRepository.Add()` | 模板 `Modify()` 且商户核销且已有投放时（`UpdateShopHasBusiness()`），operateType=2 刷商户关系 |
| 异步任务 | `GroupRuleService.AddJoinUpdateTask()` → `RuleEditJoinPartTask` | 集团券适用商场变更（isApplyToAll），幂等（任务已存在不重复加） |
| 远程调用 | `Mc.Mall.Client.APIClient.UpdateSysfunctionRes()` | 保存/修改模板的跳转按钮配置（每次新 ID） |
| 远程调用 | `Mc.Coupon.API.Client.V1.CouponAPIClient.GetRulesAsync()` | `RuleInfoController` 可用模板查询、`ImportController.ImportThirdVCode()` 第三方券码批量新增（每批 200） |
| 远程调用 | `CMSService`（商场系统 RPC） | 商场/商户基础数据、`UpdateShopHasPromotion()/Groupon()/Activity()` 刷商户业务冗余标记 |
| Redis | `CardVoucherRule_Redis.LockeTake/LockRelease()` | 模板 Add 时按主体 ID 加分布式锁防编号并发重复；拿锁失败等待 3 秒重试一次，仍失败直接返回失败 |
| 定时刷数 | `CardVoucherRuleRepository.GetListByFlushActive()/UpdateBatchActive()/UpdateToDraft()` | 激活状态批量刷数（存量数据迁移用，调用方为后台任务，具体宿主待补充） |
| AOP | `BzLogAdviceAsync` | 模板主仓储全部写方法自动记 OperatingLog |

---

## §6 核心业务规则与隐性约束

1. **「已投放」是隐式约定而非显式状态**：`StoreCount != StoreOverCount` 即视为已投放（`CardVoucherRuleService.IsPutIn()`，代码注释原话「当总库存和可用库存相等的时候，显示为未投放」），辅以 `picmRep.IsPutIn()` 投放记录判定。编辑（`CheckCardVoucherRuleData()`）、删除（`CheckDeleteCVRPutIn()`）、列表 `isPutIn` 展示全依赖它。任何绕过 `OperatingStoreCount()` 直接改库存的代码都会误触发「已投放」锁定。**AI 易错点**。
2. **StoreCount/StoreOverCount 双字段语义**：`OperatingStoreCount()` 同增同减（总量），`OperatingStoreOverGount()` 只动剩余（分配/回收场景）；负数扣减在 filter 上带 `Gte` 库存下限保护（`CardVoucherRuleRepository.OperatingStoreCount()`）。同名字段「库存」在业务上有两种含义，调用错方法会导致总库存漂移。**AI 易错点**。
3. **多表写入无事务，靠顺序 + 物理删除兜底**：`Add()`/`Modify()` 顺序 = 本库模板 → 券中心冗余 → 核销版本 → V2 附属 →（修改时）通知任务/商户关系任务；删除时券中心 `CouponRule` 是**物理删**（`CouponRuleRepository.DeleteByPlatformID()`），而本库是逻辑删（`DeleteByID()` 置 State=Deleted）。中间步骤失败会留下不一致（如本库已删但券中心残留），无补偿机制。
4. **编号生成的并发保护是 Redis 锁而非唯一索引**：`Add()` 按「主体ID」（`GetMainBodyIDByMaxRuleNo()` 由 addType 决定取 MallID/GroupID/ShopID）加 `CardVoucherRule_Redis` 锁，锁内 `GetByMaxRuleNo_*()` 取最大编号 +1。锁等待硬编码 3 秒且只重试一次，失败静默返回空 Message 的 Failure。跨主体（集团 vs 商场）编号空间独立。
5. **JoinShopList/JoinMallList 存的是快照冗余**（名称/Logo/补差比例内嵌在模板里），商户改名/换 Logo 不会自动同步到已存模板；`Modify()` 时 `CheckJoinShop()` 只过滤**状态异常**商户（`CMSService.GetShopBaseListByIDsNormal()`），全部异常则整单拒绝；补差比例兼容逻辑：`CompenScale > 0` 视为已设置，不依赖 `IsCompenScaleSet`（字段注释原话）。
6. **入场券（EntranceVoucher）有效期字段被强制清零**（`FieldHandle.EntranceVoucherConvert()`）：IndateType=Empty、日期/天数/时段全部置 MinValue/0/None、DPTList 清空。若绕过 Service 直接仓储层写模板，入场券会残留脏有效期数据。
7. **RuleNo 不可改且编码含义固定**：`Modify()` 强制 `cvr.RuleNo = contentAfter.RuleNo`；编号前缀 → 层级（`CouponBusiness` 按 `RULE_NO_PREFIX_GROUP/SHOP/MALL` 反查 LevelType）。跨层级查询（如集团列表查分配出去的券）依赖 `GroupRuleID` 而非解析编号。
8. **集团券修改的连锁同步**：`GroupModify()` → 改集团模板 → `DistribModify()` 用**同一个 groupRule 对象循环覆盖**所有分配出去的模板（循环内改 `groupRule.ID/MallID` 指针），并按目标商场重取 `MallLogo`（修复过 MallLogo 变 null 的 bug）。适用商场变更受「已发券数量 ≤ Max_GroupRule_Edit_JoinMall_SendCoupon_Count」限制，超限拒绝变更。
9. **【AI 易错点】Modify 时 CreateID/CreateName 被覆写为当前操作人**（`CardVoucherRuleService.Modify()` 注释「此处赋值代表修改数据时的日志使用」）——数据层 Create* 不再可信为「创建人」；同理仓储 `Modify()` 的操作日志 `OperatingID` 取的是 `cvr.CreateID`。排查「谁创建的」要看 `OperatingLog` 首条 Add 记录。
10. **券中心 CouponRule 冗余的关联键是复合的**：`PlatformID`（=模板ID）+ `PlatformType`（=1 猫酷券），所有券中心读写都带 `CouponBusiness.PLATFORMTYPE_VALUE` 过滤。且冗余表 `ID` 直接复用模板 ID、仅同步 Name 一个字段（`UpdateRedundance()`），改其他展示字段不会同步到券中心。
11. **删除的前置检查有先后且集团更严**：集团券要求「未分配过（`GetAllDistribIDByGroupRuleID()` 为空）+ 未投放」；商场券只查投放。第三方券删除先逻辑删 ThirdPartyVCode（`RuleDataDelete()`），且仅 `IsThirdVCode && StoreCount > 0` 时处理。
12. **XSS 与越权在 Controller 层**：`RuleHandle.XSSValidate()` 拒绝 html/JS 标签；商场层 Add/Modify 校验 `MallID != cvr.MallID` 越权（Git 历史多次越权修复，如 c840b3f48「券模板新增/编辑 增加越权校验」）。集团层 Controller 无此 MallID 校验（集团上下文本就无 MallID）。

---

## §7 常见易忽略条件与验证路径

1. **已投放模板编辑被静默拒绝**：错误码 `UpdateCommonFiledFailure` 的 Description 文案较笼统，根因常是改了 Name/库存/核销方/适用商场（`CheckCardVoucherRuleData()`）。验证 SQL/Mongo 模板（待运行验证确认）：
   ```js
   // 判断某模板是否被视为已投放（Coupon 库）
   db.CardVoucherRule.findOne({ ID: <cvrID> }, { StoreCount: 1, StoreOverCount: 1 })
   // StoreCount != StoreOverCount ⇒ 已投放锁定
   db.PutInCouponManage.findOne({ CardVoucherRuleID: <cvrID>, State: 3 })
   ```
2. **集团券改适用商场报「已发券数量超出限制」**：限额来自 `WebConfig.Max_GroupRule_Edit_JoinMall_SendCoupon_Count`，统计范围含所有分配出去模板的发券总量（`GroupRuleService.IsJoinMallCanUpdate()`）。验证：`IsJoinMallCanUpdate()` 接口直接返回 SendCount 与 IsCanUpdate。
3. **批量导入上限 50 条**：`CVRBatchImportService.BatchImport()`（`sheet.LastRowNum - 2 > 50` 拒绝），且第 0-2 行为标题/列头/说明，数据从第 3 行（Excel 第 4 行）起。两阶段：任何行校验失败则整体不插库。
4. **导入第三方券码每批 200 条**（`ImportThirdVCode()`），总限制见券 API。
5. **编译验证**（待运行验证确认）：
   ```powershell
   dotnet build source/Mc.CardVoucher.MP.sln
   ```
6. **页面入口**（test 环境验证，本地可运行）：券模板列表 `/CardVoucher/CardVoucherList`；集团层 `/GroupRule/CardVoucherList`；分配管理 `/GroupBelong/List`。审核走 API `/API/AuditRule/Audit`。
7. **模板保存后券中心未同步排查**：确认 `CouponRuleRepository.UpdateRedundance()` 是否被异常吞掉（历史 bug：不同步 + 无错误捕获导致 500，f8230c9fd 修复）；核对 `CouponRule` 按 `PlatformID+PlatformType=1` 查询。

---

## §8 关联文档

| 域 | 文档 | 接口关系 |
|---|---|---|
| 券明细域 | `docs/COUPON_INFO_KNOWLEDGE_BASE.md` | 模板发放后产生券明细；V2 表多存储机制归该域 |
| 发券域 | `docs/COUPON_SEND_KNOWLEDGE_BASE.md` | 发券读取券模板配置（含 CouponAffiliateV2 快照） |
| 核销域 | `docs/COUPON_VERIFICATION_KNOWLEDGE_BASE.md` | 核销校验读取模板规则（Verification/JoinShopList/VerifiRuleVersionID） |

---

## §9 覆盖度与待补充项

### 覆盖度自检

- §2：三组真实状态枚举（code+含义）+ 创建/审核/投放锁定/删除流转 ✔
- §3：Controller 10 + Service 7 + Repository 8 个入口，精确到文件 ✔
- §4：主表实体逐字段（类型+语义+注意），来自 `CardVoucherRule.cs` 实读 ✔
- §6：12 条隐性约束，均附 `类名.方法名()` 证据，4 条标 AI 易错点，≥2 条来自字段语义扫描（CreateID 覆写、库存双字段、JoinShop 快照冗余、Obsolete 字段）✔
- §7：2+ 条可执行验证（dotnet build / Mongo 查询模板 / 页面入口）✔
- §1.5：mermaid 分层调用链，节点为真实类名 ✔
- §2.5：8+ 目录行，根起全路径 ✔

### Git 弱信号核实结论

| 信号 | 结论 |
|---|---|
| 模板保存与 V2 表联动 | 采信：`AddCouponAffiliateV2()` 在 Add/Modify 均调用；历史「去掉再加回」（66342915e → 11dc14cda）说明 V2 写入曾被移除后恢复（为发券性能），当前状态为**写入** |
| 删除模板同步物理删券中心冗余 | 采信：`RuleDataDelete()` → `CouponRuleRepository.DeleteByPlatformID()`（提交 0f3c74666） |
| 改名同步券中心 + 防止 500 | 采信：`UpdateCCCouponRule()` → `UpdateRedundance()`（提交 f8230c9fd） |
| 集团分配保存 MallLogo 变 null | 采信：`DistribModify()` 循环内按商场重取 `MallLogo`（`GetMallByID()`） |
| 集团层列表多次修复（简介拼接/发券业务不显示/时间范围） | 部分采信：时间范围参数已见（`CardVoucherPage()` 的 createTime/updateTime 参数）；「简介拼接/发券业务显示」具体修复点未逐笔核实（低置信，不影响当前代码事实） |
| 导入条数限制 50 + 使用须知换行空格 | 采信：`BatchImport()` 行数 50 上限实读确认（提交 19e91e2e7） |
| 「券模板修改名称时同步…增加错误捕获防止500」 | 部分采信：当前 `UpdateRedundance()` 内无显式 try/catch，500 防护由全局异常中间件（Program.cs `UseExceptionHandler`）承担；「错误捕获」体现在全局而非局部（低置信表述，机制存在） |

### 待补充项

- `RuleChangeNotifyTask` / `ShopRelationTask` / `RuleEditJoinPartTask` 三类任务的**消费方宿主**（哪个后台服务轮询处理）未在本域代码内找到，待补充（可能位于 ts-coupon* 服务）。
- `Mc.CardVoucher.MP.Service/Shop/ShopRuleService.cs`、`ShopBestowalService.cs` 仅索引未深读（商户侧模板域边缘），商户券 addType=4/5 的赠与流程细节待补充。
- 选用模板库 `SelCVRuleController` 的渠道平台（PlatformType）全量枚举与 `PlatformService` 渠道开关逻辑未深扫。
- `WXUpdateCheckStateTaskService`（微信库存同步任务）整体被注释，视为废弃，未展开。
- 【裁定】2026-09-15：券明细读写全部走 V2 表，V1 表废弃（来源：用户补充）。

### 数据库 catalog 证据（2026-09-15，test 环境 MySQL 8.0.43）

- `coupon` 库存在 `cardvoucherrule` / `cardvoucherruledraft` / `cardvoucherruleorg` / `auditrulerecord` / `putinchannel` / `putincouponmanage` 等表，字段与实体一致；`couponcenter` 库存在 `couponrule` / `rulechangenotifytask` / `shoprelationtask` / `verificationrule` 等表。
- **判定为迁移前遗留**：`CardVoucherRuleRepositoryAsync` 为 `CardVoucherBaseRepositoryAsync_Mongo` 基类，且全部 HostWeb 的 appsettings 无任何 MySQL 连接串。AI 排查数据时不要把 test MySQL 的 `coupon*` 库当作活跃读写入口。
