# Packages 模块分析文档

## 概述

`packages` 目录是唐僧叨叨 Web 项目的 monorepo 共享包目录，采用了 Turborepo 进行多包管理。

---

## 包结构

### 1. eslint-config-custom

ESLint 代码规范配置包。

| 属性 | 值 |
|------|-----|
| 名称 | `eslint-config-custom` |
| 主文件 | `index.js` |
| 依赖 | `@typescript-eslint/parser`, `eslint-config-next`, `eslint-config-prettier`, `eslint-config-turbo`, `eslint-plugin-react` |

**包含文件：**
- `index.js` - ESLint 配置文件

---

### 2. tsconfig

TypeScript 编译配置包，提供预设的 tsconfig 配置。

| 属性 | 值 |
|------|-----|
| 名称 | `tsconfig` |
| 主文件 | `base.json` |
| 类型 | 私有包 (`private: true`) |

**包含文件：**
- `base.json` - 基础 TypeScript 配置
- `nextjs.json` - Next.js 项目配置
- `react-library.json` - React 库项目配置

---

### 3. tsdaodaobase

核心 UI 组件库，是最重要的共享包。

| 属性 | 值 |
|------|-----|
| 名称 | `@tsdaodao/base` |
| 主文件 | `src/index.tsx` |
| 技术栈 | React 17, TypeScript |
| UI 框架 | `@douyinfe/semi-ui` |

**主要依赖：**
- **通讯**: `wukongimjssdk` (悟空IM SDK)
- **UI组件**: `@douyinfe/semi-ui` (字节跳动Semi Design)
- **动画**: `@lottiefiles/lottie-player`, `animate.css`
- **输入**: `react-mentions` (@提及)
- **媒体**: `benz-amr-recorder` (音频录制)
- **其他**: `axios`, `qrcode.react`, `react-viewer`, `react-scroll` 等

#### 组件目录结构 (`src/Components/`)

| 组件名称 | 说明 |
|----------|------|
| `ChannelAvatar` | 频道头像组件 |
| `ChannelQRCode` | 频道二维码组件 |
| `ChannelSetting` | 频道设置面板 |
| `Checkbox` | 自定义复选框 |
| `ContextMenus` | 右键上下文菜单 |
| `Conversation` | 核心聊天会话组件 |
| `ConversationList` | 会话列表组件 |
| `ConversationSelect` | 会话选择组件 |
| `EmojiToolbar` | 表情选择工具栏 |
| `FriendApply` | 好友申请组件 |
| `GlobalSearch` | 全局搜索组件 |
| `IconClick` | 图标点击组件 |
| `IconListItem` | 图标列表项 |
| `ImageToolbar` | 图片工具栏 |
| `IndexTable` | 索引表格组件 |
| `InputEdit` | 输入编辑组件 |
| `ListItem` | 列表项组件 |
| `ListItemAvatar` | 带头像的列表项 |
| `MeInfo` | 用户信息组件 |
| `MergeforwardMessageList` | 合并转发消息列表 |
| `MessageInput` | 消息输入框组件 |
| `PopupMenus` | 弹出菜单组件 |
| `QRCodeMy` | 我的二维码组件 |
| `RoutePage` | 路由页面组件 |
| `Search` | 搜索组件 |
| `Sections` | 分区组件 |
| `SexSelect` | 性别选择组件 |
| `SmallTableEdit` | 小型表格编辑组件 |
| `Subscribers` | 订阅者/成员组件 |
| `Table` | 表格组件 |
| `UserInfo` | 用户信息组件 |
| `UserSelect` | 用户选择组件 |
| `WaveCanvas` | 波形画布组件 |
| `WKAvatar` | 悟空头像组件 |
| `WKAvatarEditor` | 头像编辑器 |
| `WKBase` | 基础布局组件 |
| `WKLayout` | 布局组件 |
| `WKNavHeader` | 导航头部组件 |
| `WKViewQueue` | 视图队列组件 |
| `WKViewQueueHeader` | 视图队列头部组件 |

#### 核心页面 (`src/Pages/`)

| 页面 | 说明 |
|------|------|
| `Chat/` | 聊天页面 |

#### 其他目录

| 目录 | 说明 |
|------|------|
| `Messages/` | 消息类型组件（如 `ApproveGroupMember`） |

---

## 技术架构

```
┌─────────────────────────────────────────────────┐
│                   apps/web                       │
│              (主应用 - Next.js)                  │
└─────────────────────┬───────────────────────────┘
                      │ 引用
┌─────────────────────▼───────────────────────────┐
│              packages/                           │
│  ┌─────────────────────────────────────────┐    │
│  │           tsdaodaobase (@tsdaodao/base)  │    │
│  │  ├── Components/ (44个UI组件)            │    │
│  │  ├── Pages/ (Chat等页面)                 │    │
│  │  └── Messages/ (消息类型组件)            │    │
│  └─────────────────────────────────────────┘    │
│  ┌────────────────┐  ┌────────────────┐        │
│  │eslint-config   │  │    tsconfig    │        │
│  │  -custom       │  │  (基础配置)     │        │
│  └────────────────┘  └────────────────┘        │
└─────────────────────────────────────────────────┘
```

---

## 包管理

- **工具**: Turborepo
- **包管理器**: Yarn
- **Monorepo根配置**: `turbo.json`

---

## 备注

1. `tsdaodaobase` 是核心共享库，封装了聊天的核心UI组件和业务逻辑
2. 使用悟空IM SDK 作为即时通讯能力
3. 组件采用 MVVM 模式（部分组件有独立的 `vm.ts` 文件）
4. 样式使用 CSS Modules + 传统 CSS 混合方式