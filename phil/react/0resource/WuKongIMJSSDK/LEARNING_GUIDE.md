# WuKongIMJSSDK 学习指南

WuKongIMJSSDK 是一个面向 Web、小程序（微信/UniApp）等平台的即时通讯（IM）JavaScript SDK。本指南将帮助您快速上手并深入理解 SDK 的核心功能。

---

## 目录

1. [快速开始](#快速开始)
2. [核心概念](#核心概念)
3. [初始化配置](#初始化配置)
4. [连接管理](#连接管理)
5. [消息收发](#消息收发)
6. [频道管理](#频道管理)
7. [会话管理](#会话管理)
8. [事件监听](#事件监听)
9. [安全机制](#安全机制)
10. [进阶功能](#进阶功能)

---

## 快速开始

### 安装

```bash
# 使用 npm
npm install wukongimjssdk

# 或使用 yarn
yarn add wukongimjssdk
```

### 基础使用

```typescript
import WKSDK, { Channel, MessageText } from 'wukongimjssdk';

// 1. 配置 SDK
const config = WKSDK.shared().config;
config.addr = 'wss://your-server.com';
config.uid = 'user123';
config.token = 'your-auth-token';

// 2. 连接服务器
WKSDK.shared().connect();

// 3. 发送消息
const channel = new Channel('channel_id', 1);
const text = new MessageText('你好，世界！');
await WKSDK.shared().chatManager.send(text, channel);
```

---

## 核心概念

### SDK 单例

SDK 采用单例模式，通过 `WKSDK.shared()` 获取实例：

```typescript
const sdk = WKSDK.shared();
```

### 核心管理器

| 管理器 | 职责 |
|--------|------|
| `connectManager` | WebSocket 连接与心跳 |
| `chatManager` | 消息发送与接收 |
| `channelManager` | 频道订阅与管理 |
| `conversationManager` | 最近会话列表 |
| `reminderManager` | 提醒项管理 |
| `receiptManager` | 已读回执管理 |
| `securityManager` | 消息加密解密 |
| `eventManager` | 事件通知 |

### 频道 (Channel)

频道是消息传递的通道，由 `channelID` 和 `channelType` 组成：

```typescript
// 私聊
const privateChat = new Channel('user_id', 1);

// 群聊
const groupChat = new Channel('group_id', 2);
```

### 消息类型

| 类型 | 值 | 说明 |
|------|-----|------|
| 文本消息 | 1 | 普通文本 |
| 图片消息 | 2 | 图片 |
| 命令消息 | 99 | 业务命令 |
| 信号消息 | 21000 | Signal 加密消息 |

---

## 初始化配置

### 完整配置示例

```typescript
import WKSDK from 'wukongimjssdk';

const sdk = WKSDK.shared();

// 基础配置
sdk.config = {
    addr: 'wss://im.example.com/ws',  // WebSocket 地址
    uid: 'user_001',                   // 用户 ID
    token: 'your_token',               // 认证 Token
    
    // 可选配置
    debug: true,                       // 开启调试模式
    heartbeatInterval: 30000,          // 心跳间隔 (毫秒)
    receiptFlushInterval: 2000,         // 已读回执批量发送间隔
    sendFrequency: 100,                // 消息发送频率
    sendCountOfEach: 5,                // 每次发送消息数量
};
```

### 设置数据提供者

数据提供者用于从服务端获取数据：

```typescript
sdk.config.provider = {
    // 获取频道信息
    channelInfoCallback: async (channel) => {
        const response = await fetch(`/api/channel/${channel.channelID}`);
        return await response.json();
    },
    
    // 同步会话列表
    syncConversationsCallback: async () => {
        const response = await fetch('/api/conversations');
        return await response.json();
    },
    
    // 同步历史消息
    syncMessagesCallback: async (channel, lastMsgSeq) => {
        const response = await fetch(`/api/messages/${channel.channelID}?from=${lastMsgSeq}`);
        return await response.json();
    },
    
    // 同步订阅者
    syncSubscribersCallback: async (channel) => {
        const response = await fetch(`/api/subscribers/${channel.channelID}`);
        return await response.json();
    },
    
    // 媒体上传
    messageUploadTaskCallback: async (task) => {
        const formData = new FormData();
        formData.append('file', task.file);
        const response = await fetch('/api/upload', { method: 'POST', body: formData });
        return await response.json();
    }
};
```

---

## 连接管理

### 建立连接

```typescript
// 监听连接状态
sdk.connectManager.addConnectStatusListener((status) => {
    switch (status) {
        case 0: // Disconnect
            console.log('连接断开');
            break;
        case 1: // Connected
            console.log('连接成功');
            break;
        case 2: // Connecting
            console.log('连接中...');
            break;
        case 3: // ConnectFail
            console.log('连接失败');
            break;
        case 4: // ConnectKick
            console.log('被踢出');
            break;
    }
});

// 建立连接
sdk.connect();
```

### 断开连接

```typescript
// 主动断开（不会自动重连）
sdk.disconnect();
```

### 重新连接

连接断开后，SDK 会自动尝试重连。如需手动重连：

```typescript
sdk.connectManager.reConnect();
```

---

## 消息收发

### 发送文本消息

```typescript
const channel = new Channel('channel_id', 1);
const text = new MessageText('这是一条文本消息');

// 发送消息
const result = await sdk.chatManager.send(text, channel);
console.log('消息发送成功', result.clientSeq);
```

### 发送图片消息

```typescript
const imageMsg = new MessageImage();
imageMsg.url = 'https://example.com/image.jpg';
imageMsg.width = 1920;
imageMsg.height = 1080;

await sdk.chatManager.send(imageMsg, channel);
```

### 发送命令消息

```typescript
const cmd = new CMDContent();
cmd.cmd = 'typing';  // 自定义命令
cmd.param = JSON.stringify({ action: 'start' });

await sdk.chatManager.send(cmd, channel);
```

### 接收消息

```typescript
// 监听消息
sdk.chatManager.addMessageListener((message) => {
    console.log('收到新消息:', message);
    
    // 获取消息内容
    const content = message.content;
    if (content instanceof MessageText) {
        console.log('文本内容:', content.text);
    }
});

// 监听特定频道的消息
sdk.chatManager.addMessageListener((message, channel) => {
    if (channel.channelID === 'target_channel') {
        console.log('收到目标频道消息:', message);
    }
}, channel);
```

### 同步历史消息

```typescript
// 从指定位置同步消息
sdk.chatManager.syncMessages(channel, {
    limit: 20,
    startMessageSeq: 0,  // 从最早的消息开始
    pullInterval: 100    // 拉取间隔
});
```

### 注册自定义消息类型

```typescript
// 注册自定义消息内容类型
sdk.register(1001, () => new CustomMessageContent());

// 或者使用 factor 注册
sdk.registerFactor((contentType) => {
    if (contentType === 1001) {
        return new CustomMessageContent();
    }
    return undefined;
});
```

---

## 频道管理

### 订阅频道

```typescript
// 订阅频道
sdk.onSubscribe(channel, (subscribers) => {
    console.log('订阅者列表:', subscribers);
});

// 订阅带选项
sdk.onSubscribe(channel, listener, { topics: ['online'] });
```

### 取消订阅

```typescript
sdk.onUnsubscribe(channel);
```

### 获取频道信息

```typescript
const info = await sdk.channelManager.fetchChannelInfo(channel);
console.log('频道信息:', info);
```

### 获取订阅者列表

```typescript
const subscribers = await sdk.channelManager.getSubscribes(channel);
console.log('订阅者:', subscribers);
```

---

## 会话管理

### 同步会话列表

```typescript
sdk.conversationManager.sync();
```

### 监听会话变化

```typescript
// 添加会话监听
sdk.conversationManager.addConversationListener((conversation, action) => {
    switch (action) {
        case 'add':
            console.log('新增会话:', conversation);
            break;
        case 'update':
            console.log('更新会话:', conversation);
            break;
        case 'remove':
            console.log('删除会话:', conversation);
            break;
    }
});
```

### 操作会话

```typescript
// 查找会话
const conversation = sdk.conversationManager.findConversation(channel);

// 删除会话
sdk.conversationManager.removeConversation(channel);

// 更新会话
sdk.conversationManager.updateOrAddConversation(conversation);
```

---

## 事件监听

### 连接状态事件

```typescript
sdk.connectManager.addConnectStatusListener((status) => {
    console.log('连接状态变化:', status);
});
```

### 消息事件

```typescript
// 消息发送中
sdk.chatManager.addProgressListener((msg, percent) => {
    console.log(`发送进度: ${percent}%`);
});

// 消息发送成功
sdk.chatManager.addSendackListener((packet) => {
    console.log('消息发送成功');
});
```

### 错误事件

```typescript
sdk.eventManager.addErrorListener((error) => {
    console.error('SDK 错误:', error);
});
```

### 踢出事件

```typescript
sdk.connectManager.addKickListener((reason) => {
    console.log('被踢出原因:', reason);
    // 重新登录等处理
});
```

---

## 安全机制

### 密钥交换

SDK 使用 Curve25519 进行 DH 密钥交换：

```
客户端                          服务端
   │                               │
   │──── 生成密钥对 ────────►       │
   │      (clientKey)              │
   │                               │
   │◄─── 返回 serverKey ────       │
   │                               │
   │──── 计算 sharedKey ────►       │
   │   ECDH(client, server)       │
```

### 消息加密

所有消息使用 AES-128-CBC 加密：

```typescript
// SDK 内部自动处理加密解密
// 发送时：消息内容 → AES 加密 → 添加校验码 → 发送
// 接收时：接收 → 校验 → 解密 → 业务处理
```

### 消息签名验证

每条消息都包含 `msgKey`，用于验证消息完整性：

```typescript
// SDK 自动验证 msgKey
// 如果验证失败，消息会被丢弃并记录日志
```

---

## 进阶功能

### 已读回执

```typescript
// 标记消息已读
sdk.receiptManager.addReaded(channel, messageSeq);

// 监听已读状态变化
sdk.receiptManager.addReceiptListener((receipt) => {
    console.log('消息已读:', receipt);
});
```

### 提醒功能

```typescript
// 同步提醒
sdk.reminderManager.sync();

// 标记提醒完成
sdk.reminderManager.done([reminderId1, reminderId2]);

// 监听提醒
sdk.reminderManager.addReminderListener((reminders) => {
    console.log('新提醒:', reminders);
});
```

### 任务管理

```typescript
// 添加任务
sdk.taskManager.addTask({
    taskID: 'task_001',
    type: 'upload',
    data: { file: file },
    progress: (p) => console.log(`进度: ${p}%`),
    success: () => console.log('成功'),
    fail: (err) => console.error('失败', err),
});

// 取消任务
sdk.taskManager.cancelTask('task_001');
```

### 平台适配

SDK 支持多平台，自动检测运行环境：

```typescript
// 检测平台
if (sdk.config.platform === 'uni') {
    // UniApp 平台
} else if (sdk.config.platform === 'wx') {
    // 微信小程序
} else {
    // Web 浏览器
}
```

---

## 常见问题

### Q: 消息发送失败怎么办？

检查网络连接和服务器状态，SDK 会自动重试。可以通过监听 `sendack` 事件获取发送结果。

### Q: 如何处理断线重连？

SDK 内置自动重连机制，默认心跳间隔 60 秒。如需自定义重连策略，可监听连接状态手动处理。

### Q: 如何实现消息漫游？

在 `syncMessagesCallback` 中实现从服务端获取历史消息的逻辑。

### Q: 如何支持 Typing 状态？

发送命令消息 `typing`，对方收到后显示 "对方正在输入..."。

---

## 更多资源

- **在线文档**: https://githubim.com/sdk/jssdk/intro.html
- **在线体验**: http://imdemo.githubim.com
- **GitHub**: https://github.com/WuKongIM/WuKongIMJSSDK

---

## API 速查

### WKSDK.shared()

获取 SDK 单例实例。

### sdk.connect()

建立 WebSocket 连接。

### sdk.disconnect()

断开连接（不自动重连）。

### sdk.chatManager.send(content, channel)

发送消息到指定频道。

### sdk.onSubscribe(channel, listener)

订阅频道消息。

### sdk.onUnsubscribe(channel)

取消订阅。

### sdk.conversationManager.sync()

同步最近会话列表。

### sdk.channelManager.fetchChannelInfo(channel)

获取频道信息。

---

*文档版本: 1.3.5*