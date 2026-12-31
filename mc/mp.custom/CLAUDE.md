# CLAUDE.md

本文件为 Claude Code 在 mp.custom 项目中工作提供指引。

## 项目概述

mp.custom 是 Mallcoo 平台的运营后台前端项目，为各商场后台管理人员提供定制化管理界面。基于 Vue 2 + Element UI 构建。

**技术栈：** Vue 2 / Element UI / Axios / Vue Router / Vuex / Webpack

## 项目结构

```
mp.custom/
├── src/
│   ├── api/              # API 接口定义
│   │   └── custom/       # 定制化接口（按商场/功能分目录）
│   ├── assets/           # 静态资源
│   ├── components/       # 公共组件
│   ├── directive/        # 自定义指令
│   ├── icons/            # 图标
│   ├── layout/           # 布局组件
│   ├── router/           # 路由配置
│   │   └── modules/      # 按模块拆分路由
│   ├── store/            # Vuex 状态管理
│   ├── styles/           # 全局样式
│   ├── utils/            # 工具函数（request.js 等）
│   └── views/            # 页面视图
│       ├── custom/       # 定制化页面（按商场缩写分目录）
│       │   ├── gh/       # 光环集团
│       │   ├── bfc/      # BFC
│       │   ├── cddyc/    # 成都大悦城
│       │   └── ...
│       └── ...
├── public/
├── vue.config.js
├── babel.config.js
└── package.json
```

## 开发规范

### 页面目录
- 定制化页面放在 `src/views/custom/{商场缩写}/{功能}/` 下
- 光环集团缩写为 `gh`

### API 定义
- 文件位置：`src/api/custom/{商场缩写}/{功能}.js`
- 使用 `@/utils/request` 封装的 axios 实例
- 统一使用 POST 方法

```javascript
import request from '@/utils/request'

export function methodName(data) {
  return request({
    url: '/缩写/MethodName',
    method: 'post',
    data
  })
}
```

### 路由配置
- 路由模块放在 `src/router/modules/custom/` 下
- 使用懒加载 `component: () => import('@/views/...')`
- 需要在 `src/router/index.js` 中引入

### 组件使用
- 优先使用 Element UI 组件
- 表格使用 `el-table` + `el-pagination`
- 表单使用 `el-form` + `el-form-item`
- 弹窗使用 `el-dialog`
- 消息提示使用 `this.$message` / `this.$confirm`

### API 响应格式

```javascript
// 标准响应结构
{
  m: 1,          // 1=HTTP层成功
  e: '',         // 错误信息
  d: {
    bizCode: 1,  // 1=业务成功，判断成功必须用 res.d.bizCode === 1
    msg: '',     // 业务消息
    data: { ... } // 实际业务数据，始终从 res.d.data 取值
  }
}
```

**接口数据读取规则（必须遵守）：**
- 成功判断：`res.d && res.d.bizCode === 1`
- 取数据：`res.d.data`
- 禁止使用 `res.d.data || res.d` 这种 fallback 写法

### 页面模板

```vue
<template>
  <div class="app-container">
    <!-- 页面内容 -->
  </div>
</template>

<script>
import { apiMethod } from '@/api/custom/xx/xx'

export default {
  name: 'PageName',
  data() {
    return {}
  },
  created() {
    this.fetchData()
  },
  methods: {
    async fetchData() {
      const res = await apiMethod({})
      if (res.d && res.d.bizCode === 1) {
        const data = res.d.data
        // 处理数据
      }
    }
  }
}
</script>
```

## 常用命令

```bash
npm run dev       # 开发服务器
npm run build     # 生产构建
npm run lint      # ESLint 检查
```

## 注意事项

- 接口请求中 `mallID` 由 request 拦截器自动注入，无需手动传递
- 页面组件命名使用 PascalCase
- CSS 使用 scoped 避免污染
- 表格数据需要做 loading 和空状态处理

## 禁止修改范围

**严禁修改底层公共层代码**，除非用户明确指导。以下内容为公共基础设施，不得擅自修改：

- `src/utils/request.js` — 请求封装（拦截器、token 注入）
- `src/layout/` — 全局布局组件
- `src/router/index.js` — 路由主入口（仅允许新增 import，不改现有逻辑）
- `src/store/` — Vuex 公共模块
- `src/components/` — 公共组件（仅允许使用，不得修改已有组件）
- `vue.config.js` — Webpack/代理配置
- `package.json` — 依赖版本（不得擅自升级或新增依赖）
- `src/directive/`、`src/icons/`、`src/styles/` — 全局指令/图标/样式

如需修改以上内容，必须先与用户确认。

## 页面样式规范（所有新增页面必须遵守）

- **优先使用 Tailwind CSS**：所有新增页面的布局、间距、颜色、字体等样式优先使用 Tailwind 工具类，禁止为这些通用样式单独写 CSS
- **禁止行内样式**：不允许在模板中使用 `style="..."` 属性
- **`<style scoped>` 仅用于例外情况**：只有 Tailwind 无法覆盖的场景（如覆盖 Element UI 组件内部样式、复杂伪元素）才写 scoped CSS，并加注释说明原因
- **表格宽度 100%**：`el-table` 必须设置 `style="width: 100%"`，列使用 `min-width` 自动撑开
- **容器最小高度**：`.app-container` 必须设置 `min-height: calc(100vh - 80px)` 确保页面撑满视口

### Tailwind 使用示例

```vue
<!-- 布局 -->
<div class="flex items-center gap-2 mb-4">

<!-- 间距 -->
<div class="px-4 py-2 mt-3">

<!-- 文字 -->
<span class="text-sm text-gray-500 font-medium">

<!-- 状态色 -->
<span class="text-green-500">已认证</span>
<span class="text-red-500">已删除</span>
<span class="text-gray-400">已解除</span>
```

## Skills 框架

本项目已安装 superpowers-zh 技能框架（位于 `.claude/skills/`）。收到功能需求时，先用 `brainstorming` skill 分析；多步骤任务用 `writing-plans` 制定计划；声称完成前用 `verification-before-completion` 验证。
