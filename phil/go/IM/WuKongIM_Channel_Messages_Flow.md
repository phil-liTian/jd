# WuKongIM SDK 根据 Channel 获取聊天内容流程分析

## 概述

本文档分析 WuKongIM JSSDK 中如何根据 `Channel` 获取聊天内容的完整流程。

## 核心数据结构

### 1. Channel（频道）

```typescript
// 位置: .source/WuKongIMJSSDK/src/model.ts:10-38
export class Channel {
    channelID!: string;      // 频道ID
    channelType!: number;   // 频道类型 (1=单聊, 2=群聊)

    public getChannelKey() {
        return `${this.channelID}-${this.channelType}`;
    }
}
```

### 2. Conversation（会话）

```typescript
// 位置: .source/WuKongIMJSSDK/src/model.ts:330-344
export class Conversation {
    channel!: Channel;                    // 频道
    unread!: number;                       // 未读消息数
    lastMessage?: Message;                 // 最后一条消息
    _remoteExtra!: ConversationExtra;      // 远程扩展数据

    // 获取频道信息
    public get channelInfo() {
        return WKSDK.shared().channelManager.getChannelInfo(this.channel);
    }
}
```

### 3. Message（消息）

```typescript
// 位置: .source/WuKongIMJSSDK/src/model.ts:85-140
export class Message {
    messageID!: string;      // 消息唯一ID
    messageSeq!: number;     // 消息序列号
    channel!: Channel;       // 所属频道
    content!: MessageContent; // 消息内容
    timestamp!: number;     // 发送时间
}
```

### 4. ChannelInfo（频道信息）

```typescript
// 位置: .source/WuKongIMJSSDK/src/model.ts:285-295
export class ChannelInfo {
    channel!: Channel;      // 频道
    title!: string;          // 频道标题
    logo!: string;          // 频道Logo
    mute!: boolean;          // 是否免打扰
    top!: boolean;           // 是否置顶
    online: boolean = false; // 是否在线
}
```

## 获取聊天内容的完整流程

### 流程图

```
UI层 (Chat.vue)
    │
    ▼
ChatManager.syncMessages(channel, opts)
    │
    ▼
Provider.syncMessagesCallback (数据源接口)
    │
    ▼
业务后端 API / WuKongIM Server
    │
    ▼
返回 Message[] 数组
```

### 详细步骤

#### Step 1: 创建 Channel 对象

```typescript
// 位置: .source/WuKongIMJSSDK/examples/src/view/Chat.vue:305-310
// 创建单聊频道
const channel = new Channel("user_id", ChannelTypePerson);

// 创建群聊频道
const channel = new Channel("group_id", ChannelTypeGroup);
```

#### Step 2: 调用 ChatManager.syncMessages 获取消息

```typescript
// 位置: .source/WuKongIMJSSDK/src/chat_manager.ts:85-92
async syncMessages(channel: Channel, opts: SyncOptions): Promise<Message[]> {
    if (!WKSDK.shared().config.provider.syncMessagesCallback) {
        throw new Error("没有设置 syncMessagesCallback");
    }
    return WKSDK.shared().config.provider.syncMessagesCallback!(channel, opts);
}
```

#### Step 3: 定义 SyncOptions 同步选项

```typescript
// 位置: .source/WuKongIMJSSDK/src/model.ts:505-513
export class SyncOptions {
    startMessageSeq: number = 0;    // 开始消息序列号
    endMessageSeq: number = 0;       // 结束消息序列号
    limit: number = 30;              // 每次限制数量
    pullMode: PullMode = PullMode.Down;  // 拉取模式
}

export enum PullMode {
    Down = 0, // 向下拉取（获取更旧的消息）
    Up = 1    // 向上拉取（获取最新的消息）
}
```

#### Step 4: 数据源回调实现

```typescript
// 位置: .source/WuKongIMJSSDK/examples/src/services/datasource.ts:6-11
WKSDK.shared().config.provider.syncMessagesCallback = async (channel: Channel, opts: SyncOptions) => {
    const resultMessages = await APIClient.shared.syncMessages(channel, opts);
    return resultMessages;
}
```

#### Step 5: API 调用获取消息

```typescript
// 位置: .source/WuKongIMJSSDK/examples/src/services/APIClient.ts:96-119
syncMessages = async (channel: Channel, opts: SyncOptions) => {
    const resp = await APIClient.shared.post('/channel/messagesync', {
        login_uid: WKSDK.shared().config.uid,
        channel_id: channel.channelID,
        channel_type: channel.channelType,
        start_message_seq: opts.startMessageSeq,
        end_message_seq: opts.endMessageSeq,
        pull_mode: opts.pullMode,
        limit: opts.limit
    });
    
    const messageList = resp["messages"];
    const resultMessages = messageList.map(msg => Convert.toMessage(msg));
    return resultMessages;
}
```

## 获取频道信息 (ChannelInfo)

### 方法一: 从缓存获取

```typescript
// 位置: .source/WuKongIMJSSDK/src/channel_manager.ts:97-99
getChannelInfo(channel: Channel): ChannelInfo | undefined {
    return this.channelInfocacheMap[channel.getChannelKey()];
}
```

使用示例:

```typescript
// 获取缓存中的频道信息
const channelInfo = WKSDK.shared().channelManager.getChannelInfo(channel);
if (channelInfo) {
    console.log(channelInfo.title);  // 频道标题
    console.log(channelInfo.logo);  // 频道Logo
}
```

### 方法二: 从服务器获取

```typescript
// 位置: .source/WuKongIMJSSDK/src/channel_manager.ts:52-72
async fetchChannelInfo(channel: Channel) {
    const channelKey = channel.getChannelKey();
    const has = this.requestQueueMap.get(channelKey);
    if (has) return;

    try {
        this.requestQueueMap.set(channelKey, true);
        const channelInfoModel = await WKSDK.shared().config.provider.channelInfoCallback(channel);
        this.channelInfocacheMap[channelKey] = channelInfoModel;
        if (channelInfoModel) {
            this.notifyListeners(channelInfoModel);
        }
    } finally {
        this.requestQueueMap.delete(channelKey);
    }
}
```

### 数据源回调实现

```typescript
// 位置: .source/WuKongIMJSSDK/examples/src/services/datasource.ts:20-46
WKSDK.shared().config.provider.channelInfoCallback = async (channel: Channel) => {
    const channelInfo = new ChannelInfo();
    
    if (channel.channelType === ChannelTypePerson) {
        // 个人频道
        channelInfo.title = channel.channelID;
        channelInfo.logo = `https://api.multiavatar.com/${channel.channelID}.png`;
    } else {
        // 群聊频道
        channelInfo.title = channel.channelID;
        channelInfo.logo = `https://api.multiavatar.com/${channel.channelID}.png`;
    }
    
    channelInfo.mute = false;
    channelInfo.top = false;
    channelInfo.channel = channel;
    return channelInfo;
}
```

## Conversation 获取 ChannelInfo

```typescript
// 位置: .source/WuKongIMJSSDK/src/model.ts:342-344
// Conversation 类提供了一个便捷的 getter
public get channelInfo() {
    return WKSDK.shared().channelManager.getChannelInfo(this.channel);
}
```

使用示例:

```typescript
// 直接从 Conversation 获取 ChannelInfo
const conversation = WKSDK.shared().conversationManager.findConversation(channel);
if (conversation) {
    const info = conversation.channelInfo;
}
```

## 完整使用示例

```typescript
// 位置: .source/WuKongIMJSSDK/examples/src/view/Chat.vue:188-206
// 拉取当前会话最新消息
const pullLast = async () => {
    const msgs = await WKSDK.shared().chatManager.syncMessages(to.value, {
        limit: 15,
        startMessageSeq: 0,
        endMessageSeq: 0,
        pullMode: PullMode.Up  // 获取最新消息
    });
    
    if (msgs && msgs.length > 0) {
        messages.value.push(...msgs);
    }
}

// 下拉加载更早的消息
const pullDown = async () => {
    const firstMsg = messages.value[0];
    const limit = 15;
    
    const msgs = await WKSDK.shared().chatManager.syncMessages(to.value, {
        limit: limit,
        startMessageSeq: firstMsg.messageSeq - 1,
        endMessageSeq: 0,
        pullMode: PullMode.Down  // 获取更旧的消息
    });
    
    if (msgs && msgs.length > 0) {
        messages.value.unshift(...msgs.reverse());
    }
}
```

## 关键类说明

| 类名 | 文件位置 | 职责 |
|------|---------|------|
| `Channel` | model.ts | 表示一个聊天频道（单聊/群聊） |
| `Conversation` | model.ts | 表示一个会话，包含频道信息和最近消息 |
| `Message` | model.ts | 表示一条聊天消息 |
| `ChannelInfo` | model.ts | 频道的业务信息（标题、头像等） |
| `ChatManager` | chat_manager.ts | 管理消息的发送、接收和同步 |
| `ChannelManager` | channel_manager.ts | 管理频道信息的缓存和获取 |
| `Provider` | provider.ts | 定义数据源回调接口 |

## 消息获取的两种方式

WuKongIM 中消息获取有 **两种方式**：

### 方式一：WebSocket 实时推送（主要方式）

当有新人消息时，服务器通过 WebSocket 长连接主动推送：

```
WuKongIM Server 
    │
    │ WebSocket 推送 RecvPacket
    ▼
ChatManager.onPacket(packet)
    │
    ▼
创建 Message 对象
    │
    ▼
notifyMessageListeners(message) // 通知所有监听者
```

关键代码：

```typescript
// 位置: .source/WuKongIMJSSDK/src/chat_manager.ts:51-72
async onPacket(packet: Packet) {
    if (packet instanceof RecvPacket) {
        // 1. 消息解密
        recvPacket.payload = SecurityManager.shared().decryption(recvPacket.payload)
        console.log("消息内容-->", recvPacket)
        
        // 2. 创建 Message 对象
        const message = new Message(recvPacket)
        
        // 3. 发送已收ACK
        this.sendRecvackPacket(recvPacket);
        
        // 4. 通知消息监听者（这就是你看到消息的地方！）
        this.notifyMessageListeners(message);
    }
}
```

### 方式二：HTTP API 拉取历史消息

进入聊天页面时，通过 HTTP 请求拉取历史消息：

```typescript
// 位置: .source/WuKongIMJSSDK/examples/src/view/Chat.vue:188-206
const pullLast = async () => {
    // 只有这里才会发起 HTTP 请求
    const msgs = await WKSDK.shared().chatManager.syncMessages(to.value, {
        limit: 15,
        pullMode: PullMode.Up
    });
    messages.value.push(...msgs);
}
```

**这就是为什么你在浏览器 Network 里看不到请求的原因**：实时消息走的是 WebSocket，不是 HTTP！

## WebSocket 二进制协议解析

WuKongIM 使用自定义二进制协议，消息通过 WebSocket 传输的二进制数据进行解析。

### 解析流程

```
WebSocket 二进制数据
        │
        ▼
┌─────────────────────────┐
│   decodeFramer()        │  ← 解析帧头
│   - packetType (4bit)   │
│   - flags (4bit)        │
│   - remainingLength     │
└─────────────────────────┘
        │
        ▼
┌─────────────────────────┐
│   根据 packetType        │
│   调用对应解码器         │
└─────────────────────────┘
        │
        ▼
   RecvPacket / SendPacket 等
```

### 帧头格式 ([`proto.ts:445-460`](.source/WuKongIMJSSDK/src/proto.ts:445))

```typescript
decodeFramer(decode: Decoder): Packet {
    const b = decode.readByte();  // 1字节
    // bit布局: [packetType(4bit) | dup(1bit) | syncOnce(1bit) | reddot(1bit) | noPersist(1bit)]
    
    f.noPersist = (b & 0x01) > 0;
    f.reddot = ((b >> 1) & 0x01) > 0;
    f.syncOnce = ((b >> 2) & 0x01) > 0;
    f.dup = ((b >> 3) & 0x01) > 0;
    f.packetType = b >> 4;
    f.remainingLength = decode.readVariableLength();  // MQTT风格可变长
}
```

### RecvPacket 消息体解析 ([`proto.ts:391-408`](.source/WuKongIMJSSDK/src/proto.ts:391))

```typescript
decodeRecvPacket(f: Packet, decode: Decoder) {
    const p = new RecvPacket();
    p.setting = Setting.fromUint8(decode.readByte())     // 1B
    p.msgKey = decode.readString()                        // 2B长度 + 内容
    p.fromUID = decode.readString()                       // 2B长度 + 内容
    p.channelID = decode.readString()                     // 2B长度 + 内容
    p.channelType = decode.readByte()                     // 1B
    p.expire = decode.readInt32()                         // 4B
    p.clientMsgNo = decode.readString()                   // 2B长度 + 内容
    p.messageID = decode.readInt64().toString()           // 8B
    p.messageSeq = decode.readInt32()                      // 4B
    p.timestamp = decode.readInt32()                       // 4B
    p.payload = decode.readRemaining()                    // 剩余全部
    return p;
}
```

### Decoder 工具类 ([`decoder.ts`](.source/WuKongIMJSSDK/src/decoder.ts))

```typescript
readByte(): number {           // 读取1字节
    return this.data[this.offset++];
}

readInt32(): number {          // 读取4字节整数
    return Number(this.readNum(4));
}

readString(): string {          // 读取字符串
    const len = this.readInt16();  // 先读2字节长度
    const strUint8Array = this.data.slice(this.offset, this.offset + len);
    this.offset += len;
    return this.uintToString(Array.from(strUint8Array));
}

readVariableLength(): number {  // MQTT风格可变长编码
    let rLength = 0, multiplier = 0;
    while (multiplier < 27) {
        const b = this.readByte();
        rLength |= (b & 127) << multiplier;
        if ((b & 128) == 0) break;
        multiplier += 7;
    }
    return rLength;
}
```

### 数据格式图解

```
┌──────────────────────────────────────────────────────────────┐
│                     RECV 消息包                               │
├──────────────────────────────────────────────────────────────┤
│  帧头 (1-4字节)                                              │
│  ┌────────┬────────┬──────────────────┐                       │
│  │type(4) │flags(4)│ remainingLength │                       │
│  └────────┴────────┴──────────────────┘                       │
├──────────────────────────────────────────────────────────────┤
│  Body                                                        │
│  ┌────────┬────────┬────────┬────────┬────────┬──────────────┐ │
│  │setting │ msgKey  │ fromUID │channelID│channelType│  expire   │ │
│  │  (1B)  │  (str)  │  (str)  │  (str)  │   (1B)    │   (4B)    │ │
│  ├────────┴─────────┴────────┴────────┴────────┴──────────────┤ │
│  │ clientMsgNo  │ messageID  │ messageSeq │ timestamp │         │ │
│  │    (str)    │   (8B)    │   (4B)     │   (4B)    │         │ │
│  ├─────────────┴────────────┴────────────┴──────────┤          │ │
│  │              payload (剩余全部)                     │          │ │
│  └────────────────────────────────────────────────┘          │ │
└──────────────────────────────────────────────────────────────┘
```

## 总结

WuKongIM SDK 通过以下方式实现根据 Channel 获取聊天内容：

1. **Channel 作为唯一标识**: 每个聊天对象通过 `channelID` 和 `channelType` 唯一标识
2. **WebSocket 实时推送**: 收到 `RecvPacket` 后通过 `notifyMessageListeners` 分发消息（主要方式）
3. **ChatManager.syncMessages**: HTTP API 拉取历史消息（进入页面时使用）
4. **ChannelManager.getChannelInfo**: 提供频道信息缓存和获取能力
5. **Provider 回调模式**: 通过回调接口接入业务后端，实现数据解耦