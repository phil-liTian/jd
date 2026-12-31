# Admin API Swagger 文档

## 目录结构

```
doc/
├── api/
│   ├── admin.api          # 主入口 API 定义文件
│   ├── goctl.yaml         # goctl 配置
│   ├── base/
│   │   └── base.api       # 公共类型定义
│   └── sys/
│       └── user.api       # 用户管理 API 定义
└── http/
    └── admin.swagger.json # 生成的 Swagger 文档
```

## API 文件格式

本项目使用 go-zero 的 api 语法来定义 API 接口，支持直接生成 Swagger 文档。

### 基本语法

```api
syntax = "v1"

info (
    title:   "API 标题"
    desc:    "API 描述"
    author:  "作者"
    email:   "邮箱"
)

type (
    // 请求类型定义
    LoginReq {
        Account  string `json:"account"`
        Password string `json:"password"`
    }
    
    // 响应类型定义
    LoginResp {
        Code    string `json:"code"`
        Message string `json:"message"`
    }
)

@server (
    jwt:        Auth           # JWT 认证
    middleware: CheckUrl        # 中间件
    group:      sys/user       # 分组
    prefix:     /api/sys/user  # 路由前缀
    tags:       "用户管理"      # Swagger 标签
)
service admin-api {
    @doc (
        summary: "用户登录"
    )
    @handler UserLogin
    post /login (LoginReq) returns (LoginResp)
}
```

## 生成 Swagger 文档

### 1. 安装 goctl

```bash
go install github.com/zeromicro/go-zero/tools/goctl@latest
```

### 2. 生成 Swagger

进入 api 目录执行：

```bash
cd admin/doc/api
goctl api swagger -dir . -api admin.api --filename admin.swagger
```

或者使用脚本：

```bash
cd admin-go/scripts
./gen-swagger.sh
```

### 3. 查看文档

1. 访问 [Swagger Editor](https://editor.swagger.io/)
2. 粘贴生成的 `admin.swagger.json` 内容
3. 或者访问 [Swagger UI](https://petstore.swagger.io/) 并导入 JSON 文件

## 添加新的 API

### 1. 创建或编辑 .api 文件

在 `doc/api/sys/` 目录下创建新的 .api 文件，如 `role.api`：

```api
import "../base/base.api"

info (
    desc:   "角色管理"
    author: "LiuFeiHua"
    email:  "1002219331@qq.com"
)

type (
    // 添加角色
    AddRoleReq {
        RoleName string `json:"roleName"`
        Status   int32  `json:"status"`
    }
)

@server (
    jwt:        Auth
    middleware: CheckUrl
    group:      sys/role
    prefix:     /api/sys/role
    tags:       "角色管理"
)
service admin-api {
    @doc (
        summary: "添加角色"
    )
    @handler AddRole
    post /addRole (AddRoleReq) returns (BaseResp)
}
```

### 2. 更新主入口文件

在 `admin.api` 中添加 import：

```api
import "sys/user.api"
import "sys/role.api"  // 新增
```

### 3. 重新生成 Swagger

```bash
goctl api swagger -dir . -api admin.api --filename admin.swagger
```

## API 定义规范

### 类型定义

- 使用 `type` 关键字定义请求和响应结构
- 使用 Go 风格的 JSON tag
- 支持 `optional`、`default` 等属性

### 服务定义

- 使用 `@server` 注解配置服务行为
- `jwt`: JWT 认证配置
- `middleware`: 中间件配置
- `group`: API 分组
- `prefix`: 路由前缀
- `tags`: Swagger 文档标签

### 处理器定义

- 使用 `@handler` 注解定义处理器
- 使用 `@doc` 注解添加接口文档
- 支持 `get`、`post`、`put`、`delete` 方法