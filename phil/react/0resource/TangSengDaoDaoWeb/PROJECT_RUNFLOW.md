# 唐僧叨叨 PC 端项目运行流程

## 项目概述

唐僧叨叨 PC 端是一个基于 **Turborepo** 的 monorepo 项目，支持 **Web 端**、**Mac 端**、**Windows 端** 和 **Linux 端**的即时通讯(IM)应用。

### 技术栈

| 技术 | 版本 | 用途 |
|------|------|------|
| React | 17.0.2 | 前端框架 |
| TypeScript | 5.x | 类型系统 |
| Turborepo | 2.x | Monorepo 构建工具 |
| Electron | 26.x | 桌面应用框架 |
| Webpack | 5.x | 模块打包 |
| Nginx | latest | 生产环境服务器 |

---

## 项目结构

```
TangSengDaoDaoWeb/
├── apps/
│   └── web/                      # 主应用
│       ├── src/                  # React 前端源码
│       │   ├── index.tsx         # 入口文件
│       │   ├── App/              # App 组件
│       │   ├── Layout/           # 布局组件
│       │   └── Pages/            # 页面组件
│       ├── src-election/         # Electron 源码
│       │   ├── main/             # 主进程
│       │   └── preload/           # 预加载脚本
│       ├── public/               # 静态资源
│       ├── package.json           # Web 应用依赖
│       └── electron-builder.js   # Electron 打包配置
├── packages/                     # 共享包
│   ├── tsdaodaobase/             # 基础模块
│   ├── tsdaodaocontacts/          # 联系人模块
│   ├── tsdaodaodatasource/        # 数据源模块
│   ├── tsdaodaologin/             # 登录模块
│   ├── eslint-config-custom/      # ESLint 配置
│   └── tsconfig/                 # TypeScript 配置
├── turbo.json                    # Turborepo 配置
├── package.json                  # 根依赖配置
├── Dockerfile                    # Docker 构建文件
└── docker-entrypoint.sh          # Docker 启动脚本
```

---

## 模块依赖关系

```
┌─────────────────────────────────────────────────────────────┐
│                      Web App (apps/web)                      │
├─────────────────────────────────────────────────────────────┤
│  @tsdaodao/base                                             │
│  ├── @tsdaodao/contacts                                     │
│  ├── @tsdaodao/datasource                                   │
│  ├── @tsdaodao/login                                        │
│  ├── wukongimjssdk (悟空IM SDK)                            │
│  └── react, axios, electron-log 等                         │
└─────────────────────────────────────────────────────────────┘
```

### 各模块职责

| 模块 | 描述 |
|------|------|
| `@tsdaodao/base` | 核心基础模块，包含 WKApp、聊天页面、UI 组件等 |
| `@tsdaodao/contacts` | 联系人管理模块 |
| `@tsdaodao/datasource` | 数据源管理模块 |
| `@tsdaodao/login` | 登录认证模块 |

---

## 运行流程

### 1. Web 端开发环境

```bash
# 安装依赖
yarn install 或 yarn bootstrap

# 启动开发服务器
yarn dev
```

**流程说明：**
1. Turborepo 调度所有 packages 的依赖安装
2. 启动 React 开发服务器（端口 3000）
3. Webpack HMR 热更新生效
4. 浏览器自动打开 `http://localhost:3000`

**关键文件：**
- `apps/web/src/index.tsx` - 入口文件，初始化 WKApp
- `turbo.json` - 定义 `dev` 任务，并行执行

---

### 2. Electron 开发环境

```bash
# 启动 Electron + Web 开发环境
yarn dev-ele
```

**流程说明：**
```
┌──────────────────────────────────────────────────────────────┐
│                     yarn dev-ele 执行流程                      │
├──────────────────────────────────────────────────────────────┤
│  1. Turbo 运行 ^dev (依赖 packages 先构建)                    │
│       ↓                                                      │
│  2. 并行启动:                                                 │
│     ├─ Web 开发服务器 (react-app-rewired start)              │
│     └─ tsc-watch 监听 src-election 变化                      │
│           ↓                                                  │
│  3. TypeScript 编译成功后自动执行 electron .                  │
│       ↓                                                      │
│  4. Electron 主进程加载 http://localhost:3000               │
└──────────────────────────────────────────────────────────────┘
```

**关键配置：**
- `apps/web/package.json` 中的 `dev-ele` 脚本
- `concurrently` 并行运行多个进程
- `wait-on tcp:3000` 等待 Web 服务就绪

---

### 3. 生产构建

#### Web 构建

```bash
yarn build
```

**流程：**
```
apps/web/build/           # React 静态资源输出
```

#### Electron 打包

```bash
# 先构建 Web
yarn build

# 打包各平台
yarn build-ele:mac       # macOS (支持 x64 + arm64)
yarn build-ele:win        # Windows
yarn build-ele:linux      # Linux
```

**Electron 打包流程：**
```
┌─────────────────────────────────────────────────────────────┐
│                   Electron 打包流程                          │
├─────────────────────────────────────────────────────────────┤
│  1. npm-run-all compile:electron                            │
│     └─ tsc -p tsconfig.e.json                               │
│        输出到 out-election/                                  │
│                                                              │
│  2. electron-builder 构建应用                                │
│     ├─ 读取 electron-builder.js 配置                         │
│     ├─ 打包 Web 资源 (build/)                               │
│     ├─ 打包 Electron 源码 (out-election/)                    │
│     └─ 输出到 dist-ele/                                     │
└─────────────────────────────────────────────────────────────┘
```

---

### 4. Docker 部署

#### 构建镜像

```bash
make build
# 或
docker build -t tangsengdaodaoweb .
```

#### 部署镜像

```bash
make deploy
```

**Dockerfile 多阶段构建：**
```
┌──────────────────────────────────────────────────────────────┐
│  Stage 1: builder                                            │
├──────────────────────────────────────────────────────────────┤
│  FROM node:20.9.0                                            │
│  → yarn install                                               │
│  → yarn build (React 应用)                                   │
└──────────────────────────────────────────────────────────────┘
                            ↓
┌──────────────────────────────────────────────────────────────┐
│  Stage 2: runtime                                           │
├──────────────────────────────────────────────────────────────┤
│  FROM nginx:latest                                            │
│  → 复制 React 构建产物到 /usr/share/nginx/html              │
│  → 复制 nginx.conf.template                                  │
│  → 使用 envsubst 注入 API_URL 环境变量                       │
└──────────────────────────────────────────────────────────────┘
```

**Nginx 配置：**
- 静态资源：`/` → `/usr/share/nginx/html`
- API 代理：`/api/` → `${API_URL}` (通过环境变量注入)

---

## 入口文件执行流程

### Web/React 入口 (`apps/web/src/index.tsx`)

```typescript
// 1. 根据运行环境配置 API 地址
if (__TAURI_IPC__) {
  // Tauri 环境
  WKApp.apiClient.config.apiURL = apiURL
} else if (__POWERED_ELECTRON__) {
  // Electron 环境
  WKApp.apiClient.config.apiURL = apiURL
} else {
  if (NODE_ENV === "development") {
    WKApp.apiClient.config.apiURL = apiURL
  } else {
    // 生产环境使用相对地址，通过 nginx 代理
    WKApp.apiClient.config.apiURL = "/api/v1/"
  }
}

// 2. 设置 Token 回调
WKApp.apiClient.config.tokenCallback = () => WKApp.loginInfo.token

// 3. 注册模块
WKApp.shared.registerModule(new BaseModule());        // 基础模块
WKApp.shared.registerModule(new DataSourceModule());  // 数据源模块
WKApp.shared.registerModule(new LoginModule());       // 登录模块
WKApp.shared.registerModule(new ContactsModule());    // 联系模块

// 4. 启动应用
WKApp.shared.startup()

// 5. React 渲染
ReactDOM.render(<App />, document.getElementById('root'))
```

### Electron 主进程入口 (`apps/web/src-election/main/index.ts`)

```typescript
// 1. 创建主窗口
createMainWindow()

// 2. 加载页面
if (NODE_ENV === "development") {
  mainWindow.loadURL("http://localhost:3000")
} else {
  // 生产环境加载打包后的文件
  mainWindow.loadFile("build/index.html")
}

// 3. 设置系统托盘
updateTray()

// 4. 注册快捷键
regShortcut()

// 5. 初始化截图功能
new Screenshots()
```

---

## 环境变量配置

| 变量 | 开发环境 | 生产环境 |
|------|---------|---------|
| `NODE_ENV` | `development` | `production` |
| `REACT_APP_VERSION` | 包版本号 | 包版本号 |
| `API_URL` | - | 后端 API 地址 |

---

## 常用命令汇总

| 命令 | 描述 |
|------|------|
| `yarn dev` | Web 开发环境 |
| `yarn dev-ele` | Electron 开发环境 |
| `yarn build` | 构建 Web 静态资源 |
| `yarn build-ele:mac` | 打包 macOS 应用 |
| `yarn build-ele:win` | 打包 Windows 应用 |
| `yarn build-ele:linux` | 打包 Linux 应用 |
| `yarn clean` | 清理缓存和构建产物 |
| `make deploy` | 构建并推送 Docker 镜像 |

---

## 关键配置文件

| 文件 | 用途 |
|------|------|
| `turbo.json` | Turborepo 任务调度配置 |
| `apps/web/package.json` | Web/Electron 依赖和脚本 |
| `apps/web/electron-builder.js` | Electron 打包配置 |
| `apps/web/tsconfig.e.json` | Electron TypeScript 配置 |
| `nginx.conf.template` | Nginx 服务器配置模板 |
| `Dockerfile` | Docker 镜像构建配置 |
| `docker-entrypoint.sh` | Docker 启动脚本 |