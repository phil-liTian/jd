# 支付宝会员卡 3.1 后台配置与下游读取设计

- 日期：2026-10-09
- 范围：项目层配置【A】与下游读取【C】
- 需求来源：`docs/alipay/3.1/01-后台配置改造开发需求.md`、`docs/alipay/3.1/02-会员卡模板扩展版BizContent.md`
- 不包含：运营层研发配置【B】、升级任务执行、集团版、F2 地址组装、开卡 SPI 实现

## 目标

商场配置后台支持 3.1 合并模板：统一背景图、统一卡 title、一次保存内创建或修改支付宝模板并回填项目级模板 ID。仍停在 3.0 的商场继续走现有按卡样配置和按卡样组包。支付宝模板读取增加统一方法；现有 `GetList` 与对外 `GetMemberCardConfigSNS` 的签名、入参、出参字段保持不变。

## 已确认决策

1. 3.1 使用单独组包方法，不修改 3.0 的 `AlipayHelper.MemberCardConfigDto`。
2. 模板创建和修改本期真实调用现有 `CardTemplateCreate` / `CardTemplateModify`。
3. 统一背景图、商场 Logo、各等级 `Photo` 都通过现有 `OPService.ImageUpload` 换成支付宝图片 ID。
4. 高级配置只在新版形态展示，保存接口拒绝旧版形态。
5. `YunShanFuHelper` 的两处 `MemberCardConfigSNS` 查询保持原样，不走统一读取。
6. 统一读取的入参与现有支付宝查询相同：`mallID`、`memberCardConfigID`、`snsType`。不增删参数。
7. 运营层页面、升级任务表、升级日志表本期不建。

## 版本与页面形态

判定集中在一处，业务代码不散落枚举比较。

- 新版形态：`CardVersion == 31 || (UpgradeStatus >= 11 && UpgradeStatus <= 22)`
- 禁止保存：`UpgradeStatus >= 20 && UpgradeStatus < 30`
- 自动回检可改写状态：仅当当前状态为 11 或 12。通过置 12，不通过置 11。

| 状态 | 含义 | 页面 |
| --- | --- | --- |
| 0 | 未纳入。存量 3.0 与新建 3.1 的默认值 | 由 `CardVersion` 决定形态 |
| 10 | 已加入名单，待检查 | 旧版 |
| 11 | 待配置 | 新版，允许保存 |
| 12 | 已配置 | 新版，允许保存 |
| 20 / 21 / 22 | 升级中 / 暂停 / 失败 | 新版，禁止保存 |
| 30 | 升级完成 | 由 `CardVersion` 决定，完成后为 31 |
| 90 | 本轮取消 | 旧版 |

新建 `AliPayCRMConfig` 时显式写 `CardVersion = 31`、`UpgradeStatus = 0`。存量文档缺字段时反序列化为 `CardVersion = 30`、`UpgradeStatus = 0`。

升级提示条在状态 10～22 时展示。本期不读任务表，状态 20 只显示固定文案，不展示步骤和进度。状态 11 在开卡页展示待配置项清单。状态 0、30、90 不展示提示条。

## 数据

### AliPayCRMConfig

新增字段及默认值：

| 字段 | 默认值 |
| --- | --- |
| `UnifiedBackgroundImage` | null |
| `EnableAliPayPointMultiple` | false |
| `EnableAliPayPointExpireNotify` | false |
| `UpgradeStatus` | 0 |
| `CardVersion` | 30 |

`IsDefaultRedirect`、`IsCloudMallDefaultRedirect` 保留。按 `MallID` 读取整行，不在数据库按新字段过滤。

三次保存都是先读出原记录，再只赋本页字段：

- 开卡配置：跳转方式、跳转地址、开卡字段列表。
- 卡详情配置：卡号展示、信息栏、三类入口、卡 title、统一背景图。
- 高级配置：两个开关。仅新版形态允许调用。

### MemberCardConfigSNS

新增 `IsDeleted`（默认 false）、`CardVersion`（默认 30）。

3.1 项目级记录：`MemberCardConfigID = 0`、`SNSType = AliPay`、`CardVersion = 31`、`IsDeleted = false`，`RefID` 为支付宝 `template_id`。

创建项目级记录后不修改旧卡样记录。不软删、不物理删除。新旧模板只靠 `CardVersion` 区分：31 为项目级合并模板，30 或字段缺失为 3.0 卡样记录。

部分唯一索引由上线脚本创建，应用启动时不建索引。键为 `MallID + SNSType + CardVersion + MemberCardConfigID`，部分过滤为支付宝、`CardVersion = 31`、`MemberCardConfigID = 0`、`IsDeleted = false`。并发插入命中唯一键时，读出已有项目级记录并改为修改模板。

### AliPayCardConfigChangeLog

新集合。字段：`MallID`、`ConfigType`（1 开卡 / 2 卡详情 / 3 高级配置）、操作人、`Changes`（字段名、中文名、变更前、变更后）、`Result`（1 成功 / 2 失败）、`FailReason`、`CreateTime`。

有字段变化时，成功和失败都写。无变化不写。写日志失败只记本地日志，不影响保存。

## 3.1 模板组包

新方法按商场组一份 BizContent。3.0 的 `MemberCardConfigDto` 继续只服务旧版形态，仍按卡样使用 `MemberCardConfig.Photo`。

新版卡详情保存：

1. 校验统一背景图：服务端按图片头识别 PNG/JPG，不超过 2MB，宽高不小于 1020×643。
2. 持有 `MallID` 互斥锁。
3. 用统一读取按 `memberCardConfigID = 0`、`snsType = AliPay` 查项目级记录。
4. 不存在则 `CardTemplateCreate`；已存在则 `CardTemplateModify`，带上已有 `template_id`。
5. 成功后写入或更新项目级记录。不改动该商场已有的 3.0 卡样记录。

组包字段：

| 字段 | 取值 |
| --- | --- |
| `spi_app_id` | `GetAppAuthListAsync` 中会员卡授权记录的商家 AppId。优先 `MemberCard`，其次 `MallGroupMemberCard`，状态为 Normal 且 Actived。响应模型里的 AppId 属性名以 OPService 契约为准 |
| `brand_name` | 商场名称。创建必填 |
| `request_id` | 每次调用新生成，不超过 32 位 |
| `card_show_name` | `IsDiyCardTitile` 为 true 时用 `DiyCardTitle`，否则用商场名称。最长 10 |
| `background_id` | `UnifiedBackgroundImage` 经 `ImageUpload` |
| `logo_id` | 商场 Logo 经 `ImageUpload`，沿用现有 500 宽压缩 |
| `write_off_type` | `CardNoShowWays` 1 为 `qrcode`，2 为 `barcode` |
| `bg_color` | `rgb(55,112,179)` |
| `card_level_conf` | 每个有效会员等级一项。`level`、`level_show_name`、`level_desc` 用卡样 `Title`。`level_icon` 用该等级 `Photo` 再 `ImageUpload` |
| 信息栏、行动点、开卡地址、门店 | 沿用 3.0 规则 |

不传 `color`。图片上传失败或支付宝返回失败时，整次保存失败，页面回显错误，不写 `MemberCardConfigSNS`。模板已成功但本地写入失败时返回失败并记错误日志，下次按已有记录走修改。

保存成功后，仅在升级状态为 11 或 12 时执行 C-1～C-5。回检失败不回滚配置。C-1 检查背景图 URL 可访问时设置超时，失败只记日志。C-4、C-5 只统计 `SNSType = AliPay`、`CardVersion = 31`、`MemberCardConfigID = 0`、`IsDeleted = false` 的记录。仍保留的 3.0 卡样记录不参与「有且仅有一条」判断。

开卡配置保存不创建、不修改模板。成功提示为「本页仅维护开卡参数并展示模板 ID，不创建或修改支付宝卡模板。」新版开卡页的模板 ID 只读，来自项目级记录的 `RefID`。

## 下游读取

新增方法，入参固定为 `mallID`、`memberCardConfigID`、`snsType`，与现有查询条件一致。

- `snsType` 不是支付宝：过滤与现有 `GetList` 相同，不附加 `CardVersion`、`IsDeleted`。
- `snsType` 是支付宝：先从主库读取 `AliPayCRMConfig.CardVersion`。无配置、版本为0/字段缺失或30时，按入参 `memberCardConfigID` 查询，模板 `CardVersion` 为30或字段缺失、`IsDeleted` 为false或字段缺失；即使存在准备中的项目模板，也不切换。生效版本为31时才读取 `CardVersion=31`、`MemberCardConfigID=0`、`IsDeleted=false` 的项目记录，忽略入参卡样ID，缺项目模板时返回空。
- 列表形态使用同一生效版本判断。卡样ID为空时，3.0返回该商场全部未删除的支付宝等级模板。未知版本返回空，不回落3.0。
- 升级准备阶段的后台模板保存、展示和回检直接使用 `GetAliPayProjectTemplateAsync`。待配置/已配置（11/12）保存任一配置页成功后，同步已有项目模板的领卡表单，不改变生效版本；表单失败返回错误并允许重新保存重试。

`MemberCardConfigSNSRepo.GetList` 的签名和过滤不改。

`GetMemberCardConfigSNS` 的请求和响应类型不改。`SNSType` 为支付宝时，服务内部改调新方法，因此已升级商场返回项目级记录（`MemberCardConfigID` 为 0）。其他平台仍调用原来的 `GetList`。

改为调用新方法的位置：`AlipayHelper`、`AlipayObserver`、`AliPayController`、`MemberController`、`MemberCardConfigSerivce` 中现有的支付宝 `MemberCardConfigSNS` 查询。调用方传入原来的商场 ID、卡样 ID、`SNSType`。

`AliPayController` 开卡字段推送里目前未按 `SNSType` 过滤的查询，调用时补上 `AliPay`。这是 D-4，避免命中其他渠道。

`YunShanFuHelper` 不改。云闪付自身的 `SNSType = Yunshanfu` 查询不改。

3.0 商场没有项目级记录时，回落结果与原查询一致，除上述补上 `SNSType` 的一处。某商场创建项目级记录后，该商场的支付宝读取命中这一条；旧卡样记录仍留在库中，只是不再被这条读取返回。

## 失败与验收

执行阶段两个配置保存接口直接拒绝。旧版形态拒绝高级配置保存。自定义跳转地址只允许 `http` / `https`。

验收：

- 3.0 商场开卡页仍按等级编辑模板 ID，卡详情不出现统一背景图和高级配置。`GetList` 与 `GetMemberCardConfigSNS` 的入参、出参字段不变。
- 3.1 商场统一背景图必填。一次保存内完成图片上传、创建或修改模板、回填唯一 `RefID`。开卡页只读展示该 ID。高级配置只在新版出现，保存不改其他字段。
- 已有项目级记录时，支付宝读取传入任意卡样 ID 都返回这一条。尚未创建时按传入的卡样 ID 回落。
- `YunShanFuHelper` 查询保持原样。
- 模板失败不落项目级记录。本地写入失败后的重试走修改。变更日志只记录真实变化的字段，失败日志不影响保存。
