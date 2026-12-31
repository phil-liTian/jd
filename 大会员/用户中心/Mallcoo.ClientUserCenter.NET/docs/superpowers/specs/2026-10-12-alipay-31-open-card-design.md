# 支付宝会员卡 3.1 开卡接口设计

- 日期：2026-10-12
- 范围：用户中心 3.1 开卡、开卡成功写 `MallCardSNS`、假卡号回写真实卡号、小程序开卡参数
- 需求来源：`docs/alipay/3.1/03-会员卡开卡接口开发需求.md`（v0.4）
- 不包含：SPI 验签与网关、三秒等待、五分钟 `card.query`、失败通知删卡、未加白熔断、存量迁移、集团版、F2–F5、小程序页面与模板创建

字段、失败码和验收条目以需求文档为准。本文只记录已确认的实现决策，以及相对 v0.4 的一处格式变更。

## 已确认决策

1. 四条初版口径锁定：等级传 `CardTitle`；3.1 绕开 `CardOpen`；黑名单和风控在本接口拦截并把失败码返回 OP，不写 Redis；幂等唯一索引只覆盖 `MallID + SNSType + MsgID`。
2. 采用方案一。新建开卡服务。`AlipayObserver.MallCardUpdate` 在 3.1 且该用户还没有正常支付宝 `MallCardSNS` 时不调用 `CardOpen`。
3. 假卡号回写不新增定时器。真实卡号写出后，沿用 `MemberOpenManage` 已投递的 `MallCardSNSTask`（`Act = 2`）。该任务经 `TSPMallCardSNSTaskService` 进入 `MallCardUpdate`，再调用回写方法。`UserCardNotify` 的 `NORMAL` 分支写入 `MallCardSNS` 后调用同一个方法。
4. 假卡号为 24 位：`ALI` + `yyyyMMddHH` + 自增 ID 左补零到 11 位。这是相对需求 §5.2「`ALI{yyyyMM}{11位}`、总长 20」的变更。唯一性仍来自自增 ID。假卡号只写入 `MallCardDistributeRecord.RefID`，不写入 `MallCard.CardNo`。
5. 不新增 Service Client SDK。OP 直接调 HostWeb。

## 架构

两条新入口：

- `POST /AlipayNotify/OpenCard`：`AlipayNotifyController` 转发到开卡服务。Action 名不带 `Async`，返回 `ResponseModel<T>`。Area 前缀不出现在 URL 中。
- `POST Alipay/GetOpenCardParams`：`Mallcoo.ClientUser.WebApi` 的 `AlipayController`，返回现有 `{m,d,e}`。

`UserCardNotify` 的 URL 和 `ApliUserCardNotifyRequest` 不新增。`UNBUND` 仍走现有删卡，不看版本。

3.0 的 `OpenCardFromAli`、`GetCardActivateUrl`、`GetConfig`、`CardOpen` 保持原路径。

开卡接口不写 `MallCardSNS`，不回调支付宝。

## 程序集边界

`Mc.ClientUser.Service` 通过 Business 引用 `Mc.ClientUser.ThirdPartAgentOnline`。观察者不能反向引用 Service。

| 单元 | 程序集 | 原因 |
| --- | --- | --- |
| `AliPayOpenCardService.OpenCard` | `Mc.ClientUser.Service` | 要调用 `MallCardService.PostMallCard` |
| `AliPayOpenCardNotify.OnCardOpened` | `Mc.ClientUser.ThirdPartAgentOnline` | `UserCardNotify` 与 `AlipayObserver` 都要调用 |
| `AliPayOpenCardNotify.TryRewriteExternalCardNo` | 同上 | `MallCardUpdate` 必须能直接调用 |
| `GetOpenCardParams` | `Mallcoo.ClientUser.WebApi` | 用户 API 不引用 ThirdPartAgentOnline，已引用 `Mc.OPService.Client` |

`AliPayCardService` 已存在，开卡不放进该类。

用户 API 取 `TemplateAppId` 时，在 WebApi 内调用 `GetAppAuthListAsync`，优先级与 `AliPayProjectTemplateSaver.ResolveSpiAppIdAsync` 相同：先取已激活的 `MemberCard`，否则 `MallGroupMemberCard`，用其 `AuthAppId`。不把该方法改成跨程序集可见，也不把 ThirdPartAgentOnline 引到用户 API。

## 组件

### 契约

放在 `Mc.ClientUser.Service.ContractModel`。

- `AliPayOpenCardRequest`：`MallID` 加 SPI 业务字段 `template_id`、`out_serial_no`、`biz_card_no`、`user_id`、`open_id`、`union_id`、`user_info`、`scene_code`、`out_string`、`ext_info`。JSON 键用 `[JsonProperty]` 绑到这些原文名。
- `AliPayOpenCardResponse`：`card_info` 含 `biz_card_no`、`external_card_no`、`open_date`、`valid_date`、`level`、`point`、`template_id`。`open_card_ext_info` 只含 `is_new_member`。不返回 `balance`、`custom_assets`、`mdcode_info`、`front_text_list`、`front_image_id`、`activity_id`、`result`。

### 开卡服务

`AliPayOpenCardService.OpenCard` 负责准入、幂等、查找或注册用户、绑定 `UserSNSInfo`、必填校验、调用 `PostMallCard`、组响应。成功才写 `MallCardDistributeRecord`。

用户标识：`user_id` 与 `open_id` 至少有一个。`OauthID` 和幂等记录 `OpenID` 优先 `user_id`，否则 `open_id`。

处理顺序对齐美团 `OpenMemberCardAsync`，渠道改为支付宝，`DataSource = MiniAliPay`。已有正常绑定的 `UserSNSInfo` 不重复插入，也不改已有 `OauthID`。是否已绑定按商场 + 用户 + 支付宝渠道判断。用户资料只补空字段。

`PostMallCard` 返回成功、已是会员、开卡处理中时继续组响应。其他错误码原样返回，不写幂等记录。

### 幂等记录

`MallCardDistributeRecord` 新增：

| 字段 | 含义 |
| --- | --- |
| `IsNewMember` | 第一次成功响应的 `is_new_member`。写入后不改 |
| `ExternalCardRewritten` | 假卡号换号已成功时为 true。默认 false。`RefID` 仍保留假卡号 |

查询新增按 `MallID + SNSType.AliPay + MsgID`。现有「用户 + 商场 + 渠道」查询留给美团。`MsgID` 存 `biz_card_no`。`RefID` 存第一次返回的 `external_card_no`。

唯一索引由上线脚本创建，应用启动不建。键为 `MallID + SNSType + MsgID`，部分过滤为 `SNSType = AliPay`，避免约束已有美团记录。不把 `RefID` 放进唯一键。脚本放在 `docs/alipay/3.1/`，`SNSType` 使用枚举 `AliPay` 的实际存储值。

并发插入冲突后读出已有记录，按重试分支返回。

### 通知与观察者

`AliPayOpenCardNotify.OnCardOpened`：仅 `CardVersion == 31`、`Event_Code = CARD_STATUS_CHANGE`、`Card_Status = NORMAL` 时执行。按 `MallID + Biz_Card_No` 读幂等记录。没有记录则记日志并返回成功，不插入 `MallCardSNS`。没有相同 `RefID = Biz_Card_No` 的正常 `MallCardSNS` 时插入一条：`RefID = Biz_Card_No`，`OpenID = AlipyUID`，`SNSType = AliPay`，`UserID` 取幂等记录。已有则直接成功。插入或已存在之后调用回写。

`CardVersion` 缺字段视为 30。非 31 的 `NORMAL` 不读不写 `MallCardSNS`，直接成功。

`AlipayObserver.MallCardUpdate`：商场开通了支付宝渠道之后，若 `CardVersion == 31` 且该用户没有正常支付宝 `MallCardSNS`，直接返回成功，不把动作改成新增，不调用 `CardOpen`。返回前仍调用回写（此时缺 SNS，回写方法自己返回）。`ResponseModel` 的默认码是成功，因此这条 SNS 任务会被现有 TSP 当作成功删掉，不会反复 `CardOpen`。

已有 `MallCardSNS` 时先调用回写。这次调用已经向 OP 发出换号更新时，同一次 `MallCardUpdate` 不再发送 `AlipayHelper.MallCardDTO` 的 `state = 2` 组包。换号条件不成立（已回写、`RefID` 已是真实卡号、或还没有真实 `CardNo`）时，积分和卡信息更新仍走现有 `CardUpdate`。换号调用失败时，本次 `MallCardUpdate` 返回失败，让尚未结束的 SNS 任务按现有失败路径重试。

### 回写

`TryRewriteExternalCardNo` 同时满足才调用 OP `CardUpdate`：

1. `CardVersion == 31`。
2. 幂等记录存在，`ExternalCardRewritten == false`，且 `RefID` 匹配 `^ALI\d{21,}$`。常规假卡号是 24 位；自增 ID 超过 11 位时数字更长，仍然视为假卡号。
3. `MallCard.CardNo` 已有值。
4. 存在正常 `MallCardSNS`，且 `RefID` 等于这次的 `biz_card_no`。

报文：

| 字段 | 取值 |
| --- | --- |
| `target_card_no` | `biz_card_no` |
| `target_card_no_type` | `BIZ_CARD` |
| `card_info.external_card_no` | 真实 `MallCard.CardNo` |
| `card_info.template_id` | 3.1 项目级模板 `RefID` |
| `card_info.point` / `level` | 当前积分的十进制字符串、当前 `CardTitle` |

不写 `changed_point`，不传 `ext_info.trade_no`。不复用 `AlipayHelper.MallCardDTO` 里 `state = 2` 的组包。

OP 返回成功后把 `ExternalCardRewritten` 置为 true，`RefID` 不变。失败不置位。由 `MallCardUpdate` 触发且 SNS 任务会按失败重试时，靠该任务重试。由 `UserCardNotify` 触发、或 SNS 任务已经按成功删掉时，补投一条 `MallCardSNSTask`（`Act = 2`），让现有 TSP 重试。未加白和无权限不熔断、不删卡。

开卡当时 `RefID` 已是真实卡号的，不调用换号。

### 开卡参数

请求复用 `AlipayActivateUrlApplyRequest`。`BusinessSourceID <= 0` 时的缺省、`DataSource == 0` 时改为 `MiniAliPay`，与 `GetCardActivateUrl` 相同。`OutString` 拼接与 `GetAlipayCardActivateUrl` 相同：`MallID$BusinessSourceID$BusinessSourceData$DataSource$LoginType$UseRiskControl$TDBlackBox`，`BusinessSourceData` 中的 `$` 换成 `_`。

响应新增 `AlipayOpenCardParamsData`：`TemplateId`、`TemplateAppId`、`OutString`、`PageType`。`PageType` 固定 `half`。`TemplateId` 为未删除的 3.1 项目级模板 `RefID`（`CardVersion = 31`、`MemberCardConfigID = 0`）。

| `m` | 条件 |
| --- | --- |
| `1` | 版本为 31，四个字段都有值。升级状态不参与 |
| `2` | 缺 `MallID`、版本不是 31、没有项目级模板、或取不到 AppId |
| `-1` | 查商场配置或向 OP 取 AppId 时抛错 |

`m` 不是 `1` 时 `d` 为空。

## 数据流

准入同时满足才继续：`CardVersion == 31`；`MallConfig.CRMSNSTypeList` 包含支付宝；存在未删除的 3.1 项目级模板且 `template_id` 等于其 `RefID`。不看 `UpgradeStatus`。

命中幂等记录：不注册用户，不调用 `PostMallCard`，不改 `RefID` 和 `IsNewMember`。猫酷卡已有真实 `CardNo` 时，响应 `external_card_no` 用真实卡号；否则用记录上的 `RefID`。

未命中：按手机号在集团项目下查找未删除用户，没有则注册。用户冻结或已有猫酷卡且卡冻结则拒绝。无猫酷卡时，用 `AliPayCRMConfig.AliPayOpenCardFieldList` 中「开卡且必填」的字段校验 `user_info`。性别只接受「男」「女」。不满足则拒绝，不调用 `PostMallCard`。

无猫酷卡才调用 `PostMallCard`。组响应前再读一次卡。有 `CardNo` 则 `external_card_no` 为真实卡号，积分和等级取该卡，`IsNewMember = true`。没有则生成 24 位假卡号，`point` 为 `"0"`，等级为默认卡样名称，`IsNewMember = true`。已有正常猫酷会员不调用 `PostMallCard`，`IsNewMember = false`，返回真实卡号、当前积分、当前 `CardTitle`。

`open_date`：已有会员取 `MallCard.CreateTime`，新会员取本次请求时间，格式 `yyyy-MM-dd HH:mm:ss`。`valid_date` 固定 `2120-01-01 23:59:59`。`biz_card_no` 与 `template_id` 回显请求。

卡号与通知的先后：

- 先有真实卡号、通知未到：`MallCardUpdate` 里回写因缺少 `MallCardSNS` 而返回。`NORMAL` 写入 SNS 后再回写。
- 先有 SNS、卡号未到：通知里回写因没有真实 `CardNo` 而返回。异步开卡成功投递的 `MallCardSNSTask` 到达 `MallCardUpdate` 后再回写。

## 错误处理

准入失败、缺必填、模板不匹配、格式非法、冻结、黑名单、风控拦截：`Data` 为空，不插入幂等记录，不调用 `PostMallCard`。码与文案按需求 §4.4。黑名单和风控使用用户中心现有拦截，失败码原样返回。

`out_serial_no`、`union_id`、`scene_code`、`out_string` 只记日志。`ext_info` 保留在请求模型里，本期不使用。开卡接口不从 `out_string` 解析商场 ID。

日志沿用现有追踪，至少打出：`MallID`、`biz_card_no`、支付宝用户标识、用户 ID、是否命中幂等、`IsNewMember`、返回的是真实卡号还是假卡号、`PostMallCard` 的码、`Card_Status`、回写的真实卡号和 `CardUpdate` 结果。不新做指标和告警。

## 测试

不新增整条开卡的集成测试工程。纯规则放在 `Mc.ClientUser.Util`，由 `Mc.ClientUser.Util.Tests` 覆盖：

- 给定自增 ID 和时间，假卡号中间 10 位是 `yyyyMMddHH`，并匹配 `^ALI\d{21,}$`。ID 不超过 11 位时总长 24。
- `user_info` 能解析手机号、姓名、生日、证件号、邮箱、地址；性别「男」「女」写入现有枚举，其他取值视为未填。
- 开卡参数的 `m`：参数齐为 `1`，缺商场、非 31、无模板或无 AppId 为 `2`，异常为 `-1`。升级状态 20、21、22 在参数齐时仍为 `1`。
- 回写门槛：版本、假卡号、真实 `CardNo`、`MallCardSNS`、尚未回写，缺一则不调用。`ExternalCardRewritten == true` 不再调用。

需求 §6 的 15 条在实现时对照调用链核对。其中第 4 条的假卡号长度按本文改为 24。重点核对：3.1 不调用 `CardOpen`；`NORMAL` 才写 `MallCardSNS`；异步开卡完成后由现有 `MallCardSNSTask` 进入回写；3.0 的 `OpenCardFromAli` 和 `GetCardActivateUrl` 保持原路径。
