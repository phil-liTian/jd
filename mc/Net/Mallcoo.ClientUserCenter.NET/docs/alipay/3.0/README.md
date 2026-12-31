# 支付宝 3.0 后台卡配置整体架构说明

> 代码入口：[`AliPayController`](../../../source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/AliPayController.cs)
> 所属项目：`Mc.ClientUser.MP.WebSite`（.NET 6 MVC）
> 说明：本文描述的是**CMS 后台运营配置**（配置入口在管理系统内），非 C 端用户侧页面。

## 1. 功能范围

支付宝 3.0 由**两个后台配置页面**组成，两个页面共用同一份 Mongo 配置实体 `AliPayCRMConfig`（以 `MallID` 为唯一维度），通过页面顶部 tab 互相跳转：

| # | 后台页面 | Action | 视图 | 前端脚本 |
|---|---|---|---|---|
| 1 | 后台开卡配置 | [`AliPayOpenCardConfig()`](../../../source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/AliPayController.cs:404) | `Views/AliPay/AliPayOpenCardConfig.cshtml` | `wwwroot/assets/scripts/alipay/alipayopencardconfig.js` |
| 2 | 后台卡详情页配置（口碑卡相关配置） | [`AliPayMemberCardConfig()`](../../../source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/AliPayController.cs:101) | `Views/AliPay/AliPayMemberCardConfig.cshtml` | `wwwroot/assets/scripts/alipay/alipaymembercardconfig.js` |

两个后台页面均受权限 `PermissionList.AliPayMemberCardConfig`（查看）/ `PermissionList.AliPayMemberCardConfigEdit`（编辑）控制，控制器整体带 `[CheckMaint("XTSCOMS")]`、`[MallPermission]`。

## 2. 参与的表（MongoDB 集合）

| 集合 / 实体 | 库 | 归属服务 | 在本功能中的作用 |
|---|---|---|---|
| `AliPayCRMConfig`（`Mc.ClientUser.Entity.AliPay.AliPayCRMConfig`） | `SP_UserCenter` | ClientUser | **核心配置表**，商场维度唯一一行，承载开卡跳转、开卡组件字段、卡详情页展示配置及三个功能列表 |
| `MemberCardConfig`（`Mc.ClientUser.Entity.MemberCardConfig`） | `SP_UserCenter` | ClientUser | 会员卡（卡样）配置。本功能只读取 `MallID` 匹配且 `Status == Normal` 的记录，用于：① 推送口碑通知 ② 判断哪些卡需要设置支付宝模板ID |
| `MemberCardConfigSNS`（`Mc.ClientUser.Entity.MemberCardConfigSNS`） | `SP_UserCenter` | ClientUser | **卡样 ↔ 第三方平台关联表**，`SNSType == AliPay` 时其 `RefID` 即支付宝卡模板ID，是开卡表单字段推送的 `template_id` 来源 |
| `MallConfig`（`Mc.Mall.Entity`） | 商城库 | Mall | 只读，后台页面用于展示商场名称等基础信息 |
| `SysfunctionRes`（`Mc.Mall.Entity.SysfunctionRes`） | 商城库 | Mall | **不落 ClientUser 库**。三个功能列表（自定义入口/卡行动点/外部权益）的“打开内容”都指向商城的系统功能资源配置，ClientUser 只保存其 `SysfunctionResID` 快照 |

### 2.1 关联关系

```mermaid
graph TB
    A[AliPayCRMConfig<br/>MallID 唯一] -->|1:N SysFunctionResList| B[SysFunctionRes 内嵌快照]
    A -->|1:N SysFunctionResActionList| C[SysFunctionRes 内嵌快照]
    A -->|1:N SysFunctionResPrivilegeList| D[SysFunctionResPrivilege 内嵌快照]
    B -->|SysfunctionResID| E[(SysfunctionRes<br/>商城库·真实资源)]
    C -->|SysfunctionResID| E
    D -->|SysfunctionResID| E
    A -->|MallID| F[MemberCardConfig<br/>会员卡配置]
    F -->|MemberCardConfigID| G[MemberCardConfigSNS<br/>SNSType=AliPay<br/>RefID=支付宝模板ID]
    A -->|MallID| H[MallConfig<br/>商城配置·只读]
    G -->|template_id| I[支付宝开放平台<br/>开卡表单模板]
```

要点：
- `AliPayCRMConfig` 内的三个列表是**快照**，只存 `SysfunctionResID / Name / ResDesc`（权益额外存描述与起止时间）。真实的“打开内容”配置存放在商城服务的 `SysfunctionRes`，保存时通过 `Mc.Mall.Client.APIClient.UpdateSysfunctionRes` 写入，再把返回的新 ID 回填。
- `MemberCardConfigSNS.RefID` 是唯一与支付宝开放平台真正打通的凭据字段，对应 `bizContent.template_id`。
- `AliPayCRMConfig.MallID` 与 `MemberCardConfig.MallID` **没有外键约束**，靠运行时按 `MallID` 查询关联。

## 3. 字段语义（AliPayCRMConfig）

见 [`AliPayCRMConfig.cs`](../../../source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCRMConfig.cs)。

| 字段 | 类型 | 所属后台页 | 语义 |
|---|---|---|---|
| [`ID`](../../../source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCRMConfig.cs:20) | long | 两页隐藏域 | 自增主键；`ID == 0` 表示新增，`> 0` 表示更新 |
| [`MallID`](../../../source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCRMConfig.cs:26) | long | 两页隐藏域 | 商场ID，同时是权限校验入参 |
| [`CardNoShowWays`](../../../source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCRMConfig.cs:31) | int | 详情页 | 卡号展示方式：1=二维码，2=条形码 |
| [`IsDiyCardTitile`](../../../source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCRMConfig.cs:41) / [`DiyCardTitle`](../../../source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCRMConfig.cs:36) | bool / string | 详情页 | 卡 Title 名称：false=用卡等级，true=自定义（≤10 字） |
| [`IsShowInfoBar`](../../../source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCRMConfig.cs:46) | bool | 详情页 | 是否展示信息栏 |
| [`InfoShowContent`](../../../source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCRMConfig.cs:51) | List\<int\> | 详情页 | 信息栏展示内容：1=等级，2=积分；未勾选则不写入 |
| [`SysFunctionResList`](../../../source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCRMConfig.cs:56) | List\<SysFunctionRes\> | 详情页 | 自定义入口列表，顺序即页面展示顺序 |
| [`SysFunctionResActionList`](../../../source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCRMConfig.cs:61) | List\<SysFunctionRes\> | 详情页 | 卡行动点列表（按钮），顺序即展示顺序 |
| [`SysFunctionResPrivilegeList`](../../../source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCRMConfig.cs:66) | List\<SysFunctionResPrivilege\> | 详情页 | 外部权益列表，口碑卡详情页按 `PrivilegeStartTime` 由近到远排序 |
| [`IsDefaultRedirect`](../../../source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCRMConfig.cs:72) | bool | — | 2020-09-28 弃用，代码中写操作已注释 |
| [`KouBeiOpenCardRedirect`](../../../source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCRMConfig.cs:76) | enum | 开卡页 | 口碑开卡完成跳转页类型：1=卡列表，2=卡详情，3=自定义链接 |
| [`RedirectUrl`](../../../source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCRMConfig.cs:81) | string | 开卡页 | 口碑跳转自定义地址（`KouBeiOpenCardRedirect == 3` 时有意义） |
| [`IsCloudMallDefaultRedirect`](../../../source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCRMConfig.cs:90) | bool | — | 2020-09-28 弃用 |
| [`CloudMallOpenCardRedirect`](../../../source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCRMConfig.cs:94) | enum | 开卡页 | 支付宝云 mall(H5) 开卡完成跳转页类型 |
| [`CloudMallRedirectUrl`](../../../source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCRMConfig.cs:99) | string | 开卡页 | 云 mall 跳转自定义地址 |
| [`AliPayOpenCardFieldList`](../../../source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/AliPay/AliPayCRMConfig.cs:104) | List\<AliPayOpenCardFieldConfig\> | 开卡页 | 开卡组件字段配置，元素含 `Field`、`IsOpenCard`（是否出现在开卡表单）、`IsMust`（是否必填） |
| `CreatorID/Creator/CreateTime/UpdatorID/Updator/UpdateTime` | — | — | 审计字段 |

### 3.1 枚举

| 枚举 | 值 | 说明 |
|---|---|---|
| [`AliPayOpenCardRedirectType`](../../../source/Mc.ClientUser.Shared/Mc.ClientUser.Enum/AliPayOpenCardRedirectType.cs) | 1 CardList / 2 CardDetail / 3 DiyUrl | 开卡完成跳转类型 |
| [`AliPayOpenCardField`](../../../source/Mc.ClientUser.Shared/Mc.ClientUser.Enum/AliPayOpenCardField.cs) | Mobile / Gender / UserName / IDNum / Birthday / Address / Email | 开卡字段（注意：源码声明顺序为 Mobile, Gender, UserName, IDNum, Birthday, Address, Email，**Birthday 与 IDNum 的枚举值顺序与直觉不同**，落库前务必按 name 而非序号理解） |
| `SNSType` | AliPay 等 | 第三方平台类型 |

## 4. 整体操作链路

两条写入链路彼此独立，互不触发，仅在“推送口碑/支付宝”这一步共用下游服务：

```mermaid
graph TB
    subgraph 后台开卡配置页
        A1[AliPayOpenCardConfig 读取] --> A2[AliPayOpenCardConfigDoEdit 保存]
        A2 --> A3[DoEditAlipayTemplateID 保存模板ID]
    end
    subgraph 后台卡详情页配置页
        B1[AliPayMemberCardConfig 读取] --> B2[AliPayCRMConfigDoEdit 保存]
    end
    A2 --> N1[MemberCardConfigNotify Act=2]
    A2 --> N2[CardFormTemplateSet 开卡表单字段]
    B2 --> N1
    B2 --> N3[AliPayMemberBenefit 权益同步]
  A3 --> DB[(MemberCardConfigSNS)]
    A2 --> DB
    B2 --> DB
```

### 4.1 读取链路

| 后台页面 | 读取内容 |
|---|---|
| 后台开卡配置 | `AliPayCRMConfig(MallID)`、`MallConfig(MallID)`、`MemberCardConfig(MallID, Status=Normal)` 按 `CardLevel` 升序、`MemberCardConfigSNS(MallID + MemberCardConfigID ∈ 上一步, SNSType=AliPay)` |
| 后台卡详情页配置 | `AliPayCRMConfig(MallID)`；权限标记写入 `ViewBag` 供视图控制“保存”按钮显隐 |

### 4.2 写入链路

- **后台开卡配置保存**：写 `AliPayCRMConfig`（跳转配置 + 开卡字段） → 逐张会员卡推送口碑通知 → 按 `MemberCardConfigSNS.RefID` 推送支付宝开卡表单字段。详见 [`02-后台开卡配置.md`](02-后台开卡配置.md)。
- **支付宝卡模板ID保存**：新增/更新 `MemberCardConfigSNS`。详见 [`02-后台开卡配置.md`](02-后台开卡配置.md#4-支付宝卡模板iddoeditalipaytemplateid)。
- **后台卡详情页配置保存**：先同步商城 `SysfunctionRes`，再落 `AliPayCRMConfig`，最后推送口碑 + 权益。详见 [`03-后台卡详情页配置.md`](03-后台卡详情页配置.md)。

## 5. 外部依赖

| 依赖 | 调用点 | 用途 |
|---|---|---|
| `Mc.Mall.Client.APIClient.UpdateSysfunctionRes` | 详情页保存 | 写入/更新“打开内容”资源，返回新 ID 列表 |
| `Mc.ClientUser.Service.Client.APIClient.MemberCardConfigNotifyAsync` | 两页保存 | `Act = 2`，通知口碑卡配置变更，触发下游同步 |
| `Mc.ClientUser.Service.Client.APIClient.AliPayMemberBenefitAsync` | 详情页保存 | 同步外部权益列表（仅在口碑通知成功后调用） |
| `Mc.OPService.Client.APIClient.CardFormTemplateSetAsync` | 开卡页保存 | 设置支付宝开卡表单模板的必填/选填字段 |
| `AliPayCRMConfigRepo.UpdateAsync` | 两页保存 | 带 `BzLogAdviceAsync`（`BzType=9`，`DBName=SP_UserCenter`），写操作日志；更新前会 `ToBsonDocument()` 快照用于差异对比 |

## 6. 关键设计特征与风险提示

1. **快照 + 外部真实资源双写**：三个功能列表先在商城服务落库拿到 `SysfunctionResID`，再写自身配置。若商城 API 返回 `Code != 1`，接口直接返回失败，**此时配置表尚未写入**，但商城侧可能已部分成功（同一请求内批量提交，非事务）。
2. **推送下游全部 `try { } catch { }` 静默吞异常**：口碑通知、权益同步、开卡表单推送失败都不会让接口返回错误，页面仍提示“保存成功”，需要靠日志排查。
3. **下游遍历粒度**：推送口碑是按该商场下**每张 `Status=Normal` 的会员卡**逐张调用，会员卡多时接口耗时线性增长。
4. **模板ID与表单字段的耦合**：`AliPayOpenCardConfigDoEdit` 中的开卡字段推送**依赖 `MemberCardConfigSNS` 已存在且 RefID 非空**；若先保存字段配置、后填模板ID，字段不会即时下发，需再次保存开卡配置页。
5. **废弃字段**：`IsDefaultRedirect`、`IsCloudMallDefaultRedirect` 均已在 2020-09-28 弃用，页面与保存逻辑中相关代码已注释，仅保留实体兼容历史数据。