# TangSengDaoDaoWeb — 唐僧叨叨 PC/Web 端

**TangSengDaoDaoWeb** 是 [唐僧叨叨（TangSengDaoDao）](https://github.com/TangSengDaoDao/TangSengDaoDaoWeb) 即时通讯系统的 PC/Web 前端项目，基于 **Turborepo Monorepo** 架构，支持 **Web 浏览器**、**Electron 桌面端**（Mac/Windows/Linux）和 **Tauri** 三种运行环境。

---

## 项目架构概览

```mermaid
graph TB
    subgraph "Monorepo Root (TangSengDaoDaoWeb)"
        ROOT_PKG[package.json<br/>Turborepo 调度]
        TURBO[turbo.json]
    end

    subgraph "apps/web — 主应用入口"
        WEB_INDEX[index.tsx<br/>环境检测 + 模块注册 + App 启动]
        WEB_APP[App/index.tsx<br/>菜单注册 + 路由注册]
        WEB_LAYOUT[Layout/index.tsx<br/>登录态判断 + WKBase 容器]
        WEB_MAIN[Pages/Main/index.tsx<br/>WKLayout 三栏布局]
        WEB_ELECTRON[src-election/<br/>Electron 主进程 + 预加载脚本]
        WEB_TAURI[Tauri API 集成<br/>更新检查/系统通知]
    end

    subgraph "packages — 共享模块"
        BASE[@tsdaodao/base<br/>UI 基座 + 消息渲染 + SDK 桥接]
        LOGIN[@tsdaodao/login<br/>登录认证模块]
        CONTACTS[@tsdaodao/contacts<br/>通讯录模块]
        DATASOURCE[@tsdaodao/datasource<br/>数据源实现]
        ESLINT[eslint-config-custom]
        TS[tsconfig]
    end

    subgraph "External"
        WUKONG[wukongimjssdk<br/>WuKongIM JS SDK]
        API[TangSengDaoDaoServer<br/>业务后端 API]
        IM_SERVER[WuKongIM Server<br/>IM 长连接服务]
    end

    ROOT_PKG -->|yarn workspaces| WEB_INDEX
    ROOT_PKG --> BASE
    ROOT_PKG --> LOGIN
    ROOT_PKG --> CONTACTS
    ROOT_PKG --> DATASOURCE

    WEB_INDEX -->|imports| BASE
    WEB_INDEX -->|imports| LOGIN
    WEB_INDEX -->|imports| CONTACTS
    WEB_INDEX -->|imports| DATASOURCE
    WEB_INDEX --> WEB_APP
    WEB_APP --> WEB_LAYOUT
    WEB_LAYOUT -->|登录后| WEB_MAIN

    BASE --> WUKONG
    DATASOURCE --> API
    WUKONG --> IM_SERVER
```

---

## 技术栈

| 技术 | 版本 | 用途 |
|------|------|------|
| React | 17.0.2 | UI 框架 |
| TypeScript | 5.x | 类型系统 |
| Turborepo | 2.x | Monorepo 构建调度 |
| Yarn Workspaces | 1.22.19 | 包管理 |
| Webpack | 5.x | 模块打包 (react-scripts) |
| Semi Design | 2.24.2 | UI 组件库 |
| Electron | 26.0.0 | 桌面应用框架 |
| Tauri | 1.5.x | 轻量桌面应用框架 |
| WuKongIM JS SDK | 1.2.x | IM 通讯引擎 |

---

## Monorepo 目录结构

```
TangSengDaoDaoWeb/
├── apps/
│   └── web/                          # 主应用（Web + Electron + Tauri）
│       ├── src/
│       │   ├── index.tsx             # 入口：环境检测、API配置、模块注册、启动
│       │   ├── App/
│       │   │   └── index.tsx         # 注册菜单（会话/通讯录）和路由
│       │   ├── Layout/
│       │   │   └── index.tsx         # 布局：登录态检查 → Login页面 或 Main页面
│       │   ├── Pages/
│       │   │   └── Main/
│       │   │       ├── index.tsx     # 主页面：WKLayout 三栏布局
│       │   │       ├── vm.ts         # MainVM：菜单状态、版本更新、设置面板
│       │   │       └── tab_normal_screen.tsx  # 左侧导航栏 UI
│       │   └── ...
│       ├── src-election/             # Electron 主进程代码
│       ├── public/                   # 静态资源（Emoji、音频等）
│       └── package.json              # 应用级依赖
│
├── packages/
│   ├── tsdaodaobase/                 # @tsdaodao/base — 核心基础包
│   │   ├── src/Components/           # 通用 UI 组件（Conversation、MessageInput 等）
│   │   ├── src/Messages/             # 消息渲染组件（文本/图片/语音/视频等）
│   │   ├── src/Pages/                # 页面级组件（ChatPage）
│   │   ├── src/Service/              # 服务层（WKApp、路由、菜单、数据源抽象）
│   │   └── package.json
│   │
│   ├── tsdaodaologin/                # @tsdaodao/login — 登录模块
│   │   └── src/index.tsx             # LoginModule：注册登录路由、登录页面组件
│   │
│   ├── tsdaodaocontacts/             # @tsdaodao/contacts — 通讯录模块
│   │   └── src/index.tsx             # ContactsModule：注册通讯录路由、联系人列表
│   │
│   ├── tsdaodaodatasource/           # @tsdaodao/datasource — 数据源模块
│   │   └── src/index.tsx             # DataSourceModule：实现 HTTP API 数据源
│   │
│   ├── eslint-config-custom/         # 共享 ESLint 配置
│   └── tsconfig/                     # 共享 TypeScript 配置
│
├── package.json                      # 根 package.json：workspaces + scripts
├── turbo.json                        # Turborepo 管线和缓存配置
├── Dockerfile                        # Docker 生产镜像构建
└── nginx.conf.template               # Nginx 静态资源服务配置
```

---

## 核心运行流程

### 1. 应用初始化流程

```mermaid
graph LR
    A[浏览器/ Electron / Tauri 启动] --> B[index.tsx]
    B --> C{环境检测}
    C -->|__TAURI_IPC__| D[Tauri 模式]
    C -->|__POWERED_ELECTRON__| E[Electron 模式]
    C -->|development| F[开发模式]
    C -->|production| G[生产模式]
    D --> H[配置 API 地址]
    E --> H
    F --> H
    G --> H
    H --> I[配置 tokenCallback]
    I --> J[加载登录信息 loginInfo.load]
    J --> K[注册模块]
    K --> L[WKApp.shared.startup]
    L --> M[渲染 React App]
```

### 2. 模块注册机制（插件化架构）

```mermaid
graph TB
    subgraph "index.tsx - 模块注册顺序"
        R1["BaseModule()<br/>注册聊天页面、消息类型、端点"]
        R2["DataSourceModule()<br/>注册 HTTP 数据源实现"]
        R3["LoginModule()<br/>注册登录页面、登录路由 /login"]
        R4["ContactsModule()<br/>注册通讯录页面、路由 /contacts"]
    end

    R1 --> R2 --> R3 --> R4

    R1 -->|extends| BASE["@tsdaodao/base<br/>提供 ModuleManager + EndpointManager"]
    R3 -->|route.register| LOGIN_PAGE["/login 登录页"]
    R4 -->|route.register| CONTACTS_PAGE["/contacts 通讯录"]
```

### 3. 页面路由与布局层级

```mermaid
graph TB
    subgraph "Layout/index.tsx"
        L1{是否已登录?}
        L1 -->|否| LOGIN["渲染 /login 登录页"]
        L1 -->|是| BASE["<WKBase> 基础容器"]
    end

    subgraph "WKBase (@tsdaodao/base)"
        BASE --> WK0["提供全局弹窗/Toast/上下文"]
    end

    subgraph "Pages/Main/index.tsx"
        WK0 --> LAYOUT["<WKLayout> 三栏布局"]
        LAYOUT --> LEFT["左侧 Sidebar<br/>TabNormalScreen：头像 + 菜单 + 设置"]
        LAYOUT --> MID["中间 ContentLeft<br/>根据 currentMenus 切换页面"]
        LAYOUT --> RIGHT["右侧 ContentRight<br/>聊天内容 / 页面栈"]
    end

    subgraph "App/index.tsx - 注册的菜单"
        MENU1["chat (/)
        会话列表 — ChatPage"]
        MENU2["contacts (/contacts)
        通讯录 — ContactsList"]
    end

    LEFT --> MENU1
    LEFT --> MENU2
    MID --> MENU1
    MID --> MENU2
```

### 4. 左侧导航栏交互

```mermaid
graph LR
    A[点击菜单项] --> B[vm.currentMenus = 菜单]
    B --> C[WKApp.routeLeft.popToRoot]
    C --> D[中间区域显示对应页面]
    D -->|chat| E[ChatPage]
    D -->|contacts| F[ContactsList]

    G[点击头像] --> H[展示 MeInfo 个人信息]
    I[点击设置图标] --> J[展开设置菜单]
    J --> K[黑暗模式切换]
    J --> L[检查更新]
    J --> M[桌面通知开关]
    J --> N[退出登录]
```

### 5. 数据流与 SDK 交互

```mermaid
graph TB
    subgraph "UI 层"
        UI1[Conversation 组件]
        UI2[ConversationList 组件]
        UI3[MessageInput 组件]
    end

    subgraph "@tsdaodao/base 服务层"
        S1[WKApp 单例]
        S2[DataSource 抽象]
        S3[EndpointManager]
    end

    subgraph "@tsdaodao/datasource"
        DS1[HTTP API 实现
        commonDataSource
        channelDataSource]
    end

    subgraph "wukongimjssdk"
        SDK1[WKSDK 连接管理]
        SDK2[ConversationManager
        会话同步]
        SDK3[ChannelManager
        频道信息]
        SDK4[MessageManager
        消息收发]
    end

    subgraph "后端服务"
        API[TangSengDaoDaoServer
        REST API]
        IM[WuKongIM Server
        WebSocket 长连接]
    end

    UI1 --> S1
    UI2 --> S1
    UI3 --> S1
    S1 --> S2
    S2 --> DS1
    DS1 -->|HTTP| API
    S1 --> SDK1
    SDK1 -->|WebSocket| IM
    SDK2 -.->|会话数据| UI2
    SDK4 -.->|消息推送| UI1
```

### 6. Electron 桌面端架构

```mermaid
graph TB
    subgraph "Electron 进程"
        EP1[主进程 Main Process
        src-election/main/]
        EP2[预加载脚本 Preload
        安全桥接 IPC]
        EP3[渲染进程 Renderer
        React App]
    end

    EP1 -->|ipc| EP2
    EP2 -->|contextBridge| EP3

    EP1 -->|autoUpdater| UPDATE[检查/下载更新]
    EP1 -->|native API| SCREEN[electron-screenshots
    截图功能]
    EP1 -->|window management| WINDOW[窗口管理]
```

### 7. Tauri 架构

```mermaid
graph TB
    subgraph "Tauri"
        T1[Rust 后端]
        T2[WebView 前端
    React App]
    end

    T1 -->|tauri://update-status| T2
    T2 -->|@tauri-apps/api/updater| T1
    T2 -->|@tauri-apps/api/process| T1
    T2 -->|@tauri-apps/api/os| T1
```

---

## 模块依赖关系

```
                    ┌──────────────────────────────────┐
                    │         apps/web (主应用)           │
                    │  ┌────────────────────────────┐    │
                    │  │  React Entry (index.tsx)   │    │
                    │  │  - 环境检测                 │    │
                    │  │  - 模块注册                 │    │
                    │  │  - App 启动                │    │
                    │  └────────────────────────────┘    │
                    └─────────────────┬────────────────┘
                                      │ imports
        ┌─────────────────────────────┼─────────────────────────────┐
        │                             │                             │
        ▼                             ▼                             ▼
┌───────────────┐           ┌───────────────┐           ┌───────────────┐
│ @tsdaodao/    │           │ @tsdaodao/    │           │ @tsdaodao/    │
│ login         │           │ contacts      │           │ datasource    │
│               │           │               │           │               │
│ - 登录页面     │           │ - 通讯录页面   │           │ - HTTP API    │
│ - 登录路由     │           │ - 联系人列表   │           │ - 数据同步    │
│ - 二维码登录   │           │ - 好友管理     │           │ - 频道数据    │
└───────┬───────┘           └───────┬───────┘           └───────┬───────┘
        │                           │                           │
        └───────────────────────────┼───────────────────────────┘
                                    │ depends on
                                    ▼
                    ┌───────────────────────────────┐
                    │     @tsdaodao/base            │
                    │  ┌─────────────────────────┐  │
                    │  │ WKApp 全局单例           │  │
                    │  │ EndpointManager 扩展点   │  │
                    │  │ ChatPage 聊天页面        │  │
                    │  │ 消息渲染组件集           │  │
                    │  │ UI 组件库                │  │
                    │  │ DataSource 抽象接口      │  │
                    │  └─────────────────────────┘  │
                    └──────────────┬────────────────┘
                                   │ depends on
                                   ▼
                    ┌───────────────────────────────┐
                    │      wukongimjssdk            │
                    │    WuKongIM 通讯引擎           │
                    └───────────────────────────────┘
```

---

## 核心模块职责

| 模块 | 包名 | 职责 |
|------|------|------|
| **Web 主应用** | `apps/web` | 应用入口、Electron/Tauri 集成、菜单注册、路由配置、布局容器 |
| **基础核心** | `@tsdaodao/base` | 全局单例 WKApp、聊天页面、消息渲染体系、UI 组件、Endpoint 扩展机制、数据源抽象 |
| **登录模块** | `@tsdaodao/login` | 登录页面、注册页面、二维码登录、登录路由注册 |
| **通讯录模块** | `@tsdaodao/contacts` | 联系人列表、好友申请、群聊列表、组织架构 |
| **数据源模块** | `@tsdaodao/datasource` | HTTP API 数据源的具体实现（用户、频道、消息、文件等服务端接口对接） |

---

## 运行方式

### Web 开发

```bash
yarn install          # 安装依赖
yarn dev              # 启动开发服务器（端口 3000）
```

### Electron 桌面端开发

```bash
yarn dev-ele          # 同时启动 Web 服务和 Electron
```

### 构建打包

```bash
yarn build            # 构建 Web 版本
yarn build-ele:mac    # 构建 Mac 桌面应用
yarn build-ele:win    # 构建 Windows 桌面应用
yarn build-ele:linux  # 构建 Linux 桌面应用
```

### Docker 部署

```bash
make deploy           # 构建并推送 Docker 镜像
```

---

## 扩展开发

项目采用 **Endpoint 扩展机制**，各模块通过 `@tsdaodao/base` 提供的 `EndpointManager` 注册功能扩展点：

```typescript
// 在自定义模块中注册菜单
WKApp.menus.register("myModule", (context) => {
  return new Menus("myModule", "/my-module", "我的模块", icon, selectedIcon);
});

// 注册路由
WKApp.route.register("/my-module", () => <MyModulePage />);

// 注册聊天工具栏
WKApp.endpointManager.setMethod(
  "myToolbar",
  () => <MyToolbarButton />,
  { category: EndpointCategory.chatToolbars }
);
```

---

## 相关项目

| 项目 | 说明 |
|------|------|
| [WuKongIM](https://github.com/WuKongIM/WuKongIM) | 底层高性能 IM 引擎（Go） |
| [WuKongIMJSSDK](https://github.com/WuKongIM/WuKongIMJSSDK) | WuKongIM JavaScript SDK |
| [TangSengDaoDaoServer](https://github.com/TangSengDaoDao/TangSengDaoDaoServer) | 唐僧叨叨业务层后端（Go） |
| [TangSengDaoDaoWeb](https://github.com/TangSengDaoDao/TangSengDaoDaoWeb) | 完整 Web/PC 客户端 |

---

## 许可证

本项目基于相关开源协议发布，详见主仓库 [LICENSE](https://github.com/TangSengDaoDao/TangSengDaoDaoWeb) 文件。