# JD Project Selector 组件

## 组件概述

`jd-project-selector` 是一个功能强大的项目选择器组件，专为京东业务场景设计。该组件提供了统一的项目、项目组和组织架构选择界面，支持单选和多选模式，并集成了搜索、面包屑导航等实用功能。

## 功能特性

### 🎯 核心功能
- **多类型支持**：支持项目、项目组、组织架构三种选择类型
- **灵活选择模式**：单选和多选模式自由切换
- **智能搜索**：实时搜索过滤功能（支持防抖）
- **可视化界面**：左右分栏布局，左侧选择，右侧显示已选项
- **组织架构强制多选**：组织架构类型自动强制多选模式

### 🚀 高级特性
- **面包屑导航**：组织架构层级浏览（CommonSelector）
- **池化选择**：项目组快速选择（PoolSelector）
- **实时同步**：双向数据绑定，支持 v-model
- **类型图标**：不同类型项目显示对应图标（组织/项目）
- **响应式设计**：适配各种屏幕尺寸
- **防抖搜索**：500ms防抖搜索，避免频繁请求
- **数据缓存**：组织架构数据本地缓存和去重
- **trigger 插槽**：内置默认展示区域，支持完全自定义覆盖
- **预设值反显**：传入 `modelValue`/`modelValueList` 后，组件挂载时自动加载数据并同步显示已选项

## 组件结构

```
jd-project-selector/
├── jd-project-selector.vue    # 主组件
├── common-selector.vue        # 组织架构选择器（带面包屑导航）
├── pool-selector.vue          # 项目组选择器（扁平化列表）
└── readme.md                  # 本文档
```

## 使用方法

### 基础用法

```vue
<template>
  <jd-project-selector
    v-model:visible="dialogVisible"
    :model-value-list="selectedProjectIds"
    selector-type="projectGroup"
    select-mode="multiple"
    @confirm="handleConfirm"
    @cancel="handleCancel"
  />
</template>

<script setup>
import { ref } from 'vue'
import JdProjectSelector from '@/components/jd-business/jd-project-selector/jd-project-selector.vue'

const dialogVisible = ref(false)
const selectedProjectIds = ref([])

const handleConfirm = (selectedData) => {
  console.log('用户确认选择:', selectedData)
}

const handleCancel = () => {
  dialogVisible.value = false
}
</script>
```

### 预设值反显

传入 `modelValue` 或 `modelValueList` 后，组件会在挂载时自动调用接口获取对应数据，并在 trigger 区域反显已选项，无需打开弹框。

```vue
<template>
  <!-- 多选：预设 ID 列表，挂载后自动反显项目名称标签 -->
  <jd-project-selector
    v-model:visible="visible"
    selector-type="projectGroup"
    select-mode="multiple"
    :model-value-list="[101, 102, 103]"
    @confirm="handleConfirm"
  />

  <!-- 单选：预设单个 ID，挂载后自动反显项目名称 -->
  <jd-project-selector
    v-model:visible="visible"
    selector-type="projectGroup"
    select-mode="single"
    :model-value="101"
    @confirm="handleConfirm"
  />
</template>
```

### 高级用法 - 组织架构选择

```vue
<template>
  <jd-project-selector
    v-model:visible="visible"
    selector-type="organization"
    select-mode="multiple"
    :organization-id="customOrganizationId"
    :model-value-list="selectedIds"
    @confirm="handleProjectConfirm"
  />
</template>

<script setup>
import { ref } from 'vue'

const visible = ref(false)
const selectedIds = ref([])
const customOrganizationId = ref(123)

const handleProjectConfirm = (selectedItems) => {
  // selectedItems 包含完整的项目信息，包括组织架构路径
  selectedIds.value = selectedItems.map(item => item.id)
  visible.value = false
}
</script>
```

### 指定绑定字段 valueField

默认情况下，所有类型均绑定 `id`；显式传入 `value-field="businessId"` 时，选择、确认更新 v-model 和回显均使用 `businessId`。若需要切换，传 `value-field`：

```vue
<template>
  <!-- projectGroup 改为绑定 businessId -->
  <jd-project-selector
    v-model:visible="visible"
    v-model="singleId"
    selector-type="projectGroup"
    select-mode="single"
    value-field="businessId"
    @confirm="handleConfirm"
  />

  <!-- project 改为绑定 id -->
  <jd-project-selector
    v-model:visible="visible"
    v-model:modelValueList="ids"
    selector-type="project"
    select-mode="multiple"
    value-field="id"
    @confirm="handleConfirm"
  />
</template>
```

> 注意：`confirm` 事件始终回传完整 `Project` 对象（同时含 `id` 和 `businessId`），`valueField` 只决定 v-model 绑定哪个字段。组件确认时会按 `valueField` 自动更新 v-model。调用方若在 `confirm` 中手动覆盖绑定值，需与 `valueField` 保持一致。

### 自定义 trigger 插槽

通过 `trigger` 插槽完全自定义已选项目的展示区域：

```vue
<template>
  <jd-project-selector
    v-model:visible="visible"
    selector-type="projectGroup"
    select-mode="multiple"
    :model-value-list="selectedIds"
    @confirm="handleConfirm"
  >
    <template #trigger="{ selectedItems, open, remove }">
      <!-- 自定义展示 -->
      <div v-if="selectedItems.length > 0">
        <el-tag
          v-for="item in selectedItems"
          :key="item.id"
          closable
          @close="remove(item.id)"
        >
          {{ item.name }}
        </el-tag>
        <el-button link @click="open">编辑</el-button>
      </div>
      <el-button v-else @click="open">+ 选择项目</el-button>
    </template>
  </jd-project-selector>
</template>
```

## API 文档

### Props 属性

| 属性名 | 类型 | 默认值 | 说明 |
|--------|------|--------|------|
| `visible` | Boolean | `false` | 控制择器弹窗显示状态，支持 `v-model:visible` |
| `modelValue` | Number | `0` | 单选模式下预设选中的项目ID，组件挂载时自动反显 |
| `modelValueList` | Array | `[]` | 多选模式下预设选中的项目ID列表，组件挂载时自动反显 |
| `selectorType` | String | `'projectGroup'` | 选择器类型：`'project'` / `'projectGroup'` / `'organization'` |
| `selectMode` | String | `'single'` | 选择模式：`'single'` / `'multiple'` |
| `showTypeSelector` | Boolean | `true` | 是否显示类型选择器 |
| `organizationId` | Number | `undefined` | 集团业务 ID。传入时以该集团为根展示其下级列表（选集团下的项目），不传时默认展示全部集团 |
| `onlyGroup` | Boolean | `false` | 只可选集团。为 `true` 时仅展示全部集团列表，集团节点不可下钻，只能勾选集团本身 |
| `projectId` | Number | `undefined` | 项目业务 ID。传入时以该项目为根展示其下级商户列表，可直接勾选商户 |
| `includeChildren` | Boolean | `false` | 「选择的父节点包含其子节点」开关值，支持 `v-model:includeChildren` |
| `showIncludeChildren` | Boolean | `true` | 是否在弹窗底部左侧显示「选择的父节点包含其子节点」复选框（仅多选模式显示） |
| `queryProject` | Boolean | `false` | 是否仅查询项目节点 |
| `placeholder` | String | `''` | 未选中时的占位文本，不传时使用内置默认文案 |
| `showTrigger` | Boolean | `true` | 是否显示 trigger 插槽的内置默认内容 |
| `triggerWidth` | Number \| String | `undefined` | trigger 区域的宽度，传数字时单位为 px，传字符串时原样设置（如 `'200px'`、`'50%'`） |
| `valueField` | `'id' \| 'businessId'` | `undefined` | 指定 v-model 绑定的字段。未传时统一使用 `'id'`；传入 `'businessId'` 时全程按业务 ID 匹配。显式传值时覆盖默认 |

### Events 事件

| 事件名 | 回调参数 | 说明 |
|--------|----------|------|
| `update:visible` | `(visible: boolean)` | 弹窗显示状态变化事件 |
| `update:includeChildren` | `(includeChildren: boolean)` | 底部「父节点包含子节点」开关变化事件 |
| `confirm` | `(selected: Project \| Project[], extra: { includeChildren: boolean })` | 用户点击确认按钮事件。第一个参数为完整选中数据，第二个参数携带 `includeChildren`，需随选中节点一起提交服务端 |
| `cancel` | — | 用户点击取消或关闭弹窗事件 |

### 入参组合与选择范围

| 场景 | 入参 | 可选范围说明 |
|------|------|------|
| 选组织架构（默认） | 不传范围参数 | 展示全部集团，可逐级下钻到组织/项目，支持勾选任意层级节点 |
| 选集团下的项目 | `organizationId` | 以该集团为根展示其下级列表，不展示「全部集团」面包屑 |
| 只可选集团 | `onlyGroup` | 仅展示全部集团列表，集团节点不可下钻，只能勾选集团本身 |
| 选项目下的商户 | `projectId` | 以该项目为根展示其下级商户列表，可直接勾选商户 |

> 优先级：`onlyGroup` > `projectId` > `organizationId`。

### Slots 插槽

#### trigger 插槽

用于自定义已选项目的展示区域（触发器），默认提供内置 UI。

| 插槽参数 | 类型 | 说明 |
|----------|------|------|
| `selectedItems` | `Project[]` | 当前已确认的选中项列表 |
| `selectMode` | `'single' \| 'multiple'` | 当前选择模式 |
| `open` | `() => void` | 打开选择器弹窗 |
| `remove` | `(id: number) => void` | 从已选列表中移除指定项目 |
| `moveUp` | `() => void` | 上移（单选模式预留，供业务层实现） |
| `moveDown` | `() => void` | 下移（单选模式预留，供业务层实现） |

### 暴露方法（defineExpose）

通过 ref 可以访问组件暴露的属性和方法：

```vue
<template>
  <jd-project-selector ref="selectorRef" v-model:visible="visible" />
</template>

<script setup>
import { ref } from 'vue'

const selectorRef = ref()

// 获取当前已确认的选中项列
const items = selectorRef.value?.confirmedItems

// 程序化打开选择器弹窗
selectorRef.value?.openDialog()
</script>
```

| 名称 | 类型 | 说明 |
|------|------|------|
| `confirmedItems` | `Ref<Project[]>` | 当前已确认的选中项列表（响应式） |
| `openDialog` | `() => void` | 程序化打开选择器弹窗 |

## 预设值反显机制

组件在 `onMounted` 时会立即发起接口请求获取列表数据，无需等待弹框打开：

- `selectorType="projectGroup"` → 调用 `getBusinessPoolPage` 接口
- `selectorType="project"` 或 `"organization"` → 调用 `requestGetOrganizationPath` 接口

接口数据加载完成后，会自动根据 `modelValue`/`modelValueList` 中的 ID 匹配对应项目，填充到 `confirmedItems`，从而在 trigger 区域正确反显。

当外部动态修改 `modelValue` 或 `modelValueList` 时，`confirmedItems` 也会实时同步更新。

## 选择器类型详解

### 1. 项目选择器 (`selector-type="project"`)

- **数据源**：组织架构中的项目节点（type=3）
- **特点**：支持单选/多选，仅 type=3 的项目节点可选；其他节点点击查看下一级，不显示选择框
- **使用场景**：选择具体项目时使用

### 2. 项目组选择器 (`selector-type="projectGroup"`)

- **数据源**：项目组池化数据（`getBusinessPoolPage`）
- **特点**：扁平化列表，快速选择，挂载即加载
- **使用场景**：批量选择项目组时使用

### 3. 组织架构选择器 (`selector-type="organization"`)

- **数据源**：完整的组织架构层级数据
- **特点**：强制多选模式，支持面包屑导航
- **使用场景**：选择组织架构节点时使用

## 数据结构

### Project 类型定义

```typescript
interface Project {
  id: number | string      // 节点ID（集团 id 可能为 string）
  name: string             // 项目/组织/集团名称
  type: 1 | 2 | 3          // 类型：1-集团，2-组织，3-项目
  logo?: string            // 集团 logo（type=1 时有值）
  organizationStr?: string // 组织架构路径（organization 类型时有值）
}
```

### 项目类型说明

- **type = 1**：集团（顶级节点，由 `/mallGroup/getAllNormal` 加载）
- **type = 2**：组织架构节点（可包含子节点）
- **type = 3**：具体项目节点（叶子节点）

## 多集团选择交互

组件在 `selectorType` 为 `project` / `organization` 时，默认进入「全部集团」列表：

1. **打开弹窗**：自动调用 `/api/pmsn/mallGroup/getAllNormal` 获取全部正常状态的集团，列表渲染多集团项
2. **面包屑**：顶部展示「全部集团」入口，点击可回到集团列表
3. **点击集团**：将该集团 push 进面包屑，并调用 `/api/pmsn/organization/v2/getListByParentId` 加载该集团下级
4. **继续下钻**：组织节点继续以面包屑 + 接口下钻的方式展示（与原有交互保持一致）
5. **搜索**：在「全部集团」态下按名称本地过滤；在下级组织态下复用原搜索接口

## 样式定制

组件提供了丰富的 CSS 类名，便于自定义样式：

```css
/* trigger 单选容器 */
.trigger-single { }

/* trigger 多选容器 */
.trigger-multiple { }

/* 多选标签 */
.trigger-tag { }

/* 占位文字 */
.trigger-placeholder { }

/* 弹框左侧面板 */
.project-list-panel { }

/* 弹框右侧已选面板 */
.selected-projects-panel { }

/* 已选项 */
.selected-item { }
```

## 性能优化

### 🚀 内置优化
- **挂载即加载**：组件挂载时立即请求数据，不依赖弹框打开
- **懒加载**：组织架构数据按需加载
- **防抖搜索**：搜索输入自动防抖处理（500ms）
- **nextTick 同步**：数据加载完成后通过 nextTick 确保 confirmedItems 正确同步

### 💡 使用建议
1. **合理设置初始值**：传入 `modelValue`/`modelValueList` 后组件会自动反显，无需额外处理
2. **及时关闭弹窗**：使用完毕后及时设置 `visible = false`
3. **监听必要事件**：只监听需要处理的事件回调
4. **避免频繁切换类型**：类型切换会重新加载数据

## 错误处理

组件内置了完善的错误处理机制：

```typescript
try {
  await getProjectPoolList()
} catch (error) {
  console.error('获取项目组列表失败:', error)
  projectGroupList.value = []
}
```

## 兼容性说明

### 技术栈要求
- **Vue 版本**：3.0+（使用 Composition API）
- **Element Plus**：2.0+（依赖组件库）
- **TypeScript**：4.0+（完全支持类型推断）
- **构建工具**：Vite/Webpack 5+（ES模块支持）

## 更新日志

### v1.4.0 (2026-08-21)
- ✨ **多集团改造**：弹窗默认进入「全部集团」列表（`/mallGroup/getAllNormal`），点击某个集团后再加载其下级组织（`/api/pmsn/organization/v2/getListByParentId`）
- ✨ 新增集团类型 `type = 1` 渲染分支：使用集团 `logo` 作为图标，复用组织节点交互（点击/单选/多选）
- ✨ 面包屑首项默认展示「全部集团」，点击可一键回到多集团列表
- ✨ 集团数据 id 兼容字符串，组件层自动尝试转 number，便于后续接口调用
- ✨ 搜索框在「全部集团」态下本地按名称模糊过滤；在下级组织态下沿用原搜索接口

### v1.3.0 (2026-08-21)
- ✨ 新增 `valueField` prop，支持使用方指定 v-model 绑定 `id` 或 `businessId`
- ✨ 默认值按 `selectorType` 推导：`projectGroup` → `'id'`；`project` / `organization` → `'businessId'`，保持零破坏
- ✨ 内部 `pool-selector` / `common-selector` 匹配键统一改读 `valueField`，消除 `id` / `businessId` 硬编码

### v1.2.0 (2026-07-31)
- ✨ 新增 `trigger` 插槽，支持自定义已选项目展示区域
- ✨ 新增 `placeholder` prop，支持自定义未选中占位文本
- ✨ 新增 `showTrigger` prop，控制是否显示内置默认 trigger 内容
- ✨ 新增 `triggerWidth` prop，支持自定义 trigger 区域宽度（数字/字符串均可）
- ✨ 新增 `queryProject` prop
- ✨ 预设值反显：传入 `modelValue`/`modelValueList` 时，`onMounted` 即加载列表并自动同步 `confirmedItems`，不再依赖弹框打开
- ✨ 外部动态修改 `modelValue`/`modelValueList` 时实时同步 `confirmedItems`
- 🐛 修复 `confirmedItems` 仅在弹框打开时才同步的问题
- 🚀 通过 `defineExpose` 暴露 `confirmedItems` 和 `openDialog`

### v1.1.0 (2026-01-28)
- ✨ 新增防抖搜索功能（500ms）
- ✨ 优化组织架构数据缓存机制
- ✨ 增强错误处理和降级处理
- ✨ 完善 TypeScript 类型定义
- 🐛 修复多选模式下数据同步问题
- 🐛 修复组织架构路径显示异常

### v1.0.0 (2026-01-27)
- ✨ 初始版本发布
- ✨ 支持项目、项目组、组织架构三种选择类型
- ✨ 单选和多选模式
- ✨ 搜索过滤功能
- ✨ 面包屑导航（组织架构）
- ✨ 响应式布局设计

## 最佳实践

### ✅ 推荐做法
1. **明确选择类型**：根据业务场景选择合适的选择器类型
2. **预设值直接传入**：通过 `model-value` / `model-value-list` 传入预设 ID，组件自动反显，无需手动赋值 `confirmedItems`
3. **使用 trigger 插槽**：有自定义展示需求时使用 `trigger` 插槽，避免在组件外部重复实现展示逻辑
4. **及时响应 confirm 事件**：在 `confirm` 回调中更新业务数据

### ❌ 避免做法
1. **避免等弹框打开再传值**：`modelValue`/`modelValueList` 应在组件初始化时即传入
2. **避免频繁切换类型**：类型切换会重新加载数据，影响性能
3. **避免手动操作 DOM**：通过 props 和事件与组件交互

## 相关组件

- [`common-selector.vue`](./common-selector.vue) - 组织架构选择器（支持面包屑导航）
- [`pool-selector.vue`](./pool-selector.vue) -目组选择器（扁平化列表）

## 技术支持

如在使用过程中遇到问题，请联系前端开发团队或提交 Issue 到项目仓库。

### 常见问题

1. **Q: 传入 `modelValueList` 但 trigger 区域没有反显？**
   A: 确认 `selectorType` 正确设置，组件会在 `onMounted` 时自动调用对应接口并同步显示，若接口返回为空请检查 ID 是否有效。

2. **Q: 多选模式下如何获取已选项的完整信息？**
   A: 监听 `confirm` 事件，参数中包含完整的项目数据，包括 `id`、`name`、`type` 和 `organizationStr`。

3. **Q: 如何隐藏内置的 trigger 展示区域？**
   A: 设置 `:show-trigger="false"` 即可。

4. **Q: 如何程序化打开弹框？**
   A: 通过 ref 调用 `selectorRef.value.openDialog()`，或直接设置 `visible = true`。

5. **Q: 组织架构类型为何无法切换为单选？**
   A: 组织架构类型强制多选，这是业务设计决策，不受 `select-mode` 影响。