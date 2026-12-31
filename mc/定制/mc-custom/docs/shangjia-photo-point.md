# 尚嘉中心拍照积分业务文档

## 业务背景

尚嘉中心（SJZX）是 Mallcoo 平台下的商场定制项目。拍照积分功能是尚嘉中心的一项 C 端功能：用户在商场消费后，通过小程序上传购物小票、凭证或发票等照片，系统据此给予积分奖励。

后台管理员可以为不同的商户（门店）配置拍照积分规则，指定用户上传哪类凭证是必传的、以及每类凭证最多允许上传几张。C 端小程序在展示"拍照积分"入口时，会先查询当前商户（或全局）的配置，据此渲染上传表单（哪些项目必填、张数限制等）。

**核心诉求：**
- 管理员按商户粒度配置拍照积分规则（小票/凭证/发票三类，分别控制是否必传及张数上限）
- 若某商户无专属配置，则回退到全局配置（`ShopId=0`）
- 若全局配置也不存在，则默认三类均为必传
- 支持操作日志记录，每次变更自动写入 `Logs` 字段

---

## 涉及模块

| 模块 | 路径 | 说明 |
|------|------|------|
| MP 端 Controller | `mc-custom-host-mp` → `ShangJiaMpController` | 后台管理接口，路径前缀 `/ShangJia` |
| C 端 Controller | `mc-custom-host-api` → `ShangJiaController` | 小程序接口，路径前缀 `/ShangJia` |
| MP 端 Service | `mc-custom-mpcore` → `ShangJiaService` | 拍照积分配置的 CRUD 逻辑 |
| C 端 Service | `mc-custom-core` → `ShangJiaService` | C 端查询配置逻辑（含回退策略） |
| 实体 | `mc-custom-pojo` → `SJPhotoPointConfig` | MongoDB 集合 `SJPhotoPointConfig` |
| MP 端请求 DTO | `mc-custom-mpcontract` → `AddPhotoPointConfigRequest` | 保存配置的请求体 |
| MP 端请求 DTO | `mc-custom-mpcontract` → `PhotoPointConfigListRequest` | 列表查询的请求体 |
| MP 端响应 DTO | `mc-custom-mpcontract` → `PhotoPointConfigListResponse` | 列表响应体 |
| C 端响应 DTO | `mc-custom-contract` → `PhotoPointConfigResponse` | C 端查询响应体 |
| 权限点 | `PermissionList.shangjia_PhotoPointConfig` = `"SJ_PhotoPointConfig"` | 配置管理权限 |

---

## 数据实体

### SJPhotoPointConfig（拍照积分配置）

MongoDB 集合 `SJPhotoPointConfig`，继承 `BaseMallIdEntity`（含 `MallID`、`id`、`IsDel`、`CreateTime`、`UpdateTime` 等公共字段）。

| 字段（MongoDB） | Java 属性 | 类型 | 含义 |
|----------------|-----------|------|------|
| `ShopId` | `shopId` | `Long` | 商户 ID；`0` 表示全局默认配置 |
| `ShopName` | `shopName` | `String` | 商户名称（`ShopId=0` 时为 `"全局配置"`） |
| `SmallTicket` | `smallTicket` | `Boolean` | 小票是否必传 |
| `SmallTicketLimt` | `smallTicketLimt` | `Integer` | 小票最大上传张数（仅 `SmallTicket=true` 时有意义） |
| `Voucher` | `voucher` | `Boolean` | 凭证是否必传 |
| `VoucherLimt` | `voucherLimt` | `Integer` | 凭证最大上传张数 |
| `Other` | `other` | `Boolean` | 发票/其他凭证是否必传 |
| `OtherLimt` | `otherLimt` | `Integer` | 发票/其他凭证最大上传张数 |
| `Logs` | `logs` | `List<OperateLog>` | 操作变更日志列表，最新记录在头部 |

> `OperateLog` 结构：`{操作人ID, 操作人姓名, 操作时间, 变更描述}`

#### 变更日志自动记录规则

实体 setter 中内置了 diff 逻辑：

| 字段变更 | 日志内容示例 |
|----------|-------------|
| `shopName` 变更 | `商户修改为：XXX` |
| `smallTicket` 变更 | `小票修改为：必传` / `小票修改为：非必传` |
| `smallTicketLimt` 变更 | `小票上传数量修改为：3` |
| `voucher` 变更 | `凭证修改为：必传` / `凭证修改为：非必传` |
| `voucherLimt` 变更 | `凭证上传数量修改为：5` |
| `other` 变更 | `发票/其他凭证修改为：必传` / `发票/其他凭证修改为：非必传` |
| `otherLimt` 变更 | `发票其他凭证上传数量修改为：2` |
| 新建配置 | `创建配置` |

---

## 实体关联关系

```
SJPhotoPointConfig（拍照积分配置，N:1 商场）
  ├─ MallID → 商场（来自 BaseMallIdEntity，标识所属商场）
  └─ ShopId → 商户（0 表示全局配置，非 0 表示商户专属配置）

查询优先级（C 端 getShopConfig）：
  商户专属配置（ShopId=传入id）
    → 全局配置（ShopId=0）
    → 硬编码默认值（三类全必传，无张数限制）
```

---

## MP 端接口清单

路径前缀：`/ShangJia`，权限点：`SJ_PhotoPointConfig`

| 接口 | 权限点 | 功能 |
|------|--------|------|
| `POST /savePhotoPointConfig` | `shangjia_PhotoPointConfig` | 新增或更新拍照积分配置 |
| `POST /delPhotoPointConfig` | `shangjia_PhotoPointConfig` | 删除拍照积分配置 |
| `POST /photoPointConfigList` | `shangjia_PhotoPointConfig` | 分页查询配置列表 |

---

## C 端接口清单

路径前缀：`/ShangJia`，无需登录

| 接口 | 认证 | 功能 |
|------|------|------|
| `POST /getShopConfig` | 无需登录 | 查询指定商户的拍照积分配置 |

---

## 核心业务逻辑

### 1. 保存配置（savePhotoPointConfig）

```
请求参数：AddPhotoPointConfigRequest（继承 IdRequest，含 mallID）
  ├─ Id > 0 → 更新已有配置
  └─ Id <= 0 → 新增配置

校验规则（validate() 方法中）：
  - shopId 为空或 0 → 自动设为 0，shopName 设为 "全局配置"
  - smallTicket=true 时，smallTicketLimt 必须 > 0
  - voucher=true 时，voucherLimt 必须 > 0
  - other=true 时，otherLimt 必须 > 0

重复性校验（Service 层，仅新增时）：
  - 同一 mallID + ShopId 已存在配置 → 抛出 BizException: "该商户已存在拍照积分配置"

操作日志：
  1. 若为更新，先从 DB 加载原始数据（entity.CreateEntity(true)）
  2. clearChangeLog() 清空变更缓冲
  3. BeanUtils.copyProperties 写入新值（触发 setter 中的 diff 记录）
  4. 若 changeLog 非空 → 在 Logs 列表头部插入新日志条目
  5. 若为新建，changeLog 固定为 "创建配置"
```

### 2. 删除配置（delPhotoPointConfig）

```
请求参数：IdRequest（含 mallID 和配置 id）
逻辑：调用基类 del()，软删除（IsDel=true）
```

### 3. 查询配置列表（photoPointConfigList）

```
请求参数：PhotoPointConfigListRequest（含 mallID、shopId 过滤条件，分页参数）
逻辑：
  - 若 request.id 不为 null → 按 ShopId 精确过滤
  - 若 request.id 为 null  → 过滤掉全局配置（ShopId != 0），仅返回商户专属配置
返回：Pager<PhotoPointConfigListResponse>，包含配置详情及 Logs 操作日志
```

### 4. C 端查询配置（getShopConfig）

```
请求参数：IdRequest（id = 商户 ShopId，mallID）
回退策略（三级优先级）：
  1. 先查 ShopId=传入id 的专属配置
  2. 查不到 → 查 ShopId=0 的全局配置
  3. 全局也查不到 → 返回硬编码默认值（三类均 true，无张数设置）
返回：PhotoPointConfigResponse（不含 Logs，仅配置字段）
```

---

## 请求/响应 DTO 说明

### AddPhotoPointConfigRequest（保存请求）

| 字段 | 类型 | 说明 |
|------|------|------|
| `id` | `long` | 配置 ID（继承自 IdRequest）；0 或负数表示新增 |
| `mallID` | `Long` | 商场 ID（继承自 BaseMallIDRequest） |
| `shopId` | `Long` | 商户 ID；null 或 0 自动处理为全局配置 |
| `shopName` | `String` | 商户名称 |
| `smallTicket` | `Boolean` | 小票是否必传 |
| `smallTicketLimt` | `Integer` | 小票张数上限 |
| `voucher` | `Boolean` | 凭证是否必传 |
| `voucherLimt` | `Integer` | 凭证张数上限 |
| `other` | `Boolean` | 发票/其他凭证是否必传 |
| `otherLimt` | `Integer` | 发票/其他凭证张数上限 |

### PhotoPointConfigListResponse（列表响应项）

与保存请求字段相同，额外包含 `logs: List<OperateLog>`，用于在管理后台展示变更历史。

### PhotoPointConfigResponse（C 端响应）

与配置字段相同，**不含** `logs`，面向小程序前端渲染上传表单使用。

---

## 关键设计说明

**ShopId=0 的全局配置**
系统设计了一个特殊的 `ShopId=0` 记录作为全局兜底配置。当某商户没有专属配置时，C 端会自动回退到此全局配置。若全局配置也不存在，则由代码层面的硬编码默认值兜底（三类凭证均设为必传）。

**列表接口的过滤差异**
MP 端列表接口（`photoPointConfigList`）在不传 shopId 参数时，会主动过滤掉 `ShopId=0` 的全局配置（`ShopId != 0`），使管理员看到的是各商户专属配置列表。全局配置需单独操作（传 id=0 查询）。

**操作日志内置于 Setter**
变更日志的生成逻辑被封装在实体的各个 setter 方法中，通过比较新旧值自动拼接日志文本，避免 Service 层手动维护 diff。日志以头插方式追加到 `Logs` 列表，最新记录在最前面。

**与停车积分抵扣的关系**
拍照积分（`SJPhotoPointConfig`）和停车积分抵扣（`ParkPointDeductionRule` / `ParkPointDeductionRecord`）是 `ShangJiaMpController` 中两个相对独立的业务模块，共用同一 Controller 和 Service。拍照积分侧重于"上传凭证的表单校验规则配置"，停车积分侧重于"车牌绑定后的到店停车费用抵扣"。两者共享商场（MallID）维度的数据隔离，但业务逻辑完全独立。

---

## 外部依赖

拍照积分功能本身**无外部服务依赖**，仅操作 MongoDB（`SJPhotoPointConfig` 集合）。

权限控制依赖：

| 依赖 | 说明 |
|------|------|
| `@CheckPermission(shangjia_PhotoPointConfig)` | 权限点 `SJ_PhotoPointConfig`，管理员需具备此权限才能访问配置 CRUD 接口 |

---

## 完整的 ShangJiaMpController 功能概览

`ShangJiaMpController` 包含尚嘉中心后台所有管理接口，拍照积分只是其中一个业务模块：

| 业务模块 | 权限点前缀 | 主要接口 |
|---------|-----------|---------|
| 积分抵扣规则 | `shangjia_PointRule*` | 规则列表、新增/修改规则、修改状态 |
| 车牌绑定管理 | `shangjia_PlateNo*` | 车牌列表、解绑、管理员绑定、导出、配置管理 |
| 用户车牌禁用 | `shangjia_PlateNo_Unbind` | 用户绑定列表、禁用车牌 |
| **拍照积分配置** | `shangjia_PhotoPointConfig` | 配置新增/修改、删除、列表 |
| 券作废 | `shangjia_CancelByVCode` / `shangjia_CancelList` | 查券信息、作废券、作废记录列表 |
| 内部数据刷新 | 无权限点 | 导入历史车牌、更新车牌大小写、复制车牌记录等 |