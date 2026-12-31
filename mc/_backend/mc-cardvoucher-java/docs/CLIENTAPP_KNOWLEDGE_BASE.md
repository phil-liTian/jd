# clientapp 领域知识库

> **业务范围**：面向 C 端用户（客户端 App）的券相关操作入口层，聚合调用 coupon-api 内部服务。  
> **不包含**：后台管理操作（→ mp 管理端域）、内部服务接口（→ coupon-api 域）、定时任务（→ taskservice/ts 域）

---

## §1 模块结构

| 子模块 | 职责 |
|--------|------|
| `mc-cardvoucher-clientapp-website` | Controller 层，暴露 HTTP 接口（REST API + 页面入口） |
| `mc-cardvoucher-clientapp-service` | Service 层，封装业务逻辑，聚合 Client 调用 |
| `mc-cardvoucher-clientapp-business` | 工具层（当前仅 MD5Business、ObjectExtensions） |
| `mc-cardvoucher-clientapp-repository` | Repository 层，直接访问 MongoDB（仅小票二维码等少数实体） |
| `mc-cardvoucher-clientapp-contractmodel` | 入参/出参 DTO，与前端约定的接口契约 |

Controller 分两类路径：
- **页面入口**（`BaseController` 子类）：路径无 `api/` 前缀，如 `sendcoupon/`、`donation/`、`smallticketqrcode/`、`template/`
- **API 接口**（`BasicApiController` → `BaseApiController` 子类）：路径以 `api/` 开头，如 `api/mycoupon`、`api/couponcheck/`、`api/couponrule/`、`api/donation/`、`api/smallticketqrcode/`、`api/couponinfo/`、`api/mall/`

---

## §2 核心状态枚举

### UseCouponState（券使用状态）
文件：`mc-cardvoucher-enum/src/main/java/com/jd/mallcoo/cardvoucher/enums/Basic/UseCouponState.java`

| code | 枚举值 | 说明 |
|------|--------|------|
| 0 | None | 无意义（序列化占位） |
| 1 | Used | 已使用 |
| 2 | Expire | 已过期 |
| 3 | Normal | 未使用（可用） |
| 4 | Donation | 转赠中 |
| 5 | GroupbuyCancel | 已作废（领取撤销） |
| 6 | Abandoned | 废弃（批量发券部分失败时，成功的那部分被废弃） |

> **注意**：`Abandoned(6)` 场景：批量发券时选择了「必须全部成功」，部分失败后，已成功的那批状态变为废弃，而非正常 Used。

### ReceiveState（领券状态）
文件：`mc-cardvoucher-enum/src/main/java/com/jd/mallcoo/cardvoucher/enums/Basic/ReceiveState.java`

| code | 枚举值 | 说明 |
|------|--------|------|
| 0 | None | 无意义（序列化占位） |
| 1 | Receive | 已领取 |
| 2 | NotReceive | 未领取 |

### JumpType（小票二维码跳转类型）
文件：`mc-cardvoucher-enum/src/main/java/com/jd/mallcoo/cardvoucher/enums/SmallTicketQrCode/JumpType.java`

| code | 枚举值 | 说明 |
|------|--------|------|
| 1 | Lottery | 抽奖 |
| 2 | GetCouponPage | 领券页面 |
| 3 | GetPointsPage | 积分领取页面 |
| 4 | Activity | 活动 |
| 5 | Preferential | 优惠 |
| 6 | Link | 外部链接 |

### DeliveryPointType（投放点类型）
文件：`mc-cardvoucher-enum/src/main/java/com/jd/mallcoo/cardvoucher/enums/SmallTicketQrCode/DeliveryPointType.java`

| code | 枚举值 | 说明 |
|------|--------|------|
| 1 | Shop | 商户投放点 |
| 2 | Mall | 商场投放点 |
| 3 | Other | 其他 |

### TemplateType（小票二维码模板类型）
文件：`mc-cardvoucher-enum/src/main/java/com/jd/mallcoo/cardvoucher/enums/SmallTicketQrCode/TemplateType.java`

| code | 枚举值 | 说明 |
|------|--------|------|
| 1 | Horizontal | 横向模板 |
| 2 | Vertical | 纵向模板 |

---

## §3 代码入口索引

### 3.1 Controller 层（入口）

所有 Controller 位于：  
`mc-cardvoucher-clientapp-website/src/main/java/com/jd/mallcoo/cardvoucher/clientapp/website/controller/`

#### 页面入口 Controller（路径无 `api/` 前缀）

| 文件 | 路径前缀 | 主要接口 | 认证要求 |
|------|----------|---------|---------|
| `SendCouponController.java` | `sendcoupon/` | `GET send` — 发券/领券页面，按 SCIID 查询券规则 | 强制登录 |
| `DonationController.java` | `donation/` | （领取转赠页面，当前方法已注释，仅保留结构） | — |
| `SmallTicketQrCodeController.java` | `smallticketqrcode/` | `GET plusbonus` — 领取积分页面；`GET pluslotterychance` — 领取抽奖机会页面 | 无 |
| `TemplateController.java` | `template/` | `POST details` — 券详情页面数据；`GET detail_lapp` — 卡券预览（按 cvrID） | 无 |

#### API Controller（路径以 `api/` 开头，位于 `controller/api/` 子目录）

| 文件 | 路径前缀 | 主要接口 | 认证要求 |
|------|----------|---------|---------|
| `MyCouponController.java` | `api/mycoupon` | 见 §3.1.1 详细说明 | 大部分强制登录 |
| `CouponCheckController.java` | `api/couponcheck/` | `POST checkUseDist` — 券与商场距离校验 | 强制登录 |
| `CouponRuleController.java` | `api/couponrule/` | `POST getRuleByPutIDs` — 按投放 ID 列表查券规则；`POST getRuleTemplate` — 券规则模板数据 | 无 |
| `CouponInfoController.java` | `api/couponinfo/` | `POST getInfoGroup` — 按发券订单/券码集合获取券信息整合 | 强制登录 |
| `DonationApiController.java` | `api/donation/` | `POST create` — 创建转赠；`POST receive` — 领取转赠；`POST getByNo` — 查转赠信息 | 强制/按需登录 |
| `SmallTicketQrCodeApiController.java` | `api/smallticketqrcode/` | `POST getSTQRCodeInfo` — 扫码后获取信息；`POST use` — 使用小票二维码 | 强制登录 |
| `MallController.java` | `api/mall/` | `POST getHasPasswordForVerify` — 查商场是否开启口令核销 | 无 |

#### §3.1.1 MyCouponController 接口明细

| 接口 | 方法 | 说明 |
|------|------|------|
| `POST getDetailByID` | `MyCouponService.getDetailByID()` | 券详情（按券 ID 或 VCode） |
| `POST getAboutToExpireCoupon` | `couponClient.getMyCouponList()` | 即将到期的券列表（searchType=1） |
| `POST getNotAboutToExpireCoupon` | `couponClient.getMyCouponList()` | 非即将到期的券列表（searchType=1） |
| `POST getAboutCoupon` | `MyCouponService.getAboutCoupon()` | 综合券包列表（仅支持按页码分页，pageType=2） |
| `POST getCouponByType` | `couponClient.getMyCouponList()` | 分类下的券列表 |
| `POST getHistoryCoupon` | `couponClient.getMyCouponList()` | 历史券（searchType=3） |
| `POST deleteCoupon` | — | 始终返回失败（券不支持删除） |
| `POST getShopByCouponID` | `couponClient.getShopByCouponID()` | 按券 ID 获取适用商户（结果去重） |
| `POST getShopByCVRID` | `couponClient.getShopByCVRID()` | 按券模板 ID 获取适用商户 |
| `POST passwordVerification` | `couponClient.passwordUse()` | 口令核销（需先验证手机号） |
| `POST checkMobileAuth` | `clientUserClient.getAuthStatusByOauthID()` | 检查用户手机号是否验证 |
| `POST getUserForOpen` | `clientUserClient.getUserForOpen()` | 领取全部券结果页用户信息 |
| `POST receiveAllCouponResult` | `catCouponClient.recieveALLCatCoupon()` | 领取全部券结果 |
| `POST receiveCouponList` | `catCouponClient.getCatCouponList()` | 领取全部券的券列表 |
| `POST getCoupon` | `mallClient.sendCouponBySCIID()` | 小票二维码领券（需先查用户信息和会员卡） |

### 3.2 Service 层

所有 Service 位于：  
`mc-cardvoucher-clientapp-service/src/main/java/com/jd/mallcoo/cardvoucher/clientapp/service/`

| 文件 | 职责 |
|------|------|
| `lapp/MyCouponService.java` | 我的券包核心逻辑：获取券详情、综合券列表、即将过期天数计算、通过 VCode 查核销方 |
| `lapp/NodeConvertService.java` | **MallID→NodeID 统一转换**（`toNodeID`/`toNodeIDList`），供各 API 在赋值 coupon-api 接口 NodeID 前调用，详见 §10 |
| `lapp/SmallTicketQrCodeService.java` | 小票二维码：扫码信息查询、使用（含积分/抽奖分支）、并发锁机制 |
| `lapp/CouponRuleService.java` | 券规则：仅保留 `getCvrInfo()` 方法，其余已注释 |
| `lapp/CouponInfoService.java` | 券信息服务（当前内容待确认） |
| `shared/MallService.java` | 商场信息获取 |
| `shared/MallConfigService.java` | 商场配置查询（含口令核销开关） |
| `objmapping/CouponMapping.java` | MapStruct 映射：coupon-api 模型 → clientapp 契约模型 |
| `objmapping/CouponDonationMapping.java` | MapStruct 映射：转赠模型转换 |

### 3.3 Repository 层

所有 Repository 位于：  
`mc-cardvoucher-clientapp-repository/src/main/java/com/jd/mallcoo/cardvoucher/clientapp/repository/`

| 文件 | 对应 MongoDB 集合 | 职责 |
|------|------------------|------|
| `smallticketqrcode/SmallTicketQrCodeRepository.java` | `SmallTicketQrCode`（coupon MongoDB） | 小票二维码规则（含投放 ID `PutInCouponManageID`） |
| `smallticketqrcode/SmallTicketQrCodeInfoRepository.java` | `SmallTicketQrCodeInfo`（coupon-ext MongoDB） | 小票二维码明细（含并发锁、领取状态） |
| `shared/MallRepository.java` | spmall MongoDB | 商场信息 |
| `shared/MallConfigRepository.java` | spmall MongoDB | 商场配置 |
| `shared/ShopRepository.java` | spmall MongoDB | 商户信息 |

---

## §4 主要数据结构与推断表结构

> 数据库为内网 MongoDB，无法直接连接，以下字段从 Repository/Entity 代码推断。

### 4.1 SmallTicketQrCode（小票二维码规则）
集合来源：`SmallTicketQrCodeRepository`（coupon MongoDB）

| 字段 | 类型 | 说明 |
|------|------|------|
| `_id` | Long | 主键 |
| `MallID` | Long | 商场 ID |
| `Name` | String | 二维码名称 |
| `JumpType` | JumpType | 跳转类型（枚举） |
| `JumpLink` | String | 跳转链接 |
| `Points` | Integer | 积分数量 |
| `EPCount` | Integer | 每人最多次数（抽奖等） |
| `EndTime` | LocalDateTime | 有效期截止时间 |
| `ThirdPartyID` | String | 第三方 ID（券 ID/抽奖 ID 等） |
| `PutInCouponManageID` | Long | **投放 ID（PutID）**，指关联的投放配置 ID |
| `State` | Integer | 状态（0=正常，3=已删除） |
| `ReplyTitle/ReplyDesc/ReplyImg` | String | 回复模板内容 |
| `TemplateContent` | Object | 模板内容（横向/纵向） |

### 4.2 SmallTicketQrCodeInfo（小票二维码明细）
集合来源：`SmallTicketQrCodeInfoRepository`（coupon-ext MongoDB）

| 字段 | 类型 | 说明 |
|------|------|------|
| `_id` | String | 主键（UUID） |
| `STQCID` | Long | 关联 SmallTicketQrCode 的 ID |
| `DPID` | Long | 投放点 ID（DeliveryPoint ID） |
| `MallID` | Long | 商场 ID |
| `QrString` | String | 二维码字符串 |
| `QrID` | String | 微信带参二维码唯一 ID |
| `ScanCodeState` | ScanCodeState | 扫码状态 |
| `ReceiveState` | ReceiveState | 领取状态（NotReceive=2 可领）|
| `ReceiveUserID` | Long | 领取用户 ID |
| `ReceiveTime` | LocalDateTime | 领取时间 |
| `ThirdPartyID` | String | 领取后回填的第三方 ID |
| `IsLock` | Boolean | 并发锁标志 |
| `LockTime` | LocalDateTime | 加锁时间（超过 6 秒自动释放） |
| `IsGeneratePDF` | Boolean | 是否已生成 PDF |
| `generateIndex` | Integer | 生成批次索引 |
| `CreateTime` | LocalDateTime | 创建时间 |

### 4.3 GetRuleByPutIDsModel（投放券规则数据模型）
文件：`mc-cardvoucher-clientapp-contractmodel/src/main/java/com/jd/mallcoo/cardvoucher/clientapp/contractmodel/dto/v1/lapp/coupon/model/GetRuleByPutIDsModel.java`

这是 clientapp 对外暴露的核心契约模型，字段极多，关键字段：

| 字段（JSON 名） | 说明 |
|----------------|------|
| `PICMID` | **投放 ID（PutID）**，即 `PutInCouponManageID` 的前端别名 |
| `CouponRuleID` | 券规则 ID |
| `RuleNo` | 券中心的卡券模板编号 |
| `Name` / `Subtitle` | 名称/副标题 |
| `Type` / `TypeDesc` | 券类型及描述 |
| `Verification` | 核销方（1=不用核销，2=商场，3=商家） |
| `StoreCount` / `StoreOverCount` | 库存总数/剩余库存 |
| `PutStoreCount` / `PutStoreOverCount` | **投放维度**的库存总数/剩余库存 |
| `EPMaxGet` / `IsEPMaxGetInfinite` | 每人最多领取数/是否无限 |
| `EDMaxGet` / `IsEDMaxGetInfinite` | 每日最多领取数/是否无限 |
| `EPEDMaxGet` / `IsEPEDMaxGetInfinite` | 每人每日最多领取数/是否无限 |
| `EPGet` / `EDGet` / `EPEDGet` | 当前用户已领取数（仅在关闭无限领取且传入用户时有值） |
| `JoinShopList` | 参与商家集合（前端展示最多 5 个，服务端已截断） |
| `JoinMallList` | 参与商场集合 |
| `DelayEffectiveDays` / `DelayEffectiveTime` | 延后生效配置 |
| `EffectiveDays` / `DateCycleType` | 相对有效期配置 |

---

## §5 PutID（投放 ID）含义说明

**PutID** 在代码中有多种名称，指向同一概念：

| 别名 | 出现位置 | 说明 |
|------|---------|------|
| `PICMID` | `GetRuleByPutIDsModel.java`、`GetRuleByPutIDsParam` | 前端/接口层别名 |
| `PutInCouponManageID` | `SmallTicketQrCodeRepository.java` | MongoDB 字段名 |
| `picmidList` | `CouponRuleController.getRuleByPutIDs()` 入参 | 入参字段名 |
| `putId` | 通用代码约定 | 常见小写驼峰形式 |

**语义**：PutID 是「投放配置 ID」，代表一次具体的「将某券规则投放到某渠道/商场/活动」的配置记录。一个券规则（CouponRuleID）可以有多个投放，每个投放有独立的库存（`PutStoreCount`）和领取限制。前端通过 `getRuleByPutIDs` 传入多个 PICMID，批量获取对应投放的券规则信息。

**热点文件**：`GetRuleByPutIDsModel.java` 有 3 次 Git 提交记录，是近期高频改动文件，改动时注意前向兼容性（前端依赖字段多，且有 `@JsonProperty` 大写驼峰约定）。

---

## §6 隐性约束

1. **适用商户截断为最多 5 个**：`MyCouponService.handleGetAboutCouponModel()`、`MyCouponController.getAboutToExpireCoupon()`、`CouponRuleController.getRuleByPutIDs()` 均对 `JoinShopList` 做 ≤5 截断。原因：2023-09-06 发现高并发时 Data 过大导致超过高防最大带宽（300 Mbps）。改动时不得随意提高此上限。

2. **即将过期天数 pageType=2 时自动加 6 天**：`MyCouponService.getCouponVerdueCount()` 中，若 `pageType=2`（按页码分页），则返回 `verdueCount + 6`，即「最近 7 天」。这是为了兼容老版本小程序。配置项 `coupon.verdue.count` 默认值为 1。

3. **getAboutCoupon 只支持 pageType=2**：`MyCouponService.getAboutCoupon()` 明确校验 `pageType != 2` 则返回参数错误，且单页条数不能超过 300 条。不得传 pageType=1（按 ID 分页）。

4. **pageSize=999 被强制改为 100**：`MyCouponController.getAboutToExpireCoupon()` 中有临时处理：`if (request.getPageSize() == 999) request.setPageSize(100)`。这是针对某版本前端硬编码 999 的兼容处理，不要删除。

5. **口令核销需先验证手机号**：`MyCouponController.passwordVerification()` 在调用 `couponClient.passwordUse()` 前，必须先调用 `getMobileNumberAuth()` 验证当前用户手机号已通过认证（`clientUserClient.getAuthStatusByOauthID()` 返回 1）。未验证时返回 `Code.MobileNotEmpty`。

6. **小票二维码并发锁：超 6 秒自动释放**：`SmallTicketQrCodeInfoRepository.getByIDLock()` 中，锁超时条件为 `IsLock=true AND LockTime <= now-6s`。若进程崩溃或超时，锁会自动释放。修改此逻辑需同时评估高并发场景下的重复领取风险。

7. **deleteCoupon 接口硬编码失败**：`MyCouponController.deleteCoupon()` 始终返回「券不支持删除功能」，不做任何实际操作。这是业务决策，不是 Bug。

8. **getByNo（查转赠信息）按需登录**：`DonationApiController.getByNo()` 使用 `AuthenticationModeEnum.ON_DEMAND`，允许未登录访问，但会通过 `getUID()` 判断是否已登录并在 `response.data.setIsLogin()` 中返回登录状态给前端。

9. **getRuleByPutIDs 有本地 Caffeine 缓存（5 秒）**：`CouponRuleController.getRuleByPutIDs()` 使用 `ExpirableCaffeineCache`，缓存名 `couponRuleCache`，key 为 `coupon:rule:putids:${md5(picmidList)}`，动态过期时间 5 秒。高频调用接口，若修改逻辑需考虑缓存穿透。

10. **小票二维码领取条件**：`SmallTicketQrCodeInfoRepository.getInfo()` 查询时强制要求 `ScanCodeState=Scan AND ReceiveState=NotReceive`，即只有「已扫码未领取」状态才能被领取。任何跳过此双重校验的修改都会导致重复领取。

---

## §7 验证路径与 API curl 模板

### 7.1 查询我的券包列表（即将到期）

```bash
curl -X POST "http://{host}/api/mycoupon/getAboutToExpireCoupon" \
  -H "Content-Type: application/json" \
  -H "Cookie: {登录 Cookie}" \
  -d '{
    "MallID": 12345,
    "PageIndex": 1,
    "PageSize": 10,
    "PageType": 2
  }'
```

预期：返回 `code=1`，`data` 为当前用户 7 天内到期的券列表（pageType=2 时自动扩展为 7 天）。

### 7.2 查询投放的券规则列表（按投放 ID）

```bash
curl -X POST "http://{host}/api/couponrule/getRuleByPutIDs" \
  -H "Content-Type: application/json" \
  -d '{
    "MallID": 12345,
    "PicmidList": [1001, 1002, 1003]
  }'
```

预期：返回 `code=1`，`data` 为 `GetRuleByPutIDsModel` 列表，每条 `JoinShopList` 最多 5 项。结果有 5 秒本地缓存。

### 7.3 创建券转赠

```bash
curl -X POST "http://{host}/api/donation/create" \
  -H "Content-Type: application/json" \
  -H "Cookie: {登录 Cookie}" \
  -d '{
    "MallID": 12345,
    "CouponID": 98765,
    "VCode": "ABCDEF123456"
  }'
```

预期：返回 `code=1`，`data` 为 `CreateDonationModel`（含转赠编号 `donationNo`）。

### 7.4 使用小票二维码（领取积分）

```bash
curl -X POST "http://{host}/api/smallticketqrcode/use" \
  -H "Content-Type: application/json" \
  -H "Cookie: {登录 Cookie}" \
  -d '{
    "Id": "uuid-of-qrcode-info",
    "MallID": 12345,
    "JumpType": 3
  }'
```

预期：返回 `code=1`，积分已通过 `clientUserClient.modifyVipBonus()` 增加。若积分达今日上限返回 `Code.AboveLimit`（2003）。

### 7.5 口令核销

```bash
curl -X POST "http://{host}/api/mycoupon/passwordVerification" \
  -H "Content-Type: application/json" \
  -H "Cookie: {登录 Cookie}" \
  -d '{
    "MallID": 12345,
    "Vcode": "ABCDEF",
    "Pwd": "口令密码",
    "ChangeChannel": 1
  }'
```

预期：若未验证手机号返回 `Code.MobileNotEmpty`；手机号已验证则调用 coupon-api 完成核销。

### 7.6 检查商场是否开启口令核销

```bash
curl -X POST "http://{host}/api/mall/getHasPasswordForVerify?mallID=12345" \
  -H "Content-Type: application/json"
```

预期：返回 `data=true/false`。

---

## §8 外部依赖与调用关系

```
clientapp（入口层）
    │
    ├── CouponClient          → coupon-api（发券/查券/用券/规则）
    ├── CatCouponClient       → coupon-api（CAT 券相关）
    ├── MallClient            → mall-api（按 SCIID 发券）
    ├── ClientUserClient      → user-api（用户信息/手机认证/积分）
    ├── OrgApi                → org-api（MallID→NodeID 转换，见 §10）
    └── MongoDB（直接访问）
        ├── SmallTicketQrCode（coupon 数据库）
        ├── SmallTicketQrCodeInfo（coupon-ext 数据库）
        ├── MallConfig / Mall / Shop（spmall 数据库）
```

> `mc-cardvoucher-service-hostweb` 已废弃，coupon-api 是唯一存活的内部券服务。

---

## §9 模块间影响点（跨域信息）

| 影响点 | 说明 |
|--------|------|
| PutID（PICMID）与 mp 管理端 | clientapp 展示的投放券规则（`getRuleByPutIDs`）由 mp 管理端配置投放，`PICMID` 是 mp 管理端投放记录的主键 |
| 适用商户截断规则共享 | 商户列表截断为 5 条的逻辑在 coupon-api Service 和 clientapp Service 各有一份，改动时需同步确认两端 |
| ReceiveState 枚举跨服务共享 | `ReceiveState` 同时被 clientapp-repository 和 coupon-api 引用，枚举值变更影响双方 |
| 小票二维码与 taskservice | 小票二维码的 PDF 生成、批量二维码生成由 taskservice 负责，`IsGeneratePDF` 字段由 taskservice 维护，clientapp 只读不写 |

---

## §10 MallID → NodeID 转换机制

### 10.1 背景

coupon-api 侧接口入参已全面废弃 `MallID/GroupID/ShopID`，改用组织架构节点 `NodeID`（单值）/ `NodeIDList`（集合），且**已移除 MallID 回退逻辑**——调用方仍传 MallID 不传 NodeID 会直接 `ParamError`（见 `docs/demand/USE_AND_CHECK_COUPON_LOGIC.md`、`CANCEL_VERIFI_LOGIC.md` 等）。

clientapp 面向 C 端前端，前端契约仍传 `MallID`（`LappBaseParam.mallID`，`@JsonProperty("MallID")`）。因此 clientapp 层必须在把 `MallID` 赋给 coupon-api 接口的 `NodeID/NodeIDList` **之前**，统一把 businessID(MallID) 转成组织架构 NodeID。

### 10.2 统一转换服务：NodeConvertService

文件：`mc-cardvoucher-clientapp-service/src/main/java/com/jd/mallcoo/cardvoucher/clientapp/service/lapp/NodeConvertService.java`（`@Service`）

| 方法 | 签名 | 规则 |
|------|------|------|
| 单值转换 | `Long toNodeID(Long businessID)` | businessID `null` 或 `≤0` → **原样返回**（不查询）；`>0` 命中 → 对应 `NodeID`；`>0` 未命中 → `NODE_NOT_FOUND(-999L)` |
| 集合转换 | `List<Long> toNodeIDList(List<Long> businessIDs)` | 保持入参顺序、逐元素按 `toNodeID` 规则转换；仅对 `>0` 的元素发起查询；`null` 入参返回空 List |

- 常量 `NodeConvertService.NODE_NOT_FOUND = -999L`：businessID>0 但组织架构未找到节点时的占位返回，使下游按"无此节点"处理而非误命中。
- 底层调 `OrgApi.getNodeInfosByBusinessIDs`，用返回的 `NodeInfoModel.getBusinessID() → getNodeID()` 建映射；RPC 失败/无数据 → 空映射 → 相关 ID 全部落 `-999`。

### 10.3 已接入的调用点

以下 controller/service 已注入 `NodeConvertService` 并在赋值 coupon-api 接口 `NodeID/NodeIDList` 前转换：

| 位置 | 接口/方法 | 目标字段 |
|------|-----------|---------|
| `CouponRuleController` | `getRuleByPutIDs`、`getRuleTemplate` | `setNodeID` |
| `DonationApiController` | `create`、`receive`、`getByNo` | `setNodeID` |
| `CouponInfoController` | `getInfoGroup` | `setNodeID` |
| `CouponExportApiController` | `bindUserByVCode` | `setNodeID` |
| `MyCouponController` | `getCouponByType`、`getHistoryCoupon` | `setNodeIDList`（`Collections.singletonList(mallID)`） |
| `MyCouponController` | `getShopByCouponID`、`getShopByCVRID` | `setNodeID` |
| `MyCouponService.getDetailByID` | `couponClient.getCVIDetailByIDAndUser` | `setNodeIDList`（该 Param 无标量 NodeID，只有 `NodeIDList`） |

> 接入时移除了原先散落的 `if (mallID > 0)` 守卫——该守卫已内聚进 `toNodeID/toNodeIDList`（`≤0` 原样返回）。

### 10.4 隐性约束

1. **拆箱风险可控**：部分 `setNodeID` 签名是 `long`（非 `Long`）。`toNodeID` 仅当入参为 `null` 时返回 `null`；而接入点的 MallID 要么必填>0、要么由集合方法处理，与改造前 `param.setNodeID(request.getMallID())` 的行为一致，未新增 NPE 风险。

2. **classpath 双 ResultVO 冲突（重要）**：classpath 上存在两个同 FQN 的 `com.jd.mallcoo.rpc.rest.entity.ResultVO`——一个来自 `mc-cardvoucher-clientcode`（有 `isSuccess()/getData()`），一个来自 `mc-common-entity:0.5.1`（经 `mc-trace-utility` 传入，**仅 public 字段 `code/msg/data`，无 `isSuccess()/getData()`**）。在 `mc-cardvoucher-clientapp-service` 模块中后者胜出。因此 `NodeConvertService.queryNodeMap` **只用两版都具备的 public 字段**（`res.code`、`res.data`）解包，成功码硬编码 `SUCCESS_CODE=1`。改这段解包逻辑时不要改回 `isSuccess()/getData()`，否则该模块编译失败。

### 10.5 服务地址配置

`OrgApi` 的 `@RetrofitClient(baseUrl = "${org.service.baseUrl:...}")`，对应配置 key `org.service.baseUrl`，已在 clientapp-website 添加：

- `src/main/resources/application.properties`：`org.service.baseUrl=${org.service.baseUrl}`（占位符）
- `src/main/prop/dev.properties`：`org.service.baseUrl=http://org-service/`（dev 值）

test/simulation/product 三个 env 的 prop 文件本就不含 service url（由外部配置中心注入，与 `coupon.service.url` 处理方式一致），无需在其中添加。
