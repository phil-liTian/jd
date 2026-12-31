# 新商场支付宝会员卡 Tab1 / Tab2 保存修复设计

- 日期：2026-10-22
- 状态：实现、离线回归与独立评审完成；真实环境联调待执行
- 设计修订：按用户意见复用 `MemberCardConfigNotifyAsync`，由 Service 内部分流版本和配置类型。
- 来源：本次对话确认的首次保存失败、表单漏推问题；`docs/alipay/3.1/01-后台配置改造开发需求.md` §5.1、§5.2。
- 范围：新商场 3.1 配置初始化、两个 Tab 的顺序保存、旧页面 ID 为 0 的再次提交、表单同步及失败重试。
- 约束：.NET 6、自定义 MongoDB Repository、现有 HTTP RPC、MP jQuery；升级执行与性能重写另行处理。

## 1. 根因

1. `AliPayController.AliPayCRMConfigDoEdit` 在插入 `AliPayCRMConfig` 前调用 `SaveProjectTemplateAsync`，而 `AliPayProjectTemplateService.SaveProjectTemplate` 拒绝 `storedConfig == null`，使新商场先保存 Tab2 无法到达插入分支。
2. Tab1 在没有 3.1 项目模板时跳过 `CardFormTemplateSetAsync`；Tab2 创建模板后没有补推，成功刷新页面也不会触发 Tab1 保存。
3. 两个保存入口仅在请求 `ID > 0` 时读取已有配置。两个页面先打开、后依次提交时，第二页仍携带 `ID=0`，可能重复插入同一商场配置。
4. 现有表单推送嵌套在有效会员等级非空分支内，只处理异常、不检查 OP 返回码。表单失败可能被当作保存成功。

## 2. 方案比较与选择

| 方案 | 行为与代价 | 结论 |
| --- | --- | --- |
| 复用 `MemberCardConfigNotifyAsync`，Service 按版本与配置类型分流 | 保留现有通知入口与 Tab2 模板先行顺序；兼容扩展请求字段；集中 3.0/3.1 组包及错误返回 | 推荐，按用户意见修订 |
| 模板仍走单独接口，MP 新增表单同步辅助逻辑 | 改动较局部，但把版本与第三方组包继续留在 MP，形成分散的推送入口 | 不采用 |
| 先保存本地配置，再创建模板、推表单 | 模板服务前置校验不变，但模板失败也会留下本次配置，改变现有失败时的落库行为 | 不采用 |

复用通知接口不等于继续发送原有 3.0 参数。现有链路为 `MemberCardConfigSerivce.MemberCardConfigNotify` → `CRMSubject.memberCardConfigNotify` → 各渠道 Observer；支付宝观察者目前使用 3.0 卡样组包，且广播层吞异常。分流后仍使用现有静态服务和 Observer 结构，新支付宝配置通知必须有可检查的结果。

### 通知类型与兼容性

保持原路由和 SDK 方法名，保留 `MallID`、`MemberCardConfigID`、`Act` 现有含义，兼容新增以下请求字段：

- `AliPayConfigType`：默认 0，表示现有会员等级/卡样通知；1 表示支付宝开卡配置/表单同步；2 表示支付宝卡详情模板保存。类型 1/2 只投递支付宝，不广播其他渠道。不能复用 `Act` 的新增/修改值来区分 Tab1/Tab2。
- `AliPayProjectTemplate`：仅类型 2 使用，承载现有 `SaveAliPayProjectTemplateRequest` 的待保存卡详情参数，以保持模板成功后才保存 Tab2 配置的顺序；内外 `MallID` 必须一致。不接收客户端声明的生效版本。

新项目级通知使用 `MemberCardConfigID=0`，每次操作调用一次，不在 MP 按等级循环调用 3.1 通知。旧调用方不传新字段时保持现有多渠道卡样广播。

版本由 Service 读取商场配置决定：已有 3.0 使用原等级模板参数；已有 3.1 使用项目模板参数；无 config 且明确是类型 2 的首次配置请求允许创建 3.1 模板。现有 3.0 状态 11/12 的待升级模板配置仍按当前规则处理，不提前修改生效版本。

普通等级变更仍保留各渠道通知，其中支付宝 Observer 也须按存储版本选择组包：3.1 修改项目级模板的等级数据，不把 3.0 卡样 BizContent 发给 3.1 模板。

## 3. 配置查找与字段归属

两个保存入口在权限校验后读取配置：请求 `ID > 0` 时按 `ID + MallID` 读取；请求 `ID=0` 时按 `MallID` 从主库优先读取。若 ID 为 0 但已有配置，复用真实 ID 并走编辑流程。请求非零 ID 未命中时返回明确失败，不能返回假成功或插入新配置。

- 真正新增配置显式写 `CardVersion=31`、`UpgradeStatus=0`。
- Tab1 只写开卡字段、两类跳转配置和修改人信息。
- Tab2 只写卡详情字段和修改人信息。
- 保留现有版本、升级状态检查和 CAS 保存机制；本次不重写它。
- 第二个页面依次提交时不得清空另一个页面已保存的字段。

本次解决依次保存与失败后的 ID 为 0 重试，不承诺多实例同时首次插入的全局唯一性；不会以进程内锁冒充分布式防重，也不自动创建或变更历史数据索引。

## 4. 模板保存准入与顺序

`AliPayProjectTemplateService.SaveProjectTemplate` 将无配置的新商场作为合法首次创建场景。已有配置继续执行现有新版形态及禁止保存校验，不能借请求参数把旧版商场直接改成 3.1。

Tab2 保持原顺序：参数处理 → 调用 `MemberCardConfigNotifyAsync`（类型 2）保存项目模板 → 保存本页配置 → 调用同一接口（类型 1）同步开卡表单。类型 2 的 Service 分支复用 `AliPayProjectTemplateService` / `AliPayProjectTemplateSaver` 内部实现。模板服务无需写入 `AliPayCRMConfig`，也不接受客户端传入的开卡字段来覆盖 Tab1。

Tab1 在持久化成功后调用 `MemberCardConfigNotifyAsync`（类型 1）。该类型仅同步表单，不重新上传背景图或创建、修改卡详情模板。

- 模板调用失败：返回失败，不插入或更新本次 Tab2 配置。
- 模板成功、本地配置保存失败：返回失败；保留已创建的项目模板，重试时按已有模板走修改。
- 配置成功、表单同步失败：保留配置与模板，返回说明配置已保存、表单同步失败的提示；再次保存可重试，不重复创建模板。

## 5. 3.1 表单同步

两个 Tab 在本页配置持久化成功后共用 `MemberCardConfigNotifyAsync` 的类型 1 分支；表单读取、字段组包与 OP 调用放在 Service/支付宝通知实现中，MP 只负责保存配置和检查通知结果。

1. 读取该商场最新已保存配置，确认生效版本为 31。
2. 只读取 `MallID + SNSType=AliPay + CardVersion=31 + MemberCardConfigID=0 + IsDeleted=false` 的项目模板，不能回落到 3.0 等级模板。
3. 尚无项目模板：允许 Tab1 保存成功，等待后续 Tab2 创建模板后同步。
4. 有项目模板：按最新 Tab1 配置组装并调用 `CardFormTemplateSetAsync`，不受有效会员等级列表是否为空的限制。
5. 手机号固定为开启且必填；Tab1 尚未保存或字段列表为空时，至少推送必填手机号。其他字段沿用现有字段名，仅 `IsOpenCard=true` 的字段参与；按 `IsMust` 分成 required 和 optional，避免重复字段。
6. OP 返回空、非成功码或抛出异常都视为同步失败，记录商场、模板和错误原因，并向页面回显。只有 OP 成功才视为同步完成。

3.1 Tab1 复用 `MemberCardConfigNotifyAsync`，通过配置类型表达只同步表单；3.1 Tab2 也使用该接口，先保存模板，再在本页持久化后补推表单。新类型的错误由 Service 返回，避免经过现有吞异常的广播分支被误报成功。生效版本仍为 3.0 的商场保持原有等级通知、表单推送和升级状态规则。

无后台定时补偿或全量扫描。恢复方式为再次保存任一 Tab；每次 3.1 同步只针对当前商场的单个项目模板。

## 6. 保存顺序验收

| 场景 | 预期 |
| --- | --- |
| 新商场先存 Tab2 | 模板成功后插入一条 31/0 配置，推送至少必填手机号；模板失败则本次配置不落库 |
| Tab2 → Tab1 | 更新同一条配置；保留卡详情，推送完整 Tab1 字段，不创建另一张模板 |
| 新商场先存 Tab1 | 插入一条 31/0 配置；无模板时允许成功，不创建卡模板 |
| Tab1 → Tab2 | 保留已保存开卡字段与跳转配置；创建模板后立即推送这些字段 |
| 两页先打开，再依次保存，第二次仍为 ID=0 | 复用已有配置 ID，不新增第二条配置、不覆盖另一页字段 |
| 表单返回失败或异常后重试 | 第一次回显同步失败且保留配置；重试复用配置和模板并再次推表单 |
| 已有项目模板但无有效会员等级，保存 Tab1 | 仍推送项目模板表单，不受旧等级列表外层条件阻挡 |
| 生效版本仍为 3.0 | 不执行新增的 3.1 表单同步，不改变原有版本或开卡接口行为 |
| 旧调用方不传新通知字段 | 保持默认类型 0 的多渠道通知；支付宝按存储版本组包，其他渠道收到原有卡样通知 |
| 3.1 支付宝配置通知 | 只投递支付宝，单次项目级处理；不会按等级重复创建模板或广播其他渠道 |
| 3.1 Tab1 更新表单 | 不重新上传背景图、不修改卡详情模板；表单失败由通知接口返回 |
| 非零 ID 不存在或不属于该商场 | 明确返回失败，不插入配置、不调用模板或表单服务 |

## 7. 实施边界与验证

预期影响 `AliPayController.cs`、`MemberCardConfigSerivce.cs`、`MemberCardConfigCModel.cs`、`AlipayObserver.cs`、`AliPayProjectTemplateService.cs`，以及用于表单组包/同步的聚焦辅助代码和现有 xUnit 测试项目。保持现有 RPC 路由与 SDK 方法，兼容扩展请求字段；保持静态服务与 Repository 获取模式。不新增框架，不调整 `GetCardActivateUrl`、`GetOpenCardParams`、OpenCard 校验及升级任务。

按 TDD 执行：先写并运行失败用例，证明无 config 的模板准入、两种保存顺序和漏推问题；再做最小修复；回归验证以上场景及已有 3.0 行为。在数据库与 OP 边界使用测试替身，生产流程本身参与验证，不能只用源码字符串断言代替行为测试。

测试按职责归属：`Mc.ClientUser.MP.WebSite.Tests` 保留 MP 配置保存编排，使用通知函数替身，不引用 Service 或 ThirdPartAgentOnline 实现；`Mc.ClientUser.Service.Tests` 承载模板准入、通知分流、表单同步、旧模板查询和 MsgPack 契约测试，仅直接引用 Service 项目；`source/tests/Mc.ClientUser.Integration.Tests` 承载两端真实业务流程的组合测试，仅直接引用 MP.Business 和 Service。组合测试使用数据库与 OP 替身，不连接真实 MongoDB、RPC 网络或支付宝。Service 测试加入 Service 解决方案，组合测试按项目单独执行。

完成后构建 MP 与 Service Host，运行相关 xUnit 测试，进行独立代码评审并修复重要问题。单元测试与替身不能证明支付宝真实组件行为，真实 OP 联调按两种保存顺序核对模板表单和开卡回传字段。

## 8. 设计自审

- 保存顺序、失败后的保留数据、重试入口均明确。
- 通知入口复用；版本与配置类型由 Service 分流，3.1 表单不依赖旧等级列表。
- 固定必填手机号与 OpenCard 当前入口要求一致。
- 未引入升级任务、后台扫描、新 RPC 路由或全局数据治理；请求只增加兼容字段。
- 类型 1/2 的推送错误可返回；类型 0 的其他渠道广播语义保持一致。
- 验收覆盖首次保存、另一页字段保留、旧 ID、错误返回、失败重试和 3.0 回归。

## 9. 交付结果

已按本设计实现，实施记录见 `docs/superpowers/plans/2026-10-22-alipay-new-mall-config-save.md`。首次实现时相关测试共 61/61、公共支付宝规则测试 100/100 通过，MP.WebSite 和 Service.HostWeb 构建通过，独立评审没有 Critical/Important 问题。用户随后要求按职责拆分测试项目；最新依赖检查及回归结果见实施计划 Task 4。

生产数据库读写/CAS、HTTP RPC 网络及真实 OP 尚未联调；本次证据覆盖离线保存编排、查询契约和 MsgPack 协议编码。升级执行及性能重写保持后续独立处理。
