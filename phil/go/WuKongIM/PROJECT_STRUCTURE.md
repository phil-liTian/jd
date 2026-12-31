# WuKongIM 项目结构文档

## 项目概述

WuKongIM 是一个高性能的即时通讯（IM）中间件项目，采用 Go 语言开发，支持分布式部署、高可用性和水平扩展。

---

## 目录结构

```
WuKongIM/
├── cmd/                    # 命令行入口
├── pkg/                    # 核心业务包（公共库）
├── internal/               # 内部包（应用层逻辑）
├── demo/                   # 演示程序
├── web/                    # Web 管理界面
├── docker/                 # Docker 配置
├── docs/                   # 文档
├── scripts/                # 脚本工具
├── resources/              # 资源文件
├── test/                   # 测试
├── .codex/                 # AI 代码助手配置
├── .joycode/               # JoyCode 配置
└── 配置文件
```

---

## 1. 命令行入口 (cmd/)

| 目录 | 说明 |
|------|------|
| [`cmd/wukongim/`](cmd/wukongim) | 主程序入口，包含配置加载和启动逻辑 |
| [`cmd/wkbench/`](cmd/wkbench) | 性能测试/基准测试工具 |

---

## 2. 核心业务包 (pkg/)

核心代码库，包含可复用的业务组件。

| 目录 | 说明 |
|------|------|
| [`pkg/channel/`](pkg/channel) | 频道（Channel）管理核心逻辑 |
| [`pkg/channelv2/`](pkg/channelv2) | 频道模块 V2 版本 |
| [`pkg/cluster/`](pkg/cluster) | 集群管理模块 |
| [`pkg/controller/`](pkg/controller) | 控制器模块 |
| [`pkg/metrics/`](pkg/metrics) | 指标收集模块 |
| [`pkg/observability/`](pkg/observability) | 可观测性（监控/日志/追踪） |
| [`pkg/protocol/`](pkg/protocol) | 通讯协议定义 |
| [`pkg/raftlog/`](pkg/raftlog) | Raft 日志模块 |
| [`pkg/slot/`](pkg/slot) | 槽位分片管理 |
| [`pkg/transport/`](pkg/transport) | 传输层实现 |
| [`pkg/wklog/`](pkg/wklog) | 日志组件 |

---

## 3. 内部包 (internal/)

应用层代码，不对外暴露的实现细节。

| 目录 | 说明 |
|------|------|
| [`internal/access/`](internal/access) | 访问控制/权限管理 |
| [`internal/app/`](internal/app) | 应用层核心 |
| [`internal/bench/`](internal/bench) | 性能基准测试 |
| [`internal/contracts/`](internal/contracts) | 契约/接口定义 |
| [`internal/gateway/`](internal/gateway) | 网关服务 |
| [`internal/log/`](internal/log) | 日志模块 |
| [`internal/observability/`](internal/observability) | 可观测性 |
| [`internal/runtime/`](internal/runtime) | 运行时管理 |
| [`internal/usecase/`](internal/usecase) | 用例层（业务逻辑编排） |

---

## 4. 演示程序 (demo/)

| 目录 | 说明 |
|------|------|
| [`demo/chatdemo/`](demo/chatdemo) | 聊天演示应用（Vue 3 + TypeScript） |

---

## 5. Web 管理界面 (web/)

前端管理界面，使用现代前端技术栈。

- **技术栈**: Vue 3 + TypeScript + Vite
- **功能**: 管理面板、监控视图等

---

## 6. Docker 配置 (docker/)

| 目录 | 说明 |
|------|------|
| [`docker/conf/`](docker/conf) | 节点配置文件 |
| [`docker/observability/`](docker/observability) | 可观测性配置（Grafana/Prometheus） |
| [`docker/sim/`](docker/sim) | 模拟环境配置 |

---

## 7. 文档 (docs/)

| 目录 | 说明 |
|------|------|
| [`docs/development/`](docs/development) | 开发指南文档 |
| [`docs/raw/`](docs/raw) | 原始设计文档和分析 |
| [`docs/superpowers/`](docs/superpowers) | 高级功能和计划 |
| [`docs/wiki/`](docs/wiki) | Wiki 知识库 |

---

## 8. 脚本工具 (scripts/)

自动化脚本，包括：
- 开发环境模拟
- 性能调优测试
- 冒烟测试

---

## 9. 资源文件 (resources/)

| 目录 | 说明 |
|------|------|
| [`resources/2.0-screen/`](resources/2.0-screen) | 2.0 版本截图 |
| [`resources/api/`](resources/api) | API 文档 |
| [`resources/architecture/`](resources/architecture) | 架构图 |
| [`resources/case/`](resources/case) | 案例资料 |
| [`resources/images/`](resources/images) | 图片资源 |
| [`resources/video/`](resources/video) | 视频教程 |

---

## 10. 配置文件

| 文件 | 说明 |
|------|------|
| `wukongim.conf.example` | 主配置文件示例 |
| `docker-compose.yml` | Docker Compose 编排 |
| `Dockerfile` | Docker 镜像构建 |
| `go.mod` / `go.sum` | Go 依赖管理 |

---

## 11. 其他配置目录

| 目录 | 说明 |
|------|------|
| [`.codex/`](.codex) | AI 代码助手配置（Skills） |
| [`.joycode/`](.joycode) | JoyCode IDE 配置 |
| [`test/e2e/`](test/e2e) | 端到端测试 |

---

## 架构分层

```
┌─────────────────────────────────────────┐
│              Web (web/)                  │  前端层
├─────────────────────────────────────────┤
│           Gateway (internal/gateway)     │  网关层
├─────────────────────────────────────────┤
│      Controller (pkg/controller)         │  控制层
├─────────────────────────────────────────┤
│      UseCase (internal/usecase)          │  用例层
├─────────────────────────────────────────┤
│      Channel (pkg/channel)               │  业务层
│      Cluster (pkg/cluster)               │
│      Slot (pkg/slot)                     │
├─────────────────────────────────────────┤
│      Transport (pkg/transport)            │  传输层
│      Protocol (pkg/protocol)             │
├─────────────────────────────────────────┤
│      RaftLog (pkg/raftlog)               │  存储层
│      Metrics (pkg/metrics)               │
└─────────────────────────────────────────┘
```

---

## 技术栈

- **后端**: Go
- **前端**: Vue 3 + TypeScript + Vite
- **容器化**: Docker + Docker Compose
- **监控**: Prometheus + Grafana
- **协议**: 自定义 IM 协议

---

*文档生成时间: 2026-05-27*