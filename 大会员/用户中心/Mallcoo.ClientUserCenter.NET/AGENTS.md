# AGENTS.md - 用户中心项目 AI 开发指引

## 项目简介

Mallcoo(猫酷)用户中心系统，基于 .NET 6，微服务架构，包含8个可部署服务站点。

业务领域文档入口：美团点评会员通见 `docs/美团点评/00_文档目录.md`（联调/UAT/实施/表清单/排障）；支付宝见 `docs/alipay/`。

## 开发前必读

在进行任何开发工作前，**必须先阅读**以下规则文件以了解项目规范：

- `.joycode/rules/architecture.md` — 项目架构、服务映射、技术栈、调用关系
- `.joycode/rules/coding-conventions.md` — 编码规范、命名、DI模式、响应模型
- `.joycode/rules/frontend-conventions.md` — 前端规范(MP后台jQuery/Bootstrap、Mobile端WeUI)
- `.joycode/rules/api-service-conventions.md` — API通信、Service Client SDK、MQ
- `.joycode/rules/data-access.md` — MongoDB Repository、ES、Redis、RabbitMQ
- `.joycode/rules/mp-development.md` — MP后台新功能开发全流程
- `.joycode/rules/webapp-development.md` — WebApi接口全链路开发流程
- `.joycode/rules/task-service-development.md` — 异步任务服务开发规范
- `.joycode/rules/blacklist-integration.md` — 用户中心黑名单能力接入规范
- `.joycode/rules/risk-center-integration.md` — 用户中心风控中心能力接入规范

根据开发任务类型，至少阅读 `architecture.md` + `coding-conventions.md` + 对应的开发规范文件。

### 分支方向硬闸（强制，最高优先级）

`develop` 上存在大量未发布、未验证的脏代码，需求开发分支最终会合入 `master` 发布生产。**任何把 `develop` 内容带入需求分支的操作，都可能把脏代码带进生产。**

- **严禁**将 `develop`（或 `master`、其他非本需求分支）合并、rebase、cherry-pick 到需求开发分支。
- 需求开发分支只能基于指定生产基线创建，只包含本需求改动。
- 需求分支需要同步最新代码时，**停止并询问用户**，不得自行 merge/rebase。
- 提测合入 `develop` **不代表**可发布生产；生产只能将经过生产范围审查的需求分支合入 `master`。
- 一旦发现需求分支已混入 `develop` 内容，**立即报告并停止**，不得继续合入 `master`。

### 提交提测链路（强制）

用户提到「提交提测」时，视为当前开发分支代码已 review 完成，按以下顺序执行：

1. `git branch --show-current` 验证当前是否为需求开发分支（非 `develop` / `master`）；不符则停止并报告。
2. 在需求分支上 `git add` + `git commit` + `git push`。
3. 切到 `develop`，`git pull` 拉取最新代码。
4. 在 `develop` 上 `git merge <需求分支>`。
5. 无冲突且验证通过后，对 `develop` 提交并 `git push`。
6. 切回需求开发分支。

**硬闸**：

- **严禁**将 `develop` 合并到需求开发分支（禁止在需求分支上 merge/rebase develop）。
- **严禁**遇到合并冲突后自行解决；冲突必须停止并交人工处理。

## 核心架构速览

```
服务站点:
  user.api          → Mallcoo.ClientUser.WebApi (小程序/H5 API)
  user.mp           → Mc.ClientUser.MP.WebSite (后台管理 MVC+cshtml)
  user.service      → Mc.ClientUser.Service.HostWeb (核心服务)
  userhangfire      → Mc.ClientUser.MallCardSNSService.HostApi (会员卡同步)
  ts-usercenter     → Mc.ClientUser.TaskService.WebApi (异步任务/tsp调度)
  ts-crmevent       → Mc.ClientUser.CRMEventBusTaskService.WebApi (CRM事件)
  syncopencard      → Mc.ClientUser.TaskService.Worker (异步开卡)
  syncmember        → Mc.ClientUser.SyncMemberService.Worker (CRM订阅)

技术栈: .NET 6 | MongoDB | Elasticsearch | Redis | RabbitMQ | Apollo配置中心
通信: Raven.Rpc.HttpProtocol (HTTP RPC + MsgPack)
前端(MP): jQuery 1.10.2 + Bootstrap 3 + Metronic
前端(Mobile): Zepto/jQuery + WeUI
```

## 关键约束

1. **数据库**: 仅MongoDB，不使用EF Core/Dapper，通过自定义Repository模式
2. **Service层**: 静态类+静态方法(历史模式)，Repository通过ServiceLocator获取
3. **服务通信**: HTTP RPC via RpcHttpClient，不引入gRPC
4. **前端(MP)**: jQuery + Revealing Module Pattern，不引入Vue/React
5. **API接口**: 统一 `[HttpPost]`，响应使用 `ResponseModel<T>` 或 `EnvelopeResult<T>`
6. **命名**: PascalCase类名，Controller/Repo/Business/Service后缀规范
7. **不添加不必要的注释**
8. **支付宝3.1图片**: MP可通过现有OP SDK并发预上传，猫酷来源URL及支付宝图片ID/摘要/时间直接保存在`AliPayCRMConfig`上传快照字段；正式背景配置在模板同步成功后保存，3.0保持原流程。
9. **支付宝模板版本**: 生效模板以`AliPayCRMConfig.CardVersion`为准；无配置、缺版本字段或30使用3.0等级模板，仅31使用项目模板。准备、暂停或取消升级不因项目模板存在而切换版本；后台模板保存、展示和检查使用专门项目查询。待配置/已配置阶段保存成功后同步项目领卡表单，不改变生效版本。
10. **研发工具授权**: `DevConfig.AccountWhitelist`中的账号为配置管理员，页面仅能管理已有MP账号的普通工具授权；仍需MP登录及`DevConfig`或`AliPayMemberCardConfig`权限。授权存于`DevConfigAccount`，以MP用户ID作为非自增主键；Primary读取、majority写入，修改以Revision CAS原子追加授权历史。普通账号不得管理权限，所有工具接口均校验工具授权。
11. **支付宝3.1模板链接**: 项目级模板创建、修改的卡行动点使用`url_type=miniAppUrl`和`mini_app_url`，省略旧`url`；小程序AppID通过OP `GetAppIDAsync`按`PlatForm=Ali`、`AppType=Mini`单独获取。`mini_page_param`指定页面，`mini_query_param`的值以`query`为参数名提交，不自动展开为`url`。当前代码把`v/index/index?url={编码后的H5 URL}`整体放入页面字段，平台兼容性待联调；拆分前需确认承接页解析`options.query`及创建接口接受查询字段，详见模板文档§4.4。自定义栏位保留`openWeb`，`more_info.url`使用完整支付宝小程序scheme，外层`page`参数再次URL编码；`//`原地址先补`http:`，不回写功能链接、不改变生效版本。3.0等级模板保持原组包。

12. **支付宝3.1 SPI应用**: 开卡SPI由ISV在OP承接，模板创建、修改的`spi_app_id`取所选会员卡授权记录的`ISVAppID`；正常、已激活且`AuthAppId`非空的集团会员卡记录优先、普通会员卡兜底，同优先级商户/ISV歧义或所选记录缺少服务商AppID时停止推送。开卡组件`templateAppId`仍取模板所属商户的`AuthAppId`，与SPI服务商应用、小程序跳转应用分开。

13. **支付宝3.1开卡表单**: `CardFormTemplateSetAsync` 的 `fields` 保留对象，`required`、`optional` 分别是包含 `common_fields` 的 JSON 字符串，不能直接提交嵌套对象；无选填字段也提交 `{"common_fields":[]}`。开卡配置及卡详情配置的新版通知均使用现有30秒专用RPC客户端，升级准备阶段同样适用。

14. **支付宝升级失败回滚**: 当前模型2轮次且配置仍为30时，暂停21、失败22或中止90可登记回滚；40/41/42分别为回滚中、失败、完成，切版本步骤5与配置31拒绝。独立Rollback周期直接调用OP CardUpdate，复用精确卡关系租约，不投递MallCardSNSTask；使用当前等级3.0模板与当前会员数据，远端成功后CAS确认，回滚结果与原升级统计分开。历史BSON缺少回滚字段时通过兼容CAS逐步初始化，保留已有预留和租约保护，扫描预留失败必须记录错误。指定3.1目标改卡含未归属轮次0均须先保存迁移意图，回滚检查包含目标匹配的轮次0关系。新升级明细RemoteAttemptCount零次且无迁移/补偿/回滚痕迹可跳过，历史缺字段保持未知；原升级失败且当前本地会员卡缺失，远端次数未知或零、没有3.1模板或迁移/补偿痕迹时，持父/卡租约复核后按缺卡业务规则自动跳过，允许已有本地回滚尝试，不补零或伪造回退成功；当前OP明确CARD_NOT_EXIT须卡租约CAS清理残留成功才记无需回滚，不能按旧错误文字跳过。当前实现及上线前待修项见`docs/alipay/3.1/12-升级失败回滚设计与实现.md`，真实模板降级须OP联调。

15. **支付宝升级人工跳过**: 当前模型2有效轮次、配置30、状态20/21/22且非步骤5，仅无有效明细租约且统计已归集的失败明细可人工跳过，原因必填1～500字符。父任务真实写入递增`ManualOperationRevision`、配置fence与明细CAS使用同一MongoDB事务（Snapshot/Primary/majority），禁止跨文档先检查后独立写；数据库必须支持事务，不降级为非原子写。明细状态、嵌入人工历史及`Fail=-1/Skipped=1`回执一并保存，原错误和迁移/远端证据保留。Maintain以稳定日志ID幂等投影操作日志后才确认回执；21/22保持原状态须手动恢复，人工跳过不调用OP、不直接切31、不视为无需回滚。接口复用MP工具授权并要求POST。

16. **支付宝升级缺卡直接失败**: 升级明细复查确认本地卡缺失、身份不匹配或正常卡号为空，以及本次OP原始响应明确`40004/CARD_NOT_EXIT`时，用`AliPayCardUpdateResult.IsPermanentFailure`直接记`Failed`；先登记一次本地或远端尝试，保留错误和迁移/补偿证据，Maintain归集失败并在无其他待处理项后收尾22，人工跳过和重推保持可用。未知状态、数据库/网络异常、无响应及仅错误文字仍按原策略重试；既有待重试记录由下一次正常回调复核后失败，禁止按旧日志批量改记录。普通卡更新与回滚保持原流程，见`docs/alipay/3.1/14-升级缺卡直接失败.md`。

17. **支付宝3.1手工模板ID**: 集团各商场可手工配置相同项目模板ID，映射限定当前MallID/AliPay/31/MemberCardConfigID=0/IsDeleted=false。独立POST只保存本地关联，不触发模板/图片/表单/通知/改卡，不切CardVersion；正常配置允许更换已有ID。准备10/11/12复用父控制租约，目标锁定或执行/回滚禁止编辑，更换12在Snapshot/Primary/majority事务内将父与配置退11；配置CAS真实写、映射和日志整体提交，检查配置在同一控制租约内完成。集团分组、SPI及既有配置通知保持原流程，共享授权与MallID路由须OP联调。旧等级ID编辑仅允许本商场正常等级的AliPay3.0未删除映射（兼容缺版本/0），禁止旁路修改31项目记录。

## 全链路开发要点

支付宝开卡配置页两版模板各自的“配置参数获取”在页面初始化时加载，模板按对应30/31版本从Primary读取，不随生效版本改选。“积分补录入会链接”使用对应模板与会员卡AuthAppId经OP CardActivateurlApplyAsync申请，out_string为`{MallID}$5$$21`，callback为当前商场H5领卡地址，失败留空，不拼固定地址。表中Callback合并为“Callback地址（会员付）”，路径为`/api/user/Alipay/OpenCardFromAli`；H5领卡地址、会员付Callback及OP申请callback统一按服务器`WebConfig.EnvironmentType`选择域名，2用`https://m.mallcoo.cn`，其他环境用`https://m-t.mallcoo.cn`。商圈ID展示授权原值，不加`MALLCOO-`；NFC会员付OutString保留来源27；3.0取正常默认等级模板、3.1取项目模板。AppAuth只经OP service-host已有列表接口获取；集团优先且商圈按当前MallInfos.MallID匹配，单项目兼容MallID/TMallID，不使用旧口碑AliMallID。只投影展示字段，不保存配置或切版本。字段、查询与发布范围见`docs/alipay/3.1/10-后台原生开卡地址.md`。

修改、评审或排查支付宝消费积分更新、`ext_info.trade_no`、订单号透传与发布范围时，读取 `docs/alipay/3.1/06-3.1升级改动说明.md` §7.1。仅商圈来源10取本次 `TradeSerialNo`，旧口碑7及非消费更新不传；缺号记录警告日志并继续更新。

支付宝3.1对外等级名称以正常 `MemberCardConfig.Title` 为准，真实卡按当前 MallID + `MallCard.CardTypeID` 从Primary关联，不使用冗余 `MallCard.CardTitle`；无真实卡才取当前默认等级。SPI、H5开卡、目标31的改卡/迁移/假卡回写均适用，等级缺失或名称为空时失败，不回退旧名称或其他等级；3.0与回滚到3.0保持原流程，详见开卡文档§4.2。

支付宝3.1 SPI从必填out_string解析商场及渠道（四段/七段），MallID以首段为准，不回退OP独立字段；新User及PostMallCard透传DataSource/BusinessSourceID/BusinessSourceData，沿用AddMember统计，不覆盖已有用户/会员首次来源。缺失或非法串直接参数错误，后三段不启用SPI风控。后续通知业务商场按可信商户/ISV/模板及领卡记录定位；OP结果通知可传MallID=0，不能用授权组首商场代替领卡商场。修改、评审或排查SPI商场路由、NFC及活动渠道统计时，读取`docs/alipay/3.1/03-会员卡开卡接口开发需求.md`§4.1及`.joycode/rules/api-service-conventions.md`。

支付宝3.1 H5开卡须同时覆盖已有会员的Act=1入口和首次注册的AddMember异步完成通知。新会员完成通知保留公共Act=2，以专用AliPayH5OpenID和原AuthToken延续开卡；仅支付宝分支核验当前UID绑定后转新增，普通同步及无H5 Token的组件SPI不得触发CardOpen。修改、评审或排查H5首次开卡、异步通知及发布范围时，读取`docs/alipay/3.1/06-3.1升级改动说明.md`的H5兼容段及`.joycode/rules/task-service-development.md`。

会员重新实施工具使用独立`MemberReimplementation`研发工具授权，按MallID互斥，微信两步和支付宝一步分别确认。当前已放开执行时间，可在任意时间提交和执行；失败或中断后人工确认继续。任务存于`MemberReimplementationTask`，清理批次与计数在Snapshot/Primary/majority事务内提交，禁止非事务降级。用户全状态扫描必须走`UserRepo`的Consume连接，逐人调用`UserAuthService.LoginOut`并记录失败，不能把退出失败当全量成功。部署与数据范围见`docs/member-reimplementation.md`。

独立支付宝升级补偿在入队和已入队消费、远端调用前，按当前轮次及精确卡身份从Primary读取升级明细，失败或人工跳过等待人工操作，Processing暂缓，避免父任务20时绕过失败结算再次调用OP。保留迁移证据，人工重推恢复待处理后才释放；普通状态自动跳过仍可补偿。修改涉及`ts-usercenter.service`及`userhangfire.service`，使用既有TaskID/MallCardSNSID索引与限量扫描，不新增数据字段。

支付宝 3.1 开卡 SPI：首次请求、已有会员及有效重试均直接调用既有公共用户绑定，以本次 UID 传入既有 `notDelOpenID` 参数保护当前卡，不修改公共方法及其任务投递；新会员必填校验在绑定之前。已有记录验证原 UID 及可读取原用户的项目归属；原用户有效且同手机号时保留领卡记录；正常本地卡缺失且无处理中 AddMember 时重新校验并提交猫酷开卡，缺卡重试按身份快照 CAS 清除历史假卡回写标记，详见开卡文档§5.2。原用户缺失、已删除、已注销或换手机号时参照 3.0 按当前手机号查找/创建用户并绑定开卡，校验目标用户、冻结、必填、黑名单和当前模板，不恢复原用户或修改旧手机号；当前手机号对应的未删除用户若已注销则拒绝。同 BizCardNo 沿用唯一领卡记录，以原身份及时间快照 CAS 更新归属、RefID、新会员标志，保留首次 UserID_Bac，重置假卡回写标志和接受时间；成功前从 Primary 确认当前 UID 的正常 `UserSNSInfo`，接受时间写入后只清同 MallID/UID/BizCardNo、其他用户的旧本地关系，有效重试继续清理。生效 31 的解绑及普通 SNS 删卡消费只处理任务创建前的正常关系，以既有 MallCardSNSID/RefID 固定远端目标，失效不改选新卡；同毫秒关系保守跳过。普通 SNS 任务在通知契约透传创建时间，支付宝在平台克隆请求内选卡，跳过时仍继续其他平台广播。UNBUND 在仍有同用户同 UID 正常卡时保留绑定，正常关系缺 UID 也保守保留，无卡时按绑定快照清理。3.0 及公共投递保持原流程，冲突时仍有 Token 清理和有效旧卡任务影响，时间与并发边界详见 `.joycode/rules/data-access.md`。

3.1 SPI 成功前以身份 CAS、majority、$max 保存 MallCardDistributeRecord.AliPayLastOpenAcceptedAt，失败不返回成功。单项目旧卡任务在两处删除入口直接核对同 MallID、同 BizCardNo 的正常记录及其当前 UID 绑定；接受时间不早于任务时仅清精确旧 MallCardSNS，不调用远端 CardDelete。单项目绑定任务成功后也仅清旧 ID，真实删卡的组内关系由 UNBUND 清理；不跨 MallID 仅凭同号判断商户，不补历史时间。重领后新建的真实删除仍执行，发送期间重领与延迟通知的并发边界仍存在。

支付宝3.1集团第一阶段仅支持真实集团授权MallInfos内全部商场生效31、同商户/ISV/项目模板、UpgradeStatus为0或30，最多100商场；用户及会员复用还须满足项目与会员池范围。集团SPI须透传可信AuthAppID/ISVAppID，领卡及SNS保存授权身份；新接受、H5重领、恢复、改卡、删除与通知共用商户/ISV/UID的Redis锁，所有消费宿主使用相同Cache_ClientUser及DB。旧删卡按全组可信领卡接受时间保护；同用户重领保留复用的SNS，换归属只清精确旧关系，调用方不得再次清理；UNBUND在身份及原事件时间校验通过、无更新接受记录且关系严格早于事件时，允许明确缺卡，或OP验签标记为真的通知结合仅卡号查询，清共享关系及无卡绑定；缺模板不再直接判未知，有卡详情链接才确认Present，仅卡号不能用于恢复或失败删卡收敛。锁失效即重试，但不承诺远端事务或公共绑定全程互斥。修改、评审、排查集团小程序/H5/SPI/删除及发布时读取[集团差异与实施说明](docs/alipay/3.1/15-集团版本支持差异分析与整改建议.md)；存量升级、混合30/31及集团回滚协调仍属第二阶段。

集团卡首次取锁忙以专用异常区分，仅普通/集团小程序登录及开卡状态查询显式暂缓SNS恢复，登录继续Token和风控，状态保持待就绪供轮询；写任务和其他恢复入口保持严格取锁，失锁、Redis及身份/模板错误仍失败。小程序登录仅`UserIsNullForLogin`保留轻用户兼容，其它失败透传，成功响应须有有效UserID/MallID/Token，详见集团文档§8.7。

集团3.1 H5显式受理遇到专用争锁异常时最多累计等待2秒；拿锁后，已有当前会员及SNS须查询远端，Present经Primary复核关系快照、会员、绑定及持锁状态后保存完成回执并复用。Unknown/仅卡号保留关系并重试，Missing才沿用旧快照退役；已有未完成回执仍重放原快照，不改选新卡。持续占锁不得假装受理成功，详见集团说明§8.8。

新增API接口需经过5层:
1. `Mc.ClientUser.Service.ContractModel` → 定义Request/Response
2. `Mc.ClientUser.Service` → 实现静态Service方法
3. `Mc.ClientUser.Service.HostWeb` → Controller暴露HTTP接口
4. `Mc.ClientUser.Service.Client` → SDK方法
5. `Mallcoo.ClientUser.WebApi` → 对外API接口

MP后台新页面需创建3个文件:
1. Controller (带`[CheckLogin]`)
2. Views: `List.cshtml` + `ListView.cshtml`
3. JS: `wwwroot/assets/scripts/{feature}/{page}.js` (Revealing Module Pattern)

## 测试项目归属

- 小程序/H5 API 响应规则测试放在 `source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi.Tests`，直接引用 WebApi，按项目单独执行；不连接真实数据库、Redis或OP。
- MP 页面与配置保存编排测试放在 `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite.Tests`，通知使用替身，不直接引用 Service 或 ThirdPartAgentOnline 实现。
- Service、第三方通知实现及其契约测试放在 `source/Mc.ClientUser.Service/Mc.ClientUser.Service.Tests`，通过 Service 现有依赖访问第三方通知实现。
- 需要验证真实 HTTP 入口链路的测试（如美团点评四需求）同样放在 `Mc.ClientUser.Service.Tests`，但**必须本地启动 `Service.HostWeb` 后用客户端走 HTTP 调用，禁止测试项目直接调用 Service 静态方法**；测试进程只保留只读仓储断言，服务地址与连接串集中在 `testsettings.json`（仅测试/开发环境，加载时强制校验）。详见 `docs/美团点评20261127批次四需求/自动化测试方案.md`。
- 跨层组合测试放在 `source/tests/Mc.ClientUser.Integration.Tests`，仅引用参与流程的生产业务项目，单独执行；当前支付宝用例使用数据库和 OP 替身。
- 公共规则测试保留在 `source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests`。运行入口见 `source/tests/README.md`。

## 规则自更新要求

当完成的开发任务涉及以下重大变更时，**必须**同步更新对应的规则文件（`.joycode/rules/` 和本文件）：

- 新增或移除服务站点
- 引入新的技术栈或框架
- 改变项目目录结构
- 新增通信模式或集成方式
- 变更命名规范或代码模式
- 新增数据存储方式

更新范围：修改受影响的规则文件内容，确保规则与代码实际状态保持一致。
