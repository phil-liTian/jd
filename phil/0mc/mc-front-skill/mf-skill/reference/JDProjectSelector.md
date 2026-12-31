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
- **防抖搜索**：500ms 防抖搜索，避免频繁请求
- **数据缓存**：组织架构数据本地缓存和去重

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
    v-model="selectedProjectId"
    v-model:modelValueList="selectedProjectIds"
    :visible="dialogVisible"
    :selector-type="selectorType"
    :select-mode="selectMode"
    @confirm="handleConfirm"
    @cancel="handleCancel"
  />
</template>

<script setup>
import { ref } from "vue";
import JdProjectSelector from "@/components/jd-business/jd-project-selector/jd-project-selector.vue";

// 基础数据
const dialogVisible = ref(false);
const selectedProjectId = ref(0);
const selectedProjectIds = ref([]);
const selectorType = ref("projectGroup"); // 'project' | 'projectGroup' | 'organization'
const selectMode = ref("single"); // 'single' | 'multiple'

// 事件处理
const handleConfirm = (selectedData) => {
  console.log("用户确认选择:", selectedData);
  dialogVisible.value = false;
};

const handleCancel = () => {
  console.log("用户取消选择");
  dialogVisible.value = false;
};
</script>
```

### 高级用法 - 组织架构选择

```vue
<template>
  <div>
    <el-button @click="openSelector">选择组织架构</el-button>

    <jd-project-selector
      v-model="projectId"
      v-model:modelValueList="projectIds"
      :visible="visible"
      selector-type="organization"
      select-mode="multiple"
      :organization-id="customOrganizationId"
      @confirm="handleProjectConfirm"
      @cancel="visible = false"
    />
  </div>
</template>

<script setup>
import { ref } from "vue";

const visible = ref(false);
const projectId = ref(0);
const projectIds = ref([]);
const customOrganizationId = ref(123); // 自定义组织ID

const openSelector = () => {
  visible.value = true;
};

const handleProjectConfirm = (selectedItems) => {
  console.log("选择的组织架构:", selectedItems);
  // selectedItems 包含完整的项目信息，包括组织架构路径
  visible.value = false;
};
</script>
```

### 项目组选择 - 池化数据

```vue
<template>
  <jd-project-selector
    v-model="selectedProjectId"
    :visible="dialogVisible"
    selector-type="projectGroup"
    select-mode="single"
    @confirm="handleProjectGroupConfirm"
  />
</template>

<script setup>
import { ref } from "vue";

const dialogVisible = ref(false);
const selectedProjectId = ref(0);

const handleProjectGroupConfirm = (selectedProject) => {
  console.log("选择的项目组:", selectedProject);
  // selectedProject 包含 { id, name, type } 信息
  dialogVisible.value = false;
};
</script>
```

## API 文档

### Props 属性

| 属性名             | 类型    | 默认值           | 说明                                                          |
| ------------------ | ------- | ---------------- | ------------------------------------------------------------- |
| `visible`          | Boolean | `false`          | 控制选择器弹窗显示状态                                        |
| `modelValue`       | Number  | `0`              | 单选模式下选中的项目 ID（支持 v-model）                       |
| `modelValueList`   | Array   | `[]`             | 多选模式下选中的项目 ID 列表（支持 v-model:modelValueList）   |
| `selectorType`     | String  | `'projectGroup'` | 选择器类型：`'project'` / `'projectGroup'` / `'organization'` |
| `selectMode`       | String  | `'single'`       | 选择模式：`'single'` / `'multiple'`                           |
| `showTypeSelector` | Boolean | `true`           | 是否显示类型选择器 弃用                                       |
| `organizationId`   | Number  | `7`              | 组织 ID，用于指定初始加载的组织架构，默认为 7（集团）         |

### Events 事件

| 事件名                  | 回调参数             | 说明                         |
| ----------------------- | -------------------- | ---------------------------- |
| `update:modelValue`     | `(value: number)`    | 单选模式下选中值变化事件     |
| `update:modelValueList` | `(value: number[])`  | 多选模式下选中值列表变化事件 |
| `update:visible`        | `(visible: boolean)` | 弹窗显示状态变化事件         |
| `confirm`               | `()`                 | 用户点击确认按钮事件         |
| `cancel`                | `()`                 | 用户点击取消或关闭弹窗事件   |

### 方法

通过 ref 可以调用组件内部方法：

```vue
<template>
  <jd-project-selector ref="projectSelectorRef" />
</template>

<script setup>
import { ref } from "vue";

const projectSelectorRef = ref();

// 清空选择
const clearSelection = () => {
  projectSelectorRef.value?.clearSelection();
};

// 获取当前选中项
const getSelectedItems = () => {
  return projectSelectorRef.value?.selectedItems;
};
</script>
```

#### 可用方法

| 方法名                          | 返回值                 | 说明                                     |
| ------------------------------- | ---------------------- | ---------------------------------------- |
| `clearSelection()`              | `void`                 | 清空所有选中项                           |
| `removeItem(projectId: number)` | `void`                 | 移除指定项目 ID 的选中项                 |
| `hasSelection`                  | `boolean`              | 是否有选中项（计算属性）                 |
| `selectedProject`               | `Project \| undefined` | 单选模式下当前选中的项目（计算属性）     |
| `selectedItems`                 | `Project[]`            | 多选模式下当前选中的项目列表（计算属性） |

## 选择器类型详解

### 1. 项目选择器 (`selector-type="project"`)

- **数据源**：组织架构中的项目节点（type=3）
- **特点**：支持单选/多选，显示项目图标
- **使用场景**：选择具体项目时使用

### 2. 项目组选择器 (`selector-type="projectGroup"`)

- **数据源**：项目组池化数据
- **特点**：扁平化列表，快速选择
- **使用场景**：批量选择项目组时使用

### 3. 组织架构选择器 (`selector-type="organization"`)

- **数据源**：完整的组织架构层级数据
- **特点**：强制多选模式，支持面包屑导航
- **使用场景**：选择组织架构节点时使用

## 数据结构

### Project 类型定义

```typescript
interface Project {
  id: number; // 项目ID
  name: string; // 项目名称
  type: 1 | 2 | 3; // 类型：1-集团，2-组织，3-项目
}
```

### 项目类型说明

- **type = 1**：集团级别（顶级节点）
- **type = 2**：组织架构节点（可包含子节点）
- **type = 3**：具体项目节点（叶子节点）

## 样式定制

组件提供了丰富的 CSS 类名，便于自定义样式：

```css
/* 主容器 */
.project-selector-container {
  /* 自定义样式 */
}

/* 左侧面板 */
.project-list-panel {
  /* 自定义样式 */
}

/* 右侧已选面板 */
.selected-projects-panel {
  /* 自定义样式 */
}

/* 搜索输入框 */
.search-input {
  /* 自定义样式 */
}

/* 项目项 */
.selected-item {
  /* 自定义样式 */
}
```

## 性能优化

### 🚀 内置优化

- **虚拟滚动**：大数据量下自动启用虚拟滚动
- **懒加载**：组织架构数据按需加载
- **防抖搜索**：搜索输入自动防抖处理
- **内存管理**：组件销毁时自动清理数据

### 💡 使用建议

1. **合理设置初始值**：避免不必要的重新渲染
2. **及时关闭弹窗**：使用完毕后及时设置 `visible = false`
3. **监听必要事件**：只监听需要处理的事件回调
4. **避免频繁切换类型**：类型切换会重新加载数据

## 错误处理

组件内置了完善的错误处理机制：

```typescript
// 数据加载失败时自动降级处理
try {
  await getOrganizationList(parentId);
} catch (error) {
  console.error("获取组织架构列表失败:", error);
  // 自动显示空状态或错误提示
  organizationList.value = [];
}
```

## 兼容性说明

- **浏览器支持**：Chrome 80+, Firefox 75+, Safari 13+, Edge 80+
- **Vue 版本**：Vue 3.0+
- **Element Plus**：依赖 Element Plus 组件库
- **TypeScript**：完全支持 TypeScript 类型推断

## 更新日志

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
2. **合理设置模式**：单选场景使用 `single` 模式，多选场景使用 `multiple` 模式
3. **及时响应事件**：监听 `confirm` 和 `cancel` 事件处理用户交互
4. **数据持久化**：在 `confirm` 事件中保存用户选择结果

### ❌ 避免做法

1. **避免混用 v-model**：单选模式使用 `v-model`，多选模式使用 `v-model:modelValueList`
2. **避免频繁切换类型**：类型切换会重新加载数据，影响性能
3. **避免手动操作 DOM**：通过 props 和事件与组件交互
4. **避免忽略错误**：监听组件错误事件，提供友好的错误提示

## 相关组件

- [`common-selector.vue`](./common-selector.vue) - 组织架构选择器
- [`pool-selector.vue`](./pool-selector.vue) - 项目组选择器

## 技术支持

如在使用过程中遇到问题，请联系前端开发团队或提交 Issue 到项目仓库。
