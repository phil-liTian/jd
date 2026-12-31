---
name: tangsengdaodao-web
description: >
  唐僧叨叨 Web/PC 端 - React + TypeScript + Electron 即时通讯前端。当用户询问 TangSengDaoDaoWeb 前端、聊天界面、React 组件、Electron 桌面应用、WuKongIM SDK 使用时必须使用此 skill。适用于用户需要理解项目架构（monorepo）、模块组织、组件结构、消息渲染、路由系统、端点扩展、IM SDK 对接、数据源配置、登录模块、通讯录模块、联系人管理、聊天页面、消息类型、工具栏、上下文菜单、频道设置、用户信息页、主题切换、通知系统、截图功能、Electron 打包、Tauri 支持等场景。
metadata:
  short-description: 唐僧叨叨 Web/PC 端开发助手
---

# TangSengDaoDaoWeb Skill

## 项目定位

TangSengDaoDaoWeb 是唐僧叨叨即时通讯系统的 **Web/PC 端前端**，基于 React + TypeScript 开发，支持 Web 端、Mac 端、Windows 端、Linux 端。由 WuKongIM JS SDK (`wukongimjssdk`) 提供通讯动力。

**技术栈：**
- React 17.0.2 + TypeScript 5.0.4
- Webpack 5.88.2 + react-app-rewired
- Semi UI 2.24.2（组件库）
- Electron 26.0.0 + Electron Builder 24.9.1（桌面端）
- Tauri 1.5.0（跨平台框架）
- Yarn 1.22.19 + Turbo 2.2.1（monorepo 构建）

## 项目结构（Monorepo）

```
TangSengDaoDaoWeb/
├── apps/web/                    # 主应用（Web + Electron + Tauri）
│   ├── src/                     # Web 源码
│   │   ├── index.tsx            # 入口：注册模块、配置 API、启动 WKApp
│   │   ├── App/                 # 根组件：注册菜单和路由
│   │   ├── Layout/              # 布局组件
│   │   └── Pages/Main/          # 主页面（聊天 + 侧边栏）
│   ├── src-election/            # Electron 主进程代码
│   │   ├── main/                # 主进程（窗口、通知、更新、截图）
│   │   └── preload/             # 预加载脚本
│   ├── src-tauri/               # Tauri 相关代码
│   ├── public/                  # 静态资源
│   └── package.json             # 依赖和脚本
├── packages/                    # 共享包
│   ├── tsdaodaobase/            # 核心基础包（最重要）
│   │   ├── src/Components/      # UI 组件
│   │   ├── src/Messages/        # 消息类型渲染组件
│   │   ├── src/Pages/           # 页面组件
│   │   ├── src/Service/         # 核心服务
│   │   └── src/Utils/           # 工具函数
│   ├── tsdaodaologin/           # 登录模块包
│   ├── tsdaodaocontacts/        # 通讯录模块包
│   ├── tsdaodaodatasource/      # 数据源模块包
│   ├── tsconfig/                # 共享 tsconfig
│   └── eslint-config-custom/    # 共享 ESLint 配置
├── package.json                 # 根 package.json（workspaces + turbo）
└── turbo.json                   # Turbo 构建配置
```

## 核心架构

### WKApp - 全局应用实例

`WKApp` 是全局单例，位于 `packages/tsdaodaobase/src/App.tsx`，提供：

| 属性/方法 | 说明 |
|-----------|------|
| `WKApp.shared` | 全局单例实例 |
| `WKApp.route` | 路由管理器 (`RouteManager`) |
| `WKApp.routeLeft` / `WKApp.routeRight` | 左右面板路由 |
| `WKApp.menus` | 底部/侧边菜单管理 |
| `WKApp.apiClient` | API 客户端 (`APIClient`) |
| `WKApp.config` | 应用配置 (`WKConfig`) |
| `WKApp.loginInfo` | 登录信息 (`LoginInfo`) |
| `WKApp.dataSource` | 数据源 (`DataSource`) |
| `WKApp.messageManager` | 消息管理器 |
| `WKApp.endpointManager` | 端点管理器（扩展点） |
| `WKApp.mittBus` | 全局事件总线 (mitt) |
| `WKApp.startup()` | 启动应用 |
| `WKApp.registerModule(module)` | 注册模块 |

### 模块系统

每个功能模块实现 `IModule` 接口，通过 `WKApp.registerModule()` 注册：

```typescript
interface IModule {
  id(): string;      // 模块唯一标识
  init(): void;       // 初始化逻辑
}
```

**内置模块：**

| 模块 | 包 | 职责 |
|------|-----|------|
| `BaseModule` | `tsdaodaobase` | 核心功能：消息注册、CMD 监听、聊天菜单、用户资料、频道设置、工具栏 |
| `LoginModule` | `tsdaodaologin` | 登录页面路由注册 |
| `DataSourceModule` | `tsdaodaodatasource` | IM 数据源对接：频道信息、成员同步、会话同步、消息扩展、提醒项 |
| `ContactsModule` | `tsdaodaocontacts` | 通讯录：新朋友、保存的群、黑名单、组织架构 |

模块注册示例（`apps/web/src/index.tsx`）：

```typescript
WKApp.shared.registerModule(new BaseModule());      // 基础模块
WKApp.shared.registerModule(new DataSourceModule()); // 数据源模块
WKApp.shared.registerModule(new LoginModule());      // 登录模块
WKApp.shared.registerModule(new ContactsModule());   // 联系模块
WKApp.shared.startup(); // 启动
```

### 消息类型系统

消息类型在 `BaseModule.init()` 中注册，分为两部分：

1. **消息内容注册**（SDK 层）：`WKSDK.shared().register(contentType, factory)`
2. **消息渲染注册**（UI 层）：`WKApp.messageManager.registerCell(contentType, component)`

**内置消息类型：**

| 类型 | ContentType | 渲染组件 |
|------|-------------|----------|
| 文本 | `MessageContentType.text` | `TextCell` |
| 图片 | `MessageContentType.image` | `ImageCell` |
| 语音 | `MessageContentTypeConst.voice` | `VoiceCell` |
| 视频 | `MessageContentTypeConst.smallVideo` | `VideoCell` |
| GIF | `MessageContentTypeConst.gif` | `GifCell` |
| 名片 | `MessageContentTypeConst.card` | `CardCell` |
| 位置 | `MessageContentTypeConst.location` | `LocationCell` |
| 合并转发 | `MessageContentTypeConst.mergeForward` | `MergeforwardCell` |
| 动图贴纸 | `MessageContentTypeConst.lottieSticker` | `LottieStickerCell` |
| 输入中 | `MessageContentTypeConst.typing` | `TypingCell` |
| 截图 | `MessageContentTypeConst.screenshot` | `ScreenshotCell` |
| 系统消息 | 1000-2000 | `SystemCell` |
| 撤回 | - | 在 `MessageCell` 中处理 |
| 未知 | `MessageContentType.unknown` | `UnknownCell` |

### 端点扩展系统（Endpoint）

通过 `WKApp.endpointManager` 和 `WKApp.endpoints` 提供扩展点，允许模块注册自定义功能：

| 扩展点 | 注册方法 | 说明 |
|--------|----------|------|
| 聊天工具栏 | `endpoints.registerChatToolbar(id, factory)` | 输入框上方工具按钮 |
| 消息上下文菜单 | `endpoints.registerMessageContextMenus(id, factory, sort)` | 长按/右键消息菜单 |
| 聊天菜单 | `shared.chatMenusRegister(id, factory)` | 发起聊天弹窗菜单 |
| 用户信息 | `shared.userInfoRegister(id, factory, sort)` | 用户资料页区块 |
| 频道设置 | `shared.channelSettingRegister(id, factory, sort)` | 群设置页区块 |
| 频道管理 | `shared.channelManageRegister(id, factory)` | 群管理页区块 |
| 通讯录头部 | `endpoints.registerContactsHeader(id, factory)` | 通讯录顶部功能 |
| 组织架构工具 | `endpoints.registerOrganizationalTool(id, factory)` | 组织架构操作 |

### 路由系统

双路由体系：

```typescript
// 全局路由（页面级）
WKApp.route.register("/", () => <ChatPage />);
WKApp.route.register("/contacts", () => <ContactsList />);
WKApp.route.register("/login", () => <Login />);

// 左右面板路由（堆栈导航）
WKApp.routeLeft.push(<Component />);   // 左侧面板
WKApp.routeRight.push(<Component />);  // 右侧面板（聊天区域）
```

### 数据源对接

`DataSourceModule` 负责将 `WKSDK` 的数据请求代理到后端 API：

| 回调 | API | 说明 |
|------|-----|------|
| `channelInfoCallback` | `GET /channels/{id}/{type}` | 频道信息 |
| `syncSubscribersCallback` | `GET /groups/{id}/membersync` | 群成员同步 |
| `syncConversationsCallback` | `POST /conversation/sync` | 最近会话同步 |
| `syncConversationExtrasCallback` | `POST /conversation/extra/sync` | 会话扩展同步 |
| `syncMessageExtraCallback` | - | 消息扩展同步 |
| `syncRemindersCallback` | `POST /message/reminder/sync` | 提醒项同步 |
| `messageReadedCallback` | `POST /message/readed` | 已读上报 |
| `messageUploadTaskCallback` | - | 媒体消息上传任务 |

## 核心包详解

### tsdaodaobase（基础包）

```
packages/tsdaodaobase/src/
├── Components/           # UI 组件
│   ├── ChannelAvatar/    # 频道头像
│   ├── ChannelSetting/   # 频道设置上下文
│   ├── Conversation/     # 会话列表
│   ├── ContextMenus/     # 上下文菜单
│   ├── EmojiToolbar/     # 表情工具栏
│   ├── GlobalSearch/     # 全局搜索
│   ├── IconListItem/     # 图标列表项
│   ├── IndexTable/       # 索引表格（联系人选择）
│   ├── InputEdit/        # 输入编辑页
│   ├── ListItem/         # 列表项组件
│   ├── MeInfo/           # 我的信息
│   ├── QRCodeMy/         # 我的二维码
│   ├── Search/           # 搜索组件
│   ├── Subscribers/      # 订阅者/成员列表
│   ├── UserInfo/         # 用户信息页
│   ├── UserSelect/       # 用户选择器
│   ├── WKAvatar/         # 头像组件
│   ├── WKBase/           # 基础上下文
│   ├── WKLayout/         # 布局组件
│   ├── WKNavHeader/      # 导航头
│   └── WKViewQueue/      # 视图队列
├── Messages/             # 消息渲染组件
│   ├── Base/             # 消息基础布局
│   ├── Text/             # 文本消息
│   ├── Image/            # 图片消息
│   ├── Voice/            # 语音消息
│   ├── Video/            # 视频消息
│   ├── Gif/              # GIF 消息
│   ├── Card/             # 名片消息
│   ├── Location/         # 位置消息
│   ├── Mergeforward/     # 合并转发
│   ├── LottieSticker/    # 动图贴纸
│   ├── Screenshot/       # 截图消息
│   ├── System/           # 系统消息
│   ├── Time/             # 时间分割线
│   ├── Typing/           # 输入中提示
│   ├── Revoke/           # 撤回消息
│   ├── Flame/            # 阅后即焚
│   ├── SignalMessage/    # 端对端加密
│   ├── ApproveGroupMember/ # 审批群成员
│   ├── Unknown/          # 未知消息
│   └── Unsupport/        # 不支持的消息
├── Pages/
│   └── Chat/             # 聊天页面
├── Service/              # 核心服务
│   ├── APIClient.ts      # API 客户端
│   ├── ChannelSetting.ts # 频道设置管理
│   ├── Const.ts          # 常量定义
│   ├── Context.ts        # 路由上下文
│   ├── Convert.ts        # 数据转换
│   ├── DataSource/       # 数据源接口
│   │   ├── DataProvider.ts
│   │   └── DataSource.ts
│   ├── EmojiService.ts   # 表情服务
│   ├── Menus.ts          # 菜单管理
│   ├── MessageManager.tsx # 消息管理
│   ├── Model.tsx         # 数据模型
│   ├── Module.ts         # 模块接口
│   ├── ProhibitwordsService.ts # 敏感词服务
│   ├── Provider.tsx      # Provider 模式
│   ├── Route.tsx         # 路由管理
│   ├── Section.tsx       # Section 管理
│   └── StorageService.tsx # 本地存储
└── Utils/                # 工具函数
    ├── NotificationUtil.ts # 通知工具
    ├── const.ts          # 常量
    ├── filehelper.ts     # 文件助手
    ├── pinYin.ts         # 拼音
    ├── search.ts         # 搜索
    ├── t2s.ts            # 简繁转换
    └── time.ts           # 时间处理
```

### tsdaodaocontacts（通讯录包）

```
packages/tsdaodaocontacts/src/
├── Blacklist/            # 黑名单页面
├── Contacts/             # 联系人列表
├── FriendAdd/            # 添加好友
├── GroupSave/            # 保存的群
├── NewFriend/            # 新朋友
├── Organizational/       # 组织架构
│   └── GroupNew/         # 新建群/添加成员
├── Service/
│   └── ContactsListManager.ts # 联系人列表管理
└── module.tsx            # 模块注册
```

## CMD 消息处理

`BaseModule` 注册了 `WKSDK.shared().chatManager.addCMDListener()` 处理系统命令：

| CMD | 处理逻辑 |
|-----|----------|
| `channelUpdate` | 更新频道信息 |
| `typing` | 显示输入中状态 |
| `groupAvatarUpdate` | 更新群头像缓存 |
| `unreadClear` | 清除会话未读数 |
| `conversationDeleted` | 删除会话 |
| `friendRequest` | 好友申请通知 |
| `friendAccept` | 接受好友申请 |
| `friendDeleted` | 好友删除同步 |
| `memberUpdate` | 群成员更新 |
| `onlineStatus` | 在线状态变更 |
| `syncConversationExtra` | 同步会话扩展 |
| `syncReminders` | 同步提醒项 |
| `messageRevoke` | 消息撤回 |
| `userAvatarUpdate` | 用户头像更新 |

## 开发建议

1. **新增消息类型**：
   - 在 `packages/tsdaodaobase/src/Messages/` 下创建新的消息组件
   - 在 `BaseModule.init()` 中注册消息内容工厂和渲染组件
   - 如有需要，在 `MessageCell.tsx` 中添加特殊处理逻辑

2. **新增页面/路由**：
   - 使用 `WKApp.route.register(path, component)` 注册全局路由
   - 或使用 `WKApp.routeLeft.push(<Component />)` 进行面板级导航

3. **扩展用户信息页**：
   - 使用 `WKApp.shared.userInfoRegister(id, factory, sort)` 注册新的 Section

4. **扩展频道设置页**：
   - 使用 `WKApp.shared.channelSettingRegister(id, factory, sort)` 注册

5. **新增聊天工具栏按钮**：
   - 使用 `WKApp.endpoints.registerChatToolbar(id, factory)` 注册

6. **新增消息上下文菜单**：
   - 使用 `WKApp.endpoints.registerMessageContextMenus(id, factory, sort)` 注册

7. **修改数据源**：
   - 修改 `packages/tsdaodaodatasource/src/datasource.ts` 中的对应方法

8. **Electron 相关**：
   - 主进程代码在 `apps/web/src-election/main/`
   - 预加载脚本在 `apps/web/src-election/preload/`
   - 通过 `window.ipc` 与主进程通信

9. **环境判断**：
   - `(window as any).__POWERED_ELECTRON__` - Electron 环境
   - `(window as any).__TAURI_IPC__` - Tauri 环境
   - `WKApp.shared.isPC` - 是否为 PC 端

## 常用脚本

```bash
# 安装依赖
yarn install

# Web 开发
yarn dev

# 构建
yarn build

# Electron 开发
yarn dev-ele

# Electron 打包
yarn build-ele:mac      # Mac
yarn build-ele:win      # Windows
yarn build-ele:linux    # Linux

# 清理缓存
yarn clean
```