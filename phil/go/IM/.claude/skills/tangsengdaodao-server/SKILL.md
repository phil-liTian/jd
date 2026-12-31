---
name: tangsengdaodao-server
description: >
  唐僧叨叨后端服务 - Go 语言即时通讯业务服务器。当用户询问 TangSengDaoDaoServer、TangSengDaoDao 后端、业务层逻辑、好友关系、群组管理、消息处理、模块开发、API 接口、数据库迁移、Webhook 处理、机器人模块、用户模块、消息模块、群组模块、文件模块、搜索模块、统计模块、工作台模块、开放 API 模块、二维码模块、举报模块、频道模块、公共模块、基础模块时，必须使用此 skill。也适用于用户需要理解项目架构（两层架构：业务层 TangSengDaoDao + 通讯层 WuKongIM）、模块组织方式、API 设计、数据库结构、模块注册机制、IM 数据源对接等场景。
metadata:
  short-description: 唐僧叨叨后端服务开发助手
---

# TangSengDaoDaoServer Skill

## 项目定位

TangSengDaoDaoServer 是唐僧叨叨即时通讯系统的**业务层**服务端，基于 Go 语言（>=1.20）开发。它与 WuKongIM（通讯层）配合，通过 Webhook（gRPC）机制交互，负责处理 IM 相关的业务逻辑。

**两层架构：**
- **通讯层 (WuKongIM)**：长连接维护、消息投递、消息存储
- **业务层 (TangSengDaoDaoServer)**：好友关系、群组、机器人、文件等业务逻辑

## 项目结构

```
TangSengDaoDaoServer/
├── main.go              # 程序入口，加载配置、初始化 server、注册模块
├── internal/modules.go  # 统一引入所有业务模块（通过 import _ 触发 init 注册）
├── modules/             # 业务模块（核心代码）
│   ├── base/            # 基础模块：应用配置、事件系统、ES、短信服务
│   ├── user/            # 用户模块：用户管理、好友关系、设备管理、登录
│   ├── group/           # 群组模块：群管理、成员、邀请、设置
│   ├── message/         # 消息模块：会话、消息、置顶、提醒
│   ├── file/            # 文件模块：多存储后端（OSS/MinIO/七牛/SeaweedFS）
│   ├── channel/         # 频道模块
│   ├── common/          # 公共模块：短号、应用配置
│   ├── openapi/         # 开放 API 模块
│   ├── robot/           # 机器人模块
│   ├── search/          # 搜索模块
│   ├── statistics/      # 统计模块
│   ├── webhook/         # Webhook 模块
│   ├── workplace/       # 工作台模块
│   ├── qrcode/          # 二维码模块
│   └── report/          # 举报模块
├── pkg/                 # 公共工具包
│   ├── cache/           # 缓存封装
│   ├── db/              # 数据库连接（MySQL/SQLite/Redis）
│   ├── util/            # 通用工具（加密、编码、分页、时间等）
│   ├── wkhttp/          # HTTP 封装
│   ├── wkhook/          # 悟空 Webhook（gRPC）
│   ├── wkevent/         # 悟空事件
│   └── ...
├── configs/             # 配置文件
├── assets/              # 静态资源
└── docs/                # 文档
```

## 模块开发规范

每个业务模块是一个独立目录，位于 `modules/<module_name>/`，必须包含以下文件：

### 必需文件

| 文件 | 说明 |
|------|------|
| `1module.go` | 模块注册文件，在 `init()` 中调用 `register.AddModule()` 注册模块 |
| `api.go` | 主 API 路由处理 |
| `const.go` | 常量定义 |
| `db*.go` | 数据库操作 |
| `service.go` | 业务逻辑服务 |
| `sql/` | 数据库迁移 SQL 文件，命名格式 `<module>-YYYYMMDD-XX.sql` |

### 可选文件

| 文件 | 说明 |
|------|------|
| `api_*.go` | 子功能 API（如 `api_manager.go`、`api_friend.go`） |
| `event.go` | 事件处理 |
| `webhook.go` | Webhook 处理 |
| `source.go` | 数据源定义 |
| `swagger/api.yaml` | OpenAPI 3.0 文档 |

### 模块注册示例（1module.go）

```go
package user

import (
    "embed"
    "github.com/TangSengDaoDao/TangSengDaoDaoServerLib/config"
    "github.com/TangSengDaoDao/TangSengDaoDaoServerLib/pkg/register"
)

//go:embed sql
var sqlFS embed.FS

//go:embed swagger/api.yaml
var swaggerContent string

func init() {
    register.AddModule(func(ctx interface{}) register.Module {
        return register.Module{
            Name: "user",
            SetupAPI: func() register.APIRouter {
                return New(ctx.(*config.Context))
            },
            SQLDir:  register.NewSQLFS(sqlFS),
            Swagger: swaggerContent,
            IMDatasource: register.IMDatasource{
                SystemUIDs: func() ([]string, error) { ... },
                HasData:    func(channelID string, channelType uint8) register.IMDatasourceType { ... },
                Whitelist:  func(channelID string, channelType uint8) ([]string, error) { ... },
                Blacklist:  func(channelID string, channelType uint8) ([]string, error) { ... },
                Subscribers: func(channelID string, channelType uint8) ([]string, error) { ... },
                ChannelInfo: func(channelID string, channelType uint8) (map[string]interface{}, error) { ... },
            },
            BussDataSource: register.BussDataSource{
                ChannelGet:      func(channelID string, channelType uint8, loginUID string) (*model.ChannelResp, error) { ... },
                GetFriends:      func(uid string) ([]*model.FriendResp, error) { ... },
                GetDevice:       func(ids []int64) ([]*model.DeviceResp, error) { ... },
                GetGroupMember:  func(groupNO, uid string) (*model.GroupMemberResp, error) { ... },
                IsShowShortNo:   func(groupNO, uid, loginUID string) (bool, string, error) { ... },
            },
        }
    })
}
```

### 模块注册机制

1. `internal/modules.go` 通过 `import _ ".../modules/xxx"` 引入所有模块
2. 每个模块的 `1module.go` 中的 `init()` 函数在 import 时自动执行
3. `register.AddModule()` 将模块注册到全局注册表中
4. `main.go` 中调用 `module.Setup(ctx)` 统一初始化所有模块

## 核心模块详解

### user 模块

- **文件**：`modules/user/api.go`, `api_friend.go`, `api_device.go`, `api_login_log.go`, `api_maillist.go`, `api_manager.go`, `api_online.go`, `api_setting.go`, `api_usernamelogin.go`
- **职责**：用户管理、好友关系、设备管理、登录（含第三方登录：GitHub/Gitee）、通讯录、在线状态
- **数据源**：提供 `ChannelGet`（单聊频道信息）、`GetFriends`（好友列表）、`GetDevice`（设备信息）
- **IM 数据源**：`SystemUIDs`（系统用户）、`HasData`/`Whitelist`（好友白名单控制）

### group 模块

- **文件**：`modules/group/api.go`（最大文件，~86KB）、`api_manager.go`, `api_setting_action.go`, `invite.go`
- **职责**：群组创建/解散、成员管理、邀请、群设置、黑名单/白名单、禁言
- **数据源**：提供 `ChannelGet`（群聊频道信息）、`GetGroupMember`、`IsShowShortNo`
- **IM 数据源**：`ChannelInfo`（群状态）、`Subscribers`（成员列表）、`Blacklist`（黑名单）、`Whitelist`（白名单/禁言白名单）

### message 模块

- **文件**：`modules/message/api.go`, `api_conversation.go`, `api_manager.go`, `api_pinned.go`, `api_reminders.go`
- **职责**：消息管理、会话管理、置顶消息、提醒项
- **子模块**：`message`（消息）、`conversation`（会话）

### file 模块

- **文件**：`modules/file/api.go`, `service.go`, `service_minio.go`, `service_oss.go`, `service_qiniu.go`, `service_seaweedfs.go`
- **职责**：文件上传/下载，支持多种云存储后端

### base 模块

- **文件**：`modules/base/1module.go`, `app/api.go`, `event/api.go`, `elastic/service.go`, `common/service_sms.go`
- **职责**：应用配置、事件系统、Elasticsearch、短信服务（抽象 + 多提供商实现）

## 数据库规范

- 每个模块独立管理自己的 SQL 迁移文件
- 迁移文件位于 `modules/<module>/sql/`
- 命名格式：`<module>-YYYYMMDD-XX.sql`
- 使用 `rubenv/sql-migrate` 进行迁移管理
- 支持 MySQL 和 SQLite

## API 规范

- 基于 Gin 框架
- 使用 `wkhttp` 包进行 HTTP 封装
- 每个模块的 API 实现 `register.APIRouter` 接口
- Swagger 文档位于 `modules/<module>/swagger/api.yaml`
- 管理后台 API 通常单独注册为 `<module>_manager` 子模块

## 与 WuKongIM 的交互

- **通讯层推送**：WuKongIM 通过 gRPC Webhook 将聊天数据推送给 TangSengDaoDaoServer
- **业务层投递**：TangSengDaoDaoServer 调用 WuKongIM 的发送消息 API 投递系统消息
- **数据源对接**：通过 `IMDatasource` 和 `BussDataSource` 向 WuKongIM 提供频道信息、成员列表、黑白名单等

## 开发建议

1. **新增模块**：在 `modules/` 下创建新目录，按规范创建文件，在 `internal/modules.go` 中添加 import
2. **修改现有模块**：直接修改对应模块目录下的文件，保持模块内聚
3. **数据库变更**：在对应模块的 `sql/` 目录下新增迁移文件
4. **API 文档**：同步更新 `swagger/api.yaml`
5. **IM 对接**：如需影响消息投递逻辑，检查并更新 `IMDatasource` 相关回调