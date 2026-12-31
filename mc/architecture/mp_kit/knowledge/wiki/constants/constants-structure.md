---
name: 常量目录结构
description: src/constants/ 各文件职责、命名规范、导入方式，以及为何不放在 utils/ 或 types/
type: concept
status: confirmed
updated: 2026-06-11
source: readme.md#十三、常量与枚举管理规范 | src/constants/
tags: [constants, enums, naming, structure]
---

## 定义

所有常量、枚举统一放在 `src/constants/` 目录，禁止在业务代码中硬编码数字或字符串状态值。

## 核心要点

### 文件职责划分

| 文件 | 存放内容 | 命名规范 |
|------|---------|---------|
| `enums.ts` | 业务枚举（UserStatus、OrderStatus 等与后端约定的状态值） | PascalCase 名，值 UPPER_SNAKE_CASE |
| `system.ts` | 系统配置常量（TOKEN_KEY、PAGE_SIZE、REQUEST_TIMEOUT 等） | UPPER_SNAKE_CASE |
| `http.ts` | HTTP 状态码、业务错误码 | UPPER_SNAKE_CASE |
| `regexp.ts` | 正则表达式常量 | UPPER_SNAKE_CASE + `_REGEXP` 后缀 |
| `options.ts` | 下拉选项/映射表（供 el-select 使用） | PascalCase + `Options` 后缀 |
| `index.ts` | 统一 re-export（`export * from './enums'` 等） | — |

### 导入方式

```typescript
// 推荐：通过 index.ts 统一导入
import { UserStatus, TOKEN_KEY, EMAIL_REGEXP, GenderOptions } from '@/constants'

// 允许：按需导入单个文件（文件较大时减少打包体积）
import { UserStatus } from '@/constants/enums'
```

### 与其他目录的边界

- `utils/` 放**函数**（有逻辑的工具），常量不是函数
- `types/` 放 TypeScript **类型声明**（interface、type），枚举是行时值，归 `constants/`
- 如果某个业务模块常量很多，可拆分：`constants/user.ts`、`constants/order.ts`

### 当前文件现状

```
src/constants/
├── index.ts      ← export * from './enums' 等五个文件
├── enums.ts      ← UserStatus, UserRole, OrderStatus, RoleType
├── system.ts     ← TOKEN_KEY, PAGE_SIZE, MAX_PAGE_SIZE, REQUEST_TIMEOUT, APP_TITLE
├── http.ts       ← HTTP_STATUS, BIZ_CODE
├── regexp.ts     ← EMAIL_REGEXP, PHONE_REGEXP, PASSWORD_REGEXP 等
└── options.ts    ← GenderOptions, UserStatusOptions, OrderStatusOptions 等
```

## 相关词条

- [[enum-pattern]]
- [[module-boundaries]]