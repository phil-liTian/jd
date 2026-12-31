---
name: TypeScript 配置
description: tsconfig.json 必须包含 typed-router.d.ts，以及自动生成类型文件的管理规范
type: config
status: confirmed
updated: 2026-06-11
source: readme.md#三、核心配置 3.2
tags: [typescript, tsconfig, typed-router, type-safety]
---

## 定义

项目通过 `tsconfig.json` 的 `include` 字段引入自动生成的路由类型文件，实现路由名称和参数的编译时检查。

## 核心要点

### tsconfig.json 必要配置

```json
{
  "compilerOptions": {
    "types": ["vite/client", "element-plus/global"]
  },
  "include": [
    "src/**/*.ts",
    "src/**/*.d.ts",
    "src/**/*.vue",
    "typed-router.d.ts"   // ⭐ 必须包含
  ],
  "exclude": ["node_modules", "dist"]
}
```

### typed-router.d.ts 的作用

- 由 `unplugin-vue-router` 在首次 `npm run dev` 时自动生成
- 位置：项目根目录 `typed-router.d.ts`（非 src/ 下）
- 提供 `RouteNames`、`RouteParams` 等类型，使 `router.push({ name: ... })` 有类型检查
- **禁止手动修改**，每次文件变化自动重新生成

### 自动生成的类型文件总览

| 文件 | 生成者 | 是否可手动修改 |
|------|--------|--------------|
| `typed-router.d.ts` | unplugin-vue-router | |
| `src/auto-imports.d.ts` | unplugin-auto-import | ❌ |
| `src/components.d.ts` | unplugin-vue-components | ❌ |

## 相关词条

- [[file-system-routing]]
- [[vite-config]]