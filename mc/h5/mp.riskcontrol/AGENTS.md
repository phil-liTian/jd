# 风控中心 Agent Guide

> AI 辅助开发入口。本文件是导航地图，细节见链接文档。

## 1 Quick Start

- [架构概览](docs/ARCHITECTURE.md) — 系统设计、分层、数据流、微前端集成
- [开发指南](docs/DEVELOPMENT.md) — 环境搭建、构建、命令、环境变量
- [代码规范](docs/QUALITY.md) — ESLint、Prettier、提交规范、团队编码约定

## 2 Architecture

| Section | Document | Description |
|---------|----------|-------------|
| 2.1 | [System Architecture](docs/ARCHITECTURE.md) | 分层、依赖图、启动流程、路由守卫、关键数据流 |
| 2.2 | 策略编排 | `views/strategy/` — 策略 CRUD + 规则组编辑（AND/OR 逻辑树） |
| 2.3 | 处置事件 | `views/dispositionResult/` — 事件列表 + 风险评分 + 黑白名单操作 |
| 2.4 | 名单管理 | `views/accessList/` — 黑名单/白名单/拦截 Tab 管理 |
| 2.5 | 外部风控 | `views/externalCallRule/` — 外部调用规则 CRUD |
| 2.6 | 操作日志 | `views/operationLog/` — 日志列表 + 详情对比弹窗 |
| 2.7 | 基础配置 | `views/basicConfig/` — 项目级配置（平台策略开关、敏感度） |

## 3 API & References

| Section | Document | Description |
|---------|----------|-------------|
| 3.1 | API 约定 | `src/apis/` — defHttp 封装、响应格式、标准/CRM 双格式 |
| 3.2 | 权限系统 | `src/utils/checkPermission.ts` — AND/OR 校验、siteId 过滤、appId 层级 |
| 3.3 | 微前端集成 | Module Federation consumer、remoteApp 宿主、共享依赖 |

## 4 Quality & Standards

| Section | Document | Description |
|---------|----------|-------------|
| 4.1 | [Code Quality](docs/QUALITY.md) | ESLint、Prettier、提交规范、.joycode 团队规范 |
| 4.2 | 代码规范 | 参见 `.joycode/rules/` 下 5 份规范文件（Vue/JS/CSS/HTML/团队） |

## 5 Development

```bash
npm run dev            # 开发服务器 (f.mp-t.mallcoo.cn, HTTPS)
npm run build:test     # 测试环境构建
npm run build:product  # 生产环境构建
npm run format         # Prettier 格式化
npm run lint           # ESLint 检查
npm run commit         # 交互式提交（pa CLI）
```

详见 [Development Setup](docs/DEVELOPMENT.md)。

## 6 Key Directories

| Directory | Layer | Purpose |
|-----------|-------|---------|
| `src/types/` | L0 | TypeScript 类型声明、微前端模块 ambient 声明 |
| `src/constant/` | L0 | 应用常量（MenuIdentify, AppId） |
| `src/utils/` | L1 | 工具函数（auth, config, permission, 指令, metricDataTransform） |
| `src/apis/` | L1 | API 封装（risk, userriskcontrol, auth），重导出 defHttp |
| `src/store/` | L2 | Pinia stores（user: 权限/菜单/用户, app: 占位） |
| `src/router/` | L3 | 路由配置、自动发现、守卫 |
| `src/components/` | L3 | 共享组件（Pagination, RiskDetailPop） |
| `src/layout/` | L3 | 布局壳（包裹 mp-layout 微前端组件） |
| `src/views/` | L4 | 业务页面（每个模块含 index.vue + page.ts） |
| `build/` | — | Vite 插件（auto-import, federation, html, info） |
| `mock/` | — | Mock 数据（仅 demo） |

> Sources: [`src/main.ts:1-41`](src/main.ts), [`src/constant/index.ts:1-8`](src/constant/index.ts), [`src/apis/index.ts:1-3`](src/apis/index.ts)

---

**Note**: This file is a navigation map (~60 lines). Details live in linked documents.