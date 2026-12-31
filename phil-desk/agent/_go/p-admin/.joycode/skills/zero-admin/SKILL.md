---
name: zero-admin
description: |
  基于 go-zero 框架创建 Go 微服务项目的完整指南。适用于以下场景：
  - 创建新的 Go 微服务后端项目
  - 搭建电商系统、管理系统等业务后台
  - 实现 RESTful API 网关 + gRPC 微服务架构
  - 需要 JWT 认证、RBAC 权限管理、Redis 缓存
  - 需要 GORM ORM、gorm/gen 代码生成
  - 集成 RabbitMQ 消息队列、Elasticsearch 搜索
  
  当用户提到：go-zero、gozero、微服务、gRPC、电商后台、管理系统、权限管理、zero-admin、Go 后端项目结构时使用此技能。
metadata:
  short-description: 基于 go-zero 的 Go 微服务项目生成器
---

# Zero-Admin Go 微服务项目生成技能

## 项目概述

本技能基于 zero-admin 项目模板，用于快速生成标准化的 Go 微服务项目。

## 核心技术栈

- Go 1.21+
- go-zero v1.9.x (HTTP 网关、gRPC 框架、配置、日志、Redis 客户端)
- gRPC v1.77.0 (微服务间通信)
- gorm v1.31.x (ORM 框架)
- gorm/gen v0.3.x (类型安全的 Model + Query 生成)

## 项目架构

前端 -> HTTP REST -> api-gateway:8888 -> gRPC/etcd -> RPC Services (sys-rpc, ums-rpc, pms-rpc, oms-rpc, sms-rpc) -> MySQL

## 项目目录结构

project-name/
├── api/                      # API 网关层
│   └── admin/               # 后台管理网关
│       ├── admin.go         # main 入口
│       ├── doc/api/         # .api 路由定义
│       ├── etc/             # yaml 配置
│       └── internal/
│           ├── config/      # 配置结构体
│           ├── handler/     # HTTP handler
│           ├── logic/       # 业务逻辑
│           ├── middleware/  # 中间件
│           ├── svc/         # ServiceContext
│           └── types/       # 请求/响应类型
├── rpc/                      # RPC 服务层
│   └── sys/                 # 系统管理服务
│       ├── sys.proto        # Protobuf 定义
│       ├── gen/             # gorm/gen 生成
│       └── internal/
├── consumer/                # RabbitMQ 消费者
├── job/                     # 定时任务
├── pkg/                     # 公共工具包
├── script/                  # 脚本
└── go.mod

## 快速开始

### 1. 初始化项目

mkdir my-project && cd my-project
go mod init github.com/yourname/my-project
go get github.com/zeromicro/go-zero@latest
go get gorm.io/gorm@latest
go get gorm.io/gen@latest
go get gorm.io/driver/mysql@latest

### 2. 创建 API 网关

#### 2.1 定义 API 路由文件 (.api 语法)

info (
    desc:    "用户信息"
    author:  "author"
)

type (
    LoginReq {
        Account  string `json:"account"`
        Password string `json:"password"`
    }
    LoginResp {
        Code    string `json:"code"`
        Message string `json:"message"`
    }
    QueryUserListReq {
        Current  int64  `form:"current,default=1"`
        PageSize int64  `form:"pageSize,default=20"`
    }
    QueryUserListResp {
        Code    string `json:"code"`
        Total   int64  `json:"total"`
        Data    interface{} `json:"data"`
    }
)

@server (
    group: sys/user
    prefix: /api/sys/user
)
service admin-api {
    @handler UserLogin
    post /login (LoginReq) returns (LoginResp)
}

@server (
    jwt: Auth
    middleware: CheckUrl
    group: sys/user
    prefix: /api/sys/user
)
service admin-api {
    @handler QueryUserList
    get /queryUserList (QueryUserListReq) returns (QueryUserListResp)
}

#### 2.2 配置 YAML

Name: admin-api
Host: 0.0.0.0
Port: 8888
Auth:
  AccessSecret: your-secret-key
  AccessExpire: 86400
  ExcludeUrl: "/api/sys/user/login"
Redis:
  Address: 127.0.0.1:6379
Etcd:
  Hosts:
    - 127.0.0.1:2379
  Key: admin-api.rpc

### 3. 创建 RPC 服务

#### 3.1 定义 Protobuf

syntax = "proto3";
packagpackagpackagpackagpackagpackagpackagpasclient";

message QueryUserListReq {
    int64 page_num = 1;
    int64 page_size = 2;
}

message UserData {
    int64 id = 1;
    string user_name = 2;
}

message QueryUserListResp {
    int64 total = 1;
    repeated UserData list = 2;
}

service UserService {
    rpc QueryUserList(QueryUserListReq) returns (QueryUserListResp);
}

#### 3.2 生成代码

go install github.com/zeromicro/goctl@latest

goctl rpc protoc rpc/sys/sys.proto \
    --go_out=./rpc/sys/ \
    --go-grpc_out=./rpc/sys/ \
    --zrpc_out=./rpc/sys/ \
    -m

goctl api go -api ./api/admin/doc/api/admin.api -dir ./api/admin/

## 数据库表设计规范

### 基础表结构

CREATE TABLE sys_user (
    id bigint PRIMARY KEY AUTO_INCREMENT,
    user_name VARCHAR(30) NOT NULL,
    nick_name VARCHAR(30) NOT NULL,
    mobile VARCHAR(11),
    password VARCHAR(100) NOT NULL,
    status TINYINT DEFAULT 1,
    dept_id BIGINT,
    create_time DATETIME DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE sys_role (
    id bigint PRIMARY KEY AUTO_INCREMENT,
    role_name VARCHAR(30) NOT NULL,
    role_key VARCHAR(100) NOT NULL,
    status TINYINT DEFAULT 1
);

CREATE TABLE sys_menu (
    id bigint PRIMARY KEY AUTO_INCREMENT,
    menu_name VARCHAR(50) NOT NULL,
    parent_id BIGINT DEFAULT 0,
    menu_path VARCHAR(200),
    menu_perms VARCHAR(100),
    menu_type CHAR(1)
);

CREATE TABLE sys_dept (
    id bigint PRIMARY KEY AUTO_INCREMENT,
    parent_id BIGINT DEFAULT 0,
    dept_name VARCHAR(30) NOT NULL,
    leader VARCHAR(20)
);

## 常用命令

go install github.com/zeromicro/goctl@latest

goctl api go -api ./api/admin/doc/api/admin.api -dir ./api/admin/

goctl rpc protoc ./rpc/sys/sys.proto \
    --go_out=./rpc/sys/ \
    --go-grpc_out=./rpc/sys/ \
    --zrpc_out=./rpc/sys/ \
    -m

## 最佳实践

### 模块划分

- sys - 系统管理（用户、角色、菜单、部门）
- ums - 会员管理
- pms - 商品管理
- oms - 订单管理
- sms - 营销管理

### 错误处理

package errorx

const (
    DefaultCode = 10000
    AuthCode = 40100
)

type CodeError struct {
    Code    string `json:"code"`
    Message string `json:"message"`
}

func NewCodeError(code, message string) *CodeError {
    return &CodeError{Code: code, Message: message}
}

func (e *CodeError) Error() string {
    return e.Message
}

## 参考资源

- go-zero 官方文档: https://go-zero.dev/
- gorm/gen 文档: https://gorm.io/gen/index.html
