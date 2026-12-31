# create-pmc

一个用于快速创建前端项目的 CLI 脚手架，提供 CRM 元数据模板与 MP 后台通用模板，基于 Vue 3 + TypeScript + Vite。

> 当前版本：**1.0.25**  
> 命令入口：`pmc`

## 简介

`create-pmc` 是一个前端项目脚手架工具，帮助开发者一键初始化基于 Vue 3 + TypeScript 的前端项目。内置两种预设模板：

- **crm 元数据模板 (`template-crm`)**：适用于 CRM 类元数据驱动的业务系统
- **mp 后台 vue3 通用模板 (`template-mp`)**：适用于 MP 后台管理系统，创建时会自动写入 `appDirector` 与 `siteIds`

## 特性

- 一键创建，交互式选择模板
- Vue 3 + TypeScript + Vite 现代化技术栈
- 默认集成 Element Plus、Pinia、Vue Router
- 内置 ESLint + Prettier + Commitlint + Husky
- 内置 Mock 服务与 E2E（Playwright）、单测（Vitest）配置
- 附带 `.joycode` 团队开发规范与 AI 规则
- 创建完成可选自动安装依赖并启动 dev server

## 安装与使用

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

## 模板说明

### crm 元数据模板

位于 `template-crm/`，适用于元数据驱动的 CRM 系统，包含完整的路由、布局、组件、状态管理、Mock、E2E、单测等配置。

### mp 后台通用模板

位于 `template-mp/`，适用于 MP 后台管理系统。创建时会额外询问两个字段并写入 [`src/utils/constant/index.ts`](template-mp/src/utils/constant/index.ts)：

- `appDirector`：目录代理路径，默认 `/a/demo`
- `siteIds`：站点 ID 列表（英文逗号分隔的数字），默认 `1,2`

## 技术栈

- Vue 3 + TypeScript
- Vite
- Element Plus
- Pinia
- Vue Router
- Axios
- ESLint + Prettier + Commitlint + Husky
- Vitest + Playwright
- 内置 Mock

## 生成的项目结构（示例）

```
my-project/
├── public/
├── mock/
├── e2e/
├── docs/
├── src/
│   ├── apis/
│   ├── assets/
│   ├── components/
│   ├── composables/
│   ├── layouts/
│   ├── router/
│   ├── stores/
│   ├── types/
│   ├── utils/
│   └── views/
├── .env.development
├── .env.production
├── .prettierrc
├── eslint.config.ts
├── vite.config.ts
├── vitest.config.ts
├── playwright.config.ts
├── tsconfig*.json
└── package.json
```

## 本地开发（开发 CLI 本身）

本仓库使用 pnpm workspace + tsdown 构建，产物为根目录下的 [`index.js`](index.js)。

```bash
# 安装依赖
pnpm install

# 构建 CLI（tsdown -> index.js）
pnpm build

# 本地测试
node index.js
```

CLI 源码位于：

- 入口：[`src/index.ts`](src/index.ts)
- 工具函数：[`src/utils.ts`](src/utils.ts)
- 构建配置：[`tsdown.config.ts`](tsdown.config.ts)

## 许可证

ISC

## 作者

phil

## 更新日志

### v1.0.25

- 完善 mp 模板初始化交互：支持自定义 `appDirector` 与 `siteIds`
- 优化模板下载与文件覆盖逻辑
- 同步更新依赖与构建工具链（tsdown）

### v1.0.1

- 优化模板结构
- 添加 AI 规则配置
- 改进 CLI 交互体验

### v1.0.0

- 初始版本发布
- 支持 crm 与 mp 模板
- 集成现代化开发工具链