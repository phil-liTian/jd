---
name: mf-project-selector
description: >
  接入模块联邦(MF)远端组织架构选择器组件(jd-project-selector)的标准指南。
  支持灵活指定选择类型（项目/项目组/组织架构）和选择模式（单选/多选）。
  当用户提到接入项目选择器、组织架构选择、选项目、选项目组、
  jd-project-selector、MF 组织架构组件时应激活此 skill。
---

# MF 组织架构选择器接入指南

- 适用范围：通过模块联邦消费 `crm.base` 基座导出的 `jd-project-selector` 组件
- 触发场景：需要在页面中接入项目/项目组/组织架构选择功能时
- 前置依赖：`vite.config.ts` 已配置 `remotes.remoteApp`

## 1. 接入流程

### 步骤 1：声明模块类型（`src/types/remoteApp.d.ts`）

追加组件模块声明（如已存在则跳过）：

```ts
declare module 'remoteApp/JDProjectSelector' {
  import { DefineComponent } from 'vue';
  const component: DefineComponent<{
    visible: boolean;
    modelValue?: number;
    modelValueList?: number[];
    selectorType?: 'project' | 'projectGroup' | 'organization';
    selectMode?: 'single' | 'multiple';
    showTypeSelector?: boolean;
    organizationId?: number;
  }>;
  export default component;
}
```

### 步骤 2：在页面中引入并使用

根据业务需求选择合适的 **选择类型** 和 **选择模式**：

| 参数           | 可选值                                            | 说明                         |
| -------------- | ------------------------------------------------- | ---------------------------- |
| `selectorType` | `'project'` / `'projectGroup'` / `'organization'` | 选择项目 / 项目组 / 组织架构 |
| `selectMode`   | `'single'` / `'multiple'`                         | 单选 / 多选                  |

> 注意：`organization` 类型会自动强制为多选模式。

### 步骤 3：按场景生成代码

#### 场景 A：单选项目组

```vue
<template>
  <el-button @click="visible = true">选择项目组</el-button>
  <jd-project-selector
    v-model="selectedId"
    :visible="visible"
    selector-type="projectGroup"
    select-mode="single"
    @confirm="handleConfirm"
    @cancel="visible = false"
  />
</template>

<script setup lang="ts">
  import { ref } from 'vue';
  import JdProjectSelector from 'remoteApp/JDProjectSelector';

  const visible = ref(false);
  const selectedId = ref(0);

  const handleConfirm = () => {
    visible.value = false;
  };
</script>
```

#### 场景 B：多选项目

```vue
<template>
  <el-button @click="visible = true">选择项目</el-button>
  <jd-project-selector
    v-model:modelValueList="selectedIds"
    :visible="visible"
    selector-type="project"
    select-mode="multiple"
    @confirm="handleConfirm"
    @cancel="visible = false"
  />
</template>

<script setup lang="ts">
  import { ref } from 'vue';
  import JdProjectSelector from 'remoteApp/JDProjectSelector';

  const visible = ref(false);
  const selectedIds = ref<number[]>([]);

  const handleConfirm = () => {
    console.log('已选项目IDs:', selectedIds.value);
    visible.value = false;
  };
</script>
```

#### 场景 C：组织架构选择（自动多选）

```vue
<template>
  <el-button @click="visible = true">选择组织架构</el-button>
  <jd-project-selector
    v-model:modelValueList="selectedIds"
    :visible="visible"
    selector-type="organization"
    select-mode="multiple"
    :organization-id="7"
    @confirm="handleConfirm"
    @cancel="visible = false"
  />
</template>

<script setup lang="ts">
  import { ref } from 'vue';
  import JdProjectSelector from 'remoteApp/JDProjectSelector';

  const visible = ref(false);
  const selectedIds = ref<number[]>([]);

  const handleConfirm = () => {
    console.log('已选组织节点IDs:', selectedIds.value);
    visible.value = false;
  };
</script>
```

## 2. Props 速查

| 属性               | 类型       | 默认值           | 说明                                 |
| ------------------ | ---------- | ---------------- | ------------------------------------ |
| `visible`          | `boolean`  | `false`          | 弹窗显示状态                         |
| `modelValue`       | `number`   | `0`              | 单选绑定值（v-model）                |
| `modelValueList`   | `number[]` | `[]`             | 多选绑定值（v-model:modelValueList） |
| `selectorType`     | `string`   | `'projectGroup'` | 选择类型                             |
| `selectMode`       | `string`   | `'single'`       | 选择模式                             |
| `showTypeSelector` | `boolean`  | `true`           | 是否显示类型切换                     |
| `organizationId`   | `number`   | `7`              | 初始组织ID                           |

## 3. 注意事项

1. **单选用 `v-model`，多选用 `v-model:modelValueList`**，不要混用
2. **`organization` 类型强制多选**，即使设置 `select-mode="single"` 也会被覆盖为多选
3. **关闭弹窗**：在 `confirm` 和 `cancel` 回调中都需要手动设置 `visible = false`
4. **组件注册**：import 后可直接在 template 中使用，无需额外注册（Vue 3 `<script setup>` 自动注册）
5. **数据类型**：选中值为项目 `id`（number 类型），type 字段区分节点类型（1-集团/2-组织/3-项目）

## 4. 接入检查清单

- [ ] `src/types/remoteApp.d.ts` 已声明 `remoteApp/JDProjectSelector` 模块
- [ ] 根据业务确定了 `selectorType`（project / projectGroup / organization）
- [ ] 根据业务确定了 `selectMode`（single / multiple）
- [ ] 正确使用 v-model 或 v-model:modelValueList 绑定数据
- [ ] confirm / cancel 事件已处理弹窗关闭
- [ ] TypeScript 编译无错误
