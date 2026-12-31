---
name: 模块职责边界
description: api/store/utils/constants 各层职责划分，防止逻辑错放
type: pattern
status: confirmed
updated: 2026-06-11
source: readme.md#二、项目目录结构
tags: [architecture, layering, separation-of-concerns]
---

## 定义

各层模块职责单一，避免相互越界。

## 核心要点

```
请求发出 → api/（纯 HTTP 函数）
              ↓
数据存储 → store/modules/（Pinia，调用 api，持有状态）
              ↓
UI 使用 → pages/ + layouts/（读取 store，不直接调 api）
```

**utils/** 仅放无副作用纯函数（如 `formatDate`、`hasPermission`）
**constants/** 仅放静态值（枚举、配置常量、正则、选项列表）
**types/** 仅放 TypeScript 类型声明，无运行时值

## 常见越界错误

| 错误写法 | 正确写法 |
|---------|---------|
| 在 `api/` 里直接调用 `useUserStore()` | 在 `store/` 的 actions 里调用 api 函数 |
| 在 `pages/` 里直接 import `axios` | 通过 `api/` 模块调用 |
| 枚举写在 `utils/` 或 `types/` | 枚举写在 `constants/enums.ts` |
| 在 `constants/` 里写函数 | 函数写在 `utils/` |

## 相关词条

- [[directory-structure]]
- [[constants-structure]]