# WuKongIM 学习指南

## 目录

- [项目概述](#项目概述)
- [学习路径](#学习路径)
- [核心概念](#核心概念)
- [架构解析](#架构解析)
- [代码阅读顺序](#代码阅读顺序)
- [关键模块详解](#关键模块详解)
- [实践指南](#实践指南)
- [常见问题](#常见问题)

---

## 项目概述

WuKongIM 是一个高性能通用通讯服务，采用 Go 语言开发，支持分布式部署、高可用和水平扩展。

### 核心特性

| 特性 | 说明 |
|------|------|
| 去中心化 | 无单点故障，节点平等 |
| 高性能 | 单机发送并发超 20 万 |
| 自研协议 | 心跳包仅 1 字节 |
| 分布式存储 | 内置自研分布式数据库 |
| 故障自动转移 | 节点宕机自动修复 |

### 技术亮点

- **魔改 Raft 协议**: 实现 pull 模式的分布式共识
- **多组 Raft**: 支持槽位分片管理
- **Pebble KV 数据库**: 自研分布式存储引擎
- **Reactors 设计**: 高效处理并发连接

---

## 学习路径

### 阶段一：基础入门（1-2 天）

```
1. 阅读 README_CN.md 了解项目定位
2. 阅读 PROJECT_STRUCTURE.md 了解目录结构
3. 运行单机版本体验基本功能
4. 查看 web/chatdemo 了解客户端集成
```

### 阶段二：核心机制（3-5 天）

```
1. 学习 internal/FLOW.md 理解核心流程
2. 理解 Gateway 网关层
3. 理解 Message 消息发送流程
4. 理解 Delivery 投递机制
5. 理解 Presence 在线状态
```

### 阶段三：分布式深入（5-7 天）

```
1. 理解 Slot 槽位分片
2. 理解 Cluster 集群管理
3. 理解 Channel Log 复制
4. 理解 Raft 共识协议
5. 理解故障转移机制
```

### 阶段四：高级特性（持续）

```
1. 理解 Plugin 插件系统
2. 理解 Conversation 会话同步
3. 理解 CMDSync 离线同步
4. 理解可观测性设计
5. 性能调优
```

---

## 核心概念

### Channel（频道）

频道是消息传输的逻辑通道，支持多种类型：

| 类型 | ChannelType | 说明 |
|------|-------------|------|
| 个人会话 | Person | 两人对话 |
| 群组 | Group | 多人群聊 |
| 客服 | CustomerService | 客服会话 |
| 社区 | Community | 社区资讯 |
| 代理 | Agent | AI 代理 |

### Slot（槽位）

- 按 UID hash 分配槽位
- 每个 Slot 有独立的 Raft 组
- 支持槽位间的数据迁移

### Message（消息）

消息生命周期：

```
Send → Append → Committed → Dispatched → Delivered → Acked
```

### Session（会话）

客户端连接会话，管理：

- 连接状态
- 心跳
- 消息路由

---

## 架构解析

### 分层架构

```
┌─────────────────────────────────────────┐
│              Web (web/)                  │  前端层
├─────────────────────────────────────────┤
│           Gateway (internal/gateway)     │  网关层
├─────────────────────────────────────────┤
│      Controller (pkg/controller)          │  控制层
├─────────────────────────────────────────┤
│      UseCase (internal/usecase)          │  用例层
├─────────────────────────────────────────┤
│      Channel (pkg/channel)               │  业务层
│      Cluster (pkg/cluster)               │
│      Slot (pkg/slot)                    │
├─────────────────────────────────────────┤
│      Transport (pkg/transport)            │  传输层
│      Protocol (pkg/protocol)             │
├─────────────────────────────────────────┤
│      RaftLog (pkg/raftlog)               │  存储层
│      Metrics (pkg/metrics)               │
└─────────────────────────────────────────┘
```

### 核心组件关系

```
App (应用入口)
  ├── Gateway (客户端接入)
  │     └── Transport (网络传输)
  │           └── Protocol (协议编解码)
  ├── API (HTTP 接口)
  ├── Cluster (集群管理)
  │     ├── Slot (槽位分片)
  │     └── RaftLog (日志复制)
  ├── Channel (频道核心)
  └── Runtime (运行时)
        ├── Delivery (投递管理)
        ├── Presence (在线状态)
        └── Conversation (会话同步)
```

---

## 代码阅读顺序

### 推荐顺序

#### 1. 入口与配置

```
cmd/wukongim/main.go          # 程序入口
wukongim.conf.example         # 配置示例
internal/app/app.go           # 应用层入口
```

#### 2. 基础设施层

```
pkg/protocol/                 # 协议定义
pkg/transport/                # 传输层
pkg/wklog/                    # 日志组件
pkg/metrics/                  # 指标收集
```

#### 3. 网关接入层

```
internal/gateway/             # 网关
internal/access/gateway/      # 网关处理器
```

#### 4. 核心业务层

```
internal/runtime/             # 运行时
  ├── delivery/               # 投递
  ├── presence/               # 在线状态
  ├── channelmeta/            # 频道元数据
  └── channelplane/           # 频道平面
```

#### 5. 用例层

```
internal/usecase/             # 业务用例
  ├── message/                # 消息
  ├── conversation/           # 会话
  ├── cmdsync/                # CMD同步
  └── channel/                # 频道
```

#### 6. 分布式层

```
pkg/cluster/                  # 集群管理
pkg/slot/                     # 槽位管理
pkg/channel/                  # 频道管理
pkg/raftlog/                  # Raft日志
```

---

## 关键模块详解

### 1. Gateway（网关层）

**职责**: 客户端连接管理、协议解析、消息路由

**核心文件**:
- `internal/gateway/gateway.go` - 网关主逻辑
- `internal/access/gateway/handler.go` - 帧处理器

**流程**:
```
客户端连接 → Session 创建 → 认证 → 激活
     ↓
接收帧 → 协议解析 → 路由到用例层
     ↓
发送帧 → 协议编码 → 推送到客户端
```

### 2. Message（消息模块）

**职责**: 消息发送、存储、确认

**核心文件**:
- `internal/usecase/message/app.go` - 消息用例
- `internal/runtime/channelplane/` - 频道平面

**消息发送流程**:
```
SendCommand → 权限校验 → 插件Hook → AppendBatch
     ↓
Committed → Dispatcher → Delivery/Conversation
     ↓
返回 SendResult
```

### 3. Delivery（投递模块）

**职责**: 消息投递、Ack 管理、重试

**核心文件**:
- `internal/runtime/delivery/manager.go` - 投递管理器
- `pkg/raftlog/` - 日志复制

**投递流程**:
```
Submit → Resolve(解析订阅者) → Push(推送到在线节点)
     ↓
等待 Ack → 重试/超时处理
```

### 4. Presence（在线状态）

**职责**: 在线状态管理、设备路由

**核心文件**:
- `internal/usecase/presence/app.go` - 在线用例
- `internal/runtime/online/registry.go` - 在线注册表

**激活流程**:
```
Activate → Register(本地) → RegisterAuthoritative(权威)
     ↓
返回 RouteAction(踢旧设备等)
```

### 5. Cluster（集群）

**职责**: 节点管理、槽位分配、故障检测

**核心文件**:
- `pkg/cluster/` - 集群管理
- `pkg/slot/` - 槽位管理

### 6. Channel（频道）

**职责**: 频道资料、订阅者管理

**核心文件**:
- `pkg/channel/` - 频道核心
- `internal/usecase/channel/` - 频道用例

---

## 实践指南

### 本地开发

#### 单机运行

```bash
# 编译
go build -o wukongim main.go

# 运行
go run main.go

# 或指定配置
go run main.go --config config/wk.yaml
```

#### 分布式运行

```bash
# 节点1
go run main.go --config ./exampleconfig/cluster1.yaml

# 节点2
go run main.go --config ./exampleconfig/cluster2.yaml

# 节点3
go run main.go --config ./exampleconfig/cluster3.yaml
```

### Docker 部署

```bash
# 克隆
git clone https://github.com/WuKongIM/WuKongIM.git

# 集群模式
cd docker/cluster
sudo docker compose up -d

# 访问
后台管理: http://127.0.0.1:15300/web
聊天演示: http://127.0.0.1:15172/login
```

### 客户端集成

#### JavaScript SDK

```typescript
import { WKIM, WKIMChannelType, WKIMEvent } from 'easyjssdk';

// 1. 初始化
const im = WKIM.init("ws://your-server:5200", {
    uid: "user_id",
    token: "auth_token"
});

// 2. 监听事件
im.on(WKIMEvent.Connect, () => {
    console.log("已连接");
});

im.on(WKIMEvent.Message, (message) => {
    console.log("收到消息:", message);
});

im.on(WKIMEvent.Error, (error) => {
    console.error("错误:", error);
});

// 3. 连接
await im.connect();

// 4. 发送消息
const result = await im.send("target_uid", WKIMChannelType.Person, {
    type: "text",
    content: "Hello!"
});
```

### 性能测试

```bash
# 使用 wkbench
go run cmd/wkbench/main.go --config bench.yaml

# 查看报告
cat report.json
```

### 调试技巧

#### 日志查看

```bash
# 应用日志
tail -f logs/app.log

# 错误日志
tail -f logs/error.log

# 告警日志
tail -f logs/warn.log
```

#### 监控指标

```
# Prometheus 端点
http://localhost:5300/metrics

# Grafana 面板
http://localhost:5300/grafana
```

#### 常见问题排查

| 问题 | 可能原因 | 排查方式 |
|------|---------|---------|
| 连接失败 | 端口不通、防火墙 | 检查网络、防火墙配置 |
| 消息发送慢 | 网络延迟、队列积压 | 查看 metrics 指标 |
| 节点通信异常 | Raft 选主失败 | 检查集群状态 |
| 投递失败 | 目标不在线 | 确认客户端连接状态 |

---

## 常见问题

### Q: 如何理解去中心化设计？

每个节点都是平等的，都可以独立提供服务。节点之间通过 Raft 协议保持数据一致，任意节点宕机不影响整体服务。

### Q: 消息如何保证不丢失？

1. 消息先写入 Raft 日志，达成共识后才返回
2. 已提交消息会异步分发到投递队列
3. 投递失败会自动重试
4. 离线消息可从 Channel Log 补偿

### Q: 如何实现水平扩展？

新增节点后，Controller 会自动分配槽位范围，数据会自动迁移到新节点。无需停机，无需手动干预。

### Q: 为什么选择自研协议？

1. 极致性能：心跳包仅 1 字节
2. 精确控制：按需设计，无冗余
3. 安全性：支持端到端加密

### Q: 如何接入自定义消息类型？

通过 Plugin 系统实现：

1. 创建插件项目
2. 实现 `Send`、`Receive` 等钩子
3. 编译为 `.wkp` 文件
4. 部署到 WuKongIM

---

## 参考资源

- [官方文档](https://githubim.com)
- [协议规范](https://githubim.com/server/advance/proto.html)
- [部署指南](https://githubim.com/install)
- [SDK 列表](./README_CN.md#配套sdk源码和demo)

---

*文档版本: v1.0*
*最后更新: 2026-05-27*