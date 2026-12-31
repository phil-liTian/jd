# 会员重新实施工具

入口：MP「研发配置 → 会员重新实施」，路径 `/MemberReimplementation/List`。

当前版本已放开北京时间 22:00～24:00 的执行时间限制，便于测试环境随时验证；正式环境如需恢复夜间窗口，应重新评估并补充相应校验。

## 运营操作

1. 配置管理员在「研发配置 → 用户权限管理」为已有 MP 账号授予“会员重新实施”。账号仍须有 MP 的 `DevConfig` 或 `AliPayMemberCardConfig` 权限。
2. 搜索项目名称或 MallID，明确选择项目。
3. 选择下面一项操作，查看预计数量。微信两步相互独立，每步都包含全项目用户退出登录。
4. 在任意时间重新预览，完整输入 `项目名称（MallID）`、填写原因并勾选影响确认。项目名称后的括号可使用全角或半角，前后空白不影响校验；预览凭据30分钟有效，绑定操作人、项目和操作类型。
5. 提交后查看执行记录。执行记录按所选项目加载，刷新页面后需重新搜索并选择项目。关闭页面不影响后台执行；页面每10秒刷新。当前版本不限制执行时间，任务会持续分批执行；失败或中断后需人工确认继续。同一项目同一时间只能有一个未结束任务，微信步骤1和步骤2需先后执行，前一步结束后再提交下一步。
6. 执行失败先按任务ID排查，再点击“确认继续”。“取消剩余任务”需确认及原因，可在任意时间使用；仅在没有有效执行租约时生效，已执行的数据不会恢复。

| 操作 | 数据范围 | 写入方式 |
|---|---|---|
| 微信步骤1 | `WxMemberCardConfig: MallID=所选项目` | 非删除记录更新为 `Status.Deleted`，同时更新修改人、修改时间 |
| 微信步骤2，第一项 | `UserSNSInfo: MallID=所选项目, Status=1, SNSEnum=3` | 物理删除 |
| 微信步骤2，第二项 | `WXOpenidAndMimi: MallID=所选项目, Status=1` | 物理删除 |
| 支付宝，第一项 | `MemberCardConfigSNS: MallID=所选项目, SNSType=6` | 物理删除，不额外限制状态或版本 |
| 支付宝，第二项 | `MallCardSNS: MallID=所选项目, SNSType=6` | 物理删除，不额外限制状态 |

每项操作清理完成后，按 `MallID` 遍历项目下**所有状态**用户，投影 `ID/Token`，非空Token调用原有 `UserAuthService.LoginOut`。空Token单独计数；异常、空响应及非成功返回均记退出失败，继续下一人。页面展示失败总数与前20个用户ID，完整失败用户ID保留在任务日志，不记录Token。退出失败不会标成全量成功，也不会自动重跑清理。

预览数量仅供核对，提交时重新捕获各数据源最大ID和预计数量。执行只处理该上界以内的匹配记录，防止任务持续追赶新数据；查询采用ID游标/限量读取，不把全项目用户一次加载进内存。需在重新实施期间停止该项目相关配置修改和卡同步/升级作业，完成后再重新配置。此工具只清理上述本地数据，不清理OP远端会员卡，也不停止其他服务的作业。

## 实现与恢复

- 新集合 `SP_UserCenter.MemberReimplementationTask` 保存任务、各表上界、阶段/计数、用户游标、租约及操作历史。使用Guid字符串为主键。
- `OneActiveTaskPerMall` 为 `MallID` 的唯一部分索引（`Active:true`），微信与支付宝共用项目互斥。相同预览重试使用同一任务ID；任务已经完成时，重放该提交也不会创建第二个任务。
- 所有任务读取走Primary、写入使用majority。单次周期领取一个项目，批量参数1～100，领取与续租使用2分钟租约。正常批次释放租约，进程中断后可在租约过期时接续。按最近更新时间轮转项目。
- 清理在Mongo事务中按主键最多读取100条，只删除/修改本批选中的ID；数据变更、真实变更计数、阶段推进和租约fence同时提交，Snapshot/Primary/majority。事务中的检查使用同一client。事务不支持或失败时停止并记录失败，不降级为非原子清理。
- `User` 必须通过既有 `UserRepo` 的 `MongoDB_UserCenter_Consume` 连接读取，不能误用清理表的 `MongoDB_UserCenter` 连接。退出登录是Redis调用，无法与Mongo进度做同库事务；中断恢复可能重复退出当前用户，使用原有幂等Token删除，成功保存游标后才继续后续用户。
- 每次退出调用前重新检查40秒协作预算及租约。清理事务有40秒取消预算。预算不强制取消已经发出的Redis调用。
- 清理返回结果不确定时只更新失败状态，不以旧内存快照覆盖数据库进度。继续会沿用已保存上界、阶段、计数与用户游标，不扩大数据范围。
- 任务失败停留为活跃记录，阻止同项目新任务；人工继续或取消均原子追加操作历史。没有自动无限重试。

## 发布与调度

发布 `user.mp` 与 `ts-usercenter.service`。在TSP配置内部周期：

```text
POST /MemberReimplementation/Execute?batchSize=100
建议每5秒一次，单调度并发1，超时大于45秒。
```

沿用任务站点现有内部网络访问控制，不对公网开放该执行路由。白天调用返回未执行；页面提交只保存任务，必须配置该周期才会推进。按实际项目数量和DB/Redis压力降低 `batchSize` 或调整周期。

数据库必须支持多文档事务。首次提交会创建任务集合索引，发布时确认应用具有相应索引权限，或按代码预建索引。`PendingTasks` 为 `Active,UpdateTimeUtc`，`MallHistory` 为 `MallID,CreateTimeUtc desc`。

上线前核对以下查询索引（已有等价索引可复用，不在请求中自动创建业务表索引），并用代表性大项目检查执行计划：

| 连接 | 集合 | 建议索引前缀 |
|---|---|---|
| MongoDB_UserCenter | WxMemberCardConfig | MallID, _id |
| MongoDB_UserCenter | UserSNSInfo | MallID, Status, SNSEnum, _id |
| MongoDB_UserCenter | WXOpenidAndMimi | MallID, Status, _id |
| MongoDB_UserCenter | MemberCardConfigSNS / MallCardSNS | MallID, SNSType, _id |
| MongoDB_UserCenter_Consume | User | MallID, _id |

MP多实例应沿用共享Data Protection密钥配置，以便预览凭据和防伪令牌跨实例有效。没有共享密钥时凭据校验失败，需重新预览，不绕过验证。应用重启、页面长时间停留或切换实例后，旧页面的防伪令牌可能失效；此时提交会返回400，页面会提示刷新后重新预览。

提交成功、业务拒绝、预览、继续/取消及执行记录查询失败均写入MP日志，包含任务ID、MallID、操作类型和操作人，便于按测试项目核对是否落库。执行记录查询异常时页面显示“执行记录加载失败，请稍后重试”，不再静默显示空列表。

测试环境核对顺序：确认操作账号是 `DevConfig.AccountWhitelist` 配置管理员，或已在“用户权限管理”授予“会员重新实施”；确认页面选择的是目标MallID；确认提交后日志出现“会员重新实施任务已创建”；再按MallID查询 `SP_UserCenter.MemberReimplementationTask`。微信步骤1即使配置为0条，也应创建任务并出现在执行记录中。

## 验证

```sh
dotnet test source/Mc.ClientUser.Shared/Mc.ClientUser.Util.Tests/Mc.ClientUser.Util.Tests.csproj --filter FullyQualifiedName~MemberReimplementation -m:1
dotnet test source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite.Tests/Mc.ClientUser.MP.WebSite.Tests.csproj --filter FullyQualifiedName~DevConfig -m:1
dotnet test source/Mc.ClientUser.Service/Mc.ClientUser.Service.Tests/Mc.ClientUser.Service.Tests.csproj --filter FullyQualifiedName~MemberReimplementation -m:1
node --test source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite.Tests/DevConfig/memberreimplementation.test.cjs
```

离线测试覆盖范围：任意时间提交与执行、跨午夜继续、确认与授权、Razor转义、实际Mongo过滤条件序列化、单批限制、租约失效、退出失败继续及进度保存失败停止。上线环境仍需验证真实Mongo事务回滚/唯一索引互斥、TSP调度、Redis退出以及真实MP操作流程。

2026-11-06本地验证：MP站点和任务站点构建通过（存在项目既有警告）；共享规则6项、Service批处理9项、MP研发配置38项、Node页面及授权27项，共80项相关测试通过。日志为 `/tmp/member-reimplementation-{mp-tests,service-tests,rules-tests,node-final,task-build}.log`。未连接业务数据库或执行真实清理。
