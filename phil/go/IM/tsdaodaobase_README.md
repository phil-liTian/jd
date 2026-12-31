# @tsdaodao/base — TangSengDaoDao 即时通讯基础包

**@tsdaodao/base** 是 [TangSengDaoDao（唐僧叨叨）](https://github.com/TangSengDaoDao/TangSengDaoDaoWeb) Web/PC 端的核心基础包，基于 **React 17 + TypeScript** 构建，封装了 IM（即时通讯）应用所需的通用 UI 组件、消息渲染体系、会话管理能力以及与底层通讯 SDK 的桥接逻辑。

本包被设计为 monorepo 中的共享基座，向上为各业务模块（如通讯录、工作台、开放 API 等插件包）提供可扩展的端点（Endpoint）机制、可插拔的消息类型和可复用的聊天界面组件。

---

## 核心定位

| 维度 | 说明 |
|------|------|
| **UI 基座** | 提供聊天页面（会话列表 + 聊天窗口）、消息输入框、频道设置、全局搜索等核心 IM 界面 |
| **消息渲染框架** | 内置文本、图片、语音、视频、文件、位置、名片、合并转发、撤回、阅后即焚等 20+ 消息类型的渲染组件 |
| **SDK 桥接层** | 封装 `wukongimjssdk`（WuKongIM JS SDK）的连接管理、会话同步、消息收发、频道信息查询等能力 |
| **插件扩展机制** | 通过 `EndpointManager` / `ModuleManager` 实现路由、菜单、工具栏、消息上下文菜单、频道设置等扩展点 |

---

## 技术栈

- **React** `^17.0.2`
- **TypeScript**
- **Semi Design** (`@douyinfe/semi-ui`) — UI 组件库
- **WuKongIM JS SDK** (`wukongimjssdk`) — 底层 IM 引擎
- **axios** — HTTP 请求
- **mitt** — 事件总线
- **react-mentions** — 输入框 @ 提及功能
- **react-avatar-editor** — 头像裁剪
- **qrcode.react** — 二维码生成
- **Lottie** — 动画贴图

---

## 目录结构

```
src/
├── App.tsx                    # 全局单例 WKApp：配置、登录态、生命周期、SDK 初始化
├── EndpointCommon.tsx         # 通用端点封装（打开会话、联系人头部扩展等）
├── Pages/
│   └── Chat/                  # 主聊天页面（会话列表 + 聊天内容 + 频道设置）
├── Components/
│   ├── Conversation/          # 聊天窗口（消息列表、发送、撤回、编辑、多选等）
│   ├── ConversationList/      # 最近会话列表
│   ├── MessageInput/          # 消息输入框（支持 @提及、快捷发送、工具栏插槽）
│   ├── ChannelSetting/        # 频道/群聊设置面板
│   ├── ChannelAvatar/         # 频道头像
│   ├── ChannelQRCode/         # 群二维码
│   ├── GlobalSearch/          # 全局搜索（联系人、群组、消息、文件）
│   ├── ContextMenus/          # 右键/长按上下文菜单
│   ├── PopupMenus/            # 消息气泡操作菜单（转发、收藏、删除、撤回等）
│   ├── EmojiToolbar/          # Emoji 表情选择器
│   ├── ImageToolbar/          # 图片工具栏
│   ├── WKBase/                # 基础布局容器
│   ├── WKLayout/              # 布局组件
│   ├── WKNavHeader/           # 导航头部
│   ├── WKViewQueue/           # 视图栈管理（类似移动端页面栈）
│   ├── WKAvatar/              # 头像组件
│   ├── WKAvatarEditor/        # 头像编辑器
│   ├── UserInfo/              # 用户信息卡片
│   ├── UserSelect/            # 用户选择器
│   ├── Subscribers/           # 群成员列表/管理
│   ├── FriendApply/           # 好友申请提示
│   ├── RoutePage/             # 路由页面容器
│   ├── Search/                # 搜索输入组件
│   ├── Sections/              # 分组列表
│   ├── IndexTable/            # 索引表格（字母索引导航）
│   ├── ListItem/              # 通用列表项
│   ├── ListItemAvatar/        # 带头像的列表项
│   ├── IconListItem/          # 带图标的列表项
│   ├── IconClick/             # 可点击图标
│   ├── InputEdit/             # 可编辑输入项
│   ├── SmallTableEdit/        # 小型表格编辑
│   ├── SexSelect/             # 性别选择
│   ├── Checkbox/              # 自定义复选框
│   ├── Table/                 # 表格组件
│   ├── WaveCanvas/            # 语音波形绘制
│   ├── QRCodeMy/              # 我的二维码
│   └── MergeforwardMessageList/ # 合并转发消息预览
├── Messages/
│   ├── Base/                  # 消息气泡基础框架（发/收头像、状态、已读回执）
│   ├── Text/                  # 文本消息
│   ├── Image/                 # 图片消息
│   ├── Voice/                 # 语音消息
│   ├── Video/                 # 视频消息
│   ├── File/                  # 文件消息
│   ├── Location/              # 位置消息
│   ├── Card/                  # 名片消息
│   ├── Gif/                   # GIF 消息
│   ├── LottieSticker/         # Lottie 贴图消息
│   ├── Mergeforward/          # 合并转发消息
│   ├── Revoke/                # 撤回消息
│   ├── Screenshot/            # 截屏通知
│   ├── Flame/                 # 阅后即焚消息
│   ├── System/                # 系统提示消息
│   ├── Time/                  # 时间分割线
│   ├── HistorySplit/          # 历史消息分割线
│   ├── Typing/                # 对方输入中...
│   ├── ApproveGroupMember/    # 入群审批消息
│   ├── JoinOrganization/      # 加入组织消息
│   ├── SignalMessage/         # 端到端加密信令消息
│   ├── Unknown/               # 未知消息兜底
│   ├── Unsupport/             # 不支持的消息类型
│   └── MessageCell.tsx        # 消息单元格分发器
└── Service/
    ├── APIClient.ts           # 基于 axios 的 API 客户端（携带 token、401 自动登出）
    ├── Module.ts              # 模块管理器 + 端点管理器（Extension/Hook 机制）
    ├── Route.tsx              # 路由管理器（URL 路由 + 上下文视图栈路由）
    ├── Menus.ts               # 底部/侧边菜单管理器
    ├── Section.tsx            # 分组列表 Section 管理器
    ├── Const.ts               # 常量定义（端点 ID、消息类型、群角色、用户关系等）
    ├── Model.tsx              # 通用数据模型（ConversationWrap、MessageWrap 等）
    ├── EmojiService.ts        # Emoji 表情服务接口与默认实现
    ├── MessageManager.tsx     # 消息类型到 React 组件的注册中心
    ├── TypingManager.tsx      # "对方正在输入..." 状态管理
    ├── ChannelSetting.ts      # 频道设置管理器
    ├── ProhibitwordsService.ts# 敏感词过滤服务
    ├── StorageService.tsx     # 本地存储封装
    ├── Provider.tsx           # React 组件与 VM（ViewModel）的绑定提供者
    ├── Context.ts             # 路由/视图上下文
    ├── Convert.ts             # 数据转换工具
    └── DataSource/
        ├── DataSource.ts      # 数据源抽象（联系人同步、频道数据、通用数据）
        └── DataProvider.ts    # 数据源提供者接口
```

---

## 核心功能详解

### 1. 全局应用核心 — `WKApp`（`App.tsx`）

`WKApp` 是一个全局单例类，负责整个 IM 应用的生命周期管理：

- **配置管理**：`WKConfig`（本地主题、分页大小、主题色）、`WKRemoteConfig`（远程配置如撤回时间限制）
- **登录态管理**：`LoginInfo`（token/uid/角色/性别等，持久化到 localStorage，支持多租户隔离 `sid`）
- **SDK 初始化**：设置 WuKongIM 连接地址回调、主题模式恢复、设备信息收集
- **插件入口**：注册模块 (`ModuleManager`)、注册端点 (`EndpointManager`)、启动主业务逻辑
- **事件总线**：基于 `mitt` 的全局事件通信

### 2. 插件化扩展机制 — `EndpointManager`（`Service/Module.ts`）

本包不提供固定的业务功能，而是通过 **Endpoint（端点）** 机制让上层模块注入功能：

```typescript
// 注册一个端点
EndpointManager.shared.setMethod(
  "myFeature",
  (param) => { /* 处理逻辑 */ },
  { category: EndpointCategory.chatToolbars, sort: 10 }
);

// 批量调用某类别的端点
const toolbars = EndpointManager.shared.invokes<JSX.Element>(EndpointCategory.chatToolbars);
```

内置扩展类别包括：
- `routes` — 页面路由
- `menus` — 导航菜单
- `chatToolbars` — 聊天输入框工具栏
- `messageContextMenus` — 消息长按/右键菜单
- `channelSetting` — 频道设置项
- `userInfo` — 用户信息卡片项
- `channelHeaderRightItems` — 频道头部右侧按钮
- `organizational` / `organizationalLayer` — 组织架构

### 3. 消息渲染体系（`Messages/` + `MessageManager`）

消息类型到 React 组件的映射采用 **注册表模式**：

```typescript
// 注册自定义消息渲染组件
WKApp.messageManager.registerCell(MessageContentTypeConst.image, () => ImageMessageCell);
```

内置覆盖的消息类型常量定义于 `Service/Const.ts`：

| 消息类型 | 常量 | 说明 |
|---------|------|------|
| 文本 | `text` | 支持 Emoji 解析、URL 高亮 |
| 图片 | `image` | 支持预览、缩放 |
| 语音 | `voice` | 支持播放暂停、波形展示 |
| 视频 | `video` | 支持播放 |
| 文件 | `file` | 支持下载 |
| 位置 | `location` | 地图位置展示 |
| 名片 | `card` | 用户名片转发 |
| GIF | `gif` | GIF 动图 |
| Lottie 贴图 | `lottieSticker` | 动画贴图 |
| 合并转发 | `mergeForward` | 合并消息预览 |
| 撤回 | `revoke` | 撤回提示 |
| 阅后即焚 | `flame` | 焚毁消息 |
| 系统通知 | `system` | 群系统消息 |
| 入群审批 | `approveGroupMember` | 审批卡片 |
| RTC 信令 | `rtcAccept` ~ `rtcHangup` | 音视频通话信令（9900-9999） |

### 4. 会话管理（`Conversation` + `ConversationList`）

- **`ConversationList`**：最近会话列表，支持未读数展示、@ 提醒、置顶、免打扰、输入中状态、右键菜单。
- **`Conversation`**：单会话聊天窗口，支持消息定位、历史消息加载、消息多选、消息编辑、消息转发、拖拽发送文件、@ 提及群成员。

### 5. 数据源抽象（`DataSource`）

`DataSource` 定义了联系人同步、频道信息获取、IM 连接地址获取等接口，由上层业务包（如 `tsdaodaobase` 的使用方）实现具体的数据获取逻辑（HTTP API），从而实现 UI 与数据层的解耦。

---

## 快速使用

### 安装

```bash
npm install @tsdaodao/base
# 或
pnpm add @tsdaodao/base
```

### 基础启动流程

```typescript
import WKApp, { ThemeMode } from "@tsdaodao/base";

// 1. 配置 API 地址和 token 获取方式
WKApp.apiClient.config.apiURL = "https://your-api-domain/api/v1/";
WKApp.apiClient.config.tokenCallback = () => WKApp.loginInfo.token;

// 2. 配置数据源（需业务层实现）
WKApp.dataSource.channelDataSource = /* 实现 IChannelDataSource */;
WKApp.dataSource.commonDataSource = /* 实现 ICommonDataSource */;

// 3. （可选）注册业务模块
ModuleManager.shared.register(new YourBusinessModule());

// 4. 启动应用
WKApp.shared.startup();
```

### 打开一个聊天会话

```typescript
import { Channel, ChannelTypePerson } from "wukongimjssdk";
import WKApp from "@tsdaodao/base";

const channel = new Channel("user123", ChannelTypePerson);
WKApp.endpoints.showConversation(channel);
```

---

## 扩展开发示例

### 扩展聊天工具栏

```typescript
import { EndpointCategory } from "@tsdaodao/base";

WKApp.endpointManager.setMethod(
  "myCustomToolbar",
  () => <MyToolbarButton />,
  { category: EndpointCategory.chatToolbars, sort: 100 }
);
```

### 注册自定义消息类型

```typescript
import WKApp from "@tsdaodao/base";

WKApp.messageManager.registerCell(9999, () => MyCustomMessageCell);
```

---

## 相关项目

| 项目 | 说明 |
|------|------|
| [WuKongIM](https://github.com/WuKongIM/WuKongIM) | 底层高性能即时通讯引擎（Go） |
| [WuKongIMJSSDK](https://github.com/WuKongIM/WuKongIMJSSDK) | WuKongIM 的 JavaScript SDK |
| [TangSengDaoDaoServer](https://github.com/TangSengDaoDao/TangSengDaoDaoServer) | 唐僧叨叨业务层后端（Go） |
| [TangSengDaoDaoWeb](https://github.com/TangSengDaoDao/TangSengDaoDaoWeb) | 完整 Web/PC 客户端（含 Electron） |

---

## 许可证

本项目基于相关开源协议发布，详见主仓库 [TangSengDaoDaoWeb](https://github.com/TangSengDaoDao/TangSengDaoDaoWeb) 的 LICENSE 文件。