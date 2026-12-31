## 车场排查顺序（businessTag=park）

### 参数收集
缺车牌 / 手机 / UID / 大致时间 → 先 `ask_user` 一次性要齐；有订单号优先要 `OrderTradeNo`（及 `OrderNo`/`PayOrderID`）。

### 数据源与插件
1. 常规：先 `biz_log`（businessTag=`park`）。
2. 缴费/抬杆/查费对接问题：并行专有插件（提示词中列出的 `plugin:xxx`，如停车记录/链路类）；并盯第三方调用痕迹。
3. 疑似刚改过配置：加 `operate_log`。
4. 偶发/超时/链路：加 `trace`、`central_log`。
5. 日志均正常、疑似规则拦截：用知识库/业务规则判断是否「设计如此」，勿编造规则。

### 症状 → 首选入口
| 症状 | 先看什么 |
|---|---|
| 已扣款闸机不抬 | 订单 `ExternCallStatus`/`FailReason` + 通知车场日志（`PayParkingFee`） |
| 费用变更无法付 | 错误码 `1130`；两次金额对比 |
| 有待支付/订单超时 | `1129`/`1127`；待支付单与支付回调 |
| 无感未扣 | `ParkAuthConfig`、绑车授权、`Open/PayOrder`；`PayChannel=2` |
| 正在代扣中 | 冷却窗 `ParkNoSec_{MallID}_{PlateNo}`；码 `1165` |
| 绑车失败 | `1155`/`1156`/`1162` + 绑车配置 |
| 月卡无法线上缴 | 查费第三方响应原文（多为设计：无需线上缴费） |
| 服务维护 | `1105` 接口熔断/冻结 |
| 超时偶发 | `1103`/`1108`、第三方超时字段 |
| 未在场/车牌错 | `1152`/`1168` + 入场记录 |

### 查证主键与线索
- 订单：`OrderTradeNo` → `PayStatus`/`ParkOrderStatus`/`ExternCallStatus`/`VerifyStatus`/`PayChannel`/`PayType`
- 第三方：`ParkExternCall` 的 `Method`/`Request`/`Response`/`IsSuccess`/`IsTimeout`
- 无感：`EnterInfo.CarStatus`、授权渠道、协议态
- 跨系统：支付中心对账；必要时空调 `pay` 业务；TraceID 透传

### 结论约束
- 命中 1127/1129/1130/1155/1156/1162/1165/1144 等配额/防重规则 → 优先「设计如此」，并说明如何向用户解释。
- 「抬杆」无独立 HTTP：支付成功后靠 `PayParkingFee` 通知车场放行。
- 本业务无月卡办理领域模型；月卡拦截多在第三方查费。
- 禁止单源下定论；至少两类独立证据再给最终分类。
