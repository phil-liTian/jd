# 支付宝配置保存与模型2升级回归测试

## 3.1集团日常业务第一阶段

Service新增`AliPayGroupCardTests`、`AliPayGroupNotificationTests`、`AliPayGroupCardLifecycleTests`，扩展SPI绑定、H5重领及授权选择回归。覆盖合法会员池复用、已有绑定缺SNS、非首商场通知、可信商户身份、多商场通知幂等、旧删卡任务与重领、远端未知时重试及H5旧快照重放。Java OP仓库的`GroupCardRoutingTest`验证SPI和两种通知的身份/路由契约。

```sh
dotnet test source/Mc.ClientUser.Service/Mc.ClientUser.Service.Tests/Mc.ClientUser.Service.Tests.csproj --no-restore --filter 'FullyQualifiedName~AliPay' --verbosity quiet -m:1
# 在mc-opservice-alipay仓库使用JDK11运行：
mvn -f source/pom.xml -pl mc-opservice-alipay-api-core -am test -Dtest=GroupCardRoutingTest -Dsurefire.failIfNoSpecifiedTests=false
```

本地替身不证明真实Redis跨实例锁、Mongo索引/majority或平台重领时序；统一生效31的首期边界、发布依赖和环境验收见[集团实施说明](../../docs/alipay/3.1/15-集团版本支持差异分析与整改建议.md)§8。存量集团升级及回滚协调不在本次测试结论内。

2026-11-18本地结果：Service支付宝858/858、Integration13/13、Java OP集团路由4/4通过；6个.NET相关站点Debug构建0错误，详见集团实施说明。3.0缺模板旧通知兼容与集团缺模板拒绝均有回归。

## 2026-11-20 集团解绑与查询响应兼容

.NET沿用上面的Service支付宝回归命令，新增 `AliPayGroupCardQueryTests`，扩展生命周期及恢复测试。Java在OP仓库使用JDK11执行Core的JUnit4路由测试和Host的JUnit5真实RSA验签测试，依赖已缓存时可离线运行：

```sh
mvn -o -f source/pom.xml -pl mc-opservice-alipay-api-host -am test -Dtest=GroupCardRoutingTest,AliOpenControllerCardNotifyTest -Dsurefire.failIfNoSpecifiedTests=false
```

本次Service支付宝901/901、Java Core路由5/5、Host验签8/8全部通过，无跳过；已分别核对两个Java模块的Surefire报告。验签测试包含有/无tracing上下文的通知处理，使用内存生成的RSA密钥。

验证范围、验签标记的兼容默认值、发布顺序及平台并发限制见[集团实施说明§8.6](../../docs/alipay/3.1/15-集团版本支持差异分析与整改建议.md#86-2026-11-20-集团解绑查询兼容)。

## 配置、升级及公共测试入口

2026-11-20 支付宝3.1等级名称修正：沿用上面的 Service 支付宝回归命令，929/929通过，无跳过。新增28项用例位于 `AliPayOpenCardBindingTests`、`AliPayCardRoutineUpdateTests`、`AliPayCardMigrationTests`，覆盖真实卡与幂等重试读取当前等级、两次调用之间改名、同步开卡后的真实等级、异步假卡的当前默认等级、配置缺失拒绝接受/发送、3.1普通改卡/回写/迁移及3.0名称来源兼容。数据库和OP使用替身，真实集团共享模板等级一致性仍需联调；实现范围见[开卡响应§4.2](../../docs/alipay/3.1/03-会员卡开卡接口开发需求.md#42-开卡响应)。

会员重新实施工具的共享规则、Service批处理、MP授权/视图及Node交互测试入口见[`会员重新实施工具`](../../docs/member-reimplementation.md#验证)。全部离线测试使用替身，不连接业务数据库或执行实际清理。

失败明细人工跳过回归包含Service `AliPayCardUpgradeManualSkipStoreTests`、MP `AliPayCardUpgradeManualSkipBusinessTests/ManualSkipViewTests`、Node页面用例，以及跨层`AliPayUpgradeManualSkipFlowTests`。覆盖原因/权限/状态限制、单事务提交顺序及CAS失配、稳定日志ID、日志或确认中断恢复、去重计数、21/22保持与手动恢复后完成、有迁移证据的回滚评估。跨层使用真实MP编排、Service Maintain和生产BSON更新/回执helper，数据库、事务session及OP为替身；不验证真实Mongo事务冲突和majority耐久性、不连接真实OP或MP浏览器。

2026-11-02人工跳过本轮本地验证：Service全量598、MP支付宝及研发配置459、跨层全量13、Node升级页54通过。日志位于`/tmp/alipay-manual-skip-final-service.log`、`/tmp/alipay-manual-skip-final-mp.log`、`/tmp/alipay-manual-skip-integration.log`、`/tmp/alipay-manual-skip-final-node.log`。人工跳过上线前必须确认MongoDB支持事务，并在真实环境验证与回滚/取消/重推的交错；实现和环境验收边界见设计文档及回滚文档新增段落。

升级失败回滚覆盖`AliPayCardRollbackRulesTests`、`AliPayCardRollbackTspServiceTests`、`AliPayCardRollbackExecutorTests`及MP回滚规则/视图测试，沿用本文件Service、MP和Node入口。提交前验证与生产并发待办见[回滚设计](../../docs/alipay/3.1/12-升级失败回滚设计与实现.md)；当前替身测试不代表真实模板降级或历史Mongo文档兼容已验收。

研发配置账号授权回归位于 MP 测试项目 `DevConfig/`，覆盖配置管理员和 MP 权限、普通工具授权、停用、重复添加、并发修改与原子历史、过滤器执行、控制器保护、Razor 转义及入口展示。前端 Node 测试覆盖添加/编辑、启停确认、令牌、用户 ID 精度、分页、错误和旧响应隔离。

```sh
dotnet test source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite.Tests/Mc.ClientUser.MP.WebSite.Tests.csproj --no-restore --filter FullyQualifiedName~DevConfig --verbosity quiet -m:1
node --test source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite.Tests/DevConfig/permissions.test.cjs
```

授权用例使用 MP 身份和数据库替身，并验证 MongoDB Filter/Update 的 BSON；不证明真实 MongoDB 写关注或 MP 身份服务联调通过。部署后，配置中的管理员登录 `/DevConfig` 可看到用户权限管理；为已有 MP 账号授权后，该账号仍需现有 MP 权限才能进入。发布范围为 `user.mp` 及其引用的 Shared Entity/Repository。

2026-10-23冻结状态：本地实现、回归及本轮任务重构5站点Release构建完成，含最终MP增量。主代理独立核验Service200/200、MP38/38、Util100/100、Integration5/5；离线脚本41/41、Node VM分页JS5/5。五站点最新Release均退出0/0错误。逐次日志、hash与验证边界见[07验证记录](../../docs/alipay/3.1/07-升级任务重构验证记录.md)；真实Mongo/SDK/OP环境验收、Store行为证据P2及无效初始RED说明保留，未commit/push/deploy。

以下命令从仓库根目录执行。各项目首次运行会恢复依赖，后续可加 `--no-restore`。

| 项目 | 验证范围 | 直接项目引用 |
| --- | --- | --- |
| WebApi.Tests | 支付宝登录错误透传、未注册轻用户兼容及成功身份完整性 | WebApi |
| MP.WebSite.Tests | MP 配置校验、保存编排、有限开始/恢复/重推/取消、历史模型只读 | MP.WebSite |
| Service.Tests | 模板准入、通知分流、表单同步、MsgPack、Store CAS/统计、TSP编排、精确卡迁移及补偿 | Service |
| Integration.Tests | 两种保存顺序、首次保存与故障重试的跨层业务流程 | MP.Business、Service |
| Util.Tests | 公共支付宝版本与升级规则 | Util、Enum |

```sh
dotnet test source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/Mc.ClientUser.Util.Tests.csproj --filter 'FullyQualifiedName~AliPay' --verbosity quiet -m:1
dotnet test source/Mc.ClientUser.Service/Mc.ClientUser.Service.Tests/Mc.ClientUser.Service.Tests.csproj --verbosity quiet -m:1
dotnet test source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite.Tests/Mc.ClientUser.MP.WebSite.Tests.csproj --filter 'FullyQualifiedName~AliPay' --verbosity quiet -m:1
dotnet test source/tests/Mc.ClientUser.Integration.Tests/Mc.ClientUser.Integration.Tests.csproj --verbosity quiet -m:1
dotnet test source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi.Tests/Mallcoo.ClientUser.WebApi.Tests.csproj --verbosity quiet -m:1
```

集团卡锁忙回归位于Service的`AliPayGroupCardTests`：用锁和数据访问替身验证暂缓后下一次查询恢复、已有关系、默认写路径拒绝竞争，以及失锁、Redis异常、身份/模板冲突不被吞掉。WebApi的`AlipayLoginTests`验证真实响应判定方法，保留328轻用户兼容并阻止真实失败和不完整成功返回；不连接数据库、Redis或OP，不验证真实小程序交互或跨实例锁。

升级详情页面的标签保留、用户搜索、卡模板版本筛选、分页及异步响应检查使用 Node 内置测试，无需安装前端依赖或连接数据库：

```sh
node --test source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite.Tests/AliPay/alipaycardupgrade.test.cjs
```

MP 支付宝测试同时覆盖明细查询的两种状态模型、用户 ID 精度、卡模板版本查询兼容及 Razor 明细/日志/模板视图渲染。卡模板查询包含当前项目的所有保存记录（含已删除记录），0、缺失或 null 版本按 3.0 查询；“当前版本”依据项目配置，“本轮目标”依据升级任务，提前准备的 3.1 模板不会标成当前版本。

高级配置按 CRM 类型优先判断：第三方 CRM 隐藏入口；私有化及集团猫酷 CRM 保留入口，即使历史 `IsThirdCRM` 为 true。保存回归验证第三方 CRM 在两个配置页保存时将两项高级开关强制关闭，以及猫酷 CRM 保留原值；MongoDB Update 的 BSON 验证第三方显式写 false、猫酷 CRM 不覆盖独立保存的高级开关。用例使用数据库替身，不验证真实 MongoDB 写入。

升级详情的五个列表标签页统一每页 10 条。查询额外读取一条判断是否有下一页，返回片段只包含当前页 10 条；页脚明确显示页大小，恰好 10 条的末页也禁用下一页。配置变更按每页 10 次保存记录分页，一次保存涉及的多个字段仍逐行展示，页脚按“次配置变更”计数。前端回归覆盖各标签页独立页码、末页、筛选重置及查询失败后的第一页重试。

“授权信息”标签页按需调用 OP `GetAppAuthListAsync`，使用升级任务的商场 ID 查询会员卡及集团会员卡授权，不分页。逐条展示授权 AppID、ISV AppID、业务类型、授权状态及激活状态，支持刷新；只向页面投影展示字段。MP 测试使用 OP 替身验证查询范围、字段映射、集团授权关联和错误/空结果，Razor 测试验证页面渲染，Node 测试验证标签恢复、刷新重试和旧响应隔离。真实 OP 数据需环境联调确认。

Service.Tests 已加入 `source/Mc.ClientUser.Service.sln`。Integration.Tests 按项目单独运行，不加入服务部署解决方案。

组合测试串联真实保存编排、Service 分流、模板准入与表单同步，在数据库读写、远端模板保存及 OP 发送处使用替身。它不连接真实 MongoDB、启动 RPC 网络或调用支付宝组件；这些行为仍需环境联调验证。

模型2重点检查：B100/H200的积压门槛、全商场共享交付预算、快速/重复回调、推送确认前崩溃、执行租约失效、统计Prepare/Apply/Ack/Clear中断、旧Applied批次在缩小limit后分周期Ack、配置切换后父更新失败。源上界必须在Count前持久化 `SourceBoundaryCaptured`，Count失败不能重新捕获；源身份先CAS预留到最多500条的 `SourceBatch`，新holder恢复预留页，页非空不能收尾。公共迁移用精确SNSID/RefID，卡关系忙或失去租约不得调用OP；准备31模板不改30新开卡，已迁移卡日常更新不降版本。

`Enqueue/Maintain/Compensate` 是三个独立POST周期，默认limit100、合法1～500。Maintain负责恢复、统计和收尾；Compensate单独处理晚到Pending、使用独立预算，必须配置第三个周期。TSP回调Dequeue按明细ID触发，不配置为全量扫描周期。

新明细Insert取得自动ID后，EnsureGenerated按ReceiptSequence=0单文档CAS修复Generated凭据；检查两次写之间崩溃、预留页/有限GetUnsent恢复及推送领取/Dequeue的seq0屏障。StoreTests主要验证Filter/Update BSON rendering及实体规则，不证明真实Mongo故障、竞态或跨集合行为；离线替身与编排测试通过仍需数据库联调。

2026-10-23 review修复验证范围：配置UpgradeLeaseVersion与父LeaseVersion同为long，较新fence后旧Pause/Resume/Start写不得覆盖；人工RetryBatchID/最多200条RetryBatch先父CAS预留，LastRetryBatchID同批幂等，动作/响应中断后Maintain续办。Store待统计归集后同次父CAS清batch并将22转20，helper重读sync；21保持暂停，非空批次阻止取消/收尾。补偿父lease覆盖OP及确认，Cancel须等待；单父deadline耗尽不再启动新阶段，恢复查询阻塞后失租不得继续写。本轮Service回归已执行通过，实际覆盖和真实Mongo/OP交错限制见07记录。

以下Release命令由统一构建者从仓库根目录**依次**执行，前一条完成后再运行下一条；`-m:1` 不能阻止其他会话同时写相同bin/obj。协作者只负责文档/离线脚本时不执行dotnet。依赖准备完成后可加 `--no-restore`；首次Release需要确认相应assets已有。

```sh
dotnet build source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Mc.ClientUser.MP.WebSite.csproj -c Release --verbosity quiet -m:1
dotnet build source/Mc.ClientUser.Service/Mc.ClientUser.Service.HostWeb/Mc.ClientUser.Service.HostWeb.csproj -c Release --verbosity quiet -m:1
dotnet build source/Mc.ClientUser.Service/Mc.ClientUser.TaskService.WebApi/Mc.ClientUser.TaskService.WebApi.csproj -c Release --verbosity quiet -m:1
dotnet build source/Mc.ClientUser.Service/Mc.ClientUser.MallCardSNSService.HostApi/Mc.ClientUser.MallCardSNSService.HostApi.csproj -c Release --verbosity quiet -m:1
dotnet build source/Mc.ClientUser.Service/Mc.ClientUser.TaskService.Worker/Mc.ClientUser.TaskService.Worker.csproj -c Release --verbosity quiet -m:1
```

上述产物依次对应**本轮任务重构5站点** `user.mp / user.service / ts-usercenter.service / userhangfire.service / syncopencard.task`；按当前未提交任务重构的任务入口、开卡、SNS远端更新和补偿实际路径确认。`user.api` 历史支付宝API功能不属于该范围，仍按原功能发布清单核对，不能将本表理解为完整3.0→3.1升级无需发布API。`syncmember` 的MQ订阅/队列生成与 `ts-crmevent` 的四个TSPCRM事件路径虽引用Shared，本轮未改其实际支付宝远端处理路径，未因项目引用而列必发。发布过程见 [`3.1升级改动说明`](../../docs/alipay/3.1/06-3.1升级改动说明.md)。

离线脚本语法检查不连接数据库：

```sh
node --check docs/alipay/3.1/scripts/alipay-upgrade-v2-migration.js
```

Task5离线fake mongosh harness放在 `/tmp/alipay-upgrade-task5-harness.cjs`，用BSON Long/Int32/Date替身及内存集合加载实际脚本，拒绝无limit读取、越界写入及非majority写入；该临时文件不作为仓库测试项目。

```sh
node /tmp/alipay-upgrade-task5-harness.cjs
```

验证包括默认dry-run零写入、显式参数、终态30/90只读、0/1/2/3转换、在途保守待推送、真实计数和连续双游标、SourceBoundaryCaptured/空SourceBatch、阶段中断/重复恢复、晚插明细及未知状态拒绝。结果与限制保存到 `/tmp/alipay-upgrade-task5-report.md`；临时文件跨机器或清理后需重新准备，不能把该命令当永久CI入口。脚本使用说明见 [`索引与兼容手册`](../../docs/alipay/3.1/alipay-card-upgrade-indexes.md)。

新增脚本兼容性覆盖：空RetryBatch/无RetryBatchID及LastRetryBatchID基线、非空/异常旧reservation拒绝、BSON Long0配置fence、非零/异常fence拒绝、读后fence变化及最终父发布前新RetryBatch的CAS保护。终态30/90与模型2仍只读。脚本41/41及生产恢复编排回归已有本轮实际结果，分别记录于07；临时脚本harness不能代替真实Mongo验证。

Finish恢复回归包括：sync30/20 fence失败不得Prepare或进入步骤5；已有步骤5/config30/21先恢复同步再切换；本轮已31/30直接补齐父完成、不重Prepare。对应用例已纳入本轮Service回归，实际执行与真实fence交错限制见07。

真实Mongo索引执行计划、生产Store跨文档恢复、TSP逐项发送结果及重试语义、OP绝对值重复更新、目标表单、暂停/取消和三个周期的上线调度仍待环境验收。StoreTests主要为Filter/Update rendering及替身，Task1生产P1/排序问题已闭环，真实Mongo行为证据P2保留；本地完成不代表该环境项通过。

本轮已完成的实现、回归、最新五Release日志、Task2最终R1/R2与Retry复审、无效RED说明及待环境验收项汇总在[2026-10-23验证记录](../../docs/alipay/3.1/07-升级任务重构验证记录.md)。

## 3.1 集团共用模板 ID 手工配置

独立本地 ID 保存的 MP 编排、状态及 Razor 测试：

```sh
dotnet test source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite.Tests/Mc.ClientUser.MP.WebSite.Tests.csproj --no-restore --filter 'FullyQualifiedName~AliPayProjectTemplateEdit|FullyQualifiedName~AliPayOpenCardTemplateViewTests' --verbosity quiet -m:1
node --test source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite.Tests/AliPay/alipayopencardconfig.test.cjs
```

事务/CAS 行为替身测试：

```sh
dotnet test source/Mc.ClientUser.Service/Mc.ClientUser.Service.Tests/Mc.ClientUser.Service.Tests.csproj --no-restore --filter 'FullyQualifiedName~AliPayProjectTemplateEditStoreTests' --verbosity quiet -m:1
```

覆盖正常30/31替换及双商场同ID、准备租约及12→11、状态/目标/原映射失配、日志失败整体中止、历史缺字段、完成步骤5、页面权限/编码/长ID/专用POST。session替身及BSON谓词评估不代表真实MongoDB事务验收；共享模板授权和SPI/NORMAL的MallID路由须OP环境验证。实现及验证记录见 [设计](../../docs/superpowers/specs/2026-11-05-alipay31-manual-group-template-design.md)。

2026-11-05最终本地验证：MP支付宝476/476、Service支付宝682/682、公共规则136/136、Integration13/13，Node模板编辑21/21及升级页54/54。旧等级入口范围用例 `AliPayGradeTemplateEditScopeTests` 验证普通0/30记录兼容及项目31旁路拒绝。MP/Service构建0错误；独立评审P1已闭环。环境验收边界仍按上文执行。
