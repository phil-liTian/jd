---
name: 布局处理
description: unplugin-vue-router 不内置 layout，如何通过 meta.layout + App.vue 动态切换布局组件
type: pattern
status: confirmed
updated: 2026-06-11
source: readme.md#三、核心配置 3.4
tags: [layout, DefaultLayout, BlankLayout, App.vue]
---

## 定义

unplugin-vue-router 不内置布局支持。本项目通过 `definePage()` 中的 `meta.layout` 字段 + `App.vue` 中的动态组件（`<component :is>`）实现布局切换。

## 核心要点

### 页面声明布局

```vue
<!-- src/pages/dashboard/index.vue -->
<script setup lang="ts">
definePage({
  meta: {
    layout: 'default',  // 使用 DefaultLayout（后台布局）
  },
})
</script>
```

```vue
<!-- src/pages/(auth)/login.vue -->
<script setup lang="ts">
definePage({
  meta: {
    layout: 'blank',   // 使用 BlankLayout（空白，登录页）
  },
})
</script>
```

### App.vue 动态渲染布局

```vue
<template>
  <component :is="layoutComponent">
    <RouterView />
  </component>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import DefaultLayout from '@/layouts/DefaultLayout.vue'
import BlankLayout from '@/layouts/BlankLayout.vue'

const route = useRoute()
const layoutComponent = computed(() => {
  return route.meta.layout === 'default' ? DefaultLayout : BlankLayout
})
</script>
```

## 相关词条

- [[define-page]]
- [[directory-structure]]