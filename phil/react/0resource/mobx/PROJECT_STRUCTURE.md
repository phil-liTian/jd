# MobX 项目目录结构

## 概述

MobX 是一个基于响应式编程的状态管理库，采用 Lerna 进行多包管理。本项目包含核心库及多个相关包。

## 根目录结构

```
mobx/
├── .changeset/          # Changeset 配置和变更日志
├── .github/             # GitHub 配置
│   ├── ISSUE_TEMPLATE/  # Issue 模板
│   └── workflows/        # GitHub Actions 工作流
├── docs/                # 文档目录
├── packages/            # 核心包目录
├── scripts/             # 构建脚本
├── website/             # 官方网站
├── .joycode/            # JoyCode IDE 配置
└── 配置文件             # ESLint, Prettier, Jest, TypeScript 等
```

## 核心包 (packages/)

### 1. mobx
核心状态管理库，包含响应式系统的实现。

**主要文件：**
- `package.json` - 包配置
- `README.md` - 使用文档

### 2. mobx-react
MobX 与 React 的集成库，提供 `observer` 等高阶组件。

**主要文件：**
- `package.json` - 包配置
- `README.md` - 使用文档

### 3. mobx-react-lite
轻量级的 mobx-react 集成，仅支持 React Hooks。

**主要文件：**
- `package.json` - 包配置
- `README.md` - 使用文档

### 4. eslint-plugin-mobx
ESLint 插件，用于检查 MobX 相关代码规范。

**目录结构：**
```
eslint-plugin-mobx/
├── __tests__/           # 测试文件
│   └── utils/           # 测试工具
├── preview/             # 预览配置
├── package.json
└── README.md
```

### 5. mobx-undecorate
用于从装饰器语法迁移到非装饰器语法的工具。

**主要文件：**
- `package.json` - 包配置
- `README.md` - 使用文档

## 文档目录 (docs/)

```
docs/
├── intro/               # 入门指南
├── best/                # 最佳实践
├── faq/                 # 常见问题
├── react/               # React 集成
├── refguide/            # API 参考指南
├── styles/              # 样式文件
├── assets/              # 文档资源（图片、图表等）
│   └── getting-started-assets/  # 入门教程资源
├── README.md            # 文档首页
├── actions.md           # Actions 文档
├── observable-state.md  # 可观察状态文档
├── reactions.md        # Reactions 文档
├── computeds.md         # Computed 文档
├── intercept-and-observe.md  # 拦截与观察文档
└── ...                  # 其他文档
```

**主要文档文件：**
| 文件 | 说明 |
|------|------|
| `the-gist-of-mobx.md` | MobX 核心概念 |
| `installation.md` | 安装指南 |
| `observable-state.md` | 可观察状态 |
| `actions.md` | Actions |
| `computeds.md` | Computed values |
| `reactions.md` | Reactions |
| `react-integration.md` | React 集成 |
| `configuration.md` | 配置选项 |

## 网站目录 (website/)

官方文档网站的源代码。

```
website/
├── core/                # 核心代码
├── i18n/                # 国际化
├── static/              # 静态资源
├── package.json
├── siteConfig.js        # 网站配置
└── sidebars.json        # 侧边栏配置
```

## 配置文件

| 文件 | 说明 |
|------|------|
| `lerna.json` | Lerna 多包管理配置 |
| `package.json` | 根包配置 |
| `tsconfig.json` | TypeScript 配置 |
| `jest.config.js` | Jest 测试配置 |
| `jest.base.config.js` | Jest 基础配置 |
| `.eslintrc.js` | ESLint 配置 |
| `.prettierrc` | Prettier 代码格式化配置 |

## GitHub 配置 (.github/)

```
.github/
├── ISSUE_TEMPLATE/      # Issue 模板
│   ├── bug.md           # Bug 报告模板
│   ├── config.yml
│   └── documentation.md # 文档改进模板
├── workflows/           # CI/CD 工作流
│   ├── build_and_test.yml   # 构建和测试
│   ├── coveralls.yml        # 覆盖率
│   └── release.yml          # 发布流程
├── dependabot.yml       # 依赖自动更新
├── FUNDING.yml          # 赞助信息
├── lock.yml             # Issue 锁定配置
├── PULL_REQUEST_TEMPLATE.md  # PR 模板
└── stale.yml            # 陈旧 Issue 处理
```

## 构建与发布

- **构建工具**: 使用自定义 `scripts/build.js`
- **包管理**: Yarn + Lerna
- **测试框架**: Jest
- **代码检查**: ESLint + Prettier

## 包依赖关系

```
mobx (核心库)
├── mobx-react (依赖 mobx)
├── mobx-react-lite (依赖 mobx)
└── eslint-plugin-mobx (独立包)
mobx-undecorate (独立迁移工具)
```