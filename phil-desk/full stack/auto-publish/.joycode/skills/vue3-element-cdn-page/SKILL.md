---
name: vue3-element-cdn-page
description: |
  通过 Vue3 和 Element Plus 的 CDN 创建单文件 HTML 页面。当用户需要快速创建一个基于 Vue3 + Element Plus 的页面、原型、demo 时使用此 skill。触发场景包括：用户提到"创建HTML页面"、"Vue3 CDN"、"Element Plus CDN"、"单文件页面"、"快速原型"、"不需要构建工具的Vue页面"等。即使用户只是说想做一个简单的管理页面或表单页面，只要没有指定使用构建工具，也应考虑使用此 skill。
---

# Vue3 + Element Plus CDN 单文件 HTML 页面

## 概述

此 skill 用于创建基于 CDN 引入 Vue3 和 Element Plus 的单文件 HTML 页面，无需任何构建工具或包管理器。适合快速原型、demo 展示、内部工具页面等场景。

## 约束规则

创建页面时必须遵循以下约束：

1. **仅使用 CDN 引入**：不使用 npm、yarn 或任何构建工具
2. **Vue3 Composition API**：使用 `setup` 语法（通过 `Vue.createApp` + `setup()` 函数）
3. **Element Plus 完整引入**：通过 CDN 引入 Element Plus 的 JS 和 CSS
4. **单文件 HTML**：所有代码（HTML、CSS、JS）都在一个 `.html` 文件中
5. **中文语言包**：默认引入 Element Plus 中文语言包

## CDN 资源地址

使用以下 CDN 地址（unpkg）：

```html
<!-- Vue 3 -->
<script src="https://unpkg.com/vue@3/dist/vue.global.prod.js"></script>

<!-- Element Plus CSS -->
<link rel="stylesheet" href="https://unpkg.com/element-plus/dist/index.css" />

<!-- Element Plus JS -->
<script src="https://unpkg.com/element-plus/dist/index.full.js"></script>

<!-- Element Plus 中文语言包 -->
<script src="https://unpkg.com/element-plus/dist/locale/zh-cn.js"></script>

<!-- Element Plus Icons (按需) -->
<script src="https://unpkg.com/@element-plus/icons-vue"></script>
```

## 页面模板结构

```html
<!DOCTYPE html>
<html lang="zh-CN">
  <head>
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>页面标题</title>
    <link rel="stylesheet" href="https://unpkg.com/element-plus/dist/index.css" />
    <style>
      /* 页面自定义样式 */
      body {
        margin: 0;
        padding: 20px;
        background: #f5f7fa;
      }
      #app {
        max-width: 1200px;
        margin: 0 auto;
      }
    </style>
  </head>
  <body>
    <div id="app">
      <!-- Element Plus 组件在此使用 -->
    </div>

    <script src="https://unpkg.com/vue@3/dist/vue.global.prod.js"></script>
    <script src="https://unpkg.com/element-plus/dist/index.full.js"></script>
    <script src="https://unpkg.com/element-plus/dist/locale/zh-cn.js"></script>
    <script src="https://unpkg.com/@element-plus/icons-vue"></script>
    <script>
      const { createApp, ref, reactive, computed, onMounted } = Vue

      const app = createApp({
        setup() {
          // 在此编写组件逻辑

          return {
            // 返回模板中需要使用的变量和方法
          }
        },
      })

      // 注册 Element Plus
      app.use(ElementPlus, {
        locale: ElementPlusLocaleZhCn,
      })

      // 注册所有图标
      for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
        app.component(key, component)
      }

      app.mount('#app')
    </script>
  </body>
</html>
```

## 使用指南

### 组件使用

在模板中直接使用 Element Plus 组件，组件名使用 kebab-case：

```html
<el-button type="primary" @click="handleClick">按钮</el-button>
<el-table :data="tableData">
  <el-table-column prop="name" label="名称"></el-table-column>
</el-table>
<el-form :model="form" label-width="80px">
  <el-form-item label="用户名">
    <el-input v-model="form.username"></el-input>
  </el-form-item>
</el-form>
```

### 图标使用

图标已全局注册，直接作为组件使用：

```html
<el-icon><search /></el-icon> <el-button :icon="Edit">编辑</el-button>
```

### 多组件 / 子组件

如果页面复杂需要拆分组件，使用 `app.component` 注册：

```javascript
app.component('my-header', {
  template: `<el-header>...</el-header>`,
  setup() {
    /* ... */
  },
})
```

## 注意事项

- CDN 版本中 Vue 的 API 通过全局变量 `Vue` 访问（如 `Vue.ref`、`Vue.reactive`）
- Element Plus 通过全局变量 `ElementPlus` 访问
- 图标通过全局变量 `ElementPlusIconsVue` 访问
- 中文语言包通过全局变量 `ElementPlusLocaleZhCn` 访问
- 不支持 `<script setup>` 单文件组件语法，需使用 `setup()` 函数形式
- 如果不需要图标，可以省略 icons-vue 的 CDN 引入
