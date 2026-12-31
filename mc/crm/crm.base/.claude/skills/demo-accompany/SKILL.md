---
name: demo-accompany
description: 当在 src/utils/ 新增工具或在 src/components/ 新增组件时，自动在 src/views/demo/ 下补充对应演示页面，并注册 demo 菜单与子路由。修改已有文件时不触发——等开发者明确要求更新演示时再更新。
---

# demo-accompany

新增 utils 工具 / components 组件时，自动在 `src/views/demo/` 下补演示页 + 菜单项 + 子路由，让新东西立即可见、可点、可演示。

## 触发与不触发

**触发**（满足任一即触发）：
- 在 `src/utils/` 下新建 `.ts` 工具文件（不含 `.md`）
- 在 `src/components/` 下新建组件目录（含至少一个 `.vue` 入口）

**不触发**：
- 修改已有 utils / 组件文件 —— 等开发者说「更新一下 demo」再处理
- 仅新增 `.md` 说明文档
- 新增 demo 页面本身、路由、菜单等 demo 体系内部文件

## 分类决策

先判断新增项属于哪个 demo 分组，分组沿用 `src/views/demo/index.vue` 的 `menuGroups` 结构：

| 新增位置 | 归入分组 | demo 子目录 |
|---------|---------|------------|
| `src/utils/<name>.ts` | 工具 | `src/views/utils/`（已有 demo.vue 就往里追加卡片）或新建 `src/views/<name>/demo.vue` |
| `src/components/jd-*` 通用组件 | 基础组件 | `src/views/<name>/simple-demo.vue` |
| `src/components/jd-business/*` 业务组件 | 业务组件 | `src/views/business/<name>/index.vue` |

判断不了分组时，问开发者。

## 执行步骤

### 1. 新建 demo 页面

参照 `src/views/utils/demo.vue` 的结构：
- **页头**：`<div class="demo-page-head">` + h1 标题 + 一句话描述
- **接入示例**：`mac-window` 代码块（local-import + remote-import 两份），提示「实际接入请用对应 skill」
- **快捷锚点**：`quick-nav` 链接列表
- **用法卡片**：每个主要 API / 场景一个 `el-card`，含 demo 交互 + 代码示例

命名规则：
- 通用组件 demo：`simple-demo.vue`
- 工具 demo：`demo.vue`
- 业务组件 demo：`index.vue`

### 2. 注册菜单

在 `src/views/demo/index.vue` 的 `menuGroups` 对应分组 `items` 数组追加：

```ts
{ key: '<name>', label: '<JDName 中文名>', path: '/demo/<name>', icon: <IconComponent> },
```

- `key` 与文件名一致
- `label` 格式：`JD<Name> 中文名`（如 `JDCropper 图片裁剪`）
- `icon` 从 `@element-plus/icons-vue` 挑语义匹配的，默认 `Box`（工具）/ `Connection`（基础）/ `FolderOpened`（业务）

### 3. 注册路由

在 `src/router/index.ts` 的 `/demo` children 数组追加：

```ts
{
  path: '<name>',
  name: 'Demo<Name>',
  component: () => import('@/views/<path-to-demo>.vue'),
},
```

### 4. 验证

- 启动 dev server，访问 `/demo` 确认菜单项出现
- 点击新菜单项确认路由生效
- 检查 demo 页面交互正常

## 风格约定（必须遵守）

- **不写多余注释**：除非是「为什么这么写」的非显然原因
- **不造抽象**：只做必需的 demo 卡片，不为「未来可能用到」的 API 加示例
- **沿用现有样式**：`mac-window` 代码块、`quick-nav` 锚点、`mf-hint` 提示等样式类直接复用，不重写
- **icon 语义**：挑与功能语义匹配的图标，别为了快用 `Box` 填充

## 何时问开发者

- 分组判断不了时
- 中文名不知怎么起时
- demo 页面需要 mock 数据 / 复杂交互，且无法从组件 API 推断时
