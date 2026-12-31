# 猫管家发券渠道 领域知识库

## §0 目录索引

| § | 标题 | 定位 |
|---|------|------|
| §1 | 业务背景与核心概念 | 首次接触该域时读 |
| §1.5 | 架构概览 | 快速建立分层认知（mermaid 图） |
| §2 | 核心业务流程/状态机 | 理解主流程和状态枚举 |
| §2.5 | 物理路径速查 | 直接定位代码目录 |
| §3 | 代码入口索引 | 按任务场景找入口 |
| §4 | 表与字段入口索引 | 改表/字段/查询时 |
| §5 | 流程/组件/任务/MQ 入口索引 | 改流程编排/定时任务/消息时 |
| §6 | 核心业务规则与隐性约束 | 改代码前必扫的 AI 易错点 |
| §7 | 验证路径 | 改完后如何验证正确性 |
| §8 | 关联文档 | 跨域联读指引 |
| §9 | 覆盖度与待补充项 | 了解文档置信度和缺口 |

## §1 业务背景与核心概念

本域是商场优惠券系统中「猫管家发券渠道」的业务域。猫管家（CatManager）是商场运营人员的发券助手品牌，CatCoupon 是该品牌下的一个发券渠道——它本身不是券实体，而是把已经定义好的卡券规则（CardVoucherRule，位于 Coupon DB）配置成可发放的发券配置（CatSendCoupon），通过指定用户、扫码、长效二维码三种方式发放给顾客，最终在 Coupon_Ext DB 生成卡券实例（CardVoucherInfo）。

**核心概念**：

- **发券配置（CatSendCoupon）**：本域的聚合根。一条配置绑定一个卡券规则（CVRID + CardVoucherRuleNO），指定发券方式（Verification）、参与商场用户（JoinMallUserIDList）、参与商家（JoinShop）、库存（StoreCount）、每人限领（EPMaxGet）、每人每日限领（EPEDMaxGet）、每日发放上限（EDMaxSend）、投放 ID（PICMID，指向 CatPutInCouponManage）等。
- **投放管理（CatPutInCouponManage）**：每条 CatSendCoupon 对应一份投放管理记录，记录库存总数（StoreCount）和剩余库存（StoreOverCount）。PICMID 是二者关联键。注意：Coupon DB 另有 PutInCouponManage 集合（35049 文档）是卡券中心主库的投放，本域的 CatPutInCouponManage 是猫管家渠道的本地库存镜像。
- **每日发券计数（EDSendCountRecord）**：按 MallID + CatSendID + DailyInt（日期整数如 20240828）累计当日发放量，与 EDMaxSend 配合做每日发放上限校验。
- **发券记录（CatSendCouponRecord）**：每次发券落一条记录，含 SendResultID 标识发券结果（1 成功 / 2 待领取 / 3 放弃 / 4 重复 / 5 库存不足 / 6 服务器错误）。
- **发券追踪（SendCouponTrace）**：用于防止重复发券。CouponID > 0 表示已发成功。短期二维码场景下用于校验「同一券码是否被他人领取」。
- **领取订单（ReceiveOrder）**：领取明细，区分单券/多券领取，IsReceive + ReceiveSuccess 标识领取结果。
- **商场配置（CatCouponConfig）**：按商场配置长效二维码有效天数（LongDayQRCode）。
- **三种发券方式（CatSendCouponType）**：1 指定用户发券 / 2 扫码发券（临时二维码，48 小时有效）/ 3 长效二维码发券（LongDayQRCode 天，默认 1 天）。

**业务定位**：本域服务两类用户——商场运营人员（通过 MP 后台配置发券规则）和顾客（通过 ClientApp 领取券）。API 是核心后端，MP 是后台管理，Job 处理定时任务（如消息推送、解冻），ClientApp 是顾客领取端。

## §1.5 架构概览

```mermaid
graph TD
    subgraph MP[MP 后台管理端]
        MP_Ctrl[CatCouponController]
        MP_Svc[CatSendCouponService<br/>CatPutInCouponManageService<br/>CatCouponConfigService]
    end
    subgraph API[API 核心后端]
        API_Ctrl[CatManagerController<br/>12 HttpPost]
        API_Svc[CatManagerService<br/>Git 热点 #1]
        API_Svc2[SendCouponService]
    end
    subgraph ClientApp[ClientApp 顾客端]
        C_Ctrl[MyCouponController]
        C_Svc[MyCouponService]
    end
    subgraph Job[Job 定时任务]
        Job_Svc[MallNewsMessageSendService<br/>UnFreezeService]
    end
    subgraph Mongo[CatCoupon Mongo DB]
        Rep1[CatSendCoupon 集合]
        Rep2[CatSendCouponRecord 集合]
        Rep3[CatPutInCouponManage 集合]
        Rep4[EDSendCountRecord 集合]
        Rep5[SendCouponTrace 集合]
        Rep6[ReceiveOrder 集合]
        Rep7[CatCouponConfig 集合]
    end
    subgraph External[跨服务/跨库]
        CouponAPI[CouponAPIClient.PutInCouponBatch<br/>PutInChannelID=7]
        CouponDB[(Coupon DB<br/>CardVoucherRule<br/>PutInCouponManage)]
        CouponExtDB[(Coupon_Ext DB<br/>CardVoucherInfo)]
        Redis[(Redis 分布式锁<br/>60s)]
    end

    MP_Ctrl --> MP_Svc
    MP_Svc --> Rep1
    MP_Svc --> Rep3
    API_Ctrl --> API_Svc
    API_Svc --> API_Svc2
    API_Svc --> Rep1
    API_Svc --> Rep2
    API_Svc --> Rep4
    API_Svc --> Rep5
    API_Svc --> Rep6
    API_Svc --> Rep7
    API_Svc --> Redis
    API_Svc --> CouponAPI
    CouponAPI --> CouponDB
    API_Svc -.创建实例.-> CouponExtDB
    C_Ctrl --> C_Svc
    C_Svc --> API_Ctrl
    Job_Svc --> Mongo
```

## §2 核心业务流程 / 状态机

### 2.1 发券方式状态流转

```mermaid
stateDiagram-v2
    [*] --> 配置创建: MP 创建 CatSendCoupon
    配置创建 --> 投放就绪: AddCatPutInManage<br/>StoreCount=StoreOverCount
    投放就绪 --> 指定用户发券: SendCouponType=AppointUser
    投放就绪 --> 临时二维码发券: SendCouponType=QrCode<br/>OperatTime+48h 失效
    投放就绪 --> 长效二维码发券: SendCouponType=LongTermQRCode<br/>OperatTime+LongDayQRCode 失效
    指定用户发券 --> 发券中: SendCatCoupon
    临时二维码发券 --> 发券中
    长效二维码发券 --> 发券中
    发券中 --> 成功: SendResultID=1
    发券中 --> 待领取: SendResultID=2
    发券中 --> 放弃: SendResultID=3
    发券中 --> 重复领取: SendResultID=4
    发券中 --> 库存不足: SendResultID=5
    发券中 --> 服务器错误: SendResultID=6
    待领取 --> 成功: 顾客领取
    待领取 --> 放弃: 超时未领取
    成功 --> [*]
    放弃 --> [*]
```

### 2.2 核心状态枚举

| 枚举 | 值 | 含义 |
|---|---|---|
| CatSendStatus.None | 0 | 初始 |
| CatSendStatus.Success | 1 | 成功 |
| CatSendStatus.UnClaimed | 2 | 待领取 |
| CatSendStatus.GiveUpBond | 3 | 放弃发券 |
| CatSendStatus.RepeatReceive | 4 | 重复领取 |
| CatSendStatus.StockNotEnough | 5 | 库存不足 |
| CatSendStatus.NetWorkErr | 6 | 服务器错误 |

| 枚举（CatSendCouponType） | 值 | 含义 |
|---|---|---|
| None | 0 | 初始 |
| AppointUser | 1 | 指定用户发券 |
| QrCode | 2 | 扫码发券（临时二维码） |
| LongTermQRCode | 3 | 长效二维码发券 |

| 枚举（ReceiveState） | 值 | 含义 |
|---|---|---|
| None | 0 | 初始 |
| Receive | 1 | 已领取 |
| NotReceive | 2 | 未领取 |

| 枚举（VerificationType） | 值 | 含义 |
|---|---|---|
| None | 0 | 初始 |
| NotVerification | 1 | 不用核销 |
| MallVerification | 2 | 商场核销 |
| ShopVerification | 3 | 商家核销 |

### 2.3 幂等语义

- **SendCouponTrace.CouponID > 0**：券已发成功，不可重复发。
- **SendCouponTrace.UserID**：短期二维码场景下，首个成功领取的 UserID 锁定该券码，其他人扫码返回「当前券码已被其他人领取」。
- **CatOptCoupon.IsSend**：冻结表标识，true 表示已进入发券流程。
- **CatOptCoupon.IsAllSuccess**：是否全部券发成功（null 或 true 的语义见 §6）。

## §2.5 物理路径速查

| 目录（相对项目根） | 内容 | 关键类/文件数 |
|------|------|--------|
| source/Mc.CatCoupon.API/Mc.CatCoupon.API.HostCore/Controller/ | API 控制器层 | CatManagerController, BaseController, PageConfigController |
| source/Mc.CatCoupon.API/Mc.CatCoupon.API.Service/ | API 业务服务层 | CatManagerService, SendCouponService, CatMenuService, CardVoucherRuleService |
| source/Mc.CatCoupon.API/Mc.CatCoupon.API.Repository/ | API 仓储层 | BannerConfig, CatMallMiniAppConfig, EDSendCountRecord, SendCouponTrace, Shop 仓储 |
| source/Mc.CatCoupon.MP/Mc.CatCoupon.MP.WebSite/Controllers/ | MP 后台控制器 | CatCouponController, CatMenuController, ServiceController |
| source/Mc.CatCoupon.MP/Mc.CatCoupon.MP.Service/ | MP 后台服务 | CatCouponConfigService, CatSendCouponService, CatPutInCouponManageService, CatSendCouponRecordService |
| source/Mc.CatCoupon.Shared/Mc.CatCoupon.Entity/ | 跨应用共享实体 | CatSendCoupon, CatSendCouponRecord, CatPutInCouponManage, EDSendCountRecord, SendCouponTrace, ReceiveOrder, CatCouponConfig |
| source/Mc.CatCoupon.Shared/Mc.CatCoupon.Enum/ | 跨应用共享枚举 | CatSendStatus, CatSendCouponType, ReceiveState, VerificationType, GrantStatus, State, AttributeType |
| source/Mc.CatCoupon.Shared/Mc.CatCoupon.Repository/Mongo/ | MongoDB 仓储基类 | CatCouponBaseRepository_Mongo, CouponBaseRepository_Mongo, CouponExtBaseRepository_Mongo, MallBaseReaderRepository_Mongo |
| source/Mc.CatCoupon.ClientApp/Mc.CatCoupon.ClientApp.WebSite/ | 顾客领取端 | Areas/API/Controllers/MyCouponController, Controllers/MyCouponController |
| source/Mc.CatCoupon.Job/Mc.CatCoupon.Job/Job/ | 定时任务 | MallNewsMessageSendService, UnFreezeService, RecordListService |

## §3 本域代码入口索引

### 3.1 API 核心后端入口（CatManagerController，12 HttpPost）

| 场景 | 入口 | 类/方法/配置 | 说明 |
|---|---|---|---|
| 顾客确认领券 | API 控制器 | CatManagerController.RecieveALLCatCoupon() → CatManagerService.SendCatCoupon(param, isLapp:true) | 轻应用端领取全部券，isLapp=true |
| 商户扫码发券 | API 控制器 | CatManagerController.SendCatCoupon() → CatManagerService.SendCatCoupon(param, isLapp:false) | 扫码确认发券，isLapp=false |
| 生成发券二维码 | API 控制器 | CatManagerController.GenerateCouponQR() | 生成临时或长效二维码 |
| 查看二维码券详情 | API 控制器 | CatManagerController.GetQRCouponList() | 显示发券二维码中券的详情 |
| 撤销二维码回收库存 | API 控制器 | CatManagerController.ReleaseCouponQR() | 撤销发券二维码，同时回收库存 |
| 微信回调入站 | API 控制器 | CatManagerController.WXCallbackToCatManager() / WXCallbackToCatManagerInner() → CatManagerService.WXCallbackToCatManager() | 微信卡券回调，决定发图文消息还是小程序消息 |
| 商户投放券 | API 控制器 | CatManagerController.PutInCoupon() → CatManagerService.PutInCoupon() → CouponAPIClient.PutInCouponBatch() | 跨服务调用 Coupon API 创建投放，PutInChannelID=7 |
| 查询用户信息 | API 控制器 | CatManagerController.QueryUserInfo() | 通过手机号或会员卡号查询用户 |
| 获取发券列表 | API 控制器 | CatManagerController.GetCouponRuleList() | 获取当前用户的猫管家发券列表（Git fix 3192a6d2e961 涉及今日剩余数量计算） |
| 领取前检查 | API 控制器 | CatManagerController.CheckRecieveALLCatCoupon() | 轻应用端获取优惠券列表前的领取检查 |
| 获取用户领取列表 | API 控制器 | CatManagerController.GetRecieveList() | 轻应用端的用户领取的券列表 |
| 获取菜单 | API 控制器 | CatManagerController.GetMenuList() | 获取所有菜单 |

### 3.2 MP 后台管理入口（CatCouponController + 服务）

| 场景 | 入口 | 类/方法/配置 | 说明 |
|---|---|---|---|
| 后台管理发券配置 | MP 控制器 | CatCouponController（7 commits 热点）→ CatSendCouponService | MP 后台 CRUD 发券配置 |
| 后台管理投放 | MP 服务 | CatPutInCouponManageService | MP 后台管理库存 |
| 后台管理商场配置 | MP 服务 | CatCouponConfigService | 管理长效二维码天数等商场级配置 |
| 后台查询发券记录 | MP 服务 | CatSendCouponRecordService | 查询发券记录，含长效二维码超时未领取展示（Git fix 0a191525f9ad） |
| 后台管理操作记录 | MP 服务 | CatOperationRecordService | 操作审计日志（Git fix d4a93733006d 修复每日发放数量限制修改后的日志记录） |

### 3.3 仓储与跨服务入口

| 场景 | 入口 | 类/方法/配置 | 说明 |
|---|---|---|---|
| 库存校验（核心） | API 服务 | CatManagerService.StoreIsEnough() | 扣库存 + 校验每日上限 + 失败回滚（Git fix c7b96f5880c3 目标） |
| 每日计数原子更新 | 仓储 | EDSendCountRecordRepAsync.UpdateGetCount() / RestoreCount() | 原子 check+update 每日发券计数；RestoreCount 为回滚 |
| 库存扣减/回滚 | 仓储 | CatPutInCouponManageRepAsync.ReceiveCoupon(isReset) | isReset=false 扣减，isReset=true 回滚 |
| 防重防并发 | 服务 | CatManagerService.GetSendCouponRedisKey() + DistributeHelper.Instance().Lock() | Redis 分布式锁，60s 超时 |
| 领券幂等 | 仓储 | SendCouponTraceRepAsync.GetListByFreezeID() / SaveSendCouponTraces() | 短期二维码防重，CouponID>0 即成功 |
| 会员卡级限制 | 服务 | CatManagerService.SendCatCoupon() 中 IsOpenCouponReceiveLimit 分支 → ClientUser API GetMallCardAsync | 校验会员卡级是否符合 CouponReceiveLimit |
| 商场配置读取 | 仓储 | CatCouponConfigRespository.Get(mallID) / ModifyQrCodeTime(mallID, days) | 读取/修改 LongDayQRCode |
| 跨服务投放 | 客户端 | CouponAPIClient.GetInstance.PutInCouponBatch() | 跨服务调用 Coupon API，PutInChannelID=7 |
| 跨服务券规则查询 | 服务 | CardVoucherRuleService.GetListByMallIDAndIDs() | 查询卡券规则列表（跨域） |

## §4 本域表与字段入口索引

| 表/字段 | Entity/Mapper | 业务语义 | 改动注意 |
|---|---|---|---|
| CatCoupon.CatSendCoupon（586 文档） | CatSendCoupon : IAutoIncr<long> | 发券配置主表 | 改字段需同步 MP 后台 + API 服务 + 跨服务 CouponV2PutIn 转换 |
| CatSendCoupon.ID | long, BsonId | 主动发券ID，主键 | 自增序列，跨表引用为 CatSendID |
| CatSendCoupon.CardVoucherRuleID | long, [BsonElement("CVRID")] | 卡券规则ID，跨库引用 Coupon.CardVoucherRule._id | 改动需同步 Coupon DB 的 CardVoucherRule |
| CatSendCoupon.PICMID | long | 投放ID，指向 CatPutInCouponManage.PICMID | 一对一关系，AddCatPutInManage 创建 |
| CatSendCoupon.EPMaxGet | int | 每人最多领取数量 | 0 表示不限制（CouponV2PutIn 转 IsEPMaxGetInfinite=true） |
| CatSendCoupon.EPEDMaxGet | int | 每人每日最多领取数量 | 0 表示不限制（CouponV2PutIn 转 IsEPEDMaxGetInfinite=true） |
| CatSendCoupon.EDMaxSend | int? | 每日最多发放数量，null/0=不限制 | 与 EDSendCountRecord 配合做每日上限 |
| CatSendCoupon.StoreCount | int | 初始投放量 | 与 CatPutInCouponManage.StoreCount 同步 |
| CatSendCoupon.JoinMallUserIDList | List<JoinMallUser> | 发放商场用户集合 | 非空时 ThirdPartyName="商场"；空时走商家逻辑 |
| CatSendCoupon.JoinShop | JoinShop | 参与商家 | 与 ShopId 配合 |
| CatSendCoupon.IsOpenCouponReceiveLimit | bool | 开启券领取限制 | true 时校验 CouponReceiveLimit |
| CatSendCoupon.CouponReceiveLimit | CouponReceiveLimitEntity | {LimitType, MermberCardLevelIds} | LimitType=2 限会员卡级领取 |
| CatCoupon.CatSendCouponRecord（2666 文档） | CatSendCouponRecord : IAutoIncr<long> | 发券记录 | 每次发券落一条，含 SendResultID |
| CatSendCouponRecord.SendResultID | int | 1成功 2待领取 3放弃 4重复 5库存不足 6服务器错误 | 映射 CatSendStatus 枚举 |
| CatSendCouponRecord.OperateTime | DateTime | 发放时间（长效二维码=冻结时间，临时二维码=扫码调接口时间，指定用户=发券时间） | 不同发券方式语义不同，超时校验基准 |
| CatSendCouponRecord.ReceiveTime | DateTime | 领取时间 | 待领取状态才有值 |
| CatSendCouponRecord.GUID | string | 标识 | 区分领取批次 |
| CatCoupon.CatPutInCouponManage（573 文档） | CatPutInCouponManage : IAutoIncr<long> | 猫管家渠道投放管理（本地库存镜像） | 注意 Coupon DB 有同名 PutInCouponManage（35049）是卡券中心主库 |
| CatPutInCouponManage.PICMID | long | 投放管理ID，与 CatSendCoupon.PICMID 关联 | 一对一 |
| CatPutInCouponManage.StoreCount | int | 库存总数（≥0） | 初始等于 StoreOverCount |
| CatPutInCouponManage.StoreOverCount | int | 剩余库存 | ReceiveCoupon 扣减，isReset 回滚 |
| CatPutInCouponManage.State | State | 状态（构造器默认 State.Normal） | 【低置信度】State 枚举完整值未读 |
| CatCoupon.EDSendCountRecord（187 文档） | EDSendCountRecord : IEntity<string> | 每日发券计数 | 按 MallID+CatSendID+DailyInt 唯一 |
| EDSendCountRecord.Count | int | 当日发放数量 | UpdateGetCount 原子加，RestoreCount 原子减 |
| EDSendCountRecord.DailyInt | long | 日期整数，格式 20240828 | DateTimeUtil.GetDailyIntByDate() 生成 |
| CatCoupon.SendCouponTrace（453 文档） | SendCouponTrace : IEntity<string> | 发券追踪（防重复发券） | CouponID>0 即发成功 |
| SendCouponTrace.CouponID | long | 发出去的券ID（有值=发成功） | 幂等校验核心字段 |
| SendCouponTrace.UserID | long | 领取用户ID | 短期二维码场景校验首领取人 |
| CatCoupon.ReceiveOrder（2350 文档） | ReceiveOrder : IAutoIncr<long> | 领取明细（多券领取） | 注意 Coupon_Ext 库有同名集合（5348）【低置信度】 |
| ReceiveOrder.IsReceive | bool | 是否已领取 | |
| ReceiveOrder.ReceiveSuccess | bool? | true=领取成功，null/false=未领取或失败 | 三态字段，注意 null 语义 |
| CatCoupon.CatCouponConfig（6 文档） | CatCouponConfig : IEntity<string> | 商场配置 | 每商场一条 |
| CatCouponConfig.LongDayQRCode | int | 长效二维码有效天数 | 默认 1，CatCouponConfigRespository.ModifyQrCodeTime() 修改 |
| CatCoupon.CatOptCoupon | CatOptCoupon（核销券冻结表） | 发券冻结表，IsSend/IsAllSuccess/IsLongQRCode/OperatTime | 跨域共享（券核销域也用），本域只读关键字段 |
| CatOptCoupon.IsSend | bool | 是否已进入发券流程 | SendCatCoupon 校验，true 且满足条件返回 QrCodeIsInvalid 或「已发放」 |
| CatOptCoupon.IsAllSuccess | bool? | null/true=全部成功，false=部分失败 | 三态字段，isLapp 场景 `==null||==true` 视为成功 |
| CatOptCoupon.IsLongQRCode | bool | 是否长效二维码 | 决定超时校验逻辑（LongDayQRCode vs 48h）和 Redis key 是否含 UserID |
| CatOptCoupon.OperatTime | DateTime | 冻结时间（发券时间基准） | 长效二维码的起算时间 |
| CatOptCoupon.QrID | string | 二维码标识 | WXCallbackToCatManager 通过 QrID 查找冻结实体 |
| CatOptCoupon.OptCouponList | List | 待发券列表 | StoreIsEnough 遍历此列表扣库存 |
| CatOptCoupon.SendWithUser | bool | 是否已指定用户发放 | 非轻应用场景校验，true 且 IsSend 返回「已发放」 |

## §5 本域流程 / 组件 / 任务 / MQ 入口索引

| 类型 | 标识 | 代码入口 | 适用场景 |
|---|---|---|---|
| Flow | 发券主流程 | CatManagerService.SendCatCoupon() | 顾客领券/扫码发券的核心流程 |
| Flow | 库存校验流程 | CatManagerService.StoreIsEnough() | 扣库存 + 每日上限校验 + 失败回滚 |
| Flow | 投放流程 | CatManagerService.PutInCoupon() → CouponAPIClient.PutInCouponBatch() | 商户投放券，跨服务调用 Coupon API |
| Flow | 微信回调流程 | CatManagerService.WXCallbackToCatManager() | 微信卡券回调，发图文或小程序消息 |
| Flow | 撤销二维码流程 | CatManagerController.ReleaseCouponQR() | 撤销二维码 + 回收库存 |
| Component | Redis 分布式锁 | DistributeHelper.Instance().Lock(key, lockValue, 60s) | 防重防 C 端重复领券 |
| Component | 防重 key 生成 | CatManagerService.GetSendCouponRedisKey() | 长效二维码含 UserID，短期不含 |
| MQ | CatCouponSendResult | CatManagerService.SendCatCoupon() 中创建 | 发券结果消息体（Mq/CatCouponSendResult Entity） |
| Job | 消息推送 | MallNewsMessageSendService（Job/Job） | 微信回调创建的 MallNewsMessageSendTask 由 Job 执行 |
| Job | 解冻 | UnFreezeService（Job/Job） | CatOptCoupon 冻结到期解冻 |
| Job | 发券记录超时展示 | CatSendCouponRecordRespository（Job） | Git fix 0a191525f9ad 长效二维码超时未领取展示 |
| Job | 发券统计 | RecordListService / OpRecordListService（Job/Job） | 发券记录统计任务 |
| Job | 导出 | ExportUnificationService（Job/Job） | 发券记录导出任务 |
| Cache | CatCouponCacheConfig | CatCouponCacheConfig.Get("Site_MP_CatCoupon") 等 | 配置缓存，微信回调 URL 拼接 |
| Cross-Service | CouponAPIClient | CouponAPIClient.GetInstance.PutInCouponBatch() | 跨服务调用 Coupon API，PutInChannelID=7 |
| Cross-Service | ClientUser API | GetMallCardAsync() | 会员卡级限制校验时查询用户会员卡 |

## §6 核心业务规则与隐性约束

- **【AI 易错点】【禁止】** 修改库存扣减/回滚逻辑时，必须同时回滚 `CatPutInCouponManage.StoreOverCount`（库存）和 `EDSendCountRecord.Count`（每日计数）。**Git fix c7b96f5880c3 (2026-06-18)** 正是修复「部分场景下只回滚了库存没有回滚每日发券」的 bug。证据：`CatManagerService.StoreIsEnough()` 失败回滚分支同时调用 `picmRepAsync.ReceiveCoupon(isReset:true)` 和 `edSendCountRecordRep.RestoreCount()`。只改一处会再次引入此 bug。

- **【AI 易错点】【隐性依赖】** 短期二维码与长效二维码的 Redis 锁 key 不同。长效二维码 key 含 UserID（`sendCatCoupon_{MallID}_{ID}_{UserID}`，一人一码），短期二维码 key 不含 UserID（`sendCatCoupon_{MallID}_{ID}`，支持部分领取）。证据：`CatManagerService.GetSendCouponRedisKey()`。改锁逻辑时必须区分两种场景，否则会破坏部分领取或防重语义。

- **【AI 易错点】【隐式语义】** 超时校验基准时间因发券方式不同而不同。长效二维码：`frozenEntity.OperatTime.AddDays(catConfig.LongDayQRCode)`（默认 1 天，可按商场配置）；短期二维码：`frozenEntity.OperatTime.AddDays(2)`（固定 48 小时）。证据：`CatManagerService.SendCatCoupon()` 超时校验分支。改超时逻辑时必须同时考虑两种场景，且 LongDayQRCode 默认值 1 不能硬编码。

- **【AI 易错点】【幂等】** `SendCouponTrace.CouponID > 0` 是券已发成功的唯一标识。短期二维码场景下，若 `successCouponTraceList.First().UserID != param.UserID` 则返回「当前券码已被其他人领取」。证据：`CatManagerService.SendCatCoupon()` 幂等校验分支。改幂等逻辑时不能只看 IsSend，必须查 SendCouponTrace。

- **【AI 易错点】【跨库引用】** `CatSendCoupon.CardVoucherRuleID`（BsonElement "CVRID"）跨库引用 `Coupon.CardVoucherRule._id`，不是本域主键。`CatSendCoupon.PICMID` 指向本域 `CatPutInCouponManage.PICMID`。改字段时不能混淆两个 CVRID 语义（一个是规则引用，一个是投放关联）。

- **【隐性依赖】** 创建 CatSendCoupon 时必须同步调用 `AddCatPutInManage()` 创建对应的 CatPutInCouponManage 记录，StoreCount = StoreOverCount = 初始库存。PICMID 是二者关联键。漏创建会导致发券时找不到库存。

- **【隐性依赖】** `CatManagerService.PutInCoupon()` 跨服务调用 `CouponAPIClient.PutInCouponBatch()` 时，`PutInChannelID=7` 是猫管家渠道在 Coupon API 的固定渠道ID。`IsEPMaxGetInfinite=(EPMaxGet>0)?false:true`，`IsEPEDMaxGetInfinite=(EPEDMaxGet>0)?false:true`，`IsEDMaxGetInfinite=true`（每日发放上限本域自己管，不传给 Coupon API）。改跨服务契约时必须保持这些转换。

- **【消歧】** CatPutInCouponManage（CatCoupon DB，573 文档，本域本地库存镜像）vs PutInCouponManage（Coupon DB，35049 文档，卡券中心主库投放）。本域发券扣的是 CatPutInCouponManage.StoreOverCount；CouponAPI.PutInCouponBatch 创建的是 Coupon.PutInCouponManage。两者不冲突，但改库存逻辑时要确认改的是哪个。

- **【消歧】** EPMaxGet（每人最多领取数量）vs EPEDMaxGet（每人每日最多领取数量）vs EDMaxSend（每日最多发放数量，null/0=不限制）。三者是独立限制，发券时都要校验。EPMaxGet/EPEDMaxGet 是用户维度，EDMaxSend 是配置维度。

- **【叫法统一】** 正文统一使用「发券配置」指 CatSendCoupon，「投放管理」指 CatPutInCouponManage，「发券记录」指 CatSendCouponRecord，「每日发券计数」指 EDSendCountRecord。改代码时按 §3 入口索引定位实现名。

- **【低置信度】** `GrantStatus` 枚举仅确认 `FrozenIn` 用于 StoreIsEnough 创建新 CatOptCoupon 时设置。完整枚举值未读取（证据：`CatManagerService.StoreIsEnough()` 成功分支）。待补充：GrantStatus 完整值。

- **【低置信度】** `State` 枚举仅确认 `Normal` 用于 CatPutInCouponManage 构造器。完整枚举值未读取。待补充。

- **【低置信度】** `JoinMallUserIDList` 语义：代码显示非空时 `ThirdPartyName="商场"`，空时走商家逻辑（`shop.Name + AttributeType`）。是否白名单/黑名单未确认（用户答「不确定」）。待补充：用户业务经验确认。

- **【低置信度】** 跨库副本现象（CatOptCoupon/CatSendCouponRecord/ReceiveOrder 在 CatCoupon 和 Coupon_Ext 两库都存在且文档数不同）。用户答「不确定」。代码显示本域 App 读写 CatCoupon 库，Coupon_Ext 由其他服务维护。待补充：确认哪个是主存。

- **【AI 易错点】【隐性依赖】** `CatManagerService.SendCatCoupon()` 在获取分布式锁后必须重新获取 `frozenEntity`（`cocRepAsync.GetByGuid(param.ID, param.MallID)`），防止锁前数据被其他线程修改。证据：SendCatCoupon 流程步骤 4。改锁逻辑时不能省略 re-fetch，否则会基于过期数据做决策。

- **【AI 易错点】【消歧】** `CatOptCoupon.IsAllSuccess` 三态语义：null 或 true 表示「可视为全部成功」（isLapp 场景 `IsAllSuccess==null||IsAllSuccess==true` 时返回 QrCodeIsInvalid）；false 表示部分失败。改发券状态判断时不能简单当 bool 处理，必须考虑 null。

- **【隐性依赖】** `CatManagerService.AddOpeartionRecord()` 在关键操作（创建/修改发券配置、投放、每日限额修改）后必须调用，写入 CatOperationRecord。Git fix d4a93733006d 修复的就是「每日发放数量限制修改后的日志记录 bug」。改后台 CRUD 时不能漏调。

- **【隐性依赖】** `CouponV2PutIn()` 转换 CatSendCoupon 到 Coupon.API ContractModel 时，`ThirdPartyName` 逻辑：JoinMallUserIDList 非空 → "商场"；空 → `shop.Name + AttributeType`。这影响 Coupon API 侧的投放来源标识。改转换逻辑时要注意。

- **【低置信度】** `CatSendCoupon.Type`（CardVoucherType 枚举）完整值未读取。仅知它影响 CheckIsExist 去重（mid+cvid+type+joinShopList+attributeType）。待补充：CardVoucherType 完整值。

- **【低置信度】** `DateTimeUtil.GetDailyIntByDate()` 和 `DateTimeUtil.GetDailyInt()` 的实现差异未确认。前者用 frozenEntity.OperatTime（发券时间），后者用 DateTime.Now（当前时间）。StoreIsEnough 用 GetDailyInt()，SendCatCoupon 超时校验用 GetDailyIntByDate(OperatTime)。改日期逻辑时不能混用。

- **【AI 易错点】【隐式语义】** `CatManagerService.FindAndModifySendStatus()` 在库存校验通过后将 CatOptCoupon 冻结状态改为「已发放」。非轻应用场景（isLapp=false）还要调用 `ModifySendWithUser`。改状态流转时必须同步调用 ModifySendWithUser，否则 SendWithUser 标记不更新会导致重复发券校验失效。

- **【隐性依赖】** 微信回调 `WXCallbackToCatManager()` 的消息类型由 `CatMallMiniAppConfig.NotifyType` 决定。ImageText 或 IsDemotion=true → 发 H5 图文消息；否则发小程序消息（创建 MallNewsMessageSendTask）。改回调逻辑时要注意商场级配置差异，不能默认所有商场走同一逻辑。

## §7 常见易忽略条件与验证路径

- **改库存扣减/回滚逻辑后**：运行 `dotnet run --project source/Mc.CatCoupon.API/Mc.CatCoupon.API.HostWeb`（API 核心后端），调用 `POST http://127.0.0.1:<port>/CatCoupon/SendCatCoupon/` 触发一次发券，然后检查 MongoDB：
  ```
  // 确认库存已扣减
  db.CatPutInCouponManage.find({MallID: <mallID>, PICMID: <picmid>}, {StoreOverCount: 1})
  // 确认每日计数已累加
  db.EDSendCountRecord.find({MallID: <mallID>, CatSendID: <catSendID>, DailyInt: <YYYYMMDD>}, {Count: 1})
  ```
  然后构造一个会触发回滚的场景（如库存不足），确认两者都回滚。

- **改超时校验逻辑后**：检查日志：
  ```
  grep "超过最晚领取时间" <API 日志路径> | tail -5
  ```
  分别用长效二维码（OperatTime + LongDayQRCode 天）和短期二维码（OperatTime + 48h）场景验证。

- **改投放/跨服务调用后**：编译验证：
  ```
  dotnet build source/Mc.CatCoupon.sln
  ```
  然后调用 `POST http://127.0.0.1:<port>/CatCoupon/PutInCoupon/`，检查 Coupon DB 是否创建了 PutInCouponManage 记录（PutInChannelID=7）。

- **改微信回调后**：调用 `POST http://127.0.0.1:<port>/CatCoupon/WXCallbackToCatManager/`，检查 CatCoupon.MallNewsMessageSendTask 集合是否新增任务，或图文消息是否正确返回。

- **改发券配置 CRUD 后**：MP 后台 `dotnet run --project source/Mc.CatCoupon.MP/Mc.CatCoupon.MP.WebSite`，登录后台修改一条 CatSendCoupon，检查 CatOperationRecord 是否记录了操作日志（Git fix d4a93733006d 涉及每日发放数量限制修改后的日志记录）。

- **改 Redis 锁逻辑后**：检查 Redis 锁是否正确释放（60s 超时兜底）：
  ```
  // 连接 Redis（test: DB=0, prod: DB=6）
  redis-cli -h master-t.redis -p 6379 -n 0 KEYS "sendCatCoupon_*"
  ```
  验证长效二维码 key 含 UserID，短期二维码 key 不含 UserID。

- **改幂等逻辑后**：构造短期二维码重复领取场景，检查 SendCouponTrace 集合：
  ```
  db.SendCouponTrace.find({FreezeID: <freezeID>}, {CouponID: 1, UserID: 1, SendCount: 1})
  ```
  确认 CouponID>0 的记录 UserID 与请求 UserID 是否匹配，不匹配应返回「当前券码已被其他人领取」。

- **注意（本域常见生效条件）**：
  - Redis 必须可达（`master-t.redis:6379`，test 用 DB=0，prod 用 DB=6，上线前确认）
  - MongoDB 从库连接用 `readPreference=secondaryPreferred`
  - CatCouponConfig.LongDayQRCode 默认 1，若商场未配置会走默认值
  - 跨服务 CouponAPI 必须可达，否则 PutInCoupon 失败

## §8 关联文档

- `docs/CARDVOUCHER_RULE_KNOWLEDGE_BASE.md`（待创建）：卡券规则域。本域通过 CVRID 跨库引用 CardVoucherRule。涉及发券配置创建、券规则展示时联读。
- `docs/CARDVOUCHER_INFO_KNOWLEDGE_BASE.md`（待创建）：卡券实例域。本域发券成功后在 Coupon_Ext DB 创建 CardVoucherInfo。涉及发券结果、券生命周期时联读。
- `docs/COUPON_VERIFY_KNOWLEDGE_BASE.md`（待创建）：券核销域。本域 CatOptCoupon 是核销券冻结表，核销域消费。涉及冻结/解冻/核销时联读。
- `docs/MALL_CONFIG_GUIDE.md`（Guide 候选，待创建）：商场上下文与越权防护 Guide。本域 MallID 跨库引用 SP_Mall.Mall，mid→mallID 越权防护机制需 Guide 统一说明。
- `docs/EXCEPTION_FILTER_GUIDE.md`（Guide 候选，待创建）：异常处理与管道 Guide。API.Filters/McExceptionFilter.cs（Git fix acb515ff760a 涉及异常机制调整）。

## §9 覆盖度与待补充项

- **代码推断覆盖**：
  - 实体：CatSendCoupon, CatSendCouponRecord, CatPutInCouponManage, EDSendCountRecord, SendCouponTrace, ReceiveOrder, CatCouponConfig 已读全字段
  - 状态枚举：CatSendStatus, CatSendCouponType, ReceiveState, VerificationType 完整值已确认
  - 入口：CatManagerController 12 个端点 + CatManagerService 核心方法签名已覆盖
  - 表：CatCoupon DB 7 个核心集合字段已覆盖
  - 流程：发券主流程、库存校验、投放、微信回调已覆盖

- **领域语言统一**：主称谓已确认（发券配置/投放管理/发券记录/每日发券计数/发券追踪/领取订单/商场配置）。仍待确认：JoinMallUserIDList 的白/黑名单语义。

- **用户/资料补充**：用户在 Q&A 中对 6 个深度问题均答「不确定」，缺少用户经验输入。需求文档、接口文档、测试用例、老手经验均无。

- **多源证据补强**：
  - 已读取：代码（codegraph）、MongoDB catalog（4 DB / 320 集合）、Git 历史（85 commits，6 条 fix 线索）
  - DB 证据补强：EDSendCountRecord 字段确认每日计数机制；CatSendCoupon 字段确认 EPMaxGet/EPEDMaxGet/EDMaxSend 语义；CatSendCouponRecord.OperateTime 注释确认长效二维码用冻结时间

- **Q&A 补充**：0 条隐性约束来自用户（全部「不确定」），6 条来自代码 + Git fix 线索推断。

- **待补充**：
  1. GrantStatus / State / AttributeType 枚举完整值
  2. JoinMallUserIDList / JoinShop 的白名单/黑名单语义（需用户业务经验）
  3. 跨库副本现象（CatCoupon vs Coupon_Ext）的主存判定
  4. EDSendCountRecord.UpdateGetCount / RestoreCount 的原子操作实现细节（是否用 FindOneAndUpdate）
  5. CatOptCoupon 实体完整字段（本域只读关键字段，完整定义在券核销域）
  6. 测试用例断言、运行时 SQL、前端菜单叫法
  7. 长效二维码生成时机（是创建 CatSendCoupon 时生成，还是首次扫码时生成）
  8. MP 后台 CatCouponController 7 个端点的完整签名（仅知 commit 热点，未读方法体）

<!-- 该文档由 doc-init 生成于 2026-07-07；定位：AI 修改猫管家发券渠道业务域前的快速参考文档；基线 commit: c7b96f5 -->
