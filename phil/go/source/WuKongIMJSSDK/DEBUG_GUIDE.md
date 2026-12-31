# WuKongIMJSSDK 调试指南

本文档详细介绍如何调试 WuKongIMJSSDK 项目，包括 SDK 源码调试、WebSocket 流量分析、断点调试等常用技巧。

---

## 目录

1. [环境准备](#环境准备)
2. [SDK 源码调试](#sdk-源码调试)
3. [示例项目调试](#示例项目调试)
4. [WebSocket 流量分析](#websocket-流量分析)
5. [浏览器开发者工具](#浏览器开发者工具)
6. [常见调试场景](#常见调试场景)
7. [VSCode 调试配置](#vscode-调试配置)

---

## 环境准备

### 安装依赖

```bash
# 安装 SDK 依赖
yarn install

# 安装示例项目依赖
cd examples && yarn install
```

### 启动 WuKongIM 服务端

调试前需要确保有可用的 IM 服务端：

```bash
# 使用 Docker 启动（推荐）
docker run -d -p 5001:5001 -p 8001:8001 wukongim/wukongim

# 或自行部署 WuKongIM 服务端
# 参考: https://github.com/WuKongIM/WuKongIM
```

---

## SDK 源码调试

### 方式一：直接调试源码

examples 项目已配置为直接引用源码：

```typescript
// examples/src/services/datasource.ts
import { WKSDK } from "../../../src/sdk"
```

这种方式下修改源码会实时反映到 examples 项目中。

### 方式二：Watch 模式构建

使用 Rollup 监听模式实时构建 SDK：

```bash
# 在项目根目录运行
yarn dev

# 输出会生成到 lib/ 目录
# - lib/wukongimjssdk.umd.js  (UMD 格式)
# - lib/wukongimjssdk.esm.js  (ES Module)
# - lib/wukongimjssdk.cjs.js  (CommonJS)
```

### 方式三：生成 Source Map

修改 `tsconfig.json` 启用 sourceMap：

```json
{
  "compilerOptions": {
    "sourceMap": true,  // 改为 true
    "outDir": "./lib"
  }
}
```

然后构建：

```bash
yarn build
```

生成的 `.map` 文件会在浏览器调试器中显示原始 TypeScript 源码。

---

## 示例项目调试

### 启动示例项目

```bash
cd examples

# 启动开发服务器
yarn dev
```

默认会在 `http://localhost:5173` 启动。

### 配置调试参数

在 Login 页面配置：

1. **API 基地址**: 你的 WuKongIM 服务端地址（如 `http://127.0.0.1:5001`）
2. **登录账号**: 用户唯一 ID（可随意输入）
3. **登录密码**: 认证 Token（可随意输入）

### 示例项目目录结构

```
examples/src/
├── main.ts                    # 入口文件
├── App.vue                    # 根组件
├── router/                    # 路由配置
├── services/                  # 服务层
│   ├── APIClient.ts          # API 请求
│   ├── datasource.ts         # SDK 数据源配置
│   └── convert.ts            # 数据转换
├── components/               # 公共组件
│   └── Conversation/         # 会话列表组件
└── view/                     # 页面
    ├── Login.vue             # 登录页
    └── Chat.vue              # 聊天页
```

---

## WebSocket 流量分析

### 使用浏览器开发者工具

1. 打开 Chrome/Firefox 开发者工具（F12）
2. 切换到 **Network（网络）** 标签
3. 筛选 `ws://` 或 `wss://` 查看 WebSocket 连接
4. 点击连接查看 Frames（帧）数据

### WebSocket 调试技巧

```typescript
// 在 SDK 源码中添加日志
// src/websocket.ts
class WKWebSocket {
    // ...
    send(data: any) {
        console.log('[WS Send]', data);
        // ... 原逻辑
    }
    
    onOpen(event: any) {
        console.log('[WS Open]', event);
        // ... 原逻辑
    }
    
    onMessage(event: any) {
        console.log('[WS Receive]', event.data);
        // ... 原逻辑
    }
}
```

### 使用第三方工具

| 工具 | 说明 |
|------|------|
| [WebSocket King](https://websocketking.com) | 在线 WebSocket 客户端 |
| [Postman](https://www.postman.com) | 支持 WebSocket 测试 |
| [wscat](https://github.com/websockets/wscat) | 命令行 WebSocket 客户端 |

---

## 浏览器开发者工具

### Console 日志

SDK 支持 `debug` 模式，开启后可查看详细日志：

```typescript
// 开启调试模式
WKSDK.shared().config.debug = true;

// 查看日志输出
// [WKSDK] Connecting to: wss://...
// [WKSDK] Connected successfully
// [WKSDK] Sending message: {...}
// [WKSDK] Received message: {...}
```

### Source 面板断点

1. 打开 Source 面板
2. 在左侧文件树中找到 `src/` 目录
3. 找到要调试的文件，如 `chat_manager.ts`
4. 点击行号添加断点

### Network 面板

- **Timing**: 查看请求耗时
- **Payload**: 查看请求/响应数据
- **WebSocket Frames**: 查看实时消息帧

### Application 面板

- **Local Storage / Session Storage**: 查看存储的会话数据
- **IndexedDB**: 查看 SDK 缓存的频道/消息数据

---

## 常见调试场景

### 1. 消息发送失败

```typescript
// 监听发送失败
WKSDK.shared().chatManager.addSendackListener((packet) => {
    if (packet.result !== 0) {
        console.error('消息发送失败', packet);
    }
});

// 监听连接状态
WKSDK.shared().connectManager.addConnectStatusListener((status) => {
    console.log('连接状态:', status);
    // 0: Disconnect
    // 1: Connected
    // 2: Connecting
    // 3: ConnectFail
    // 4: ConnectKick
});
```

### 2. 消息解密失败

```typescript
// 检查密钥交换
// src/security.ts
class SecurityManager {
    // 在此处添加日志
    computeSharedKey() {
        console.log('Client Private Key:', this.clientPrivateKey);
        console.log('Server Public Key:', this.serverPublicKey);
        // ...
    }
}
```

### 3. 消息内容解析错误

```typescript
// 监听消息解析
WKSDK.shared().chatManager.addMessageListener((message) => {
    console.log('原始消息:', JSON.stringify(message));
    console.log('消息内容:', message.content);
    console.log('内容类型:', message.contentType);
});
```

### 4. 频道订阅问题

```typescript
// 监听订阅状态
WKSDK.shared().channelManager.onSubscribe(channel, (subscribers) => {
    console.log('订阅成功', subscribers);
}, {
    topics: ['message']
});

// 查看订阅列表
const subs = WKSDK.shared().channelManager.getSubscribes(channel);
console.log('当前订阅:', subs);
```

### 5. 会话同步问题

```typescript
// 监听会话变化
WKSDK.shared().conversationManager.addConversationListener((conv, action) => {
    console.log(`会话${action}:`, conv);
});

// 手动触发同步
WKSDK.shared().conversationManager.sync();
```

---

## VSCode 调试配置

### Launch.json 配置

创建 `.vscode/launch.json`：

```json
{
    "version": "0.2.0",
    "configurations": [
        {
            "type": "chrome",
            "request": "launch",
            "name": "调试示例项目",
            "url": "http://localhost:5173",
            "webRoot": "${workspaceFolder}/examples",
            "sourceMaps": true,
            "sourceMapPathOverrides": {
                "webpack:///./src/*": "${workspaceFolder}/src/*"
            }
        },
        {
            "type": "node",
            "request": "launch",
            "name": "构建 SDK",
            "cwd": "${workspaceFolder}",
            "runtimeExecutable": "yarn",
            "runtimeArgs": ["dev"],
            "console": "integratedTerminal"
        }
    ]
}
```

### 断点调试 TypeScript

1. 安装 Debugger for Chrome 扩展
2. 在 TypeScript 源码中添加断点
3. 确保 `tsconfig.json` 中 `sourceMap` 为 `true`
4. 按 F5 启动调试

### 调试技巧

```typescript
// 条件断点
// 在断点面板右键，选择 "Edit Breakpoint" -> "Expression"
// 输入条件，如: message.contentType === 1

// 日志点
// 右键断点 -> "Log Message"
// 输入: console.log(message)

// 异常断点
// 在 Breakpoints 面板勾选 "Caught Exceptions" 和 "Uncaught Exceptions"
```

---

## 调试命令速查

```bash
# 构建 SDK
yarn build

# 监听模式构建
yarn dev

# 代码格式化
yarn format

# 代码检查
yarn lint

# 启动示例项目
cd examples && yarn dev

# 安装依赖
yarn install
```

---

## 更多资源

- [悟空IM官网](https://githubim.com)
- [在线演示](http://imdemo.githubim.com)
- [WuKongIM 服务端](https://github.com/WuKongIM/WuKongIM)
- [Chrome DevTools 文档](https://developer.chrome.com/docs/devtools/)

---

*文档版本: 1.3.5*