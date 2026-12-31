## Claude Code 工具专属约定

- **codegraph 优先**：查代码先 `codegraph_explore`，索引在 `.codegraph/`；不可用回退 Grep/Read。Edit 前仍需 Read 文件字节。
- **文件写入**：用原生 Write / Edit；`ctx_execute` / Bash 子进程不持久化文件。
- **大输出处理**：日志 / 编译输出 / 多文件聚合用 `ctx_batch_execute` 或 `ctx_execute_file`，原始字节不进上下文。
- **编译验证**：根目录 `mvn -T 1C -DskipTests compile`（禁分模块 -pl 反复编译）。

## 开发规范（全量加载）

以下规则通过 `@` import 全量注入上下文，Claude Code 每次会话自动加载，无需按需触发：

@.claude/rules/directory-structure.md
@.claude/rules/database-guidelines.md
@.claude/rules/error-handling.md
@.claude/rules/quality-guidelines.md
@.claude/rules/logging-guidelines.md
@.claude/rules/redis-guidelines.md
@.claude/rules/alibaba-java-guidelines.md
@.claude/rules/karpathy-skills.md
@.claude/rules/pitfalls.md
@.claude/rules/comet-workflow-guard.md

> 索引与分类见 `.claude/rules/README.md`；任务路由见 [knowledge/MAP.md](./knowledge/MAP.md)。

所有操作禁止git自动提交，如果必须需要提交，需要请求开发者确认

## 项目范围约定

- **前端项目**：`mc-model-web`（路径 `../mc-model-web`，与本仓库同级）
- **全栈判断**：每次新任务开始时，必须判断本次改动是仅后端、仅前端，还是前后端都需要修改；如两者都涉及，实现计划中必须同时包含两侧任务

<comet-ambient-resume>
<!-- Managed by Comet. Edits inside this block may be replaced by comet init/update. -->
<!-- Contract: comet.resume_probe.v2 -->

## Comet Ambient Resume

在这个仓库中，开始处理需要改动或调查的任务前，如果可能存在活跃 Comet workflow，把当前用户请求传入只读探针：`comet resume-probe . --stdin --json`。

- 如果用户通过宿主明确调用任意 Comet Skill（例如 `@comet`、`/comet`、`@comet-native` 或 `/comet-hotfix`），显式调用优先于本恢复协议；不要运行 resume probe，直接进入被调用的 Skill。
- 只信任返回的 `workflow`、`skill` 和 `entrySource`；它们只由项目配置或无配置兼容回退决定。不得扫描或切换另一套 workflow。
- 如果 probe 返回 `auto_resume`，简短说明选中的 active change，并进入 `nextCommand` 指向的永久入口。不要把状态命令当作恢复入口直接推进。
- 如果 probe 返回 `ask_user`，只问一个简短问题并等待用户回复。
- 如果当前请求未明确调用 Comet Skill，且 probe 返回 `out_of_scope` 或 `none`，不要进入 Comet workflow。
- 如果配置或状态无效且没有 `nextCommand`，停止并报告原因；不要猜测另一个 workflow。
- 不能只因为存在 active change 就把无关任务挂到该 change。Native 的未提交改动由 Native 入口检查，不由探针自动归因。
</comet-ambient-resume>
