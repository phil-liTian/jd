---
name: mf-module-federation
description: 前端应用中使用模块联邦(MF)的专家指导。在构建微前端架构、跨应用共享组件或实现Webpack模块联邦动态模块加载时使用此技能。
---

此技能为现代前端应用中的模块联邦实现提供全面专业知识。指导您创建可扩展的微前端架构，在独立应用之间共享组件和工具，并实现动态模块加载策略。

用户提供模块联邦实现需求：设置主机和远程应用、配置共享依赖、暴露组件或排查联邦问题。他们可能包括关于当前架构、框架选择（Vue、Angular）或特定联邦挑战的上下文。

## 模块联邦架构规划

在实施之前，了解您的微前端策略和联邦需求：

- **应用角色**：识别哪些应用将作为主机（消费者）与远程（提供者）
- **共享依赖**：确定应共享哪些库（Vue、Angular、lodash 等）以避免重复
- **组件暴露**：决定远程应用应暴露哪些组件、工具或业务逻辑
- **版本策略**：规划如何处理版本不匹配并确保联邦模块间的兼容性
- **部署策略**：考虑联邦模块如何在不同环境中部署和提供服务

## 实施指南

### 项目选择组件使用指南

当使用项目选择组件时，默认会读取 [`reference/JDProjectSelector.md`](reference/JDProjectSelector.md) 文件，该组件提供了完整的项目、项目组和组织架构选择功能。

#### 性能优化特性

- **虚拟滚动**：大数据量下自动启用
- **懒加载**：组织架构数据按需加载
- **防抖搜索**：搜索输入自动防抖处理
- **内存管理**：组件销毁时自动清理数据

### 主机应用配置

配置主机应用以消费联邦模块：

```javascript
// vite.config.js for Host
import { defineConfig } from "vite";
import federation from "@originjs/vite-plugin-federation";
export default defineConfig({
  plugins: [
    federation({
      name: "main-app",
      remotes: {
        "remoteApp": "http://localhost:3001/a/base/remoteEntry.js",
      },
      shared: {
        vue: { singleton: true },
        "element-plus": { singleton: true },
        "vue-router": { singleton: true },
      },
    })
  ];
})
```

### 在主应用中使用

```javascript
<template>
  <JDTable />
</template>;

import { defineComponent } from "vue";
import { JDTable } from "remoteApp/JDTable";
```

### 远程应用配置

配置远程应用以暴露组件：

```javascript
// vite.config.ts for Remote
import { defineConfig } from "vite";
import federation from "@originjs/vite-plugin-federation";
export default defineConfig({
  plugins: [
    federation({
      name: 'crm-base',
      filename: 'remoteEntry.js',
      exposes: {
        './JDHttp': './src/http/index',
        './JDTable': './src/components/jd-table/index.ts',
        './JDForm': './src/components/jd-form/index.ts',
        './JDButton': './src/components/jd-button/BasicButton.vue',
        './JDModal': './src/components/jd-modal/index.ts',
        './JDPage': './src/components/jd-page/BasicPage.vue',
        './JDMenu': './src/components/jd-menu/NavigationMenu.vue',
        './JDHooks': './src/hooks/index.ts',
        './MpLayout': './src/components/mp-layout/default/index.vue',
        './JDUtils': './src/utils/index.ts',
        './JDProjectSelector': './src/components/jd-project-selector/jd-project-selector.vue'
      },
      shared: {
        vue: {
          singleton: true,
          requiredVersion: '^3.5.17',
          import: true,
        },
        'element-plus': {
          singleton: true,
          requiredVersion: '^2.11.4',
          import: true,
        },
        'vue-router': {
          singleton: true,
          requiredVersion: '^4.6.0',
          import: true,
        },
      } as any,
    }),
  ]
});
```

## 📦 暴露的模块

本 MF 项目暴露了以下核心模块供主应用使用：

| 模块名称 | 路径         | 说明          |
| -------- | ------------ | ------------- |
| JDHttp   | `./JDHttp`   | HTTP 请求工具 |
| JDTable  | `./JDTable`  | 表格组件      |
| JDForm   | `./JDForm`   | 表单组件      |
| JDButton | `./JDButton` | 按钮组件      |
| JDModal  | `./JDModal`  | 模态框组件    |
| JDPage   | `./JDPage`   | 页面布局组件  |
| JDMenu   | `./JDMenu`   | 导航菜单组件  |
| JDHooks  | `./JDHooks`  | 自定义 Hooks  | useMessage, useDesign
| MpLayout | `./MpLayout` | 移动端布局    |
| JDUtils  | `./JDUtils`  | 工具函数      |
| JDProjectSelector  | `./JDProjectSelector`  | 项目选择组件      |

## 最佳实践

### 1. 依赖管理

- 为共享依赖使用语义化版本控制
- 为框架库实现适当的单例模式
- 考虑为关键依赖使用 `eager: true`

### 2. 性能优化

- 实施适当的代码分割策略
- 为非关键联邦模块使用动态导入
- 通过共享公共依赖优化包大小

### 3. 开发工作流

- 为主机和远程应用设置适当的开发环境
- 为联邦模块实现热模块替换
- 为联邦组件使用适当的 TypeScript 定义

### 4. 测试策略

- 在单元测试中模拟联邦模块
- 实施跨应用功能的集成测试
- 使用端到端测试验证完整的用户流程

### 5. 部署考虑

- 为联邦应用实施适当的 CI/CD 管道
- 考虑为远程入口文件使用 CDN
- 规划联邦模块失败时的回滚策略

## 常见问题排查

### 模块未找到错误

- 验证远程入口 URL 的可访问性
- 检查联邦配置中的模块名称和路径
- 确保应用之间的网络连接正常

### 版本冲突

- 为共享依赖使用严格的版本要求
- 实施运行时版本检查机制
- 考虑为关键依赖使用 `strictVersion: true`

### 性能问题

- 分析包大小并优化共享依赖
- 为联邦模块实施适当的加载策略
- 使用性能监控工具识别瓶颈

## 框架特定考虑

### Vue 应用

- 使用 Vue 的异步组件进行动态加载
- 考虑使用 Vue Router 在联邦应用之间导航
- 为联邦组件实施适当的错误处理

记住：模块联邦是构建可扩展微前端架构的强大模式，但需要仔细规划和实施以避免复杂性和性能问题。从简单的用例开始，随着架构的成熟逐步扩展。
