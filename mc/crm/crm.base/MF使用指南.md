# CRM Base MF 使用指南

## 📋 项目概述

CRM Base 是一个基于 Vue 3 + TypeScript + Vite 的远程模块联邦(Micro Frontend)项目，主要用于 CRM 系统的公共逻辑处理，提供可复用的组件、工具函数和布局方案。本项目由 [`create-pmc`](https://github.com/) 脚手架中的 `template-crm` 模板生成。

## 🚀 技术栈

- **前端框架**: Vue 3.5.17
- **构建工具**: Vite 4.5.14
- **编程语言**: TypeScript
- **UI 框架**: Element Plus 2.11.4
- **状态管理**: Vue Router 4.6.0
- **模块联邦**: @phil/vite-plugin-federation
- **样式预处理**: Less/Sass
- **包管理**: pnpm

## 🛠️ 项目脚手架 (create-pmc)

本项目基于 `create-pmc`（命令入口 `pmc`）脚手架的 `template-crm` 模板初始化。`create-pmc` 是一个用于快速创建前端项目的 CLI 工具，提供 CRM 元数据模板与 MP 后台通用模板，基于 Vue 3 + TypeScript + Vite。

> 当前版本：**1.0.25**  
> 命令入口：`pmc`

### 脚手架特性

- 一键创建，交互式选择模板
- Vue 3 + TypeScript + Vite 现代化技术栈
- 默认集成 Element Plus、Pinia、Vue Router
- 内置 ESLint + Prettier + Commitlint + Husky
- 内置 Mock 服务与 E2E（Playwright）、单测（Vitest）配置
- 附带 `.joycode` 团队开发规范与 AI 规则
- 创建完成可选自动安装依赖并启动 dev server

### 安装与使用

推荐直接通过包管理器创建，无需全局安装：

```bash
# 使用 npm
npm create pmc@latest

# 使用 pnpm
pnpm create pmc

# 使用 yarn
yarn create pmc
```

也可以全局安装后使用 `pmc` 命令：

```bash
npm install -g create-pmc
pmc
```

### 交互式创建

直接运行命令按提示操作：

```bash
pmc
```

依次输入：项目名称 → 选择模板 → （mp 模板）目录代理路径 → （mp 模板）站点 ID 列表 → 是否立即运行。

### 命令行参数

```bash
pmc [project-name] [options]

选项:
  -t, --template <type>   指定模板类型 (crm | mp)
  -i, --immediate         创建后立即安装依赖并启动 dev server
  -h, --help              显示帮助信息
```

### 示例

```bash
# 交互式创建，默认项目名 mc-demo
pmc

# 指定项目名称
pmc my-project

# 指定模板
pmc my-crm --template crm
pmc my-mp  --template mp

# 创建后立即安装依赖并启动
pmc my-project -t mp -i
```

### 模板说明

#### crm 元数据模板

位于 `template-crm/`，适用于元数据驱动的 CRM 系统，包含完整的路由、布局、组件、状态管理、Mock、E2E、单测等配置。本项目即基于此模板生成。

#### mp 后台通用模板

位于 `template-mp/`，适用于 MP 后台管理系统。创建时会额外询问两个字段并写入 [`src/utils/constant/index.ts`](template-mp/src/utils/constant/index.ts)：

- `appDirector`：目录代理路径，默认 `/a/demo`
- `siteIds`：站点 ID 列表（英文逗号分隔的数字），默认 `1,2`

### 本地开发 CLI 本身

脚手架仓库使用 pnpm workspace + tsdown 构建：

```bash
# 安装依赖
pnpm install

# 构建 CLI（tsdown -> index.js）
pnpm build

# 本地测试
node index.js
```

CLI 源码位于：

- 入口：`src/index.ts`
- 工具函数：`src/utils.ts`
- 构建配置：`tsdown.config.ts`

## 📦 暴露的模块

本 MF 项目暴露了以下核心模块供主应用使用：

| 模块名称 | 路径 | 说明 |
|---------|------|------|
| JDHttp | `./JDHttp` | HTTP 请求工具 |
| JDTable | `./JDTable` | 表格组件 |
| JDForm | `./JDForm` | 表单组件 |
| JDButton | `./JDButton` | 按钮组件 |
| JDModal | `./JDModal` | 模态框组件 |
| JDPage | `./JDPage` | 页面布局组件 |
| JDMenu | `./JDMenu` | 导航菜单组件 |
| JDHooks | `./JDHooks` | 自定义 Hooks |
| MpLayout | `./MpLayout` | 移动端布局 |
| JDUtils | `./JDUtils` | 工具函数 |
| JDRichText | `./JDRichText` | 富文本组件 |
| JDCropper | `./JDCropper` | 图片裁剪组件 |

## 🔧 开发环境搭建

### 1. 环境要求

- Node.js 18.16.0 (推荐使用 volta 管理)
- pnpm 包管理器

### 2. 安装依赖

```bash
pnpm install
```

### 3. 开发模式

```bash
# 开发预览模式
npm run dev

# 或者
npm run serve
```

### 4. 构建模式

```bash
# 构建并预览（用于 MF 远程模块）
npm start

# 仅构建
npm run build

# 生产环境构建
npm run build:product

# 测试环境构建
npm run build:test
```

## 🔧 项目结构

```
src/
├── api/              # API 接口定义
│   ├── user.ts      # 用户相关 API
│   └── mp/          # 移动端 API
├── assets/          # 静态资源
├── components/      # 公共组件
│   ├── jd-button/   # 按钮组件
│   ├── jd-form/     # 表单组件
│   ├── jd-menu/     # 菜单组件
│   ├── jd-modal/    # 模态框组件
│   ├── jd-page/     # 页面布局
│   ├── jd-table/    # 表格组件
│   └── mp-layout/   # 移动端布局
├── data/            # 数据配置
│   └── menu-configs/ # 菜单配置
├── design/          # 设计相关
├── enums/           # 枚举定义
├── hooks/           # 自定义 Hooks
│   ├── core/        # 核心 Hooks
│   ├── index.ts     # Hooks 导出
│   └── web/         # Web 相关 Hooks
├── http/            # HTTP 工具
├── router/          # 路由配置
├── style/           # 全局样式
├── types/           # TypeScript 类型定义
├── utils/           # 工具函数
└── views/           # 页面视图
```

## 🎯 使用规范

### 1. 组件开发规范

- 组件命名使用大驼峰命名法：`UserProfile`
- 文件名使用小写+中划线：`user-profile.vue`
- 使用 `<style scoped>` 避免样式污染
- Props 必须定义类型和默认值

### 2. 代码规范

- 变量命名使用驼峰命名法：`userInfo`
- 常量使用全大写下划线：`MAX_COUNT`
- 布尔值以 `is/has/can/should` 开头：`isValid`
- 使用 ES6+ 语法，避免使用 var
- 优先使用箭头函数

### 3. 文件组织

- 每个文件只导出一个主要功能
- 模块文件名使用 kebab-case：`user-service.ts`
- 按功能分组组织代码

## 🔗 主应用集成

主应用可以通过以下方式集成本 MF 模块：

```javascript
// 在主应用的 vite.config.ts 中配置
federation({
  name: 'main-app',
  remotes: {
    'crm-base': 'http://localhost:3001/a/base/remoteEntry.js',
  },
  shared: {
    vue: { singleton: true },
    'element-plus': { singleton: true },
    'vue-router': { singleton: true },
  },
})
```

然后在主应用中使用：

```javascript
// 导入远程组件
import JDTable from 'crm-base/JDTable'
import JDForm from 'crm-base/JDForm'
import { useMessage } from 'crm-base/JDHooks'
```

## 📋 开发注意事项

### 1. 开发模式 vs 构建模式

- **开发模式** (`npm run dev`): 用于本地开发调试，不支持 MF 远程加载
- **构建模式** (`npm start`): 会构建生成 `remoteEntry.js`，支持 MF 远程加载

### 2. 代理配置

项目配置了 API 代理：
- `/api/pmsn` -> `https://mp-t.mallcoo.cn/`

### 3. 路径别名

- `@` -> `/src`
- `@c` -> `/src/components`
- `@hooks` -> `/src/hooks`
- `@utils` -> `/src/utils`
- `@api` -> `/src/api`

## 🎨 样式规范

- 使用 BEM 命名规范：`block__element--modifier`
- 避免使用 ID 选择器
- 使用直接子选择器优化性能
- 按属性顺序组织 CSS

## 🧪 测试

项目集成了 Mock 服务，可以通过 `vite-plugin-mock` 进行 API 模拟。同时内置了单测（Vitest）与 E2E（Playwright）配置。

## 📚 相关文档

- [Vue 3 官方文档](https://v3.cn.vuejs.org/)
- [Element Plus 文档](https://element-plus.org/)
- [Vite 文档](https://vitejs.dev/)
- [模块联邦文档](https://github.com/originjs/vite-plugin-federation)

## 🔧 常见问题

### Q: 开发时组件无法正常显示？
A: 确保使用 `npm run dev` 进行开发，使用 `npm start` 进行 MF 构建测试。

### Q: 主应用无法加载远程模块？
A: 检查 MF 构建是否成功，确认 `remoteEntry.js` 文件是否正确生成。

### Q: 样式冲突怎么办？
A: 使用 scoped CSS 或 CSS Modules，避免全局样式污染。

### Q: 如何使用 pmc 创建新项目？
A: 参考上文"项目脚手架"章节，使用 `pnpm create pmc` 或全局安装 `pmc` 命令。

## 📞 联系方式

如有问题，请联系项目维护者或提交 Issue。

---

最后更新：2026年9月1日