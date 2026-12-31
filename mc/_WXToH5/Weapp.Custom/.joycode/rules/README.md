# 项目编码规范总览

本目录汇总了本项目所有**通用硬性编码规范**,适用于新天地V3 及其他定制商场项目。

> **重要:** 任何具体的"项目记忆/上下文/踩坑经验"仍保留在 `.joycode/memory/` 中,本目录只放规则。

## 规范文档清单

### 基础规范

- [`image-component.md`](image-component.md) — 图片必须用 `mc-image` 组件,且用 `view` 包裹
- [`naming.md`](naming.md) — 变量函数(小驼峰)/class 样式(kebab-case)命名约定
- [`dataset-naming.md`](dataset-naming.md) — WXML `data-*` 与 JS `dataset` 字段使用小驼峰(区别于 prop 的 kebab-case)

### CSS / 样式

- [`css-style.md`](css-style.md) — CSS 嵌套层数 / 禁止 flex gap / SCSS 编译规则 / 类名缩短规范 / 弹窗高度策略

### WXML / 模板

- [`wxml-template.md`](wxml-template.md) — 禁止 `<text>` / WXML 表达式限制 / 模板策略模式 / 横滑列表结构

### JS / 模块

- [`js-code.md`](js-code.md) — if 嵌套层数 / 减少重复属性访问(解构) / ESM import 引入 / 组件文件拆分规范

### 构建纪律

- [`audit-history-tolerance.md`](audit-history-tolerance.md) — audit 历史违规容忍规则：区分本次新增与历史遗留，历史违规不阻断交付

> **禁止自动编译规则已提升为全局规则**，见 `~/.claude/CLAUDE.md`「禁止自动编译/构建」章节，适用于所有项目（小程序 + 后台 Vue）。

### 历史专题(Store List 组件)

- [`CODING_RULES.md`](CODING_RULES.md) — Store List 组件编码规范(命名/属性/方法)

---

## 与 memory 的边界

- **规则(本目录)**:普适性、可复用的硬性约束,与具体项目/商场无关
- **memory(`.joycode/memory/`)**:项目上下文、特定组件实现细节、历史踩坑经验

如果一条内容属于"任何项目/组件都应遵守的写法",放到本目录;如果只针对某个具体组件/接口/数据流,放到 memory。