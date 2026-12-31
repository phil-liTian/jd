---
name: vue-form-page
description: >
  基于 Vue 3 + Element Plus 的「表单提交」页面模块生成指南。
  当用户需要创建包含表单录入、表单验证、数据提交的详情/编辑/新增页面时使用此 skill，
  涵盖基本信息表单、规则设置区块、动态字段、el-select multiple 多选、
  日期范围、复选框组、嵌套表格、区块分割（h3 + el-divider）、
  TypeScript 类型定义、API 封装、Vitest 单元测试等完整模块结构。
  当用户提到新建表单页、编辑页、详情录入页、新增页面、
  数据录入表单、带校验的表单、表单提交页时，应激活此 skill。
  即使用户只说"创建一个表单"或"新建一个录入页面"也应使用此 skill。
metadata:
  short-description: Vue3 + Element Plus 表单录入/编辑页生成
---

# Vue 表单页生成指南

## 模板文件

`templates/` 目录包含来自真实项目的完整源码，生成新页面时直接读取对应文件作为参照：

- `templates/Form.vue` — 页面主组件（单 el-card + h3/el-divider 区块分割 + 表单校验 + 多选 + 动态字段）
- `templates/types.ts` — 域内私有类型（re-export 全局 `@/types/<domain>`）
- `templates/constants.ts` — 枚举映射 + 下拉选项 + toOptions 工具
- `templates/__tests__/Form.spec.ts` — 组件单元测试

## 目标模块结构

```
mock/<domain>/
└── index.ts          ← vite-plugin-mock 接口（响应结构 { m, e, d }）

src/types/
└── <domain>.ts       ← 跨域共享类型（接口 DTO + 业务实体 + 表单数据类型）

src/apis/
└── <domain>/
    ├── index.ts      ← 业务域唯一接口出口
    └── __tests__/
        └── index.spec.ts

src/views/<domain>/
├── Form.vue          ← 表单主页面（新增/编辑复用）
├── types.ts          ← 域内私有类型
├── constants.ts      ← 枚举/选项常量
└── __tests__/
    ├── constants.spec.ts
    └── Form.spec.ts
```

## 核心约定

### 整体布局

- 单个 `<el-card shadow="never" style="margin: 0 12px; border: none">` 包裹所有内容（不要阴影和边框）
- 每个功能区域用 `<h3>` 标题 + `<el-divider />` 分割（标题和分割线必须有）
- 表单使用 `<el-form label-width="150" ref="formRef" :model="formData" :rules="rules">`
- 底部固定提交/取消按钮区

### 多选字段（重要）

当表单中存在多选需求时，**必须使用 `el-select` 的 `multiple` 模式**，不使用弹框选择器。

样式要求：选中项以蓝色边框 tag 展示，tag 带关闭按钮可逐个移除。

```vue
<el-form-item label="参与项目：" prop="projects">
  <el-select
    v-model="formData.projects"
    multiple
    placeholder="请选择参与项目"
    style="width: 400px"
    clearable
    collapse-tags
    collapse-tags-tooltip
  >
    <el-option
      v-for="item in PROJECT_OPTIONS"
      :key="item.value"
      :label="item.label"
      :value="item.value"
    />
  </el-select>
</el-form-item>
```

自定义 tag 样式（蓝色边框 + 蓝色文字）通过 CSS 实现：

```scss
:deep(.el-select) {
  .el-tag {
    background-color: #ecf5ff;
    border-color: #409eff;
    color: #409eff;

    .el-tag__close {
      color: #409eff;

      &:hover {
        background-color: #409eff;
        color: #fff;
      }
    }
  }
}
```

### 表单字段类型对应组件

| 场景                  | 组件                                  | 注意事项                                  |
| --------------------- | ------------------------------------- | ----------------------------------------- |
| 单行文本              | `el-input`                            | `style="width: 400px"`, 带 `clearable`    |
| 多行文本              | `el-input type="textarea"`            | 带 `maxlength` 和 `rows`                  |
| 数字输入              | `el-input-number`                     | `controls-position="right"`, 设 `min/max` |
| 单选                  | `el-radio-group`                      | 用 `:value` 绑定选项值                    |
| 多选（少量固定选项）  | `el-checkbox-group`                   | 展示所有选项                              |
| 多选（选项较多/动态） | `el-select multiple`                  | **必须用此方式，不用弹框**                |
| 日期                  | `el-date-picker`                      | 带 `value-format`                         |
| 日期范围              | `el-date-picker type="datetimerange"` | 用独立 ref 管理                           |
| 开关                  | `el-switch`                           | 带说明文字                                |
| 下拉单选              | `el-select`                           | 选项从 constants 导入                     |
| 穿梭框                | `el-transfer`                         | 大量分组选择时使用                        |

### 动态字段

条件显示字段用 `v-if` 或 `template v-if`：

```vue
<el-form-item label="扣减积分：">
  <el-switch v-model="formData.IsSubtractScore" />
</el-form-item>
<el-form-item v-if="formData.IsSubtractScore" label-width="150px">
  扣减积分值：
  <el-input-number v-model="formData.SubtractScore" ... />
</el-form-item>
```

### 动态列表字段

可增删的时段/行项目等：

```vue
<el-form-item v-for="(item, index) in formData.timeList" :key="index">
  <el-time-picker v-model="item.time" is-range ... />
  <el-button type="primary" @click="removeTime(index)">删除</el-button>
</el-form-item>
<el-form-item>
  <el-button type="primary" @click="addTime">新增</el-button>
</el-form-item>
```

### 表单内嵌表格

需要在表单中展示/编辑列表数据时，表格直接放在 `el-form-item` 内部：

```vue
<el-form-item label="规则内容:">
  <el-button type="primary" @click="addRule">新增</el-button>
</el-form-item>
<el-form-item label-width="150px">
  <el-table :data="ruleList" stripe style="width: 800px">
    <el-table-column label="名称" prop="name" />
    <el-table-column label="操作">
      <template #default="{ $index }">
        <el-button type="primary" link @click="removeRule($index)">删除</el-button>
      </template>
    </el-table-column>
  </el-table>
</el-form-item>
```

### 表单提交

```ts
async function handleSubmit() {
  const valid = await formRef.value?.validate().catch(() => false);
  if (!valid) return;
  submitting.value = true;
  try {
    if (isEdit.value) {
      await updateXxx(formData.value);
    } else {
      await createXxx(formData.value);
    }
    ElMessage.success(isEdit.value ? '编辑成功' : '创建成功');
    router.back();
  } catch {
    ElMessage.error('提交失败');
  } finally {
    submitting.value = false;
  }
}
```

### 编辑模式数据回填

```ts
const route = useRoute();
const isEdit = computed(() => !!route.query.id);

onMounted(async () => {
  if (isEdit.value) {
    const detail = await getXxxDetail(route.query.id as string);
    Object.assign(formData.value, detail);
  }
});
```

## 生成流程

1. **读取模板**：先读取 `templates/` 下对应文件，理解完整结构
2. **收集业务信息**：确认域名、表单字段、校验规则、枚举值、API 方法名、是否支持编辑
3. **按文件逐一生成**：
   - `mock/<domain>/index.ts`（mock 接口，遵循 `{ m, e, d }` 响应结构）
   - `src/types/<domain>.ts`（跨域共享类型：表单数据类型 + DTO）
   - `src/apis/<domain>/index.ts`（业务域唯一接口出口）
   - `src/views/<domain>/types.ts`（re-export `@/types/<domain>`）
   - `src/views/<domain>/constants.ts`（枚举/选项常量）
   - `src/views/<domain>/Form.vue`（表单主页面）
   - `src/views/<domain>/__tests__/Form.spec.ts`（组件单元测试）

## API 层职责

与 `vue-table-form-page` skill 一致：

- `src/apis/<domain>/index.ts` 是业务域的**唯一接口出口**
- 用 `defHttp`（来自 `@/apis/index`）发起请求
- 响应解包、入参转换、DTO 转换均在此层完成
- **禁止**在 views 中直接 import `defHttp`

## 校验规则

```ts
const rules = reactive<FormRules>({
  Name: [{ required: true, trigger: 'blur', message: '请输入活动名称' }],
  EnableBeginTime: [{ required: true, trigger: 'change', message: '请选择活动时间' }],
  projects: [{ required: true, trigger: 'change', message: '请选择参与项目', type: 'array' }],
});
```

注意：多选字段的校验需加 `type: 'array'`。

## 测试要求

- `views/<domain>/__tests__/Form.spec.ts`：mock API 模块，`@vue/test-utils` mount + 全局注册 `element-plus`
- 测试表单渲染、校验触发、提交调用
