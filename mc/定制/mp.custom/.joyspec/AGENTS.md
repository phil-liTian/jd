# JoySpec 指南

适用于使用 JoySpec 进行规约驱动开发的 AI 编码助手的指令。

## 快速检查清单

- 搜索现有工作：`joyspec spec list --long`、`joyspec list`（仅在需要全文搜索时使用 `rg`）
- 确定范围：新能力 vs 修改现有能力
- 选择唯一的 `change-id`：kebab-case，动词开头（`add-`、`update-`、`remove-`、`refactor-`）
- 创建脚手架：`proposal.md`、`tasks.md`、`design.md`（仅在需要时）以及每个受影响能力的差异规约
- 编写差异：使用 `## ADDED|MODIFIED|REMOVED|RENAMED Requirements`；每个需求至少包含一个 `#### Scenario:`
- 验证：`joyspec validate [change-id] --strict` 并修复问题
- 请求审批：在提案获批前不要开始实现

## 三阶段工作流

### 阶段一：创建变更
在以下情况下创建提案：
- 添加功能或特性
- 进行破坏性更改（API、数据库模式）
- 更改架构或模式
- 性能优化（会改变行为）
- 更新安全模式

触发词（示例）：
- "帮我创建一个变更提案"
- "帮我规划一个变更"
- "帮我创建一个提案"
- "我想创建一个规约提案"
- "我想创建一个规约"

模糊匹配指导：
- 包含以下之一：`proposal`、`change`、`spec`
- 且包含以下之一：`create`、`plan`、`make`、`start`、`help`

以下情况跳过提案：
- 缺陷修复（恢复预期行为）
- 错别字、格式、注释
- 依赖更新（非破坏性）
- 配置更改
- 为现有行为添加测试

**工作流**
1. 查看 `.joyspec/project.md`、`joyspec list` 和 `joyspec list --specs` 了解当前上下文。
2. 选择唯一的动词开头的 `change-id`，并在 `.joyspec/changes/<id>/` 下创建 `proposal.md`、`tasks.md`、可选的 `design.md` 以及规约差异的脚手架。
3. 使用 `## ADDED|MODIFIED|REMOVED Requirements` 编写规约差异，每个需求至少包含一个 `#### Scenario:`。
4. 运行 `joyspec validate <id> --strict`，并在分享提案之前解决所有问题。

### 阶段二：实现变更
将这些步骤作为 TODO 跟踪，逐一完成。
1. **阅读 proposal.md** - 了解要构建什么
2. **阅读 design.md**（如存在）- 审查技术决策
3. **阅读 tasks.md** - 获取实现清单
4. **按顺序实现任务** - 按序完成
5. **确认完成** - 在更新状态之前确保 `tasks.md` 中的每一项都已完成
6. **更新清单** - 在所有工作完成后，将每个任务设为 `- [x]`，使列表反映实际情况
7. **审批门槛** - 在提案经过审查和批准之前，不要开始实现

### 阶段三：归档变更
部署后，创建单独的 PR 来：
- 移动 `changes/[name]/` → `changes/archive/YYYY-MM-DD-[name]/`
- 如果能力发生变化，更新 `specs/`
- 对于纯工具类变更，使用 `joyspec archive <change-id> --skip-specs --yes`（始终显式传递变更 ID）
- 运行 `joyspec validate --strict` 确认归档的变更通过检查

## 执行任何任务之前

**上下文检查清单：**
- [ ] 阅读 `specs/[capability]/spec.md` 中的相关规约
- [ ] 检查 `changes/` 中的待处理变更是否有冲突
- [ ] 阅读 `.joyspec/project.md` 了解项目约定
- [ ] 运行 `joyspec list` 查看活跃变更
- [ ] 运行 `joyspec list --specs` 查看现有能力

**创建规约之前：**
- 始终检查能力是否已存在
- 优先修改现有规约，而非创建重复项
- 使用 `joyspec show [spec]` 审查当前状态
- 如果请求不明确，在创建脚手架之前先提出 1-2 个澄清问题

### 搜索指导
- 枚举规约：`joyspec spec list --long`（脚本使用 `--json`）
- 枚举变更：`joyspec list`（或 `joyspec change list --json` - 已弃用但仍可用）
- 查看详情：
  - 规约：`joyspec show <spec-id> --type spec`（用 `--json` 进行过滤）
  - 变更：`joyspec show <change-id> --json --deltas-only`
- 全文搜索（使用 ripgrep）：`rg -n "Requirement:|Scenario:" .joyspec/specs`

## 快速入门

### CLI 命令

```bash
# 基本命令
joyspec list                  # 列出活跃变更
joyspec list --specs          # 列出规约
joyspec show [item]           # 显示变更或规约
joyspec validate [item]       # 验证变更或规约
joyspec archive <change-id> [--yes|-y]   # 部署后归档（添加 --yes 用于非交互式运行）

# 项目管理
joyspec init [path]           # 初始化 JoySpec
joyspec update [path]         # 更新指令文件

# 交互模式
joyspec show                  # 提示选择
joyspec validate              # 批量验证模式

# 调试
joyspec show [change] --json --deltas-only
joyspec validate [change] --strict
```

### 命令选项

- `--json` - 机器可读输出
- `--type change|spec` - 消歧项目类型
- `--strict` - 全面验证
- `--no-interactive` - 禁用提示
- `--skip-specs` - 归档时不更新规约
- `--yes`/`-y` - 跳过确认提示（非交互式归档）

## 目录结构

```
.joyspec/
├── project.md              # 项目约定
├── specs/                  # 当前事实 - 已构建的内容
│   └── [capability]/       # 单一聚焦的能力
│       ├── spec.md         # 需求和场景
│       └── design.md       # 技术模式
├── changes/                # 提案 - 应该变更的内容
│   ├── [change-name]/
│   │   ├── proposal.md     # 为什么、做什么、影响
│   │   ├── tasks.md        # 实现清单
│   │   ├── design.md       # 技术决策（可选；见标准）
│   │   └── specs/          # 差异变更
│   │       └── [capability]/
│   │           └── spec.md # ADDED/MODIFIED/REMOVED
│   └── archive/            # 已完成的变更
```

## 创建变更提案

### 决策树

```
新请求？
├─ 恢复规约行为的缺陷修复？ → 直接修复
├─ 错别字/格式/注释？ → 直接修复
├─ 新功能/能力？ → 创建提案
├─ 破坏性更改？ → 创建提案
├─ 架构更改？ → 创建提案
└─ 不确定？ → 创建提案（更安全）
```

### 提案结构

1. **创建目录：** `changes/[change-id]/`（kebab-case，动词开头，唯一）

2. **编写 proposal.md：**
```markdown
# 变更：[变更简述]

## 为什么
[1-2 句话说明问题/机会]

## 变更内容
- [变更项目列表]
- [破坏性更改标记 **BREAKING**]

## 影响
- 受影响的规约：[列出能力]
- 受影响的代码：[关键文件/系统]
```

3. **创建规约差异：** `specs/[capability]/spec.md`
```markdown
## ADDED Requirements
### Requirement: 新功能
系统应（SHALL）提供...

#### Scenario: 成功场景
- **WHEN** 用户执行操作
- **THEN** 预期结果

## MODIFIED Requirements
### Requirement: 现有功能
[完整的修改后需求]

## REMOVED Requirements
### Requirement: 旧功能
**原因**：[为什么移除]
**迁移**：[如何处理]
```
如果多个能力受到影响，请在 `changes/[change-id]/specs/<capability>/spec.md` 下创建多个差异文件——每个能力一个。

4. **创建 tasks.md：**
```markdown
## 1. 实现
- [ ] 1.1 创建数据库模式
- [ ] 1.2 实现 API 端点
- [ ] 1.3 添加前端组件
- [ ] 1.4 编写测试
```

5. **在需要时创建 design.md：**
如果满足以下任一条件，则创建 `design.md`；否则省略：
- 跨模块变更（多个服务/模块）或新的架构模式
- 新的外部依赖或重大数据模型更改
- 安全性、性能或迁移复杂度
- 在编码之前需要通过技术决策来消除歧义

最小 `design.md` 骨架：
```markdown
## 背景
[背景、约束、利益相关者]

## 目标 / 非目标
- 目标：[...]
- 非目标：[...]

## 决策
- 决策：[做什么以及为什么]
- 考虑的替代方案：[选项 + 理由]

## 风险 / 权衡
- [风险] → 缓解措施

## 迁移计划
[步骤、回滚]

## 开放问题
- [...]
```

## 规约文件格式

### 关键：场景格式

**正确**（使用 #### 标题）：
```markdown
#### Scenario: 用户登录成功
- **WHEN** 提供有效凭据
- **THEN** 返回 JWT 令牌
```

**错误**（不要使用列表项或加粗）：
```markdown
- **Scenario: 用户登录**  ❌
**Scenario**: 用户登录     ❌
### Scenario: 用户登录      ❌
```

每个需求必须至少有一个场景。

### 需求措辞
- 使用 SHALL/MUST 表示规范性需求（除非有意为非规范性，否则避免使用 should/may）

### 差异操作

- `## ADDED Requirements` - 新能力
- `## MODIFIED Requirements` - 行为变更
- `## REMOVED Requirements` - 废弃的功能
- `## RENAMED Requirements` - 名称变更

标题使用 `trim(header)` 匹配——空白字符被忽略。

#### 何时使用 ADDED vs MODIFIED
- ADDED：引入一个可以作为独立需求的新能力或子能力。当变更是正交的（例如添加"斜杠命令配置"）而非改变现有需求语义时，优先使用 ADDED。
- MODIFIED：更改现有需求的行为、范围或验收标准。始终粘贴完整的、更新后的需求内容（标题 + 所有场景）。归档器将用你在此提供的内容替换整个需求；部分差异会丢失之前的细节。
- RENAMED：仅在名称更改时使用。如果同时更改了行为，使用 RENAMED（名称）加 MODIFIED（内容），并引用新名称。

常见陷阱：使用 MODIFIED 添加新关注点但未包含之前的文本。这会导致归档时丢失细节。如果你没有明确更改现有需求，请改为在 ADDED 下添加新需求。

正确编写 MODIFIED 需求：
1) 在 `.joyspec/specs/<capability>/spec.md` 中找到现有需求。
2) 复制整个需求块（从 `### Requirement: ...` 到其场景结束）。
3) 粘贴到 `## MODIFIED Requirements` 下并编辑以反映新行为。
4) 确保标题文本完全匹配（空白不敏感），并保留至少一个 `#### Scenario:`。

RENAMED 示例：
```markdown
## RENAMED Requirements
- FROM: `### Requirement: Login`
- TO: `### Requirement: User Authentication`
```

## 故障排除

### 常见错误

**"Change must have at least one delta"**
- 检查 `changes/[name]/specs/` 是否存在且包含 .md 文件
- 验证文件是否有操作前缀（## ADDED Requirements）

**"Requirement must have at least one scenario"**
- 检查场景是否使用 `#### Scenario:` 格式（4 个 #）
- 不要对场景标题使用列表项或加粗

**静默场景解析失败**
- 需要精确格式：`#### Scenario: Name`
- 调试命令：`joyspec show [change] --json --deltas-only`

### 验证提示

```bash
# 始终使用严格模式进行全面检查
joyspec validate [change] --strict

# 调试差异解析
joyspec show [change] --json | jq '.deltas'

# 检查特定需求
joyspec show [spec] --json -r 1
```

## 典型流程脚本

```bash
# 1) 探索当前状态
joyspec spec list --long
joyspec list
# 可选全文搜索：
# rg -n "Requirement:|Scenario:" .joyspec/specs
# rg -n "^#|Requirement:" .joyspec/changes

# 2) 选择变更 ID 并创建脚手架
CHANGE=add-two-factor-auth
mkdir -p .joyspec/changes/$CHANGE/{specs/auth}
printf "## 为什么\n...\n\n## 变更内容\n- ...\n\n## 影响\n- ...\n" > .joyspec/changes/$CHANGE/proposal.md
printf "## 1. 实现\n- [ ] 1.1 ...\n" > .joyspec/changes/$CHANGE/tasks.md

# 3) 添加差异（示例）
cat > .joyspec/changes/$CHANGE/specs/auth/spec.md << 'EOF'
## ADDED Requirements
### Requirement: 双因素认证
用户在登录时必须（MUST）提供第二因素。

#### Scenario: 需要 OTP
- **WHEN** 提供有效凭据
- **THEN** 需要 OTP 挑战
EOF

# 4) 验证
joyspec validate $CHANGE --strict
```

## 多能力示例

```
.joyspec/changes/add-2fa-notify/
├── proposal.md
├── tasks.md
└── specs/
    ├── auth/
    │   └── spec.md   # ADDED: 双因素认证
    └── notifications/
        └── spec.md   # ADDED: OTP 邮件通知
```

auth/spec.md
```markdown
## ADDED Requirements
### Requirement: 双因素认证
...
```

notifications/spec.md
```markdown
## ADDED Requirements
### Requirement: OTP 邮件通知
...
```

## 最佳实践

### 简洁优先
- 默认新增代码少于 100 行
- 在证明不足之前使用单文件实现
- 没有明确理由不引入框架
- 选择成熟、经过验证的模式

### 复杂度触发条件
仅在以下情况下增加复杂度：
- 性能数据显示当前方案太慢
- 具体的规模需求（>1000 用户，>100MB 数据）
- 多个已证实的用例需要抽象

### 清晰的引用
- 使用 `file.ts:42` 格式标注代码位置
- 引用规约格式为 `specs/auth/spec.md`
- 关联相关变更和 PR

### 能力命名
- 使用动词-名词：`user-auth`、`payment-capture`
- 每个能力单一用途
- 10 分钟可理解性原则
- 如果描述需要用"和"，则应拆分

### 变更 ID 命名
- 使用 kebab-case，简短且描述性：`add-two-factor-auth`
- 优先使用动词开头的前缀：`add-`、`update-`、`remove-`、`refactor-`
- 确保唯一性；如果已被使用，追加 `-2`、`-3` 等

## 工具选择指南

| 任务 | 工具 | 原因 |
|------|------|------|
| 按模式查找文件 | Glob | 快速模式匹配 |
| 搜索代码内容 | Grep | 优化的正则搜索 |
| 读取特定文件 | Read | 直接文件访问 |
| 探索未知范围 | Task | 多步骤调查 |

## 错误恢复

### 变更冲突
1. 运行 `joyspec list` 查看活跃变更
2. 检查是否有重叠的规约
3. 与变更负责人协调
4. 考虑合并提案

### 验证失败
1. 使用 `--strict` 选项运行
2. 检查 JSON 输出了解详情
3. 验证规约文件格式
4. 确保场景格式正确

### 缺少上下文
1. 先阅读 project.md
2. 检查相关规约
3. 查看最近的归档
4. 请求澄清

## 速查表

### 阶段标识
- `changes/` - 已提案，尚未构建
- `specs/` - 已构建并部署
- `archive/` - 已完成的变更

### 文件用途
- `proposal.md` - 为什么和做什么
- `tasks.md` - 实现步骤
- `design.md` - 技术决策
- `spec.md` - 需求和行为

### CLI 要点
```bash
joyspec list              # 进行中的是什么？
joyspec show [item]       # 查看详情
joyspec validate --strict # 是否正确？
joyspec archive <change-id> [--yes|-y]  # 标记完成（添加 --yes 用于自动化）
```

记住：规约是事实。变更是提案。保持它们同步。



