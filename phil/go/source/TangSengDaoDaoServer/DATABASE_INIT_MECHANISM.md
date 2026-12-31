# 数据库初始化机制分析

## 概述

TangSengDaoDaoServer 通过 **Go 的 `init()` 函数** 和 **模块注册机制** 来实现数据库的初始化。

## 初始化流程

### 1. main.go 触发入口

```go
import (
    _ "github.com/TangSengDaoDao/TangSengDaoDaoServer/internal"  // 空导入
)

func runAPI(ctx *config.Context) {
    // ...
    err := module.Setup(ctx)  // 在这里初始化所有模块（包括数据库）
    // ...
}
```

### 2. 空导入触发 init()

[`internal/modules.go`](internal/modules.go) 使用空导入引入所有模块：

```go
package modules

import (
    _ "github.com/TangSengDaoDao/TangSengDaoDaoServer/modules/user"
    _ "github.com/TangSengDaoDao/TangSengDaoDaoServer/modules/message"
    _ "github.com/TangSengDaoDao/TangSengDaoDaoServer/modules/group"
    // ...
)
```

### 3. 模块的 init() 函数注册

每个模块（如 [`modules/user/1module.go:21`](modules/user/1module.go:21)）都有 `init()` 函数：

```go
func init() {
    register.AddModule(func(ctx interface{}) register.Module {
        x := ctx.(*config.Context)
        api := New(x)  // 这里会创建 DB 实例
        return register.Module{
            Name: "user",
            // ...
        }
    })
}
```

### 4. module.Setup() 完成初始化

在 `module.Setup(ctx)` 中（来自外部库 `TangSengDaoDaoServerLib`），会：
- 遍历所有注册的模块
- 初始化数据库连接
- 执行 SQL 迁移脚本
- 设置路由等

### 5. DB 实例获取

各模块通过 `ctx.DB()` 获取数据库会话：

```go
func NewDB(ctx *config.Context) *DB {
    return &DB{
        session: ctx.DB(),  // 从 Context 中获取数据库会话
        ctx:     ctx,
    }
}
```

## 执行流程总结

1. `main()` → 导入 `internal` 包
2. `internal/modules.go` → 导入各业务模块
3. 各模块 `init()` → 调用 `register.AddModule()` 注册自己
4. `module.Setup(ctx)` → 初始化数据库 + 路由 + 事件等
5. 各 Handler 即可通过 `ctx.DB()` 访问数据库

## 核心原理

### 为什么使用空导入？

Go 的空导入 `import _ "package"` 会：
- 执行该包的 `init()` 函数
- 但不导入任何符号

### 为什么使用 init()？

- `init()` 在 `main()` 之前自动执行
- 适合做包级别的初始化和注册
- 保证所有模块在程序正式运行前完成注册

### 注册模式的优点

1. **解耦**：各模块独立定义，不相互依赖
2. **可扩展**：新增模块只需添加空导入即可
3. **延迟初始化**：数据库连接在 `module.Setup()` 时才真正建立