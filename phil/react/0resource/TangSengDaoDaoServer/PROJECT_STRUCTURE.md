# 唐僧叨叨 TangSengDaoDaoServer 项目目录结构

## 项目概述

唐僧叨叨是一个运营级别的开源即时通讯聊天软件，由 [WuKongIM](https://github.com/WuKongIM/WuKongIM) 提供通讯动力。该项目是业务服务端，负责处理好友关系、群组、机器人等业务逻辑。

**技术栈**: Go 语言 (>=1.20)

---

## 目录结构详解

```
TangSengDaoDaoServer/
├── .claude/               # Claude IDE 配置目录
├── .github/               # GitHub 配置
│   ├── ISSUE_TEMPLATE/    # Issue 模板
│   └── workflows/         # GitHub Actions 工作流
├── .joycode/              # JoyCode IDE 配置
├── assets/                # 静态资源目录
├── configs/               # 配置文件
├── docker/                # Docker 相关配置
├── docs/                  # 文档和截图
├── internal/              # 内部模块注册
├── modules/               # 业务模块（核心代码）
├── pkg/                   # 公共工具包
├── testenv/               # 测试环境配置
├── main.go                # 程序入口
├── go.mod / go.sum        # Go 模块依赖
├── Dockerfile*            # Docker 构建文件
└── Makefile               # 构建脚本
```

---

## 核心目录详解

### 1. modules/ - 业务模块目录

业务层的核心代码，采用模块化设计，包含以下子模块：

| 模块 | 路径 | 说明 |
|------|------|------|
| **base** | `modules/base/` | 基础模块，包含应用配置、事件处理、Elasticsearch、短信服务等 |
| **user** | `modules/user/` | 用户模块，核心模块，包含用户管理、好友关系、设备管理、登录等 |
| **channel** | `modules/channel/` | 频道/渠道模块 |
| **common** | `modules/common/` | 公共模块，包含短号管理、应用配置等 |
| **file** | `modules/file/` | 文件模块，支持多种云存储（OSS、MinIO、七牛、SeaweedFS） |
| **group** | `modules/group/` | 群组模块，包含群管理、邀请、设置等 |
| **message** | `modules/message/` | 消息模块，包含会话管理、消息、置顶、提醒等功能 |
| **openapi** | `modules/openapi/` | 开放API模块 |
| **qrcode** | `modules/qrcode/` | 二维码模块 |
| **report** | `modules/report/` | 举报/报告模块 |
| **robot** | `modules/robot/` | 机器人模块 |
| **search** | `modules/search/` | 搜索模块 |
| **source** | `modules/source/` | 数据源模块 |
| **statistics** | `modules/statistics/` | 统计模块 |
| **webhook** | `modules/webhook/` | Webhook 模块 |
| **workplace** | `modules/workplace/` | 工作台模块 |

#### 模块内部结构

每个业务模块通常包含以下文件和目录：

```
modules/<module_name>/
├── 1module.go              # 模块注册文件
├── api*.go                 # API 处理函数（多个文件按功能划分）
├── api_*.go                # API 子模块
├── api_manager.go          # 管理类 API
├── api_*_test.go           # API 测试文件
├── const.go                # 常量定义
├── db*.go                  # 数据库操作（多个文件）
├── db_manager.go           # 数据库管理
├── event.go                # 事件处理
├── service.go              # 业务逻辑服务
├── source.go               # 数据源
├── webhook.go              # Webhook 处理
├── 1module.go              # 模块定义
├── sql/                    # 数据库迁移 SQL 文件
│   └── <module>-YYYYMMDD-XX.sql
├── swagger/                # Swagger API 文档
│   └── api.yaml
└── service/                # 额外服务（如有）
```

#### 模块详细说明

##### user 模块（最核心的模块）

```
modules/user/
├── 1module.go              # 用户模块注册
├── api.go                  # 用户主 API
├── api_device.go           # 设备管理 API
├── api_friend.go           # 好友关系 API
├── api_gitee.go            # Gitee 登录
├── api_github.go           # GitHub 登录
├── api_login_log.go        # 登录日志
├── api_maillist.go         # 通讯录 API
├── api_manager.go          # 用户管理 API
├── api_online.go           # 在线状态 API
├── api_setting.go          # 用户设置 API
├── api_usernamelogin.go    # 用户名登录
├── const.go                # 常量定义
├── db*.go                  # 数据库操作（好友、设备、在线状态等）
├── event_friend.go         # 好友事件处理
├── service.go              # 用户服务
├── source.go               # 数据源
├── webhook.go              # Webhook
└── sql/                    # 数据库迁移文件（17个）
```

##### message 模块（消息核心）

```
modules/message/
├── 1module.go              # 消息模块注册
├── api.go                  # 消息主 API
├── api_conversation.go     # 会话 API
├── api_manager.go          # 消息管理 API
├── api_pinned.go           # 置顶消息 API
├── api_reminders.go        # 提醒 API
├── const.go                # 消息类型常量
├── db*.go                  # 数据库操作（消息、对话、阅读状态等）
├── event.go                # 消息事件处理
├── service.go              # 消息服务
└── sql/                    # 数据库迁移文件（13个）
```

##### group 模块（群组）

```
modules/group/
├── 1module.go              # 群组模块注册
├── api.go                  # 群组主 API（85.7KB，最大的文件）
├── api_manager.go          # 群组管理 API
├── api_setting_action.go   # 群设置操作
├── const.go                # 常量
├── db*.go                  # 数据库操作
├── event.go                # 群组事件
├── invite.go               # 邀请处理
├── invite_db.go            # 邀请数据库操作
├── service.go              # 群组服务
├── source.go               # 数据源
└── sql/                    # 数据库迁移文件（8个）
```

##### base 模块（基础设施）

```
modules/base/
├── 1module.go              # 基础模块注册
├── app/                    # 应用相关
│   ├── api.go              # 应用 API
│   ├── const.go            # 常量
│   ├── db.go               # 数据库
│   └── service.go          # 应用服务
├── common/                 # 公共组件
│   ├── const.go            # 常量
│   ├── service_aliyun.go   # 阿里云服务
│   ├── service_sms.go      # 短信服务（抽象）
│   ├── service_smsbao.go   # 短信宝
│   └── service_unisms.go   # UNISMS
├── elastic/                # Elasticsearch
│   ├── db.go               # ES 数据库
│   └── service.go          # ES 服务
├── event/                  # 事件系统
│   ├── api.go              # 事件 API
│   ├── db.go               # 事件数据库
│   └── handler.go          # 事件处理器
└── sql/                    # 数据库迁移文件（4个）
```

##### file 模块（文件存储）

支持多种云存储后端：

```
modules/file/
├── 1module.go              # 文件模块注册
├── api.go                  # 文件 API
├── const.go                # 常量定义
├── service.go              # 主服务
├── service_minio.go        # MinIO 存储
├── service_oss.go          # 阿里云 OSS
├── service_qiniu.go        # 七牛云存储
├── service_seaweedfs.go   # SeaweedFS 存储
├── service_*_test.go       # 各存储服务测试
└── swagger/                # API 文档
```

---

### 2. pkg/ - 公共工具包

```
pkg/
├── cache/                  # 缓存封装
├── db/                     # 数据库连接
│   ├── db.go              # 数据库主文件
│   ├── mysql.go           # MySQL 连接
│   ├── redis.go           # Redis 连接
│   └── sqlite.go          # SQLite 连接
├── keylock/               # 分布式锁
├── markdown/              # Markdown 解析
├── network/               # 网络工具
├── pool/                  # 协程池
│   ├── dispatcher.go      # 调度器
│   ├── queue.go           # 队列
│   └── worker.go          # 工作器
├── redis/                 # Redis 封装
├── register/              # 服务注册
├── util/                  # 通用工具（19个文件）
│   ├── aes.go            # AES 加密
│   ├── base62.go         # Base62 编码
│   ├── common.go         # 通用函数
│   ├── decimal.go        # 精确计算
│   ├── dh.go             # DH 密钥交换
│   ├── hash.go           # Hash 操作
│   ├── ip.go             # IP 地址处理
│   ├── json.go           # JSON 处理
│   ├── md5.go            # MD5
│   ├── page.go           # 分页
│   ├── qreflect.go       # 反射工具
│   ├── sha.go            # SHA
│   ├── sign.go           # 签名
│   ├── string.go         # 字符串处理
│   ├── stringbuffer.go   # 字符串缓冲
│   ├── time.go           # 时间处理
│   ├── uuid.go           # UUID 生成
│   └── yuan_cent.go      # 金额转换（元/分）
├── wait/                  # 等待组
├── wkevent/               # 悟空事件
├── wkhook/                # 悟空 Webhook（gRPC）
│   ├── webhook.proto     # Proto 定义
│   └── webhook*.pb.go    # 生成的代码
├── wkhttp/                # HTTP 封装
└── wkrsa/                 # RSA 加密
```

---

### 3. assets/ - 静态资源

```
assets/
├── assets/                 # 应用内资源
│   ├── avatar.png         # 默认头像
│   ├── dept_avatar.png    # 部门头像
│   ├── fileHelper.jpeg    # 文件助手
│   └── g_avatar.jpeg     # 群头像
└── web/                   # Web 页面资源
    ├── *.html             # HTML 页面
    ├── css/               # 样式表
    ├── images/            # 图片资源
    ├── js/                # JavaScript
    └── i18n/              # 国际化
```

---

### 4. configs/ - 配置文件

```
configs/
├── tsdd.yaml              # 主配置文件
└── push/                  # 推送配置
    └── push_dev.p12       # iOS 推送证书
```

---

### 5. docker/ - Docker 配置

```
docker/tsdd/
├── docker-compose.yaml    # Docker Compose 配置
└── configs/               # 容器内配置
    ├── tsdd.yaml         # 服务配置
    └── wk.yaml           # 悟空IM配置
```

---

### 6. docs/ - 文档目录

```
docs/
├── architecture.png       # 架构图
├── architecture1.png     # 架构图（新版）
├── logo.*                 # Logo 文件
├── deadlock-analysis-and-solution.md  # 死锁分析文档
├── download/              # 下载二维码
│   ├── android.png
│   └── iOS.png
└── screenshot/           # 截图（15张）
```

---

## 架构设计

根据 [README.md](README.md) 的描述，系统采用两层架构：

```
┌─────────────────┐     ┌─────────────────┐
│     客户端       │     │   TangSengDaoDao │
│ (Android/iOS/Web)│────▶│     Server       │
└─────────────────┘     └────────┬────────┘
                                 │
                        Webhook (gRPC)
                                 │
                        ┌────────▼────────┐
                        │    WuKongIM     │
                        │    (通讯层)      │
                        └─────────────────┘
```

- **通讯层 (WuKongIM)**: 负责长连接维护、消息投递、消息存储
- **业务层 (TangSengDaoDao)**: 负责好友关系、群组、机器人等业务逻辑

---

## 模块注册机制

所有业务模块通过 `internal/modules.go` 统一注册，形成模块化的服务体系。

每个模块需要包含 `1module.go` 文件来定义模块的注册函数。

---

## 数据库迁移

每个模块都包含 `sql/` 目录，存放按时间戳命名的 SQL 迁移文件：

命名格式: `<module>-YYYYMMDD-XX.sql`

例如：
- `modules/user/sql/user-20191106-01.sql`
- `modules/message/sql/message-20250624-01.sql`

---

## API 文档

每个模块的 `swagger/` 目录下包含 OpenAPI 3.0 规范的 YAML 文档，如：

- `modules/channel/swagger/api.yaml`
- `modules/common/swagger/api.yaml`
- `modules/group/swagger/api.yaml`

---

## 技术特点

1. **模块化设计**: 清晰的模块划分，便于维护和扩展
2. **多存储支持**: 文件模块支持多种云存储后端
3. **完善的数据库迁移**: 每个模块独立管理数据库变更
4. **RESTful API**: 所有业务逻辑通过 HTTP API 暴露
5. **事件驱动**: 支持事件处理机制
6. **Webhook**: 通过 gRPC 与通讯层交互

---

*文档生成时间: 2026-05-27*