# WuKongIMJSSDK 项目架构文档

## 项目概述

WuKongIMJSSDK 是一个面向 Web、小程序（微信/UniApp）等平台的即时通讯（IM）JavaScript SDK，支持消息发送接收、频道订阅、会话管理等功能，采用单例模式管理各功能模块。

---

## 目录结构

```
WuKongIMJSSDK/
├── src/                          # 源代码目录
│   ├── index.ts                  # SDK 入口，单例模式初始化所有管理器
│   ├── sdk.ts                    # SDK 导出文件
│   ├── config.ts                 # SDK 配置类 (WKConfig)
│   ├── connect_manager.ts        # WebSocket 连接管理器
│   ├── chat_manager.ts           # 消息发送/接收管理器
│   ├── channel_manager.ts        # 频道订阅/成员管理
│   ├── conversation_manager.ts   # 最近会话管理
│   ├── receipt_manager.ts        # 消息已读回执管理
│   ├── reminder_manager.ts       # 提醒项管理
│   ├── event_manager.ts          # 事件通知管理
│   ├── security.ts               # 消息加密/解密 (AES)
│   ├── websocket.ts              # WebSocket 封装层
│   ├── model.ts                  # 数据模型定义
│   ├── proto.ts                  # 协议包定义与编解码
│   ├── encoder.ts               # 二进制编码器
│   ├── decoder.ts                # 二进制解码器
│   ├── task.ts                   # 任务管理器
│   ├── provider.ts               # 数据提供者接口定义
│   ├── const.ts                  # 常量定义
│   ├── guid.ts                   # GUID 生成工具
│   └── version.ts                # 版本号
├── examples/                     # 示例项目
├── scripts/                       # 构建脚本
├── package.json                   # 项目配置
├── rollup.config.js              # Rollup 构建配置
├── tsconfig.json                 # TypeScript 配置
└── webpack.config.js             # Webpack 配置
```

---

## 核心模块架构

### 1. WKSDK 单例入口 ([`src/index.ts`](src/index.ts))

SDK 主入口类，采用单例模式，初始化并管理所有功能模块：

```
WKSDK
├── config              # 配置对象
├── connectManager      # 连接管理器
├── chatManager         # 消息管理器
├── channelManager      # 频道管理器
├── conversationManager # 会话管理器
├── reminderManager     # 提醒管理器
├── securityManager     # 安全加密
├── receiptManager      # 回执管理
├── eventManager        # 事件管理
├── taskManager         # 任务管理
└── messageContentManager # 消息内容工厂
```

**主要功能：**
- 单例获取：`WKSDK.shared()`
- 消息注册：`register(contentType, handler)`
- 连接管理：`connect()` / `disconnect()`
- 频道订阅：`onSubscribe()` / `onUnsubscribe()`
- 消息构建：`newMessageText()` / `newChannel()` 等

---

### 2. 连接管理器 ([`src/connect_manager.ts`](src/connect_manager.ts))

负责 WebSocket 连接的建立、维护与重连。

**核心功能：**

| 功能 | 说明 |
|------|------|
| `connect()` | 建立 WebSocket 连接 |
| `disconnect()` | 断开连接（不重连） |
| `reConnect()` | 自动重连机制 |
| `sendPing()` | 心跳检测 |
| `onPacket()` | 处理服务端数据包 |

**连接状态：**
```typescript
enum ConnectStatus {
    Disconnect,    // 断开
    Connected,    // 已连接
    Connecting,   // 连接中
    ConnectFail,  // 连接失败
    ConnectKick   // 被踢出
}
```

**密钥交换流程：**
1. 生成 DH 密钥对 (Curve25519)
2. 发送 ConnectPacket (含 clientKey)
3. 收到 ConnackPacket (含 serverKey)
4. 计算 sharedKey 并生成 AES 密钥

**心跳机制：**
- 定时发送 PingPacket
- 超时重试 3 次后自动重连

---

### 3. 聊天管理器 ([`src/chat_manager.ts`](src/chat_manager.ts))

负责消息的发送、接收与监听。

**核心功能：**

| 方法 | 说明 |
|------|------|
| `send(content, channel)` | 发送消息 |
| `sendWithOptions()` | 带选项发送 |
| `onPacket()` | 处理收到的数据包 |
| `syncMessages()` | 同步历史消息 |

**消息发送流程：**
```
用户发送消息
    ↓
创建 SendPacket
    ↓
加入发送队列 (sendingQueues)
    ↓
等待连接成功
    ↓
加密消息内容 (AES)
    ↓
发送 SendPacket
    ↓
等待 SendackPacket
    ↓
更新消息状态
```

**消息接收流程：**
```
收到 RecvPacket
    ↓
校验 msgKey (防篡改)
    ↓
解密 payload
    ↓
解析为 Message 对象
    ↓
发送 RecvackPacket (已读回执)
    ↓
通知消息监听器
```

---

### 4. 频道管理器 ([`src/channel_manager.ts`](src/channel_manager.ts))

负责频道订阅、成员管理与频道信息。

**核心功能：**

| 方法 | 说明 |
|------|------|
| `onSubscribe()` | 订阅频道 |
| `onUnsubscribe()` | 取消订阅 |
| `fetchChannelInfo()` | 获取频道信息 |
| `syncSubscribes()` | 同步订阅者列表 |
| `getSubscribes()` | 获取频道订阅者 |

**订阅状态：**
```typescript
enum SubscribeAction {
    subscribe = 0,    // 订阅
    unsubscribe = 1   // 取消订阅
}
```

---

### 5. 会话管理器 ([`src/conversation_manager.ts`](src/conversation_manager.ts))

管理最近会话列表（类似微信的聊天列表）。

**核心功能：**

| 方法 | 说明 |
|------|------|
| `sync()` | 同步最近会话 |
| `syncExtra()` | 同步会话扩展信息 |
| `findConversation()` | 查找会话 |
| `createEmptyConversation()` | 创建空会话 |
| `updateOrAddConversation()` | 更新/新增会话 |
| `removeConversation()` | 删除会话 |

**会话操作：**
```typescript
enum ConversationAction {
    add,      // 新增
    update,   // 更新
    remove    // 删除
}
```

---

### 6. 回执管理器 ([`src/receipt_manager.ts`](src/receipt_manager.ts))

管理消息已读回执的批量处理。

**核心功能：**
- 缓存需要回执的消息
- 定时批量发送已读状态
- 减少服务端请求压力

---

### 7. 提醒管理器 ([`src/reminder_manager.ts`](src/reminder_manager.ts))

管理提醒项（如 @我、申请加群等）。

**核心功能：**

| 方法 | 说明 |
|------|------|
| `sync()` | 同步提醒项 |
| `done(ids)` | 标记提醒完成 |

---

### 8. 安全模块 ([`src/security.ts`](src/security.ts))

基于 CryptoJS 实现 AES-128-CBC 加密。

**加密流程：**
```typescript
// 发送消息
payload → AES 加密 → msgKey 校验码 → 发送

// 接收消息
接收 → 校验 msgKey → AES 解密 → payload
```

**DH 密钥交换：**
1. 客户端生成密钥对 (clientKey)
2. 服务端返回 serverKey
3. 计算 sharedKey = ECDH(clientPrivate, serverPublic)
4. 生成 AES 密钥

---

### 9. WebSocket 封装 ([`src/websocket.ts`](src/websocket.ts))

统一封装多平台 WebSocket 接口：

| 平台 | 检测 |
|------|------|
| UniApp | `uni.connectSocket` |
| 微信小程序 | `wx.connectSocket` |
| Web | `new WebSocket()` |

---

### 10. 协议层 ([`src/proto.ts`](src/proto.ts))

定义 IM 通信协议包：

| 包类型 | 方向 | 说明 |
|--------|------|------|
| CONNECT | C→S | 连接请求 |
| CONNACK | S→C | 连接确认 |
| SEND | C→S | 发送消息 |
| SENDACK | S→C | 发送回执 |
| RECV | S→C | 收到消息 |
| RECVACK | C→S | 收到回执 |
| PING | C→S | 心跳请求 |
| PONG | S→C | 心跳响应 |
| SUB | C→S | 订阅频道 |
| SUBACK | S→C | 订阅确认 |
| DISCONNECT | S→C | 断开连接 |

---

### 11. 数据提供者 ([`src/provider.ts`](src/provider.ts))

定义业务层回调接口：

```typescript
class Provider {
    connectAddrCallback          // 获取连接地址
    channelInfoCallback         // 获取频道信息
    syncSubscribersCallback      // 同步订阅者
    syncConversationsCallback    // 同步会话
    syncMessagesCallback         // 同步消息
    messageUploadTaskCallback    // 媒体上传任务
    syncRemindersCallback        // 同步提醒
    reminderDoneCallback         // 提醒完成
    messageReadedCallback        // 消息已读
}
```

---

## 主逻辑流程图

```
┌─────────────────────────────────────────────────────────────────┐
│                        SDK 初始化                                 │
│                   WKSDK.shared().init()                         │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                       配置参数                                   │
│     WKSDK.shared().config = {                                   │
│         addr: "wss://...",                                       │
│         uid: "user_id",                                         │
│         token: "auth_token"                                     │
│     }                                                           │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                    建立 WebSocket 连接                           │
│                   ConnectManager.connect()                       │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │  1. 创建 WebSocket                                        │  │
│  │  2. 发送 ConnectPacket (含 DH clientKey)                 │  │
│  │  3. 收到 ConnackPacket (含 serverKey)                    │  │
│  │  4. 计算 sharedKey，生成 AES 密钥                        │  │
│  │  5. 开启心跳                                               │  │
│  └──────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                       消息通信                                   │
│  ┌───────────────────────┐    ┌───────────────────────┐       │
│  │       发送消息         │    │       接收消息         │       │
│  │  ChatManager.send()   │    │  ConnectManager.onPacket()   │
│  │         ↓             │    │         ↓             │       │
│  │  加密 payload         │    │  校验 msgKey         │       │
│  │         ↓             │    │         ↓             │       │
│  │  创建 SendPacket      │    │  解密 payload        │       │
│  │         ↓             │    │         ↓             │       │
│  │  加入发送队列         │    │  解析为 Message      │       │
│  │         ↓             │    │         ↓             │       │
│  │  WebSocket.send()     │    │  通知监听器          │       │
│  └───────────────────────┘    └───────────────────────┘       │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                       会话管理                                   │
│            ConversationManager 维护最近会话列表                   │
└─────────────────────────────────────────────────────────────────┘
```

---

## 消息类型定义 ([`src/const.ts`](src/const.ts))

```typescript
class MessageContentType {
    static unknown: number = 0      // 未知消息
    static text: number = 1        // 文本消息
    static image: number = 2        // 图片消息
    static stream: number = 98      // 流式消息
    static cmd: number = 99         // 命令消息
    static signalMessage: number = 21000  // Signal 加密消息
}
```

---

## 数据模型 ([`src/model.ts`](src/model.ts))

| 模型 | 说明 |
|------|------|
| `Channel` | 频道（channelID + channelType） |
| `Message` | 消息对象 |
| `MessageContent` | 消息内容基类 |
| `MessageText` | 文本消息 |
| `MessageImage` | 图片消息 |
| `Conversation` | 会话 |
| `Subscriber` | 订阅者 |
| `ChannelInfo` | 频道信息 |
| `Reminder` | 提醒项 |

---

## 使用示例

```typescript
import WKSDK, { Channel, MessageText } from 'wukongimjssdk';

// 1. 配置
const config = WKSDK.shared().config;
config.addr = 'wss://your-server.com';
config.uid = 'user123';
config.token = 'your-token';

// 2. 设置数据提供者
config.provider.syncConversationsCallback = async () => {
    return await fetchConversations();
};

// 3. 监听连接状态
WKSDK.shared().connectManager.addConnectStatusListener((status) => {
    console.log('连接状态:', status);
});

// 4. 连接
WKSDK.shared().connect();

// 5. 发送消息
const channel = new Channel('channel_id', 1);
const text = new MessageText('Hello');
await WKSDK.shared().chatManager.send(text, channel);

// 6. 监听消息
WKSDK.shared().chatManager.addMessageListener((message) => {
    console.log('收到消息:', message);
});
```

---

## 构建配置

- **Rollup**: 用于打包 ESM/CJS/UMD 格式
- **TypeScript**: 源码使用 TypeScript 编写
- **构建输出**:
  - `lib/wukongimjssdk.esm.js` - ES Module
  - `lib/wukongimjssdk.cjs.js` - CommonJS
  - `lib/wukongimjssdk.umd.js` - UMD (浏览器直接引用)

---

## 依赖库

| 库 | 用途 |
|----|------|
| crypto-js | AES 加密 |
| curve25519-js | DH 密钥交换 |
| bignumber.js | 64 位整数处理 |
| md5-typescript | MD5 哈希 |

---

## 文档

在线文档: https://githubim.com/sdk/jssdk/intro.html