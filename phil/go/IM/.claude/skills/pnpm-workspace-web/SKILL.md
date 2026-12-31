---
name: pnpm-workspace-web
description: >
  pnpm workspace IM Web 项目规划助手。当用户需要创建一个新的 IM Web 项目、使用 pnpm workspace 管理多个 packages、或者规划 monorepo 项目结构时使用此 skill。适用于从零开始搭建 IM 前端项目、设计 packages 划分、设计 apps 结构、配置 pnpm workspace 等场景。
metadata:
  short-description: pnpm workspace IM Web 项目规划助手
---

# pnpm-workspace-web Skill

## 项目定位

本 skill 用于规划和创建基于 **pnpm workspace** 的 IM Web 项目（Monorepo），参考 TangSengDaoDaoWeb 的架构设计，去除非必要配置，提供一个精简、高效的 IM 前端项目结构。

**目标：** 创建一个开箱即用、结构清晰、易于维护的 IM Web Monorepo 项目。

## 技术栈

- **包管理器：** pnpm 8.x
- **构建工具：** Vite 5.x
- **前端框架：** React 19.x
- **类型系统：** TypeScript 5.x
- **状态管理：** Zustand / Context
- **UI 组件：** 可选的组件库
- **IM SDK：** WuKongIM JS SDK

## 项目结构

```
imweb/
├── apps/
│   └── web/                      # 主应用
│       ├── src/
│       │   ├── main.tsx          # React DOM 入口
│       │   ├── App.tsx           # 根组件
│       │   └── pages/            # 页面组件
│       ├── public/              # 公共静态资源
│       │   ├── emoji/           # 表情包
│       │   └── audio/           # 音频文件
│       ├── index.html
│       ├── vite.config.ts
│       └── package.json
├── packages/
│   ├── tsconfig/                 # 共享 TypeScript 配置
│   │   ├── base.json             # 基础配置
│   │   ├── react.json            # React 配置
│   │   ├── nextjs.json           # Next.js 配置（可选）
│   │   └── package.json
│   ├── eslint-config-custom/     # 共享 ESLint 配置
│   │   ├── index.js
│   │   └── package.json
│   ├── imcore/                   # IM 核心包
│   │   ├── src/
│   │   │   ├── App.tsx           # WKApp 全局应用实例
│   │   │   ├── App.css
│   │   │   ├── EndpointCommon.tsx # 端点扩展
│   │   │   ├── Components/       # UI 组件
│   │   │   │   ├── Avatar/       # 头像组件
│   │   │   │   ├── ChannelAvatar/    # 频道头像
│   │   │   │   ├── ChannelSetting/   # 频道设置
│   │   │   │   ├── ChannelQRCode/    # 频道二维码
│   │   │   │   ├── Checkbox/         # 复选框
│   │   │   │   ├── ContextMenus/      # 右键菜单
│   │   │   │   ├── Conversation/      # 会话列表
│   │   │   │   ├── ConversationList/   # 会话列表
│   │   │   │   ├── ConversationSelect/ # 会话选择
│   │   │   │   ├── EmojiToolbar/      # 表情工具栏
│   │   │   │   ├── FriendApply/        # 好友申请
│   │   │   │   ├── GlobalSearch/       # 全局搜索
│   │   │   │   ├── IconClick/          # 图标点击
│   │   │   │   ├── IconListItem/       # 图标列表项
│   │   │   │   ├── ImageToolbar/       # 图片工具栏
│   │   │   │   ├── IndexTable/         # 索引表格
│   │   │   │   ├── InputEdit/          # 输入编辑
│   │   │   │   ├── ListItem/           # 列表项
│   │   │   │   ├── ListItemAvatar/     # 带头像列表项
│   │   │   │   ├── MeInfo/             # 我的信息
│   │   │   │   ├── MergeforwardMessageList/ # 合并转发列表
│   │   │   │   ├── MessageInput/        # 消息输入框
│   │   │   │   ├── PopupMenus/          # 弹出菜单
│   │   │   │   ├── QRCodeMy/            # 我的二维码
│   │   │   │   ├── RoutePage/          # 路由页面
│   │   │   │   ├── Search/             # 搜索组件
│   │   │   │   ├── Sections/           # 分区组件
│   │   │   │   ├── SexSelect/           # 性别选择
│   │   │   │   ├── SmallTableEdit/     # 小表格编辑
│   │   │   │   ├── Subscribers/         # 订阅者/成员
│   │   │   │   ├── Table/               # 表格组件
│   │   │   │   ├── UserInfo/           # 用户信息
│   │   │   │   ├── UserSelect/         # 用户选择
│   │   │   │   ├── WaveCanvas/         # 波形画布
│   │   │   │   ├── WKAvatar/           # WK头像
│   │   │   │   ├── WKAvatarEditor/     # 头像编辑
│   │   │   │   ├── WKBase/             # 基础上下文
│   │   │   │   ├── WKLayout/           # 布局组件
│   │   │   │   ├── WKNavHeader/        # 导航头部
│   │   │   │   ├── WKViewQueue/        # 视图队列
│   │   │   │   └── WKViewQueueHeader/  # 视图队列头部
│   │   │   ├── Messages/               # 消息类型渲染
│   │   │   │   ├── Base/               # 消息基础布局
│   │   │   │   ├── Text/               # 文本消息
│   │   │   │   ├── Image/              # 图片消息
│   │   │   │   ├── Voice/              # 语音消息
│   │   │   │   ├── Video/              # 视频消息
│   │   │   │   ├── Gif/                # GIF消息
│   │   │   │   ├── Card/               # 名片消息
│   │   │   │   ├── Location/           # 位置消息
│   │   │   │   ├── Mergeforward/       # 合并转发
│   │   │   │   ├── LottieSticker/      # 动图贴纸
│   │   │   │   ├── Screenshot/         # 截图消息
│   │   │   │   ├── System/             # 系统消息
│   │   │   │   ├── Revoke/             # 撤回消息
│   │   │   │   ├── Flame/               # 阅后即焚
│   │   │   │   ├── SignalMessage/       # 端对端加密
│   │   │   │   ├── Typing/              # 输入中
│   │   │   │   ├── Time/                # 时间分割线
│   │   │   │   ├── HistorySplit/       # 历史分割线
│   │   │   │   ├── ApproveGroupMember/  # 审批群成员
│   │   │   │   ├── JoinOrganization/    # 加入组织
│   │   │   │   ├── Unknown/            # 未知消息
│   │   │   │   ├── Unsupport/           # 不支持的消息
│   │   │   │   └── MessageCell.tsx     # 消息单元格
│   │   │   ├── Service/                 # 服务层
│   │   │   │   ├── APIClient.ts        # API 客户端
│   │   │   │   ├── ChannelSetting.ts   # 频道设置服务
│   │   │   │   ├── Const.ts            # 常量定义
│   │   │   │   ├── Context.ts          # 上下文
│   │   │   │   ├── Convert.ts          # 数据转换
│   │   │   │   ├── EmojiService.ts     # 表情服务
│   │   │   │   ├── Menus.ts            # 菜单管理
│   │   │   │   ├── MessageManager.tsx  # 消息管理
│   │   │   │   ├── Module.ts           # 模块接口
│   │   │   │   ├── Model.tsx           # 数据模型
│   │   │   │   ├── Provider.tsx       # Provider
│   │   │   │   ├── Route.tsx          # 路由管理
│   │   │   │   ├── Section.tsx         # 分区管理
│   │   │   │   ├── StorageService.tsx  # 本地存储
│   │   │   │   ├── TypingManager.tsx   # 输入状态管理
│   │   │   │   ├── ProhibitwordsService.ts # 敏感词服务
│   │   │   │   └── DataSource/         # 数据源
│   │   │   │       ├── DataProvider.ts
│   │   │   │       └── DataSource.ts
│   │   │   ├── Utils/                   # 工具函数
│   │   │   │   ├── const.ts            # 常量
│   │   │   │   ├── time.ts             # 时间处理
│   │   │   │   ├── filehelper.ts       # 文件助手
│   │   │   │   ├── pinYin.ts           # 拼音
│   │   │   │   ├── search.ts           # 搜索
│   │   │   │   ├── t2s.ts              # 简繁转换
│   │   │   │   ├── NotificationUtil.ts # 通知工具
│   │   │   │   └── extends/            # 文件扩展名图标
│   │   │   ├── Pages/                   # 页面组件
│   │   │   │   └── Chat/                # 聊天页面
│   │   │   │       ├── index.tsx
│   │   │   │       ├── index.css
│   │   │   │       ├── vm.ts
│   │   │   │       └── assets/
│   │   │   └── index.ts                 # 导出入口
│   │   └── package.json
│   ├── imlogin/                    # 登录模块（可选）
│   │   ├── src/
│   │   │   └── module.tsx
│   │   └── package.json
│   ├── imcontacts/                 # 通讯录模块（可选）
│   │   ├── src/
│   │   │   ├── Blacklist/
│   │   │   ├── Contacts/
│   │   │   ├── FriendAdd/
│   │   │   ├── GroupSave/
│   │   │   ├── NewFriend/
│   │   │   ├── Organizational/
│   │   │   └── module.tsx
│   │   └── package.json
│   └── imdatasource/               # 数据源模块（可选）
│       ├── src/
│       │   └── datasource.ts
│       └── package.json
├── pnpm-workspace.yaml
├── package.json
├── .gitignore
├── .eslintrc.js
├── tsconfig.json
└── README.md
```

## 核心文件配置

### 1. pnpm-workspace.yaml

```yaml
packages:
  - 'apps/*'
  - 'packages/*'
```

### 2. 根 package.json

```json
{
  "name": "imweb",
  "version": "1.0.0",
  "private": true,
  "type": "module",
  "scripts": {
    "dev": "pnpm -r --parallel run dev",
    "build": "pnpm -r run build",
    "preview": "pnpm --filter web preview",
    "lint": "pnpm -r run lint",
    "clean": "pnpm -r run clean && rm -rf node_modules",
    "typecheck": "pnpm -r run typecheck"
  },
  "devDependencies": {
    "@types/node": "^20.10.0",
    "@types/react": "^18.2.0",
    "@types/react-dom": "^18.2.0",
    "eslint": "^8.55.0",
    "eslint-config-custom": "*",
    "typescript": "^5.3.0",
    "vite": "^5.0.0"
  },
  "engines": {
    "node": ">=18.0.0",
    "pnpm": ">=8.0.0"
  }
}
```

### 3. apps/web/package.json

```json
{
  "name": "web",
  "version": "1.0.0",
  "private": true,
  "type": "module",
  "scripts": {
    "dev": "vite",
    "build": "tsc && vite build",
    "preview": "vite preview",
    "lint": "eslint src --ext ts,tsx",
    "clean": "rm -rf dist"
  },
  "dependencies": {
    "react": "^18.2.0",
    "react-dom": "^18.2.0",
    "imcore": "*"
  },
  "devDependencies": {
    "@vitejs/plugin-react": "^4.2.0",
    "typescript": "^5.3.0",
    "vite": "^5.0.0",
    "eslint": "^8.55.0",
    "eslint-config-custom": "*"
  }
}
```

### 4. apps/web/vite.config.ts

```typescript
import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react()],
  server: {
    port: 3000,
    proxy: {
      '/api': {
        target: 'http://localhost:8080',
        changeOrigin: true
      }
    }
  },
  build: {
    outDir: 'dist'
  },
  resolve: {
    alias: {
      '@': '/src'
    }
  }
})
```

### 5. packages/imcore/package.json

```json
{
  "name": "imcore",
  "version": "1.0.0",
  "type": "module",
  "main": "./src/index.ts",
  "types": "./src/index.ts",
  "scripts": {
    "build": "tsc --noEmit",
    "lint": "eslint src --ext ts,tsx",
    "clean": "rm -rf dist"
  },
  "dependencies": {
    "zustand": "^4.4.0"
  },
  "peerDependencies": {
    "react": "^18.2.0",
    "react-dom": "^18.2.0"
  }
}
```

### 6. packages/tsconfig/base.json

```json
{
  "compilerOptions": {
    "composite": false,
    "declaration": true,
    "declarationMap": true,
    "esModuleInterop": true,
    "forceConsistentCasingInFileNames": true,
    "inline": false,
    "isolatedModules": true,
    "moduleResolution": "bundler",
    "noEmit": true,
    "resolveJsonModule": true,
    "skipLibCheck": true,
    "strict": true,
    "target": "ES2020",
    "lib": ["ES2020", "DOM", "DOM.Iterable"]
  }
}
```

### 7. packages/tsconfig/react.json

```json
{
  "extends": "./base.json",
  "compilerOptions": {
    "jsx": "react-jsx",
    "module": "ESNext",
    "moduleResolution": "bundler",
    "types": ["vite/client"]
  }
}
```

### 8. packages/eslint-config-custom/index.js

```javascript
module.exports = {
  root: true,
  extends: ['eslint:recommended', 'plugin:react/recommended', 'plugin:react-hooks/recommended'],
  plugins: ['react-refresh'],
  rules: {
    'react-refresh/only-export-components': ['warn', { allowConstantExport: true }],
    'react/react-in-jsx-scope': 'off'
  },
  env: {
    browser: true,
    es2020: true
  }
}
```

## packages 划分建议

### 方式一：单一 imcore 包（推荐起步）

```
packages/
├── tsconfig/
├── eslint-config-custom/
└── imcore/                    # 核心包
```

### 方式二：多包拆分（适合大型项目）

```
packages/
├── tsconfig/
├── eslint-config-custom/
├── ui/                        # 纯 UI 组件库
├── core/                      # 核心逻辑
├── hooks/                     # 自定义 Hooks
└── utils/                     # 工具函数
```

## 开发流程

### 1. 初始化项目

```bash
mkdir imweb && cd imweb

# 创建 pnpm-workspace.yaml
echo 'packages:
  - "apps/*"
  - "packages/*"' > pnpm-workspace.yaml

# 创建目录结构
mkdir -p apps/web/src/apps/web/public apps/web/public/emoji apps/web/public/audio
mkdir -p packages/imcore/src/Components packages/imcore/src/Messages
mkdir -p packages/imcore/src/Services packages/imcore/src/Utils packages/imcore/src/types
mkdir -p packages/tsconfig packages/eslint-config-custom
```

### 2. 安装依赖

```bash
# 全局安装 pnpm
npm install -g pnpm

# 安装根目录依赖
pnpm install
```

### 3. 开发命令

```bash
# 启动开发模式
pnpm dev

# 构建所有包
pnpm build

# 类型检查
pnpm typecheck
```

## 与 TangSengDaoDaoWeb 对比

| 项目 | TangSengDaoDaoWeb | imweb |
|------|-------------------|-------|
| 包管理器 | Yarn + Turbo | pnpm |
| 构建工具 | Webpack | Vite |
| Electron | 支持 | 可按需添加 |
| Docker | 有 | 无 |
| Nginx | 有 | 无 |
| docs 目录 | 有 | 无 |
| Tauri | 支持 | 可按需添加 |

## 注意事项

1. **pnpm workspace**：子包之间通过 `workspace:*` 协议相互引用
2. **类型导出**：确保 `packages/*/src/index.ts` 作为包的主入口
3. **依赖共享**：公共依赖建议提升到根 package.json
4. **构建顺序**：如果 packages 之间有依赖关系，确保构建顺序正确