# Gooze-Vben API 项目学习指南

## 描述
本 Skill 用于学习 gooze-vben-api 项目中的 Go 语言实践，同时支持生成标准化的 Go API 项目结构。

## 学习路径

### 第一阶段：Go 基础概念

#### 1.1 项目入口 - [`cmd/admin/main.go`](gooze-vben/gooze-vben-api/cmd/admin/main.go:1)

```go
package main

import (
    _ "gooze-vben-api/internal/admin/bootstrap"

    _ "github.com/soryetong/gooze-starter/modules/casbinmodule"
    _ "github.com/soryetong/gooze-starter/modules/dbmodule"

    "github.com/soryetong/gooze-starter/gooze"
)

func main() {
    gooze.Run()
}
```

**Go 知识点：**
- `package main` - Go 程序的入口包，每个可执行程序必须有一个 main 包
- `import _ "package"` - 匿名导入，只执行包的 init() 函数
- `func main()` - 程序入口函数，无参数无返回值

#### 1.2 模块定义 - [`go.mod`](gooze-vben/gooze-vben-api/go.mod:1)

```go
module gooze-vben-api

go 1.24.1

require (
    github.com/casbin/gorm-adapter/v3 v3.33.0
    github.com/gin-gonic/gin v1.10.1
    gorm.io/gorm v1.30.0
    // ...
)
```

**Go 知识点：**
- `module` - 定义模块名称，作为包的根路径
- `go 1.24.1` - 指定的 Go 版本
- `require` - 项目依赖声明
- 匿名导入常用于驱动注册（如数据库驱动）

---

### 第二阶段：项目结构与分层架构

#### 2.1 项目目录结构

```
gooze-vben-api/
├── cmd/                    # 程序入口
│   └── admin/main.go       # 主函数
├── configs/                # 配置文件
│   └── admin.yaml          # YAML 配置
├── internal/               # 内部业务逻辑（推荐包名）
│   └── admin/              # 管理员模块
│       ├── bootstrap/      # 启动引导
│       ├── dto/           # 数据传输对象
│       ├── handler/       # HTTP 处理器
│       ├── logic/         # 业务逻辑层
│       └── router/        # 路由注册
├── middleware/             # 中间件
├── models/                 # 数据模型
└── go.mod
```

**Go 知识点：**
- `cmd/` - 应用程序入口，目录名通常与可执行文件相关
- `internal/` - Go 1.4+ 引入的私有包目录，只能被父级目录导入
- `configs/` - 配置文件的存放位置

#### 2.2 分层架构说明

| 层级 | 目录 | 职责 | Go 实践 |
|------|------|------|---------|
| 入口层 | cmd/ | 程序启动入口 | main() 函数，flag 解析 |
| 引导层 | bootstrap/ | 服务初始化 | init() 注册服务 |
| 路由层 | router/ | HTTP 路由 | Gin 框架路由注册 |
| 处理器层 | handler/ | 请求处理 | 参数绑定，响应返回 |
| 逻辑层 | logic/ | 业务逻辑 | 核心业务实现 |
| DTO 层 | dto/ | 数据传输 | 结构体定义，JSON 标签 |
| 模型层 | models/ | 数据模型 | GORM 模型定义 |

---

### 第三阶段：核心代码解析

#### 3.1 服务启动引导 - [`bootstrap/AdminServer.go`](gooze-vben/gooze-vben-api/internal/admin/bootstrap/AdminServer.go:1)

```go
package bootstrap

import (
    "gooze-vben-api/internal/admin/logic"
    "gooze-vben-api/internal/admin/router"

    "github.com/soryetong/gooze-starter/gooze"
    "github.com/soryetong/gooze-starter/modules/httpmodule"
    "github.com/soryetong/gooze-starter/pkg/gzutil"
)

func init() {
    gooze.RegisterService(&AdminServer{})
}

type AdminServer struct {
    *gooze.IServer
    httpModule httpmodule.IHttp
}

func (self *AdminServer) OnStart() (err error) {
    RegisterCustomHandlers()
    new(logic.SystemLogic).CacheApiInfo()
    self.httpModule.OnStop(self.exitCallback())
    self.httpModule.Init(self, gooze.Config.App.Addr, gooze.Config.App.Timeout, router.InitRouter())
    err = self.httpModule.Start()
    return
}
```

**Go 知识点：**
- `init()` - 包初始化函数，在 main() 之前自动执行
- 结构体嵌套：`struct { *gooze.IServer }` - 组合模式，实现接口
- 方法接收者：`func (self *AdminServer)` - 值/指针接收者
- `new(Type)` - 创建类型实例，返回指针

#### 3.2 路由注册 - [`router/router.go`](gooze-vben/gooze-vben-api/internal/admin/router/router.go:1)

```go
func InitRouter() *gin.Engine {
    setMode()
    r := gin.New()
    
    r.Use(gzmiddleware.Begin())
    r.Use(gzmiddleware.ErrorHandler())
    r.Use(gzmiddleware.Cross())
    r.Use(middleware.Record())
    
    publicGroup := r.Group("api/v1")
    {
        publicGroup.GET("/health", func(c *gin.Context) {
            c.JSON(200, "ok")
        })
        InitSystemAuthPublicRouter(publicGroup)
    }
    
    privateAuthGroup := r.Group("api/v1")
    privateAuthGroup.Use(gzmiddleware.Jwt())
    privateAuthGroup.Use(gzmiddleware.Casbin())
    {
        // 私有路由...
    }
    
    return r
}
```

**Go 知识点：**
- `*gin.Engine` - 指针类型，Gin 引擎
- `gin.New()` - 创建新的 Gin 实例
- `r.Use()` - 注册中间件
- `r.Group()` - 路由分组，实现中间件复用
- 匿名函数：`func(c *gin.Context)` - 闭包用法

#### 3.3 业务路由 - [`router/system.go`](gooze-vben/gooze-vben-api/internal/admin/router/system.go:1)

```go
func InitUserAuthRouter(routerGroup *gin.RouterGroup) {
    userGroup := routerGroup.Group("/user")
    {
        userGroup.GET("/info", gooze.HandlerAdapter(handler.UserInfo))
        userGroup.POST("/add", gooze.HandlerAdapter(handler.UserAdd))
        userGroup.GET("/list", gooze.HandlerAdapter(handler.UserList))
        userGroup.PUT("/update/:id", gooze.HandlerAdapter(handler.UserUpdate))
        userGroup.DELETE("/delete/:id", gooze.HandlerAdapter(handler.UserDelete))
    }
}
```

**Go 知识点：**
- RESTful 风格路由：GET/POST/PUT/DELETE
- 路径参数：`:id` 动态路由
- 路由分组嵌套：模块化管理

---

### 第四阶段：数据模型

#### 4.1 基础模型 - [`models/model.go`](gooze-vben/gooze-vben-api/models/model.go:1)

```go
package models

import (
    "time"
    "gorm.io/gorm"
)

type GnModel struct {
    Id        int64          `gorm:"primary" json:"id"`
    CreatedAt time.Time      `json:"createdAt" gorm:"created_at"`
    UpdatedAt time.Time      `json:"-"`
    DeletedAt gorm.DeletedAt `json:"-"`
}
```

**Go 知识点：**
- 结构体定义：`type StructName struct`
- 可见性：首字母大写为导出，小写为私有
- 标签（Tag）：`` `gorm:"xxx" json:"xxx"` ``
- GORM 标签：`primary`、`created_at`、`-`（忽略字段）

#### 4.2 用户模型 - [`models/sys_user.go`](gooze-vben/gooze-vben-api/models/sys_user.go:1)

```go
package models

const (
    SysUserStatusNormal  = 1
    SysUserStatusDisable = 2
)

type SysUsers struct {
    GnModel
    Username      string `json:"username" gorm:"username"`
    Nickname      string `json:"nickname" gorm:"nickname"`
    Password      string `json:"password" gorm:"password"`
    Salt          string `json:"salt" gorm:"salt"`
    Mobile        string `json:"mobile" gorm:"mobile"`
    Gender        int64  `json:"gender" gorm:"gender"`
    Email         string `json:"email" gorm:"email"`
    Status        int64  `json:"status" gorm:"status"`
    RoleId        int64  `json:"roleId" gorm:"role_id"`
    SysRole       SysRoles `json:"sysRole" gorm:"foreignKey:RoleId;references:Id"`
}

func (*SysUsers) TableName() string {
    return "sys_users"
}
```

**Go 知识点：**
- 结构体嵌入：`GnModel` - 匿名成员，继承字段
- 常量定义：`const ( ... )`
- 方法定义：`func (接收者) MethodName() 返回值`
- GORM 关联：`foreignKey`、`references`

---

### 第五阶段：业务逻辑层

#### 5.1 认证逻辑 - [`logic/auth.go`](gooze-vben/gooze-vben-api/internal/admin/logic/auth.go:1)

```go
package logic

import (
    "context"
    "errors"
    "gooze-vben-api/internal/admin/dto"
    "gooze-vben-api/models"
    "time"

    "github.com/soryetong/gooze-starter/gooze"
    "github.com/soryetong/gooze-starter/services/gzauth"
    "github.com/soryetong/gooze-starter/pkg/gzutil"
    "go.uber.org/zap"
)

type AuthLogic struct{}

func NewAuthLogic() *AuthLogic {
    return &AuthLogic{}
}

func (self *AuthLogic) SystemAuthLogin(ctx context.Context, params *dto.LoginReq) (resp *dto.LoginResp, err error) {
    user := new(models.SysUsers)
    if err = gooze.Gorm().Model(&models.SysUsers{}).Where("username = ?", params.Username).First(user).Error; err != nil {
        return nil, errors.New("用户不存在")
    }
    
    if user.Status != models.SysUserStatusNormal {
        return nil, errors.New("用户已被禁用")
    }

    if gzutil.ValidatePasswd(params.Password, user.Salt, user.Password) == false {
        return nil, errors.New("密码错误")
    }

    token, err := gzauth.GenerateJwtToken(map[string]interface{}{
        "id":       user.Id,
        "username": user.Username,
        "role_id":  user.RoleId,
        "exp":      time.Now().Add(time.Minute * 20).Unix(),
    })
    
    resp = &dto.LoginResp{
        AccessToken: token,
        Id:          user.Id,
        RealName:    user.Username,
        Username:    user.Username,
    }
    return
}
```

**Go 知识点：**
- `context.Context` - 上下文，用于传递请求作用域的值
- `errors.New()` - 创建错误
- GORM 查询链：`Model().Where().First()`
- `new(Type)` - 创建实例指针
- 多返回值：`func() (resp, err error)`
- 命名返回值：`resp *dto.LoginResp`
- 切片和映射字面量：`map[string]interface{}{}`
- `interface{}` - 空接口，类似泛型
- 导入外部包：`gooze.Gorm()`

---

### 第六阶段：DTO 与 Handler

#### 6.1 DTO 定义 - [`dto/auth.go`](gooze-vben/gooze-vben-api/internal/admin/dto/auth.go:1)

```go
package dto

type LoginReq struct {
    Username string `json:"username" binding:"required"`
    Password string `json:"password" binding:"required"`
}

type LoginResp struct {
    Id          int64    `json:"id"`
    Password    string   `json:"password"`
    RealName    string   `json:"realName"`
    Roles       []string `json:"roles"`
    Username    string   `json:"username"`
    AccessToken string   `json:"accessToken"`
}
```

**Go 知识点：**
- 包导出规则：大写开头为导出
- JSON 标签：序列化/反序列化控制
- binding 标签：参数验证（需配合验证器）
- 切片类型：`[]string`

#### 6.2 Handler 处理 - [`handler/auth_gen.go`](gooze-vben/gooze-vben-api/internal/admin/handler/auth_gen.go:1)

```go
package handler

import (
    "github.com/gin-gonic/gin"
    "github.com/soryetong/gooze-starter/gooze"
    "github.com/soryetong/gooze-starter/pkg/gzerror"
    "gooze-vben-api/internal/admin/dto"
    "gooze-vben-api/internal/admin/logic"
)

var authLogic = logic.NewAuthLogic()

func SystemAuthLogin(ctx *gin.Context) error {
    var req dto.LoginReq
    if err := ctx.ShouldBind(&req); err != nil {
        return gzerror.TransErr(err)
    }

    resp, err := authLogic.SystemAuthLogin(ctx, &req)
    if err != nil {
        return err
    }

    gooze.Success(ctx, resp)
    return nil
}
```

**Go 知识点：**
- 包级别变量：`var authLogic = ...`
- `ctx.ShouldBind(&req)` - 自动绑定请求参数
- 错误处理模式：返回 error 而非抛异常
- `gooze.Success()` - 统一响应格式
- 指针传参：`&req` 传递地址

---

### 第七阶段：中间件

#### 7.1 操作日志中间件 - [`middleware/record.go`](gooze-vben/gooze-vben-api/middleware/record.go:1)

```go
func Record() gin.HandlerFunc {
    return func(ctx *gin.Context) {
        startTime := time.Now()
        
        // ... 请求处理 ...
        
        ctx.Next()  // 调用后续处理器
        
        // ... 响应处理 ...
    }
}
```

**Go 知识点：**
- 函数式编程：返回函数
- `gin.HandlerFunc` - 中间件类型
- `ctx.Next()` - 执行后续中间件/处理器
- defer 延迟执行模式

---

### 第八阶段：配置文件

#### 8.1 YAML 配置 - [`configs/admin.yaml`](gooze-vben/gooze-vben-api/configs/admin.yaml:1)

```yaml
app:
  name: gooze-cli
  env: debug
  addr: ":18002"
  timeout: 1
  routerPrefix: /api/v1
databases:
  - name: master
    driver: mysql
    dsn: root:123456@tcp(127.0.0.1:3307)/gooze-admin?charset=utf8&parseTime=True&loc=Local&timeout=5s
    useGorm: true
    logLevel: 3
jwt:
  secretKey: 123456
  expire: 86400
```

**Go 知识点：**
- viper 库：配置管理
- YAML 格式：缩进敏感
- 环境配置：dev/release/debug

---

## 项目生成能力

### 生成标准 Go API 项目结构

```
phil-api/
├── .env.admin
├── go.mod
├── README.md
├── api/admin/
├── cmd/admin/main.go
├── configs/
├── internal/admin/
│   ├── bootstrap/
│   ├── dto/
│   ├── handler/
│   ├── logic/
│   └── router/
├── middleware/
├── models/
└── test/
```

### 关键文件模板

#### go.mod
```go
module phil-api

go 1.21

require (
    github.com/gin-gonic/gin v1.10.1
    gorm.io/gorm v1.30.0
)
```

#### main.go
```go
package main

import (
    _ "phil-api/internal/admin/bootstrap"
    "github.com/soryetong/gooze-starter/gooze"
)

func main() {
    gooze.Run()
}
```

---

## 执行步骤

### 学习模式
1. 按照第一阶段到第八阶段的顺序学习
2. 每个阶段阅读对应的源文件
3. 理解 Go 语言特性在项目中的实际应用

### 项目生成模式
1. **创建基础目录结构**
2. **生成 go.mod 和配置文件**
3. **生成入口文件和 bootstrap**
4. **生成 models 层**
5. **生成 middleware**
6. **生成 internal/admin 各层代码**
7. **生成 SQL 脚本和文档**

---

## 注意事项

- 优先参考 gooze-vben-api 的实现模式
- 确保遵循 Go 项目标准布局
- 使用 Gin 框架特性
- 遵循 RESTful API 设计规范
- 注意包的导入路径和命名规范