---
name: mallcoo-release-lookup
description: 查询猫酷 midendpub 发布平台中交投、联投、南充、南宁、自贡五个客户的生产环境 customerId、客户应用、各应用最新成功发布的 tag，并到应用 Git 仓库核实提交和对应发布分支。当用户要求查询这些客户的线上版本、生产发布、最新 tag、发布分支，或提到 midendpub.mallcoo.cn 的 customer、app、deployapply 接口时使用。
---

# 猫酷生产发布查询

依次查询客户 → 应用 → 发布历史 → Git 引用。默认查五个客户的全部 K8s 应用；用户指定 `tuan`、`promotion` 等关键词时才加关键词。只读查询，不发起部署，也不切换用户工作区分支。

## 认证与查询工具

使用用户当前提供的有效 Cookie。不要将 Cookie、`pub_session` 值写进技能、报告、脚本、Git 或日志。通过进程环境变量 `MALLCOO_COOKIE`、标准输入 `--cookie-stdin` 或脚本的隐藏输入提示传入。Cookie 缺失或失效时，请用户提供新的登录态；不要沿用技能创建时的凭据。

以技能目录为基准执行下列命令；从其他目录调用时使用脚本绝对路径。脚本仅使用 Python 3 标准库，自动分页并校验返回结构。

```bash
python3 scripts/query_api.py customers
python3 scripts/query_api.py apps --customer-id 33
python3 scripts/query_api.py releases --customer-id 33
```

对后两个命令加 `--keyword tuan` 可限制业务范围。加 `--include-non-k8s` 可移除应用接口的 `isK8s=true` 限制；用户要求包含非 K8s 项目时使用。

读取 [references/api.md](references/api.md) 了解已验证字段、请求模板及分页规则。网络访问被沙箱阻止时，按运行环境的权限流程重试。

## 1. 找到生产客户

调用 `GET /api/customer?pageSize=1000`，遍历所有客户。按中文名称、`code`、是否删除和生产/测试描述识别目标，保留生产客户完整名称与 `id`。排除测试、开发、UAT、已删除记录；不要只取名称包含关键字的第一条。

以下为 2026-12-22 实际接口返回的定位线索，每次运行仍要重新查询，不直接用缓存 ID 替代查询：

| 用户称呼 | 生产客户名称 | code | customerId |
| --- | --- | --- | --- |
| 交投 | 湖北交投 | hbci | 28 |
| 联投 | 湖北联投生产环境 | hubeiliantou | 33 |
| 南充 | 南充CRM生产 | nanchongcrmprod | 62 |
| 南宁 | 南宁产融生产环境 | nanningprod | 45 |
| 自贡 | 自贡cdp | zigongcdp | 31 |

交投、自贡名称不含“生产”，结合上面的已核实名称/code 与当前记录判断，不能因缺少“生产”二字而漏掉。若出现多个生产候选或名称/code 变更，先展示候选和证据，再询问具体范围。

## 2. 列出每个客户的应用

逐个传入步骤 1 的 `customerId`，查询 `/api/app` 的所有分页。默认不传 `keyword`；示例中的 `33` 和 `tuan` 不是固定参数。

保留 `customerId`、应用 `id`、`projectCode`、`projectName`、`sourceAddress`、`projFileAddress`。用 `(customerId, projectCode)` 关联发布记录。不要只按 Git 地址合并应用：一个仓库可能同时部署 MP、API、service、task，最新发布可各不相同。

## 3. 找到各应用最新成功生产发布

查询对应客户 `/api/deployapply` 的所有分页，再逐应用精确匹配 `customerId` 和 `projectCode`。保留全部发布证据；只从 `environmentType=2`（`Product`）且 `deployStatus=3`（`Success`）、未删除的记录中选取最新成功生产发布。失败、待审、构建中、测试环境记录不作为线上版本。

优先按明确的实际发布完成时间判定最新。已验证的响应没有独立完成时间字段；此时按 `createTime` 降序、`id` 降序选择最新成功发布申请，并在报告注明此口径。保留 `applyOnlineBeginTime` 和 `updateTime` 供核对；前者是申请上线窗口，后者是记录更新时间，不能直接宣称实际发布完成时间。若存在重发、并发、回滚或时间冲突导致口径不能确定真实最后部署，标记待核实并列出候选。

同时检查 `isConfigOnly`。若最新成功发布仅更新配置，分别列出“最新成功发布记录”和“最新成功代码发布记录”，用后者追溯代码 tag。没有成功记录的应用仍需输出一行“无成功生产发布记录”，不要从其他客户或其他应用借用版本。

取发布记录 `branch` 为“发布引用”，取 `commit` 为部署提交。该字段名不能证明它是 Git 分支；它实际可能保存 Git tag。不要把 `tagNames`（应用分类标签）当发布版本，也不要把 `autoBranchTest=develop` 当生产发布分支。

## 4. 从 Git 地址核验 tag 和发布分支

优先使用应用 `sourceAddress`；发布记录 `gitAddress` 常为空，仅在有值且仓库匹配时作为补充。按仓库地址定位当前工作区已有仓库，兼容同一仓库的 HTTP/SSH 地址及 SSH 端口，不根据目录名猜仓库。复用相同仓库的 Git 查询。

先用本地 Git 核验；输出时注明本地引用是否已与远端核对。用户要求最新分支时用 `git ls-remote` 核实远端 heads/tags；需要完整历史时在临时目录建立 bare 仓库并 fetch heads/tags，避免改变用户现有仓库引用和工作区。对 Git 地址、tag、分支等外部值使用参数数组或可靠的 shell 引号，不拼接可执行 shell 文本；拒绝作为选项的值。

按以下顺序取证：

1. 精确查询 `refs/tags/<发布引用>` 和 `refs/heads/<发布引用>`，不要按名称前缀猜测。远端命令示例：`git ls-remote --heads --tags <git地址> refs/tags/<发布引用> 'refs/tags/<发布引用>^{}' refs/heads/<发布引用>`。
2. 对 tag 执行 `git -C <仓库> rev-parse --verify 'refs/tags/<tag>^{commit}'`，获取剥离 annotated tag 后的提交。与发布记录完整 `commit` 对比；不一致时报告冲突，不能声称已核实。若只有 head 存在，输出“发布引用为分支，未找到同名 tag”。
3. 查询指向该提交的分支：`git -C <仓库> for-each-ref --points-at=<提交> --format='%(refname)' refs/heads refs/remotes`。排除 `refs/remotes/*/HEAD` 符号引用。
4. 若没有分支指向该提交，查询包含提交的分支：`git -C <仓库> for-each-ref --contains=<提交> --format='%(refname)' refs/heads refs/remotes`。这类结果只能描述为“包含发布提交的候选分支”。
5. 用分支命名、客户标识、发布流水线记录和提交历史辅助判断来源。仅有包含关系无法唯一恢复打 tag 时的来源分支；多个候选须全部列出并标记无法唯一确定。分支已删除、仓库无权限或引用缺失时分别说明，保留已核实的 tag 与 commit。

已核实的样例：联投 `tuan.mp` 的发布引用 `release_20260624_midend1600` 是 annotated tag，剥离后为 `3f286afe91fa5531cf09345e8051f74388920896`，与发布记录一致；2026-12-22 工作区本地 `origin/master_liantou` 指向同一提交。把它作为方法示例，运行时重新验证，不视作永久线上版本或永远唯一的来源分支。

## 5. 输出结果

先给客户映射，再输出客户总览：应用数、Git 仓库数、有/无成功生产代码发布、分支核验状态分布、业务线分布。随后必须逐客户覆盖 `/api/app` 返回的全部应用，不得只总结当前工作区相关仓库或 `tuan`、`promotion` 等少数项目。

逐项目输出表格，默认包含：项目名称、Git 地址、用途/业务线、项目类型、最新成功发布 tag/引用、对应分支、版本、项目情况。不输出应用名称列、应用配置的测试分支和 Git 项目编号；版本默认展示部署提交前 8 位；发布记录 ID、申请创建时间、完整提交号等追溯字段默认不输出，用户明确要求追溯证据时再补充。项目情况需简要说明应用状态、有无成功发布、Git 地址未配置、分支指向或包含关系、无法唯一恢复来源分支等。同一 Git 仓库的 MP/API/service/task 不能互相借用版本；一个仓库对应多个项目时逐项目列出。

报告结构按状态分区：主表列出有成功生产发布且 Git 仓库可访问的项目；无成功生产发布的项目单独成节；无权限或仓库不存在的项目统一放在报告末尾，不混入主表。无权限项目表保留项目名称、Git 地址、发布 tag、commitId 和对应分支；分支无法核验时明确标注。所有明细表都直接包含 Git 地址，不再额外生成重复的 Git 仓库地址索引。

报告末尾给出 Git 仓库地址索引，标注仓库对应的应用数和远端读取结果。证据等级区分“分支指向发布提交”“分支包含发布提交”“无法核实”。应用较多时按客户拆分为独立 Markdown 报告，并另建一个总览文档链接各客户报告；报告中不得包含 Cookie 或登录凭据。

明确查询时间（Asia/Shanghai）、应用关键词、是否限制 K8s、分页是否完整、是否有配置发布及 Git 核验失败。不要把最新成功发布申请等同于已经确认的当前运行镜像；需要确认实际运行版本时指出需要部署详情或运行平台证据。
