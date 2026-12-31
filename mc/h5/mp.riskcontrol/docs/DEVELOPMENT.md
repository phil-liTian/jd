# Development Setup — 风控中心

## 1 Prerequisites

- Node.js 22.18.0（Volta 自动切换）
- npm（项目使用 npm，非 pnpm/yarn）
- 配置 hosts: `127.0.0.1 f.mp-t.mallcoo.cn`

> Sources: [`package.json`](package.json) (volta.node), [`vite.config.ts`](vite.config.ts) (server.host)

## 2 Quick Start

```bash
# 安装依赖
npm install

# 启动开发服务器
npm run dev

# 浏览器访问
# https://f.mp-t.mallcoo.cn/a/riskcontrol/
```

> Sources: [`package.json`](package.json) (scripts.dev), [`vite.config.ts`](vite.config.ts) (server), [`.env.development`](.env.development)

## 3 Build Commands

| Command | Description | Mode |
|---------|-------------|------|
| `npm run dev` | 开发服务器（HTTPS，热更新） | development |
| `npm run build` | 构建（含 vue-tsc 类型检查） | default |
| `npm run build:test` | 测试环境构建 | test |
| `npm run build:product` | 生产环境构建 | production |
| `npm run build:simulation` | 仿真环境构建 | simulation |
| `npm run preview` | 预览生产构建 | — |

> Sources: [`package.json`](package.json) (scripts)

## 4 Quality Commands

| Command | Description |
|---------|-------------|
| `npm run format` | Prettier 格式化所有文件 |
| `npm run format:check` | Prettier 格式检查（不修改） |
| `npm run lint` | ESLint 检查（.vue, .js, .ts, .tsx） |
| `npm run commit` | 交互式提交（pa CLI，中文） |
| `npm run commit:en` | 交互式提交（pa CLI，英文） |

> Sources: [`package.json`](package.json) (scripts), [`commitlint.config.js`](commitlint.config.js), [`.husky/pre-commit`](.husky/pre-commit), [`.husky/commit-msg`](.husky/commit-msg)

## 5 Project Structure

```
.
├── src/
│   ├── types/          # L0 — TS 类型声明、微前端模块声明
│   ├── constant/       # L0 — 应用常量（MenuIdentify, AppId）
│   ├── utils/          # L1 — 工具函数（auth, config, permission, 指令）
│   ├── apis/           # L1 — API 封装（risk, userriskcontrol, auth）
│   ├── store/          # L2 — Pinia stores（user, app）
│   ├── router/         # L3 — 路由（自动发现 + 守卫 + 权限）
│   ├── components/     # L3 — 共享组件（Pagination, RiskDetailPop）
│   ├── layout/         # L3 — 布局壳（mp-layout 微前端组件）
│   ├── views/          # L4 — 业务页面（index.vue + page.ts）
│   └── main.ts         # 入口
├── build/              # Vite 插件（auto-import, federation, html, info）
├── mock/               # Mock 数据（vite-plugin-mock）
├── public/             # 静态资源
├── docs/               # 文档
├── .joycode/rules/     # 团队编码规范（Vue/JS/CSS/HTML/团队）
├── .env.development    # 开发环境变量
├── .env.test           # 测试环境变量
├── .env.production     # 生产环境变量
├── vite.config.ts      # Vite 配置
└── tsconfig.app.json   # TypeScript 配置
```

> Sources: [`src/main.ts`](src/main.ts), [`vite.config.ts`](vite.config.ts), [`tsconfig.app.json`](tsconfig.app.json)

## 6 Environment Variables

| Variable | Dev/Test | Production | Purpose |
|----------|----------|------------|---------|
| `VITE_APP_PACKAGE_ENV` | development/test | production | 部署环境标识 |
| `VITE_APP_LOCAL` | mp-t.mallcoo.cn | mp.mallcoo.cn | 主 API 地址 |
| `VITE_APP_MPRES` | mpres-t.mallcoo.net | mpres.mallcoo.net | 静态资源地址 |
| `VITE_APP_PIC` | i1-t.mallcoo.cn | i1.mallcoo.cn | 图片 CDN |
| `VITE_APP_PASSWORD_URL` | pmsn.mp-t.mallcoo.cn | pmsn.mp.mallcoo.cn | 权限管理系统 |
| `VITE_APP_LOGOUT_URL` | passport.mp-t.mallcoo.cn | passport.mp.mallcoo.cn | SSO 登录/登出 |
| `VITE_APP_BI_URL` | bi.mp-t.mallcoo.cn | bi.mp.mallcoo.cn | BI 分析服务 |
| `VITE_APP_USER` | user.mp-t.mallcoo.cn | user.mp.mallcoo.cn | 用户服务 |

开发/测试共享 `-t` 子域名，生产去掉 `-t`。

> Sources: [`.env.development`](.env.development), [`.env.test`](.env.test), [`.env.production`](.env.production)

## 7 Dev Server Proxy

| Path | Target | Purpose |
|------|--------|---------|
| `/a/basic/` | `VITE_APP_LOCAL` | 宿主应用（微前端） |
| `/api/pmsn/` | `VITE_APP_LOCAL` | 权限/用户 API |
| `/api/` | `VITE_APP_LOCAL` | 业务 API |
| `/res1/` | `VITE_APP_MPRES` | 静态资源（URL 重写） |

> Sources: [`vite.config.ts`](vite.config.ts) (server.proxy)

## 8 Path Aliases

| Alias | Path | Usage |
|-------|------|-------|
| `@` | `src/` | 通用导入 |
| `@r` | `src/router/` | 路由导入 |
| `@s` | `src/store/` | Store 导入 |
| `@a` | `src/apis/` | API 导入 |
| `@u` | `src/utils/` | 工具导入 |

> Sources: [`vite.config.ts`](vite.config.ts) (resolve.alias), [`tsconfig.app.json`](tsconfig.app.json) (compilerOptions.paths)

## 9 Tech Stack

| Category | Technology | Version |
|----------|-----------|---------|
| Framework | Vue 3 (Composition API) | 3.5 |
| Language | TypeScript | 5.9 |
| Build | Vite | 7 |
| UI Library | Element Plus | 2.11 |
| State Management | Pinia | 3.0 |
| Router | Vue Router | 4.6 |
| HTTP Client | Axios (via remoteApp/JDHttp) | 1.13 |
| Micro-Frontend | @originjs/vite-plugin-federation | 1.4 |
| Date Utils | dayjs | 1.11 |
| Code Highlight | prismjs | 1.30 |

> Sources: [`package.json`](package.json) (dependencies)

## 10 Deployment

在发布系统中构建和部署，不在本地构建：

- 发布系统: [pub2.mallcoo.cn/a/app](http://pub2.mallcoo.cn/a/app)
- 构建时选择对应模式（test / simulation / production）
- 部署后通过 `https://mp-t.mallcoo.cn/a/riskcontrol/`（测试）或 `https://mp.mallcoo.cn/a/riskcontrol/`（正式）访问