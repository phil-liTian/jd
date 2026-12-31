# JDTable 组件使用文档

## 概述

JDTable 是一个基于 Element Plus 封装的表格组件，支持搜索、分页、操作按钮等功能。通过配置文件即可快速构建带搜索功能的表格，无需关心内部实现细节。

## 核心特性

- 🔍 **内置搜索表单** - 自动集成搜索功能
- 📊 **数据分页** - 自动处理分页逻辑
- ⚡ **配置驱动** - 通过配置快速生成表格
- 🎯 **操作按钮** - 支持自定义操作列
- 📱 **响应式设计** - 适配不同屏幕尺寸

## 快速开始

### 1. 基本使用

```vue
<template>
  <JDTable
    :columns="columns"
    :data="tableData"
    :form-config="formConfig"
    @register="handleRegister"
  />
</template>

<script setup>
  import { ref } from 'vue';
  import { JDTable, useTable } from '@/components/jd-table';

  // 表格配置
  const columns = [
    {
      prop: 'id',
      label: 'ID',
      width: 80,
    },
    {
      prop: 'name',
      label: '名称',
      width: 120,
    },
    {
      prop: 'action',
      label: '操作',
      width: 200,
      list: [
        { label: '编辑', type: 'primary', key: 'edit' },
        { label: '删除', type: 'danger', key: 'delete' },
      ],
    },
  ];

  // 表格数据
  const tableData = ref([
    { id: 1, name: '测试数据1' },
    { id: 2, name: '测试数据2' },
  ]);

  // 搜索表单配置
  const formConfig = {
    type: 'search',
    schemas: [
      {
        label: '名称',
        prop: 'name',
        component: 'input',
      },
    ],
  };

  // 注册表格实例
  const [register, { reload }] = useTable();
  const handleRegister = tableInstance => {
    register(tableInstance);
  };
</script>
```

### 2. 使用 API 获取数据

```vue
<template>
  <JDTable
    :columns="columns"
    :api="fetchData"
    :form-config="formConfig"
    @register="handleRegister"
  />
</template>

<script setup>
  import { JDTable, useTable } from '@/components/jd-table';

  // API 函数
  const fetchData = async params => {
    const response = await fetch('/api/data', {
      method: 'POST',
      body: JSON.stringify(params),
    });
    return response.json();
  };

  // 注册表格实例
  const [register, { reload }] = useTable();
  const handleRegister = tableInstance => {
    register(tableInstance);
  };
</script>
```

## 参数配置

### 表格属性 (Props)

| 参数          | 类型       | 默认值 | 说明                        |
| ------------- | ---------- | ------ | --------------------------- |
| `columns`     | `Array`    | `[]`   | 表格列配置                  |
| `data`        | `Array`    | `[]`   | 表格数据（当不使用 api 时） |
| `api`         | `Function` | `null` | 数据获取函数                |
| `formConfig`  | `Object`   | `{}`   | 搜索表单配置                |
| `beforeFetch` | `Function` | `null` | 请求前的数据处理函数        |
| `afterFetch`  | `Function` | `null` | 请求后的数据处理函数        |

### 列配置 (Columns)

| 参数    | 类型            | 默认值 | 说明                         |
| ------- | --------------- | ------ | ---------------------------- |
| `prop`  | `String`        | -      | 数据字段名                   |
| `label` | `String`        | -      | 列标题                       |
| `width` | `Number/String` | -      | 列宽度                       |
| `list`  | `Array`         | -      | 操作按钮配置（仅 action 列） |

### 操作按钮配置 (Action List)

| 参数    | 类型     | 默认值      | 说明                                            |
| ------- | -------- | ----------- | ----------------------------------------------- |
| `label` | `String` | -           | 按钮文本                                        |
| `type`  | `String` | `'primary'` | 按钮类型（primary/success/warning/danger/info） |
| `key`   | `String` | -           | 按钮标识符                                      |

### 表单配置 (FormConfig)

| 参数               | 类型      | 默认值        | 说明             |
| ------------------ | --------- | ------------- | ---------------- |
| `type`             | `String`  | `'search'`    | 表单类型         |
| `schemas`          | `Array`   | `[]`          | 表单项配置       |
| `baseColProps`     | `Object`  | `{ span: 6 }` | 列布局配置       |
| `actionColOptions` | `Object`  | -             | 操作按钮布局配置 |
| `showResetButton`  | `Boolean` | `false`       | 是否显示重置按钮 |
| `showSubmitButton` | `Boolean` | `false`       | 是否显示提交按钮 |

### 表单项配置 (Schemas)

| 参数             | 类型     | 默认值 | 说明                                    |
| ---------------- | -------- | ------ | --------------------------------------- |
| `label`          | `String` | -      | 标签文本                                |
| `prop`           | `String` | -      | 字段名                                  |
| `component`      | `String` | -      | 组件类型（input/select/date-picker 等） |
| `componentProps` | `Object` | `{}`   | 组件属性                                |
| `defaultValue`   | `Any`    | -      | 默认值                                  |

## 使用示例

### 示例 1：基础搜索表格

```vue
<template>
  <JDTable
    :columns="columns"
    :data="tableData"
    :form-config="searchConfig"
  />
</template>

<script setup>
  import { ref } from 'vue';

  const columns = [
    { prop: 'id', label: 'ID', width: 80 },
    { prop: 'name', label: '用户名', width: 120 },
    { prop: 'email', label: '邮箱' },
    { prop: 'status', label: '状态', width: 100 },
    {
      prop: 'action',
      label: '操作',
      width: 150,
      list: [
        { label: '查看', type: 'primary', key: 'view' },
        { label: '编辑', type: 'success', key: 'edit' },
      ],
    },
  ];

  const tableData = ref([
    { id: 1, name: '张三', email: 'zhang@example.com', status: '活跃' },
    { id: 2, name: '李四', email: 'li@example.com', status: '禁用' },
  ]);

  const searchConfig = {
    type: 'search',
    schemas: [
      {
        label: '用户名',
        prop: 'name',
        component: 'input',
        componentProps: {
          placeholder: '请输入用户名',
        },
      },
      {
        label: '状态',
        prop: 'status',
        component: 'select',
        componentProps: {
          options: [
            { label: '全部', value: '' },
            { label: '活跃', value: '活跃' },
            { label: '禁用', value: '禁用' },
          ],
        },
      },
    ],
  };
</script>
```

### 示例 2：API 数据获取

```vue
<template>
  <JDTable
    :columns="columns"
    :api="getUserList"
    :form-config="searchConfig"
    :before-fetch="handleBeforeFetch"
    :after-fetch="handleAfterFetch"
    @register="handleRegister"
  />
</template>

<script setup>
  import { ref } from 'vue';
  import { JDTable, useTable } from '@/components/jd-table';

  const [register, { reload }] = useTable();

  const columns = [
    { prop: 'id', label: 'ID', width: 80 },
    { prop: 'username', label: '用户名', width: 120 },
    { prop: 'email', label: '邮箱' },
    { prop: 'createTime', label: '创建时间', width: 180 },
    {
      prop: 'action',
      label: '操作',
      width: 200,
      list: [
        { label: '编辑', type: 'primary', key: 'edit' },
        { label: '删除', type: 'danger', key: 'delete' },
      ],
    },
  ];

  // API函数
  const getUserList = async params => {
    const response = await fetch('/api/users/list', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(params),
    });
    return response.json();
  };

  // 请求前处理
  const handleBeforeFetch = params => {
    console.log('请求参数:', params);
    return params;
  };

  // 请求后处理
  const handleAfterFetch = data => {
    console.log('响应数据:', data);
    return data;
  };

  const handleRegister = tableInstance => {
    register(tableInstance);
  };
</script>
```

### 示例 3：高级搜索配置

```vue
<template>
  <JDTable
    :columns="columns"
    :api="fetchData"
    :form-config="advancedSearchConfig"
  />
</template>

<script setup>
  const advancedSearchConfig = {
    type: 'search',
    baseColProps: { span: 8 },
    actionColOptions: {
      span: 24,
      style: { textAlign: 'center' },
    },
    schemas: [
      {
        label: '关键词',
        prop: 'keyword',
        component: 'input',
        componentProps: {
          placeholder: '请输入搜索关键词',
        },
      },
      {
        label: '日期范围',
        prop: 'dateRange',
        component: 'date-picker',
        componentProps: {
          type: 'daterange',
          startPlaceholder: '开始日期',
          endPlaceholder: '结束日期',
          format: 'YYYY-MM-DD',
          valueFormat: 'YYYY-MM-DD',
          startKey: 'startDate',
          endKey: 'endDate',
        },
      },
      {
        label: '分类',
        prop: 'category',
        component: 'select',
        componentProps: {
          multiple: true,
          placeholder: '请选择分类',
        },
      },
    ],
  };
</script>
```

## 组件方法

通过 `useTable` 钩子可以获取表格实例方法：

```javascript
import { useTable } from '@/components/jd-table';

const [register, methods] = useTable();

// 可用方法
methods.reload(); // 重新加载数据
```

## 事件处理

### 表格事件

| 事件名     | 参数            | 说明             |
| ---------- | --------------- | ---------------- |
| `register` | `tableInstance` | 表格实例注册事件 |

### 操作按钮事件

操作按钮的点击事件通过 `$attrs` 传递，可以在父组件中监听：

```vue
<template>
  <JDTable
    :columns="columns"
    :data="tableData"
    @edit="handleEdit"
    @delete="handleDelete"
  />
</template>

<script setup>
  const handleEdit = row => {
    console.log('编辑:', row);
  };

  const handleDelete = row => {
    console.log('删除:', row);
  };
</script>
```

## 最佳实践

### 1. 数据结构规范

```javascript
// API返回数据格式
{
  "code": 200,
  "data": {
    "list": [...], // 数据列表
    "total": 100, // 总条数
    "page": 1, // 当前页
    "pageSize": 20 // 每页条数
  }
}
```

### 2. 搜索参数处理

```javascript
// 搜索表单会自动生成如下参数
{
  "page": 1, // 当前页码
  "pageSize": 20, // 每页条数
  // ...其他搜索字段
}
```

### 3. 性能优化建议

- 使用 `api` 属性而非 `data` 属性，实现真正的分页加载
- 合理设置 `pageSize`，避免一次性加载过多数据
- 使用 `beforeFetch` 和 `afterFetch` 处理数据转换逻辑

## 常见问题

### Q: 如何自定义操作按钮的样式？

A: 通过 `list` 配置中的 `type` 属性控制按钮样式，支持 Element Plus 的所有按钮类型。

### Q: 如何处理复杂的搜索条件？

A: 使用 `beforeFetch` 函数对搜索参数进行预处理，转换为你需要的格式。

### Q: 如何刷新表格数据？

A: 通过 `useTable` 获取的 `reload` 方法可以手动刷新数据。

### Q: 支持哪些表单组件？

A: 支持所有 Element Plus 的表单组件，如 input、select、date-picker、checkbox、radio 等。

## 更新日志

### v1.0.0

- ✨ 初始版本发布
- 🔍 支持搜索表单功能
- 📊 支持数据分页
- ⚡ 支持配置驱动开发
