# 支付宝会员卡 3.1 运营层升级与存量卡重推设计

- 日期：2026-10-09
- 范围：运营层研发配置【B】+ 存量支付宝会员卡按新模板重推（TSP Enqueue / Dequeue）
- 需求来源：`docs/alipay/3.1/01-后台配置改造开发需求.md` §4 / §6.2 / §6.3 / §8 / §9.2 / §10.7，以及本轮对存量卡同步的补充决策
- 关联：`docs/superpowers/specs/2026-10-09-alipay-card-31-config-design.md`（【A】项目层配置与【C】下游读取）
- 不包含：项目层 Tab 改造、扩展版 BizContent、下游统一读取、集团版、F2、开卡 SPI、监控指标采集、取消后自动删除合并模板、独立 Worker、研发配置页 QPS

## 目标

在用户管理后台提供「研发配置 → 支付宝会员卡升级」临时工具：手动添加商场、检查配置、开始 / 暂停 / 取消、查看进度与日志。点击「开始」后分页生成明细子任务；由 `Mc.ClientUser.TaskService.WebApi` 的 TSP 周期 `Enqueue` 批量推送、`Dequeue` 幂等回调，对每张已有支付宝会员卡调用现有 `AliPayCardUpdate(Act = 2)` 按实时会员信息与项目级合并模板重推。全部明细成功且未解决失败数为 0 后，将商场切到 3.1。

## 已确认决策

1. 【B】控制台与存量卡重推同一轮设计与实现，不拆成「只做页面」。
2. 明细单独落库：从该商场正常状态的支付宝 `MallCardSNS` 复制身份字段，一条卡一条明细，带状态，支持进度与断点续跑。
3. 明细只冻结身份（`TaskID`、`MallID`、`UserID`、`MallCardSNSID`、`RefID`、`OpenID`）。执行时走 `AliPayCardUpdate(Act = 2)`，积分、等级、模板按当时实时数据组包。
4. 不新增 .NET 6 Worker；不在研发配置页配置 Redis QPS。吞吐由 TSP 周期间隔与 `Enqueue(limit)` 控制。
5. 「开始」时同步分页生成明细（按 `MallCardSNS.ID` 升序），不是异步扫卡。
6. 失败自动重试，上限 3 次；超过后计入未解决失败。未解决失败数不为 0 不切 `CardVersion = 31`。运营层可对失败明细重推。
7. 配置检查复用【A】的 C-1～C-5，运营层「检查配置」与「开始」前置校验共用同一实现。
8. 取消后合并模板不自动删除，确认文案提示人工清理。
9. 本分区为临时工具，全量迁移完成后可整体下线，不影响【A】长期功能。

## 组件与数据流

| 位置 | 职责 |
| --- | --- |
| `Mc.ClientUser.MP.WebSite` | 研发配置入口、升级列表、详情、操作接口；手动控制状态；「开始」时分页生成明细 |
| Shared Entity / Repo | `AliPayCardUpgradeTask`、`AliPayCardUpgradeDetail`、`AliPayCardUpgradeLog` |
| 配置检查 | 复用【A】`AliPayCardConfigChecker`（C-1～C-5） |
| `Mc.ClientUser.TaskService.WebApi` | `Enqueue` / `Dequeue`；Dequeue 调 `AliPayCardUpdate(Act = 2)` 并回写父任务统计 |
| TSP | 周期触发 Enqueue，回调 Dequeue |

```text
运营层「开始」
  → 配置检查通过
  → 任务/配置 UpgradeStatus = 20
  → 分页扫描 MallCardSNS(AliPay, Normal) 写入 Detail
  → CurrentStep = 推送中

TSP 周期 → Enqueue(limit)
  → 取 Status=升级中 且未锁定的待处理 Detail
  → SendBatch 到 TSP，成功则锁定

TSP 回调 → Dequeue(detailId)
  → 已成功则直接返回（幂等）
  → 否则 AliPayCardUpdate(Act=2)
  → 成功/失败回写 Detail 与父任务 $inc 统计
  → 全部终态且 UnresolvedFailCount=0 → CardVersion=31, Status=30
```

## 状态与步骤

升级状态值域与【A】一致（`AliPayCardUpgradeStatus`）：

| 值 | 含义 | 运营层可用操作 |
| --- | --- | --- |
| 0 | 未纳入 | 添加商场 |
| 10 | 待检查 | 检查配置、取消 |
| 11 | 待配置 | 检查配置、取消 |
| 12 | 已配置 | 检查配置、开始、取消 |
| 20 | 升级中 | 暂停、详情 |
| 21 | 已暂停 | 开始（续跑）、取消 |
| 22 | 升级失败 | 开始（续跑）、取消、重推失败明细 |
| 30 | 升级完成 | 仅详情 |
| 90 | 本轮取消 | 可重新添加商场开新任务 |

父任务 `CurrentStep`：

| 值 | 名称 | 含义 |
| --- | --- | --- |
| 1 | 生成明细 | 「开始」后分页插明细；未结束前 Enqueue 不推该任务 |
| 2 | 推送中 | 明细已全部生成，Enqueue / Dequeue 处理中 |
| 3 | 完成 | 已切版本或本轮终态收尾 |

区间规则与【A】相同：名单阶段 `>= 10 && < 20`；执行阶段 `>= 20 && < 30`（配置页禁止保存）；任务表 `Status` 与配置表 `UpgradeStatus` 必须同步更新。

## 数据

### AliPayCardUpgradeTask

集合名：`AliPayCardUpgradeTask`。一个商场同一时间只允许一条活跃任务（状态不在 30 / 90）；历史终态任务可保留多条。

| 字段 | 说明 |
| --- | --- |
| `ID` | 主键 |
| `MallID` | 商场 |
| `FromVersion` / `ToVersion` | 固定 30 → 31 |
| `Status` | 与 `AliPayCardUpgradeStatus` 同值域 |
| `CurrentStep` / `CurrentStepName` | 见上表 |
| `TotalCount` | 明细总数（生成完成后确定） |
| `SuccessCount` / `FailCount` / `RetryCount` | 统计 |
| `UnresolvedFailCount` | 未解决失败；为 0 才允许切版本 |
| `Checkpoint` | 生成明细断点：上一页最后的 `MallCardSNS.ID`，存为数字字符串（如 `"12345"`）；未开始扫描时为空 |
| `DetailGenerated` | bool，明细是否全部生成完毕；Enqueue 只推 `true` 的任务 |
| `LastError` | 最近错误摘要 |
| `StartTime` / `EndTime` / `ElapsedMs` | 耗时 |
| `CreatorID` / `Creator` | 操作人 |
| `CreateTime` / `UpdateTime` | 时间 |

写入边界：

- 运营层：创建任务（Status=10）、开始 / 暂停 / 取消的手动控制状态、生成明细时的 Checkpoint / TotalCount / DetailGenerated、操作人与时间。
- TSP Dequeue：SuccessCount / FailCount / RetryCount / UnresolvedFailCount / LastError / EndTime / ElapsedMs，以及执行结果状态（含切版本时的 30）。
- 状态更新使用 `ID + 期望当前 Status` 原子条件更新。

### AliPayCardUpgradeDetail

集合名：`AliPayCardUpgradeDetail`。唯一键：`(TaskID, MallCardSNSID)`。

| 字段 | 说明 |
| --- | --- |
| `ID` | 主键 |
| `TaskID` / `MallID` | 关联父任务与商场 |
| `MallCardSNSID` | 源 `MallCardSNS.ID` |
| `UserID` / `RefID` / `OpenID` | 身份快照 |
| `Status` | 0 待处理、1 推送中（已锁定待回调）、2 成功、3 失败 |
| `LockState` | 0 未锁定、1 已推送 TSP |
| `RetryCount` | 已重试次数 |
| `MaxRetry` | 默认 3 |
| `LastError` | 最近错误 |
| `CreateTime` / `UpdateTime` / `StartTime` / `EndTime` | 时间 |

生成规则：

1. 「开始」配置检查通过后，将任务与配置置 `20`，`CurrentStep = 1`。
2. 按 `MallCardSNS.ID` 升序分页读取：`MallID` + `SNSType = AliPay` + `Status = Normal`，且 `ID > Checkpoint`。
3. 每页批量插入明细；唯一键冲突跳过。每页成功后更新 Checkpoint。
4. 全部扫完后写 `TotalCount`、`DetailGenerated = true`、`CurrentStep = 2`。
5. 中途失败：任务保持 `20`，Checkpoint 保留；再次「开始」（或同一次请求重入）从断点续插，不新建任务。

### AliPayCardUpgradeLog

集合名：`AliPayCardUpgradeLog`。字段与需求 §6.3 一致：`LogType`（模板 / CRM 失败 / 删卡 / 状态变更 / 版本切换；运营层手动操作记状态变更）、`Level`、`Step`、`Message`、`Detail`、操作人、时间。

统一写入方法落库；写失败只记本地日志，不反噬主流程。

### AliPayCardConfigChangeLog

沿用【A】已建集合。运营层详情页只读展示字段级 diff。

## TSP Enqueue / Dequeue

控制器放在 `Mc.ClientUser.TaskService.WebApi`，模式对齐现有 `MemberUpgradeController` / `TSPMallCardUpdateTaskService`。

### Enqueue

- 入参：`limit`（默认 200）。
- 条件：父任务 `Status = 20` 且 `DetailGenerated = true`；明细 `Status = 待处理` 且 `LockState = 0`。
- 动作：`SendBatch` 推 TSP，RouteUrl 指向本任务 Dequeue；推送成功的明细 `LockState = 1`、`Status = 推送中`；推送失败的保持未锁定，下一轮再推。
- 暂停（21）/ 取消（90）/ 完成（30）的商场不推。

### Dequeue

- 入参：明细 ID。
- 幂等：明细已是成功 → 直接返回成功，不计次、不调支付宝。
- 父任务已非升级中（暂停 / 取消 / 完成等）→ 解锁回待处理且不调支付宝，等再次开始后由 Enqueue 重推。
- 执行：`AliPayCardBusiness.AliPayCardUpdate(Act = 2)`，用明细上的 `MallID` + `UserID`。
- 成功：明细 Status=成功，父任务 `SuccessCount` `$inc` 1。
- 失败且 `RetryCount < MaxRetry`：`RetryCount` +1，父任务 `RetryCount` `$inc` 1，明细解锁回待处理。
- 失败且达到上限：明细 Status=失败，父任务 `FailCount` 与 `UnresolvedFailCount` `$inc` 1。
- 本地已无正常支付宝 `MallCardSNS`：明细标成功（跳过成功），写 Warn 日志，避免卡死未解决失败数。
- 收尾判定（`DetailGenerated = true` 且不存在待处理 / 推送中明细时）：
  - `UnresolvedFailCount = 0` → 原子更新父任务 Status=30、CurrentStep=3，配置表 `CardVersion = 31`、`UpgradeStatus = 30`，写版本切换日志。
  - `UnresolvedFailCount > 0` → 原子更新父任务与配置表 Status / UpgradeStatus = 22（升级失败），等待运营层重推失败明细后再「开始」续跑。

父任务计数一律原子 `$inc`，禁止先读后写。

## 运营层页面

所在系统：现有 `Mc.ClientUser.MP.WebSite`。

1. 一级菜单「研发配置」→ 入口导航页，首个入口「支付宝会员卡升级」。
2. 列表：商场（ID / 名称）、升级状态多选、加入时间范围；列含当前版本、状态、步骤、进度（Success/Total）、失败 / 未解决失败（>0 高亮）、时间、操作人、操作按钮。
3. 添加商场：批量选择；校验存在 `AliPayCRMConfig`、`CardVersion = 30`、无执行中任务、`UpgradeStatus ∈ {0, 90}`；通过则建任务 Status=10，配置快照置 10，写日志；失败逐条返回原因。
4. 检查配置：名单阶段可用；结果 12 或 11，写日志与未通过项。
5. 开始：仅 12 / 21 / 22。从 12 进入时再次执行配置检查，不通过则回落 11 且不启动，通过则分页生成明细。从 21 / 22 续跑时不再重新扫卡（明细已存在），只把状态改回 20 并确保 `DetailGenerated = true`，由后续 Enqueue 继续推待处理 / 已重推的明细。
6. 暂停：20 → 21；在途已锁定明细允许跑完，不再新推。
7. 取消：10 / 11 / 12 / 21 / 22 → 90，二次确认并提示合并模板需人工清理；`CardVersion` 保持 30。
8. 详情：基本信息、统计、步骤、升级日志分页、配置变更日志分页；失败明细可勾选重推（Status 改回待处理、清 LockState，父任务 `UnresolvedFailCount` 相应 `$inc` -1，下限 0）。

## 权限

双重限制，均在服务端执行：

1. 新增权限点「研发配置」；未授权菜单不可见、接口拒绝。
2. 配置文件账号白名单，默认包含 `mc_sj610348`；支持热更新。不在白名单即使有权限点也拒绝。

开始 / 暂停 / 取消 / 添加商场 / 重推均写升级日志（操作人、时间、前后状态）。

## 失败与边界

1. 生成明细中途失败：保持 20 + Checkpoint；再次开始从断点续插。
2. 生成期间源卡消失或状态异常：跳过并记 Warn，不计入成功。
3. Dequeue 与日常 `MallCardSNSTask` 无关，不混用队列。
4. 取消不回滚已成功明细；已创建的项目级合并模板不自动删除。
5. 【A】执行阶段禁止配置页保存；运营层暂停 / 失败后若需改配置，须先取消本轮或等完成（取消后商场回到旧版形态）。
6. 上线顺序仍为 C → A → B；本模块依赖【A】已具备项目级模板与配置检查实现。

## 验收

1. 权限点与白名单缺一即拒绝，含直接打接口；`mc_sj610348` 默认可访问。
2. 添加商场校验：无配置 / 已是 3.1 / 执行中任务 / 非法状态均拒绝并给出原因。
3. 「开始」后分页生成明细；`(TaskID, MallCardSNSID)` 唯一，重入不重复。
4. Enqueue 只推 `Status=20` 且 `DetailGenerated=true` 的待处理未锁定明细；暂停 / 取消后不再推。
5. Dequeue 对已成功明细幂等；失败未达 3 次可再被 Enqueue；达 3 次进未解决失败。
6. 重推失败明细后可再次进入推送，且未解决失败数正确回落。
7. 全部成功且未解决失败数为 0 时，且仅此时，`CardVersion` 变为 31、`UpgradeStatus` 变为 30。
8. 任务表与配置表 `UpgradeStatus` 在每次手动操作后保持一致。
9. 取消需二次确认，文案含合并模板人工清理提示。
10. 并发重复点击同一操作不产生重复活跃任务或状态错乱。
