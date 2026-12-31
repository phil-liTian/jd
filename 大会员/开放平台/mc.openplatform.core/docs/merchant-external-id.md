# 商户外部 ID（ThirdPartyShopCode / DevShopID）说明

> 项目：`mc.openplatform.core`  
> 创建时间：2026-08-13  
> 数据来源：MongoDB 集合 `ThirdPartyShopCode`  
> 管理端：`Mc.OpenPlatform.MP.WebSite`（`/ThirdParty/ShopCodeManage`）  
> 内部服务：`Mc.Openplatform.Service.WebApi`（`Third/v1/*`、`Developers/*`）  
> 开放消费：`Mc.OpenPlatform.ClientApp.WebApi`（入参 `DevShopID`）

---

## 一、背景

第三方系统（开发者 App、停车/券/CRM 平台等）有自己的商户编号，猫酷有自己的 `ShopID`。开放平台用 **商户外部 ID 映射表** 把两边对上。

开放 API 多数商户相关接口支持三种标识 **三选一**：

| 开放入参 | 含义 | 落在哪 |
|----------|------|--------|
| `McShopID` / `ShopID` | 猫酷商户 ID | 商场 **`Shop.ID`**（Mongo `_id`） |
| `CrmShopID` | 商场 CRM 商户编号 | 商场 **`Shop.ShopCode`** |
| `DevShopID` | 开发者侧商户编号（即「外部 ID」） | **不在 Shop 表**，在 **`ThirdPartyShopCode.ThirdPartyCode`**，用 `ShopID` 关联 `Shop.ID` |

未导入映射时，传 `DevShopID` 无法解析到猫酷商户，接口会失败（常见文案：「开发者商户ID错误」）。

相关设计（导入去重 / 冻结商户搜索）：[shopcode-import-dedup-and-frozen-search-design.md](./superpowers/specs/2026-07-08-shopcode-import-dedup-and-frozen-search-design.md)。

---

## 二、核心概念

### 2.1 实体 `ThirdPartyShopCode`

定义：`Mc.OpenPlatform.Entity/ThirdParty/ThirdPartyShopCode.cs`

| 字段 | 含义 |
|------|------|
| `ID` | 主键 |
| `MallID` | 商场 ID |
| `ShopID` | 猫酷商户 ID |
| `IsInline` | `true` 内联（绑开发者）；`false` 外联（绑第三方平台类型） |
| `DevID` | 开发者 ID（内联专用，对应 `DeveloperInfo._id`） |
| `TPSTID` | 第三方系统类型 ID（外联专用，对应 `ThirdPartySysType._id`） |
| `ThirdPartyCode` | **外部 ID**（开发者/平台侧的商户编号） |
| `IsDel` | 软删 |

两种绑定：

```
内联：MallID + DevID  + ThirdPartyCode  → ShopID
外联：MallID + TPSTID + ThirdPartyCode  → ShopID
```

约束（业务上）：**同一开发者/平台下，一个外部 ID 只能关联一个商户**。同一商户可挂多个外部 ID。

### 2.2 字段命名陷阱（必读）

同一概念在不同层名字不同；导入 Excel 的列名与实体字段还对不上。

| 场景 | 「外部 ID」叫什么 | 「三方（开发者/平台）ID」叫什么 |
|------|-------------------|--------------------------------|
| Excel 导入列 | **外部 ID** → DTO `ExternalID` | **第三方 ID** → DTO `ThirdPartyCode` |
| 实体 `ThirdPartyShopCode` | **`ThirdPartyCode`** | `DevID` 或 `TPSTID` |
| 开放 API 入参 | **`DevShopID`** | 鉴权上下文里的 `DevID` |
| Service `Third/v1` 入参 | `TPSCCode` / `ThirdPartyCode` / `ShopCode`（出参） | `TPSTID` / `TPSID` / `DevID` |
| MP 后台列表出参 | `ThirdPartyCode` | `DevID` + `DevName`，或 `TPSTID` + `TPSTName` |

导入 DTO（`ThirdPartyShopCodeImport`）：

- `ThirdPartyCode` = Excel「第三方 ID」（开发者 ID 或平台类型 ID）
- `ExternalID` = Excel「外部 ID」→ 落库后写入实体的 `ThirdPartyCode`

不要把导入 DTO 的 `ThirdPartyCode` 当成外部 ID。

### 2.3 与商场 `Shop` 表字段对照

商场商户实体：`Mc.Mall.Entity.Shop`（包 `Mc.Mall.SPEntity`，集合一般即 `Shop`）。

| 开放 / 映射侧 | Shop 字段 | 说明 |
|---------------|-----------|------|
| `McShopID` | **`ID`** | 主键 `_id` |
| `CrmShopID` | **`ShopCode`** | 注释「商家编号」；`Shop/v2/Add` 里用入参 `CrmShopID` 写入；`Update/ByID` 里用入参 `ShopCode` 更新 |
| **外部 ID / `DevShopID`** | **无对应字段** | 存在开放平台集合 `ThirdPartyShopCode`：`ThirdPartyCode` + `ShopID`(=`Shop.ID`) + `DevID`/`TPSTID` |
| `MainShopID`（`Shop/v2` 入参） | **`MainID`** | 「主数据系统商家 id」，**不是**开放平台外部 ID |
| — | `RefID` | 「关联 ID」，开放商户外部 ID 流程未使用 |

关系示意：

```
Shop（商场库）                          ThirdPartyShopCode（开放平台库）
┌─────────────────────┐                 ┌──────────────────────────────┐
│ ID          ← McShopID                │ ShopID  ───────────► Shop.ID │
│ ShopCode    ← CrmShopID               │ ThirdPartyCode ← DevShopID   │
│ MainID      ← MainShopID（主数据）     │ DevID / TPSTID / IsInline     │
│ Name / ...                            │ MallID                       │
└─────────────────────┘                 └──────────────────────────────┘
```

因此：在商场后台打开某商户，**看不到**开放平台外部 ID；要到 MP「商户外部 ID 关联」或查 `ThirdPartyShopCode`。`Shop.ShopCode` 对的是 CRM 编号，不要当成 `DevShopID`。

### 2.4 调用关系

```
MP 后台 ShopCodeManage / Excel 导入 / 定制站点 Developers/*
        │  CRUD
        ▼
Mongo: ThirdPartyShopCode
        ▲
        │ 查询 / 写入
Service.WebApi  Third/v1/*  ← 内部系统（经 Service.Client）
        ▲
        │ Get(mallID, devID, devShopID)
ClientApp 开放 API：McShopID / CrmShopID / DevShopID 三选一解析
```

解析优先级（`ShopService.GetShopID`）：

1. 有 `McShopID` → 查猫酷商户（需 `Status == Normal`）
2. 否则有 `CrmShopID` → 按 CRM `ShopCode` 查
3. 否则有 `DevShopID` + 当前 `DevID` → 查 `ThirdPartyShopCode`，取出 `ShopID`
4. 都失败 → 返回 `0`

---

## 三、MP 后台管理接口

页面：`/ThirdParty/ShopCodeManage/?mallID={mallID}&groupID={groupID}`  
测试示例：`https://open.mp-t.mallcoo.cn/ThirdParty/ShopCodeManage/?mallID=10008&groupID=4`

权限（`PermissionList`，SiteID=18）：

| 权限点 | 含义 |
|--------|------|
| `sp_ThirdPartyShopCodeList` | 列表 |
| `sp_ThirdPartyShopCodeEdit` | 编辑 |
| `sp_ThirdPartyShopCodeBatchEdit` | 批量编辑 |

> 已赋权限仍提示「登录超时或没有此权限」时，优先强刷 / 清缓存 / 无痕窗口（前端页面缓存），再核 CMS。

Controller：`Mc.OpenPlatform.MP.WebSite/Areas/API/Controllers/ThirdPartyController.cs`  
路由前缀：`/API/ThirdParty/{Action}`（Area=`API`）  
前端：`wwwroot/assets/scripts/ThirdParty/shopCodeManage.js`

### 3.1 接口一览

| 方法 | 路径 | 作用 |
|------|------|------|
| POST | `/API/ThirdParty/GetThirdPartyShopCodePageList_MP/` | 分页列表 |
| POST | `/API/ThirdParty/AddThirdPartyShopCode/` | 新增 |
| POST | `/API/ThirdParty/UpdateThirdPartyShopCode/` | 单条修改 |
| POST | `/API/ThirdParty/UpdateAllThirdPartyShopCode/` | 批量修改（后端已提供；当前列表页 JS 未直接调用） |
| POST | `/API/ThirdParty/DeleteThirdPartyShopCode/` | 单条删除 |
| POST | `/API/ThirdParty/DeleteAllThirdPartyShopCode/` | 按条件批量删除 |
| POST | `/API/ThirdParty/GetListExist/` | 新增/修改前判重 |
| POST | `/API/ThirdParty/GetDeveloperInfoList/` | 内联：开发者下拉 |
| POST | `/API/ThirdParty/GetThirdPartySysType/` | 外联：三方类型下拉 |

### 3.2 列表查询注意

- 筛商户请传 **`McShopID`**，不要传 `ShopID`。  
  鉴权 Filter 会按 `ShopID` 校验店铺上下文，冻结/删除商户会被拦。Controller 内若 `McShopID > 0 && ShopID <= 0`，会把 `McShopID` 赋给 `ShopID` 再查库。
- 内联：`IsInline=1` + `DevID`；外联：`IsInline=2` + `TPSTID`。
- 外部 ID 筛选用 `ThirdPartyCode`。

列表出参模型：`GetThirdPartyShopCodeListModel`（含 `ShopName`、`DevName` / `TPSTName`、`ThirdPartyCode` 等）。

### 3.3 新增/修改入参要点

`GetThirdPartyShopCodeListParam`：

| 字段 | 说明 |
|------|------|
| `MallID` | 商场 |
| `ShopID` | 猫酷商户 |
| `IsInline` | `"1"` 开发者 / `"2"` 平台 |
| `DevID` | 内联必填 |
| `TPSTID` | 外联必填 |
| `ThirdPartyCode` | **外部 ID**（此处已是实体语义） |
| `ID` | 修改时必填 |

页面在提交前会调 `GetListExist` 做「外部 ID 是否已绑别的商户」校验。

---

## 四、Excel 导入

页面：`/ThirdParty/ImportShopCode`  
接口：`POST /Import/ImportThirdPartyShopCode?mallID={mallID}`  
实现：`Mc.OpenPlatform.MP.WebSite/Controllers/ImportController.cs`  
模板：`~/Templet/ThirdPartyShopCodeTemplet.xlsx`（下载名「商户外部ID导入模板.xlsx」）

### 4.1 列映射

| Excel 列 | 导入 DTO | 落库 |
|----------|----------|------|
| 商户 ID | `ShopID` | `ThirdPartyShopCode.ShopID` |
| 商户名称 | `ShopName` | 仅展示/校验辅助 |
| 第三方类型 | `Type` | `"开发者"` → `IsInline=true`；`"平台"` → `IsInline=false` |
| 第三方 ID | `ThirdPartyCode` | 开发者 → `DevID`；平台 → `TPSTID` |
| 第三方名称 | `ThirdPartyName` | 仅展示 |
| **外部 ID** | `ExternalID` | **`ThirdPartyShopCode.ThirdPartyCode`** |

### 4.2 校验与去重

1. 字段校验：MallID、商户 ID 格式与存在性、类型 ∈ {开发者, 平台}、第三方 ID 存在、外部 ID 非空。  
2. **文件内**按 `[第三方ID + 外部ID]` 判重：保留首条，其余报错 `三方 id+外部 id 重复，请重新导入`。  
3. **库内**：该开发者/平台下，外部 ID 已关联**其他**商户 → `此开发者的外部ID已关联其他商户。`  
4. 同商户 + 同外部 ID 已存在 → 计为更新（`updateCount++`），**当前更新分支已注释，不会真正 Update**。  
5. 否则 `AddThirdPartyShopCode`。

返回 JSON 大意：

```json
{
  "Code": 1,
  "Message": "成功",
  "data": [ /* 错误行，含 ErrorReason */ ],
  "ocount": 0,
  "rpeatCount": 0,
  "errCount": 0,
  "suCount": 0,
  "addCount": 0,
  "updateCount": 0
}
```

无数据文件：`Code=614`，`Message=上传的文件没有数据`。

---

## 五、Service 内部接口（`Third/v1`）

面向内部系统，做 **外部 ID ↔ 猫酷 ShopID** 互查与写入。

Controller：`Mc.Openplatform.Service.WebApi/Area/User/Controllers/V1/ThirdPartyController.cs`  
业务：`Mc.OpenPlatform.Service/ThirdParty/ThirdPartyShopService.cs`  
客户端封装：`Mc.OpenPlatform.Service.Client/APIUrl.cs`、`APIClient` / `APIClientAsync`

统一前缀：`Third/v1/`，均为 **POST**。

### 5.1 外部 ID → 猫酷 ShopID

#### `Third/v1/GetShopID/ByThirdCode`

按当前 App 所属开发者 + 外部编号，查猫酷 `ShopID`。

| 入参 | 必填 | 说明 |
|------|------|------|
| `AppID` | 与 PublicKey 二选一 | 应用 ID |
| `PublicKey` | 与 AppID 二选一 | 公钥（可解析出 App） |
| `TPSCCode` | 是 | 第三方商户外部编号 |

流程：解析 App → `MallID` + `DeveloperInfoID` → `ThirdPartyShopCode.Get(mallID, devID, TPSCCode)` → 返回 `ShopID`。

失败常见：公钥错误/过期、App 不存在/未开始/已过期、映射不存在（`DataIsNull`）。

#### `Third/v1/GetShopID/ByThirdCodeAndTPSID`

外联场景：商场 + 平台类型 + 外部编号 → `ShopID`。

| 入参 | 必填 | 说明 |
|------|------|------|
| `MallID` | 是 | 商场 |
| `TPSID` | 是 | 第三方平台类型 ID（即 `TPSTID`） |
| `ThirdPartyCode` | 是 | 外部 ID |

#### `Third/v1/GetShopIDList/ByThird`

按平台列出该商场全部映射。

| 入参 | 说明 |
|------|------|
| `MallID` | 商场 |
| `TPSTID` | 第三方平台 ID |

出参：`List<{ ShopID, ShopCode }>`，其中 `ShopCode` = 外部 ID。

#### `Third/v1/GetShopIDList/ByThirdAndCode`

按平台 + 外部编号查询，**可跨商场**。

| 入参 | 说明 |
|------|------|
| `TPSTID` | 平台 ID |
| `ThirdPartyCode` | 外部 ID |

出参：`List<{ ShopID, ShopCode, MallID }>`。

> 入参 DTO 里 `ThirdPartyCode` 的 XML 注释误写成「商场 ID」，以字段名为准。

### 5.2 猫酷 ShopID → 外部 ID

#### `Third/v1/GetThirdCode/ByShopID`

| 入参 | 说明 |
|------|------|
| `MallID` | 商场 |
| `ShopID` | 猫酷商户 |
| `ThirdType` | `1` 开发者（`DevID` 必传）；`2` 平台（`TPSTID` 必传） |
| `DevID` | 开发者 |
| `TPSTID` | 平台类型 |

出参：`List<{ ShopID, ShopCode }>`。

#### `Third/v1/GetThirdCode/ByMultiShopIDs`

同上，`ShopIDs: List<long>` 批量。

#### `Third/v1/GetThirdShopList/ByShopID`

返回该商户在本商场下的**全部**映射（不限单一开发者/平台）。

| 入参 | 说明 |
|------|------|
| `MallID` | 商场 |
| `ShopID` | 猫酷商户 |

出参：

- `ThirdDevList`：`{ DevID, DevShopID }`（内联）
- `ThirdPlatformList`：`{ PtfID, PtfShopID }`（外联）

### 5.3 三码互转 / 写入 / 辅助

#### `Third/v1/GetShopInfo`

`McShopID` / `CrmShopID` / `DevShopID` 三选一，再带上 `MallID` + `DevID`。

出参 `ShopInfoModel`：

| 字段 | 说明 |
|------|------|
| `McShopID` | 猫酷商户 ID |
| `CrmShopID` | CRM 编号 |
| `DevShopIDList` | 该开发者下的外部 ID 列表 |

#### `Third/v1/AddThirdPartyShopCode`

程序化新增映射。

| 入参 | 说明 |
|------|------|
| `MallID` | 商场 |
| `ShopID` | 猫酷商户 |
| `ThirdPartyType` | `"1"` 开发者 / `"2"` 平台 |
| `ThirdPartyID` | 开发者 ID（可转 long）或平台类型 ID |
| `ThirdPartyCode` | **外部 ID** |

已存在冲突时失败，文案类似：`该平台或开发者已与({ShopID})关联外部ID:{code}，无法再次关联到别的商户...`。

#### `Third/v1/GetThirdPartyInfoList`

入参仅 `MallID`。返回该商场开发者列表 + 全量第三方系统类型（录入辅助，不是映射本身）。

---

## 六、定制站点接口（`Developers/*`）

Controller：`Mc.Openplatform.Service.WebApi/Area/Custom/Controllers/DevelopersController.cs`  
逻辑与 MP 后台 CRUD 同类，操作人写死为「定制站点」（`UpdateID/CreateID=1234`）。

| 路径 | 作用 |
|------|------|
| `POST Developers/AddThirdPartyShopCode` | 新增 |
| `POST Developers/UpdateThirdPartyShopCode` | 修改 |
| `POST Developers/DeleteThirdPartyShopCode` | 删除 |
| `POST Developers/GetListExist` | 判重 |
| `POST Developers/GetDeveloperInfoList` | 开发者列表 |

（同 Controller 还有会员通 `AddApp` / `EditApp`，与商户外部 ID 无关。）

---

## 七、开放 API 如何消费外部 ID

ClientApp 不单独提供「查外部 ID」的对外接口，而是在各业务接口入参里收 `DevShopID`，内部解析。

核心实现：

- V1：`Mc.OpenPlatform.ClientApp.Service/Shop/ShopService.cs` → `GetShopID(...)`
- V2：`Mc.OpenPlatform.ClientApp.Service/Shop/ShopServiceV2.cs` → `GetShopID(...)`（逻辑相同）
- 部分券接口直接 `ThirdPartyShopCodeService.Get(mallID, devID, devShopID)`

网关入口示例：`https://openapi10.mallcoo.cn/{ApiUrl}`（由 `ApiConfig` 转发到 ClientApp.WebApi）。代码路由为小写 `v2`，网关上常见写成 `V2`，一般大小写不敏感。

典型错误码（`ClientCode`）：

| Code | 枚举 | 文案 |
|------|------|------|
| 20 | `ShopDataIsNull` | 商家不存在或已冻结 |
| 21 | `ShopIsNull` | 商家不存在 |
| 22 | `ShopIsFreezed` | 商家已冻结 |
| 30023 | `McShopIDError` | 猫酷商户ID错误 |
| 30024 | `CrmShopIDError` | CRM商户ID错误 |
| 30025 | `DevShopIDError` | 开发者商户ID错误 |

### 7.1 `Shop/v1` 与 `Shop/v2` 的 `Update/ByID`

| 项 | V1 | V2 |
|----|----|----|
| 对外 URL | `https://openapi10.mallcoo.cn/Shop/V1/Update/ByID/` | `https://openapi10.mallcoo.cn/Shop/V2/Update/ByID/` |
| 代码路由 | `Shop/v1/Update/ByID` | `Shop/v2/Update/ByID` |
| Controller | `ShopController.UpdateShopField` | `ShopV2Controller.UpdateShopField` |
| Service | `ShopService.UpdateShopField` | `ShopServiceV2.UpdateShopField` |
| 入参 | `V1.UpdateShopFieldParam` | `V2.UpdateShopFieldParam` |
| 可更新 Shop 字段 | 仅 `Name`、`ShopCode`、`Area` | `Name`、`SecondaryName`、`PinYin`、业态、`ShopType`/`ShopMode`/`Status`、`Area`、`Desc`、`Address`、`Logo`/`Photo`、`ShopFloorList`、`TelphoneList`、`BusinessHours`、`BlockID`、`MainShopID`→`MainID`、`ShopCode`、`OpStatus` |
| 出参 | 无 Data，成功即 `Code=1` | `ShopFieldReturnModel`：`McShopID` + `CrmShopID` |
| 下游 | 商场 `UpdateShopField` | 商场 `UpdateShopFieldV2` |

定位规则 **V1 / V2 相同**（三选一，按顺序）：

| 优先级 | 入参 | 解析 |
|--------|------|------|
| 1 | `McShopID` | 调商场 `GetShopInfo`，要求 `Status == Normal` |
| 2 | `CrmShopID` | 按 CRM `ShopCode` 查，同样要求 Normal |
| 3 | `DevShopID` | `ThirdPartyShopCode.Get(MallID, 当前App的DevID, DevShopID)` → `ShopID`（**不校验**商户冻结状态） |

三个都空 → 参数错误。解析结果 `shopId == 0` → `ShopDataIsNull`（商家不存在或已冻结）。

注意：若同时传了 `McShopID` 且该商户已冻结，第 1 步失败后会继续尝试 `CrmShopID` / `DevShopID`。只传冻结的 `McShopID`、没有另外两个，就会报 `ShopDataIsNull`。

#### 会不会写「商户外部 ID」列表？

**不会。** V1 / V2 的 `Update/ByID` 对 `ThirdPartyShopCode` **只读、不写**：

| 动作 | V1 `Update/ByID` | V2 `Update/ByID` | V2 `Add` |
|------|------------------|------------------|----------|
| 用 `DevShopID` 查已有映射 | 会（可选） | 会（可选） | 会（判重） |
| **插入** `ThirdPartyShopCode` | **否** | **否** | **是**（`AddDevShop`，内联） |
| 更新 / 删除映射 | 否 | 否 | 否 |
| 更新商场 `Shop` 属性 | 是（3 个字段） | 是（字段更全） | 新建 `Shop` |

因此：

- 只调 `Update/ByID`（无论 V1 还是 V2），**MP「商户外部 ID 关联」列表不会多出记录**。
- 传了 `DevShopID` 但映射不存在 → 解析失败 `ShopDataIsNull`，**不会顺手建映射**。
- 只传 `McShopID` / `CrmShopID` → 与外部 ID **完全无关**，只改 `Shop` 表。

开放侧**唯一会自动插入外部商户列表**的商户接口是 **`POST Shop/v2/Add`**：`DevShopID` 必填，新建猫酷商户后 `tpscRep.AddDevShop(...)`，创建人「开放平台接口」，`IsInline=true`。同一开发者下外部 ID 已存在 → `开发者商家ID(外部ID)已存在`。V1 **没有** Add。

`Shop/v1/Update`（批量同步，不是 ByID）按 `ShopList[].ID` 直接更商场商户，同样**不碰** `ThirdPartyShopCode`。

若商户已在猫酷存在、只缺映射，应走 MP「商户外部 ID 关联」或 `Third/v1/AddThirdPartyShopCode`，不要用 `Shop/v2/Add`（会再新建一家商户）。

同组查询：`Shop/v1/GetDetail`、`Shop/v2/GetDetail` 也是三选一定位，只读，不写映射。V2 详情对冻结返回 `ShopIsFreezed`，删除/不存在返回 `ShopIsNull`。

### 7.2 其它主要使用面（ClientApp.WebApi）

不穷举每个 Action，按域归类：

| 域 | 控制器（示例） | 用法 |
|----|----------------|------|
| 商户 | `Shop/v1`、`Shop/v2` | 见 7.1；另有 V1 `GetActList` 等 |
| 消费 | `Consume/v1`、`Consume/v2` | 消费上报等 |
| 退货 | `Return/v1` | 多处 `GetShopID` |
| 积分 | `Score`、`Score/v2`、`User/Score` | 扣减/记录；商户扣减时三选一 |
| 券 | `Coupon/v1`、`Customization/Coupon` | `DevShopID` 无效 → `DevShopIDError` |
| POS | `Pay/Pos` | `ShopValidate(DevShopID)` |
| 小程序 | `MpOAuth` 等 | 回填 `result.Data.DevShopID = third.ThirdPartyCode` |

**要点**：合作方要用自己的商户号调开放接口，必须先有映射（MP 导入 / `Shop/v2/Add` / `Third/v1/AddThirdPartyShopCode`），且绑定的是**当前调用 App 所属开发者**（内联）。

---

## 八、排查清单

开放接口报「开发者商户ID错误」/「商家不存在或已冻结」或解析 ShopID=0：

1. MP `ShopCodeManage` 是否已有该商场 + 该开发者 + 该外部 ID 的记录；或是否曾用 `Shop/v2/Add` 建过。  
2. 绑定类型是否为「开发者」（内联），`DevID` 是否等于当前 App 的开发者。  
3. Excel 是否把「第三方 ID」和「外部 ID」填反（最常见）。  
4. 商户是否冻结/删除：`GetShopID`（含 `Shop/v2/Update/ByID`）走 `McShopID`/`CrmShopID` 时要求 `Status == Normal`；走 `DevShopID` 只查映射表，不校验商户状态。  
5. `Shop/v2/Update/ByID` 本身**不会建映射**；没有记录时不要指望只传 `DevShopID` 就能更新。  
6. 导入时「同商户同外部 ID」只计更新、**不会改库**；若期望覆盖，需在页面上手动修改或删除后重导。

MP 列表页「有权限仍进不去」：先强刷 / 清缓存 / 无痕，再核 CMS `sp_ThirdPartyShopCode*`（SiteID=18）。

---

## 九、关键代码索引

| 职责 | 路径 |
|------|------|
| 实体 | `Mc.OpenPlatform.Entity/ThirdParty/ThirdPartyShopCode.cs` |
| MP 页面 | `Mc.OpenPlatform.MP.WebSite/Controllers/ThirdPartyController.cs`（`ShopCodeManage`） |
| MP API | `Mc.OpenPlatform.MP.WebSite/Areas/API/Controllers/ThirdPartyController.cs` |
| MP 导入 | `Mc.OpenPlatform.MP.WebSite/Controllers/ImportController.cs` |
| MP 前端 | `wwwroot/assets/scripts/ThirdParty/shopCodeManage.js`、`ImportShopCode.js` |
| MP Service | `Mc.OpenPlatform.MP.Service/ThirdParty/ThirdPartyShopCodeService.cs` |
| Service API | `Mc.Openplatform.Service.WebApi/Area/User/Controllers/V1/ThirdPartyController.cs` |
| Service 业务 | `Mc.OpenPlatform.Service/ThirdParty/ThirdPartyShopService.cs` |
| 定制站点 | `Mc.Openplatform.Service.WebApi/Area/Custom/Controllers/DevelopersController.cs` |
| 内部 Client | `Mc.OpenPlatform.Service.Client/APIUrl.cs` |
| 开放解析 V1 | `Mc.OpenPlatform.ClientApp.Service/Shop/ShopService.cs` |
| 开放商户 V2（Add / Update/ByID / GetDetail） | `Mc.OpenPlatform.ClientApp.WebApi/Area/Shop/Controllers/V2/ShopV2Controller.cs`、`.../Service/Shop/ShopServiceV2.cs` |
| ClientApp 映射仓储 | `Mc.OpenPlatform.ClientApp.Repository/ThirdParty/ThirdPartyShopCodeRepository.cs`（含 `AddDevShop`） |
| 权限枚举 | `Mc.OpenPlatform.MP.WebSite/Core/PermissionList.cs` |
