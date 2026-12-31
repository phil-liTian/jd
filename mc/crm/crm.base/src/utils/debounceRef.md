# useDebouncedRef 使用指南

## 概述

`useDebouncedRef` 是一个 Vue 3 的组合式函数，用于创建一个带有防抖功能的响应式引用。它基于 Vue 的 `customRef` 实现，可以在值发生变化时延迟触发更新，适用于需要减少频繁更新的场景，如搜索输入、表单验证等。

## 功能特性

- **防抖处理**：在指定延迟时间内，只有最后一次值变化会触发更新
- **类型安全**：支持 TypeScript 泛型，可以为任何类型的值添加防抖功能
- **自动清理**：内部自动管理定时器，避免内存泄漏
- **简单易用**：API 设计与 Vue 的 `ref` 类似，易于理解和使用

## API 说明

### useDebouncedRef

```typescript
function useDebouncedRef<T>(value: T, delay: number): Ref<T>
```

#### 参数

- `value`：初始值，可以是任何类型
- `delay`：防抖延迟时间，单位为毫秒

#### 返回值

- 返回一个 Vue 的 `Ref` 对象，可以像普通 `ref` 一样使用

## 使用示例

### 基本用法

```typescript
import { useDebouncedRef } from '@/utils/debounceRef';

// 创建一个防抖的字符串引用，延迟 500ms
const searchText = useDebouncedRef('', 500);

// 在模板中使用
// <input v-model="searchText" placeholder="搜索..." />
```

### 正确的使用方式

需要注意的是，`useDebouncedRef` 会导致输入框内容也延迟更新，这通常不是我们想要的效果。正确的做法是使用普通的 `ref` 配合防抖函数：

```vue
<template>
  <div>
    <input v-model="inputText" placeholder="输入搜索关键词..." />
    <p>输入内容：{{ inputText }}</p>
    <p>搜索结果：{{ searchResults }}</p>
  </div>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue';

// 普通 ref，输入框会实时更新
const inputText = ref('');
const searchResults = ref('');

// 创建防抖函数
const debounce = (fn: Function, delay: number) => {
  let timeoutId: NodeJS.Timeout;
  return (...args: any[]) => {
    clearTimeout(timeoutId);
    timeoutId = setTimeout(() => fn(...args), delay);
  };
};

// 创建防抖搜索函数
const debouncedSearch = debounce((query: string) => {
  if (query.trim()) {
    console.log('执行搜索:', query);
    searchResults.value = `搜索结果：${query}`;
    // 这里可以执行搜索 API 调用
  } else {
    searchResults.value = '';
  }
}, 1000);

// 监听输入变化，使用防抖函数
watch(inputText, (newValue) => {
  debouncedSearch(newValue);
});
</script>
```

### 如果确实需要防抖的 ref

如果你确实需要一个防抖的 ref（例如用于表单验证），可以这样使用：

```vue
<template>
  <div>
    <input v-model="debouncedValue" placeholder="输入内容..." />
    <p>防抖后的值：{{ debouncedValue }}</p>
  </div>
</template>

<script setup lang="ts">
import { useDebouncedRef } from '@/utils/debounceRef';

// 创建防抖引用，输入框会延迟更新
const debouncedValue = useDebouncedRef('', 1000);
</script>
```

### 不同类型值的防抖

```typescript
// 数字类型
const debouncedCount = useDebouncedRef(0, 300);

// 对象类型
const debouncedUser = useDebouncedRef({ name: '', age: 0 }, 500);

// 数组类型
const debouncedList = useDebouncedRef<string[]>([], 800);
```

## 与 useDebounce 的区别

文件中同时提供了 `useDebounce` 函数，它们的主要区别：

- `useDebouncedRef`：返回一个响应式引用，适用于模板中的双向绑定
- `useDebounce`：返回一个防抖函数，适用于包装现有函数

```typescript
// useDebounce 示例
import { useDebounce } from '@/utils/debounceRef';

const debouncedSearch = useDebounce((query: string) => {
  console.log('搜索:', query);
  // 执行搜索逻辑
}, 500);

// 使用
debouncedSearch('搜索关键词');
```

## 最佳实践

1. **合理设置延迟时间**：根据具体场景设置合适的延迟时间，搜索建议 300-1000ms，表单验证建议 500-1500ms

2. **避免过长的延迟**：延迟时间过长会影响用户体验，建议不超过 2000ms

3. **结合 watch 使用**：使用 `watch` 监听防抖后的值变化，执行相应的业务逻辑

4. **清理副作用**：在组件卸载时，确保相关的副作用被正确清理

```typescript
import { onUnmounted } from 'vue';

const searchText = useDebouncedRef('', 500);

// 组件卸载时清理
onUnmounted(() => {
  // useDebouncedRef 内部已处理定时器清理，无需额外操作
});
```

## 注意事项

- `useDebouncedRef` 内部使用 `setTimeout` 实现防抖，在组件卸载时会自动清理定时器
- 如果在短时间内频繁更新值，只有最后一次更新会在延迟时间后生效
- 该函数适用于 Vue 3 的组合式 API，不兼容 Vue 2

## 性能优势

使用 `useDebouncedRef` 可以有效减少不必要的计算和 API 调用：

- 减少 API 请求次数：用户输入时不会立即触发搜索请求
- 降低计算开销：避免频繁的状态更新导致的重复渲染
- 提升用户体验：减少因频繁更新导致的界面闪烁或卡顿