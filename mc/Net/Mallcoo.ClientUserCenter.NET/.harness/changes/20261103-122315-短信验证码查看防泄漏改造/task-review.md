# 任务拆分评审（短信验证码查看防泄漏改造）

**结论**：3 个任务对 design v2 §2.4.1~§2.4.7 的全部改动承接完整（逐条核对无遗漏、无设计外工作），跨任务方法签名、枚举名、参数衔接一致，七项关键约束均传递到位；但存在 2 个已证实的拆分缺陷——task-003 引用的 `smsVCodeViewLogRepo` 控制器字段落点只在 task-002，README「002/003 无代码依赖、可并行」不成立；task-001 的 `parallel_with: ["003"]` 与依赖方向直接矛盾且正文三处引用不存在的"任务004"。

## 1. 【已证实】task-003 调用的 `smsVCodeViewLogRepo` 实例在 MessageController 中的字段落点无归属，README「002/003 无代码依赖、可并行」不成立

| 项目 | 内容 |
|---|---|
| **问题** | task-003 两个 Action 骨架直接调用 `smsVCodeViewLogRepo.GetList/GetCount`，但该字段（`RepositoryContainer.Resolve<SMSVCodeViewLogRepo>()`）在 MessageController 类顶部的声明步骤只出现在 task-002 的实施清单；task-003 的 Consumes 与实施步骤均不含"获取该 Repo 实例"，也未声明对 task-002 的任何依赖。 |
| **影响** | 001→003 先行实施或 002/003 并行实施时，task-003 代码无法编译（字段不存在）；实施者只能自行补字段——属未记录的工作项，且与 task-002 合并时出现重复成员。完成标志「页面正常展示查看日志」在 task-002 合入前不可达成，README 的并行调度指引会直接误导执行。 |
| **证据** | task-002 实施节明确「类顶部追加字段 `SMSVCodeViewLogRepo smsVCodeViewLogRepo = MongoDB.Repository.RepositoryContainer.Resolve<SMSVCodeViewLogRepo>();`」；task-003 实施节对 MessageController 只写「追加两个 Action」，Consumes 仅列任务001 的 Repo 方法/枚举与既有 Pager/视图骨架，骨架步骤2/3 直接引用 `smsVCodeViewLogRepo`；README 依赖图段写「二者无代码依赖，可在 task-001 完成后并行实施」，对 MessageController.cs 仅提示"合并冲突"。源码现状：MessageController 类顶仅有 `smsVCodeRepo`、`smsVCodeListLogRepo` 两字段，无任何 viewLog 字段。 |
| **建议修复** | 任选其一并同步改 README：① 在 task-003 的 MessageController 实施清单中补「类顶部追加 `smsVCodeViewLogRepo` 字段（与 task-002 合并时去重）」，使两任务对该字段各自独立可完成；② 把 README 改为「003 复用 002 新增的类字段，003 在 002 之后实施」并给 task-003 补 `depends_on: ["002"]`；③ task-003 的 Action 内局部解析实例，彻底解耦（同时保留 README 的合并冲突提示）。 |

<details>
<summary>查看原文：task-002 实施节 / task-003 骨架与 Consumes / README 依赖图 / MessageController 类字段</summary>

- **task-002**（实施·MessageController 修改清单）：「类顶部追加字段 `SMSVCodeViewLogRepo smsVCodeViewLogRepo = MongoDB.Repository.RepositoryContainer.Resolve<SMSVCodeViewLogRepo>();`（对齐既有 `smsVCodeListLogRepo` 解析方式）」。
- **task-003**（实施）：「追加 `SMSVCodeViewLogList` 与 `SMSVCodeViewLogListView` 两个 Action」——无字段步骤；骨架「步骤2: smsVCodeViewLogRepo.GetList(mallID, ...)」「步骤3: smsVCodeViewLogRepo.GetCount(同条件)」。
- **README**（依赖图）：「task-002 与 task-003 依赖同一数据层（task-001），二者无代码依赖，可在 task-001 完成后并行实施。注意两者都修改 MessageController.cs……并行时注意文件合并冲突。」
- **源码**：MessageController 类顶字段仅 `smsVCodeRepo = MongoDB.Repository.RepositoryContainer.Resolve<SMSVCodeRepo>()`、`smsVCodeListLogRepo = ...Resolve<SMSVCodeListLogRepo>()`。

</details>

## 2. 【已证实】task-001 frontmatter `parallel_with: ["003"]` 与依赖方向直接矛盾，正文三处引用不存在的"任务004"

| 项目 | 内容 |
|---|---|
| **问题** | task-001 声明与 003 可并行，但 task-003 `depends_on: ["001"]` 且其 Action 直接消费 001 交付的 `PermissionList.SMSVCodeViewLogList` 枚举与 `SMSVCodeViewLogRepo`，README 依赖图也是 T001→T003——同一文件内"共同前置"（目标段自述）与 `parallel_with: ["003"]` 自相矛盾。另 task-001 正文三处把历史页称作"任务004"（目标段「历史页（任务004）」、Produces 两处「供任务002/004 使用」「供任务004 使用」），而历史页实为 task-003，全拆分只有 3 个任务。 |
| **影响** | 调度器采信 `parallel_with` 时，003 可在枚举/Repo 未交付时启动，Action 引用的 `PermissionList.SMSVCodeViewLogList` 与 `SMSVCodeViewLogRepo` 不存在，编译失败；无论采信哪份声明都与另一份冲突。"任务004"引用使实施者/验收者按编号找交付方时扑空（权限点枚举到底谁交付需回查 README 才能澄清）。 |
| **证据** | task-001 frontmatter：`depends_on: []`、`parallel_with: ["003"]`；task-003 frontmatter：`depends_on: ["001"]`，Consumes 任务001 的 Repo 与枚举；README mermaid 图 `T001 --> T003`；task-001 目标段「这些是单条查看接口（任务002）与历史页（任务004）的共同前置」。 |
| **建议修复** | task-001 的 `parallel_with` 改为 `[]`；正文三处"任务004"改为"任务003"（Produces 中 GetList/GetCount 的消费方也应只写 003——002 仅用 InsertAsync）；若要保留 README 的 002/003 并行意图，应在 task-002/task-003 上声明 `parallel_with`（当前两任务该字段均为空，README 有意、frontmatter 无声明）。 |

<details>
<summary>查看原文：task-001 frontmatter / task-001 目标段与 Produces / task-003 frontmatter / README 依赖图</summary>

- **task-001** frontmatter：`depends_on: []`、`parallel_with: ["003"]`。
- **task-001** 目标段：「这些是单条查看接口（任务002）与历史页（任务004）的共同前置。」Produces：「`SMSVCodeViewLogRepo.GetList/GetCount(...)`，供任务002/004 使用」「`PermissionList.SMSVCodeViewLogList` 枚举项，供任务004 使用」。
- **task-003** frontmatter：`depends_on: ["001"]`；Consumes：「任务001 的 `SMSVCodeViewLogRepo.GetList/GetCount(...)` 与 `PermissionList.SMSVCodeViewLogList`」。
- **README** 依赖图 mermaid：`T001[task-001 实体/仓储/权限点] --> T003[task-003 历史记录页]`。

</details>

**已核验无问题的要点**（不列问题，仅说明核验结论）：

- **承接完整性**：§2.4.1 实体+Repo→task-001；§2.4.2 列表置空+`ViewBag.mallID`+导出删两列→task-002；§2.4.3 `GetSMSVCodeDetail`+日志降级→task-002；§2.4.4 `SMSVCodeRepo.GetByID` 双条件→task-001；§2.4.5 视图小眼睛+JS→task-002；§2.4.6 两视图+两 Action+`smsvcodelist_log.js`→task-003；§2.4.7 枚举末尾追加→task-001。每处改动有唯一归属，脱敏置空与视图改小眼睛同在 task-002 内闭环（AC-001 不跨任务）。
- **跨任务契约**：`GetByID(long ID, long MallID)`（001 Produces ↔ 002 调用）一致；`GetList/GetCount(long mallID, string @operator, string mobile, DateTime?, DateTime?, …)`（001 Produces ↔ 003 Consumes，位置参数顺序）一致；`PermissionList.SMSVCodeViewLogList` 三个任务名称一致；`Pager.GetJumperForAjax(int, int, int, string)` 与源码签名一致，`(int)count` 强转对齐 `MessageController#SMSVCodeListView` 既有写法；README 任务表三个链接与实际文件名一致。
- **可实施性**：`Context.Request` 在视图中可用有项目先例（Views/Home/Error.cshtml `@Context.Request.TryGetValue("msg")`）；`value="@Context.Request.Query["mallID"]"`（返回 StringValues，缺省渲染空串，随后 POST 被 `[MallPermission]` 拦截"请指定商场"）按同一机制可行；`string @operator` 的 `@` 仅为 C# 标识符转义，ASP.NET Core 模型绑定按参数名 `operator` 匹配表单字段（大小写不敏感），task-003 JS 拼 `operator=...` 可正确绑定；`MallPermissionAttribute` 经 `TryGetValue` 按 Query→Route→Form 顺序取 mallID，task-003 的表单回传链路成立。
- **关键约束传递**：服务端置空（002 关键决策行1）、ID+MallID 双条件（001 `GetByID` 骨架🔴 + 002 步骤2🔴）、日志降级不阻断（002 业务边界🔴 + 关键决策行3）、mallID 必传不回落（003 业务边界🔴 + 关键决策行1）、事件委托绑定（002 关键决策行4）、权限点独立/沿用（003 关键决策行4；002 沿用 `SMSVCodeList` 符合 D2）、导出只删两列（002 DownExcelBLL 骨架步骤4）——全部落位。
- **骨架事实**：`Entity.SMSVCodeViewLog` 限定名与 MessageController 既有 `new Entity.SMSVCodeListLog()` 写法一致；`MongoDB.Repository.RepositoryContainer.Resolve<...>` 与类顶既有两字段完全同款；枚举末尾追加与 PermissionList 现状兼容；`js-view-vcode`/`js-vcode-detail`/`GetSMSVCodeDetail`/`SMSVCodeViewLog*` 在现库无命名冲突；`GetByID` 骨架参照的 MallConfigRepo#GetByID 双条件 `Filter.And` 写法确实存在；`smsvcodelist_log.js` 为新建文件，与 002 修改的 `smsvcodelist.js` 无文件冲突。

**验证边界**：本轮为静态核验——通读 4 个任务产物、README、design.md v2、spec.md 与上一轮 design-review.md，并读取/局部读取源码（MessageController、SMSVCodeListView/SMSVCodeList 视图、smsvcodelist.js、SMSVCodeRepo、SMSVCodeListLog、SMSVCodeListLogRepo、MallPermissionAttribute、BaseController、ClientUserBaseRepository_Mongo 及 Pager/DownExcelBLL/Ext/PermissionList/OcrBatchTestList/OCRTemplateEdit/MallConfigRepo 的局部片段），grep 核验了 Razor 取参先例、@operator 绑定依据、图标/命名冲突、枚举尾部等。未执行编译、运行或浏览器验证，未修改任何被评审产物。MVC JSON 序列化大小写配置（design §2.3 假设 PascalCase 响应）未找到注册点、未核验，该点属上游设计契约而非任务拆分缺口，未纳入本次评审范围。

**版本适用性**：结论仅对应本次核验版本。相关内容变化后，受影响结论应标为"待重新核验"，确认后再沿用；定位标识和指纹不会自动重定位或重新评审。

<!-- review-metadata: 仅供版本追溯，不展示为评审正文。
review_protocol: core_findings_v1
review_mode: detailed
review_scope: focused_design_and_code
result: REVIEWED
reviewed_artifacts:
  - artifact: README.md
    sha256: "7a9df5a64c97d014698d9acedd220efd5a2a628b2dc3095cddbac311bce37c27"
  - artifact: tasks/task-001-vcode-view-log-entity-repo.md
    sha256: "ca0618d89a7de4c3dfddedf8175257a4262c48b53e8c2f1dbe7ef04563fe4c76"
  - artifact: tasks/task-002-vcode-detail-api-and-list-masking.md
    sha256: "c687b9d97af06e30fcbb02e1d4c59bbf05d7212935685a62499bb0e544a73b6f"
  - artifact: tasks/task-003-vcode-view-log-list-page.md
    sha256: "a52072efb85ec684c6a8ffafde9f678f8d4d615ba4f00df91b7cfb4477a3dbb2"
  - artifact: design.md (v2, upstream basis)
    sha256: "1d3057bcc7feda19f8a588e59e2429f685e923add00066fe803a5ead32e08b27"
  - artifact: spec.md (upstream basis)
    sha256: "8bd5622b93d314f544bfc9584f1e4cfaf1723a0ab02ceb78712418271ed256cf"
review_basis:
  - symbol: "Mc.ClientUser.MP.WebSite.Controllers.MessageController"
    sha256: "a7e33be6d3c07c54c8fae645aa1edd77474d223de778739906832b4d3a91b07c"
  - symbol: "Mc.ClientUser.Enum.PermissionList"
    sha256: "053acb6d2e1c17c8c4ec9901d11d76c2419a7eae381637d004bec616f6aba88a"
  - symbol: "Mc.ClientUser.Repository.SMSVCodeRepo"
    sha256: "1773ee93655ac6996b3a3f88f3eb8419b9c80ef180e81af274ea81b51cdceaef"
  - symbol: "Mc.ClientUser.Entity.SMSVCodeListLog"
    sha256: "9ae8e632b6beb27a39fb788ce6b92d1cf2b9f629982d0fb0e2bfc6d5325e6055"
  - rule: plan_review_task_rubric
    sha256: "4613478a1b7e909239823e628b3a90e266a1d130c3186826a65160c01f693e9d"
  - rule: plan_review_detailed_review
    sha256: "2024239fe10d1f5e9410f82bc26d56433df94aa466d0fdf953b073c6a5b0eed0"
  - rule: plan_review_report_format
    sha256: "e7fc8b8e0104ebf232b939badff1ca2cf672de969112c4cb0931144eae51361c"
budget_note: 主流程+Agent 共享代码检索预算超出 12 次上限（超出部分用于 Razor 取参先例、@operator 绑定、命名冲突核验及问题证据确认，均为只读）；未影响发现收敛。
finding_dispositions:
  - finding: 1
    disposition: 用户已授权修改（选③局部解析），已整改：task-003 Action 内局部 Resolve Repo 实例，关键决策/骨架步骤0/完成标志同步；002/003 frontmatter 互声明 parallel_with；README 同步说明
  - finding: 2
    disposition: 用户已授权修改，已整改：task-001 parallel_with 改空、三处"任务004"改为"任务003"、Produces 消费方修正（GetList/GetCount 归 003，002 仅用 InsertAsync）
-->
