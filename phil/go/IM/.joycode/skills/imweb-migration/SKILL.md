---
name: imweb-migration
description: |
  将 TangSengDaoDaoWeb 逐步迁移到新技术栈（React 19）到 imweb/ 目录中。当用户需要：
  (1) 迁移 Web 项目到 imweb/ monorepo
  (2) 创建新的 IM Web packages 或 apps
  (3) 使用 React 19 开发 IM 功能
  (4) 规划渐进式迁移策略
  (5) 理解 imweb 项目结构或 pnpm workspace 配置
  请使用此 skill。
metadata:
  short-description: IM Web 技术栈迁移助手
---

# IM Web 迁移 Skill

## 项目概览

### 目录结构

```
/Users/litian.phil/phil/go/IM/
├── .source/TangSengDaoDaoWeb/  # 源项目（待迁移）
├── imweb/                       # 目标项目（React 19 + pnpm workspace）
│   ├── apps/                    # 应用层
│   │   └── web/                 # 主 Web 应用
│   │       ├── src/
│   │       │   ├── app.css
│   │       │   ├── App.tsx
│   │       │   ├── main.tsx
│   │       │   └── pages/
│   │       ├── index.html
│   │       ├── package.json
│   │       ├── vite.config.ts
│   │       └── tsconfig.json
│   ├── packages/                # 共享包（待创建）
│   ├── pnpm-workspace.yaml      # workspace 配置
│   ├── package.json
│   └── tsconfig.json
```

### 技术栈

- **React**: 19.x（使用最新特性）
- **构建工具**: Vite 5.x
- **包管理**: pnpm 8.x（workspace 模式）
- **语言**: TypeScript 5.x
- **状态管理**: 待规划
- **路由**: 待规划

## 迁移策略

### 阶段一：基础设施搭建

1. 完善 imweb/apps/web 的基础结构
2. 配置必要的共享 packages
3. 建立开发环境

### 阶段二：核心模块迁移

按优先级迁移（建议顺序）：
1. **UI 组件库** (`packages/ui`) - 基础组件
2. **工具函数** (`packages/utils`) - 通用工具
3. **类型定义** (`packages/types`) - 共享类型
4. **Hooks** (`packages/hooks`) - 业务 hooks
5. **业务组件** - 聊天相关组件
6. **页面组件** - 各功能页面

### 阶段三：功能模块

- 登录/注册
- 通讯录
- 聊天列表
- 聊天详情
- 消息类型（文本、图片、语音、视频等）
- 群组功能
- 设置页面

## 开发规范

### Package 命名

```
@imweb/ui        # UI 组件库
@imweb/utils     # 工具函数
@imweb/types     # 类型定义
@imweb/hooks     # 自定义 Hooks
@imweb/utils     # 工具函数
@imweb/sdk       # IM SDK 封装
```

### 代码规范

- 使用 React 19 新特性（如 use() hook、ref 作为 prop）
- 组件使用函数式组件 + TypeScript
- 样式方案待确定（CSS Modules / Tailwind / CSS-in-JS）
- 使用 ESLint + TypeScript 进行代码检查

### 命名规范

- **组件命名**: 原来叫 WK 的组件统一改成 IM 开头（如 `WKMessage` → `IMMessage`、`WKChat` → `IMChat`）
- **Package 命名**: 所有 Package 使用 `@imweb/` 前缀（如 `@imweb/ui`、`@imweb/core`）
- **类型命名**: 使用统一的类型前缀（如 `IMUser`、`IMChannel`、`IMMessage`）

## 工作流程

### 创建新的 Package

1. 在 `imweb/packages/` 下创建目录
2. 创建 `package.json`（命名格式：`@imweb/<package-name>`）
3. 创建 `tsconfig.json`
4. 在根目录 `package.json` 的 `devDependencies` 添加 workspace 引用
5. 导出模块到 `packages/index.ts`（可选）

### 创建新的 App

1. 在 `imweb/apps/` 下创建目录
2. 创建 `package.json`
3. 配置 `vite.config.ts`
4. 创建入口文件

### 开发调试

```bash
# 进入项目目录
cd /Users/litian.phil/phil/go/IM/imweb

# 安装依赖
pnpm install

# 启动开发服务器
pnpm dev

# 构建生产版本
pnpm build

# 类型检查
pnpm typecheck
```

## 参考资源

- **唐僧叨叨 Web 端源码**: `.source/TangSengDaoDaoWeb/`
- **pnpm workspace 配置**: `imweb/pnpm-workspace.yaml`
- **WuKongIM SDK**: `.source/WuKongIMJSSDK/`
- **已有 imweb Web 应用**: `imweb/apps/web/`