<!-- JOYSPEC:START -->
# JoySpec 指南

这些指令适用于在此项目中工作的 AI 助手。

当请求符合以下情况时，请始终打开 `@/.joyspec/AGENTS.md`：
- 提及规划或提案（如 proposal、spec、change、plan 等词）
- 引入新功能、破坏性更改、架构转变或重大的性能/安全工作
- 听起来含糊不清，并且在编码之前你需要权威的规约

使用 `@/.joyspec/AGENTS.md` 了解：
- 如何创建和应用变更提案
- 规约格式和约定
- 项目结构和准则

保留此管理块，以便 'joyspec update' 可以刷新指令。




<!-- JOYSPEC:END -->

## 已知坑点

### 增量算法基线与截止口径必须一致
**坑**：用台账基线做增量叠加时，若基线快照时刻与写入 updateTime 存在窗口（先算快照后 setUpdateTime），区间边界会漏算/重算。
**解法**：增量下界必须严格等于台账 updateTime（gt 排他），且基线字段与增量字段口径统一（同用 CreateTime、金额同取绝对值），保证 base+delta 无缝等于全表。
