# JdPagination 分页组件

基于 Element Plus `el-pagination` 二次封装，统一京东业务风格，支持 `v-model` 双向绑定、简洁/背景两种模式以及左右分栏布局。

- **组件名**：`JdPagination`（亦称 `jd-pagination`）
- **文件位置**：`src/components/jd-business/jd-pagination/`
- **依赖**：`element-plus`
- **作者**：phil
- **更新时间**：2026-08-21

---

## 一、引入方式

### 1. 全局注册（推荐）

```ts
// src/main.ts
import JdPagination from '@/components/jd-business/jd-pagination';

app.use(JdPagination);
```

### 2. 局部注册

```vue
<script setup lang="ts">
import { JdPagination } from '@/components/jd-business/jd-pagination';
</script>
```

---

## 二、基础用法

```vue
<template>
  <jd-pagination
    v-model:current-page="page"
    v-model:page-size="size"
    :total="total"
    @current-change="handleCurrentChange"
  />
</template>

<script setup lang="ts">
import { ref } from 'vue';

const page = ref(1);
const size = ref(10);
const total = ref(0);

const handleCurrentChange = (page: number) => {
  console.log('当前页:', page);
};
</script>
```

---

## 三、Props

| 属性 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| `currentPage` | 当前页码，支持 `v-model:current-page` | `number` | `1` |
| `pageSize` | 每页条数，支持 `v-model:page-size` | `number` | `10` |
| `total` | 数据总条数 | `number` | `0` |
| `layout` | 组件布局，子组件间用逗号分隔 | `string` | `'total, sizes, prev, pager, next, jumper, ->, slot'` |
| `pageSizes` | 每页显示个数选择器的选项 | `number[]` | `[10, 20, 50, 100, 200]` |
| `background` | 是否为分页按钮添加背景色 | `boolean` | `true` |
| `small` | 是否使用小型分页样式 | `boolean` | `false` |
| `disabled` | 是否禁用分页 | `boolean` | `false` |
| `pagerCount` | 移动端页码按钮的最大数量 | `number` | `7` |

> 其余 Element Plus 原生属性（如 `hide-on-single-page` 等）通过 `$attrs` 透传至内部 `el-pagination`。

### layout 可选项

`sizes` / `prev` / `pager` / `next` / `jumper` / `total` / `slot` / `->`

`->` 之前的元素会靠左对齐，之后的元素靠右对齐。

---

## 四、Events

| 事件名 | 说明 | 回调参数 |
| --- | --- | --- |
| `update:current-page` | `v-model:current-page` 绑定值更新 | `(page: number)` |
| `update:page-size` | `v-model:page-size` 绑定值更新 | `(size: number)` |
| `size-change` | 每页条数变化 | `(size: number)` |
| `current-change` | 当前页变化 | `(page: number)` |
| `prev-click` | 点击上一页 | `(page: number)` |
| `next-click` | 点击下一页 | `(page: number)` |

> 内置逻辑：切换 `pageSize` 时，若当前页不是第一页，会自动重置到第一页。

---

## 五、Expose

通过 `ref` 可访问以下属性：

| 名称 | 说明 | 类型 |
| --- | --- | --- |
| `currentPage` | 当前页（响应式） | `Ref<number>` |
| `pageSize` | 每页条数（响应式） | `Ref<number>` |

---

## 六、典型场景示例

### 1. 与列表页组合（搭配 vue-table-form-page 列表页骨架）

```vue
<template>
  <div class="page">
    <jd-table :data="list" />
    <jd-pagination
      v-model:current-page="query.page"
      v-model:page-size="query.size"
      :total="total"
      layout="total, sizes, prev, pager, next, jumper, ->, slot"
      @current-change="fetchList"
      @size-change="fetchList"
    >
      <template #default>
        <el-button text type="primary" @click="exportData">导出</el-button>
      </template>
    </jd-pagination>
  </div>
</template>
```

### 2. 简洁模式（无背景）

```vue
<jd-pagination :background="false" :total="100" />
```

### 3. 左侧展示统计、右侧展示分页

```vue
<jd-pagination layout="->, prev, pager, next" :total="100" />
```

### 4. 配合远程搜索重置页码

```vue
<jd-pagination
  v-model:current-page="page"
  v-model:page-size="size"
  :total="total"
  @current-change="onPageChange"
  @size-change="onSizeChange"
/>
```

```ts
const onSearch = () => {
  page.value = 1; // 搜索重置到第一页
  size.value = 10;
  fetchList();
};
```

---

## 七、注意事项

1. **受控/非受控**：组件内部基于 `computed` 转发 `currentPage` / `pageSize`，同时支持受控（外部传值 + `v-model`）和非受控两种使用方式。
2. **页面重置**：切换 `pageSize` 时组件会自动回到第 1 页；切换筛选条件时请手动将 `currentPage` 置为 1。
3. **样式覆盖**：组件通过 `:deep` 注入 Element Plus 变量（`--el-pagination-bg-color` 等），如需全局调整请在 `style/design` 层处理，避免直接修改本文件。
4. **透传属性**：所有未在 Props 中显式声明的属性（例如 `hide-on-single-page`、`prev-text`、`next-text` 等）都会通过 `$attrs` 透传给 `el-pagination`。
5. **插槽**：通过 `layout` 中的 `slot` 占位渲染默认插槽，可在分页右侧插入按钮、提示等内容。