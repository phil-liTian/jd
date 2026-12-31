---
name: imweb-migration
description: >
  将 .source/TangSengDaoDaoWeb 迁移为 imweb monorepo 项目的助手。当用户需要将 TangSengDaoDaoWeb 的某个模块、组件、页面、服务迁移到 imweb 时必须使用此 skill。处理：目录结构映射、WK 命名改为 im 命名、包名重命名、yarn+turbo 改为 pnpm workspace、Webpack 改为 Vite、依赖升级等场景。
metadata:
  short-description: TangSengDaoDaoWeb → imweb monorepo 迁移助手
---

# imweb-migration Skill

## 迁移概述

将 `.source/TangSengDaoDaoWeb`（yarn + turbo + webpack）迁移为 `imweb/`（pnpm workspace + vite），保持主体目录结构，全面将 `WK` 前缀命名改为 `im`。

**源项目路径：** `.source/TangSengDaoDaoWeb/`  
**目标项目路径：** `imweb/`

## 包名映射

| 原包名 | 新包名 | 目录 |
|--------|--------|------|
| `@tsdaodao/base` | `imcore` | `packages/imcore/` |
| `@tsdaodao/login` | `imlogin` | `packages/imlogin/` |
| `@tsdaodao/contacts` | `imcontacts` | `packages/imcontacts/` |
| `@tsdaodao/datasource` | `imdatasource` | `packages/imdatasource/` |
| `eslint-config-custom` | `eslint-config-custom` | `packages/eslint-config-custom/` |
| `tsconfig` | `tsconfig` | `packages/tsconfig/` |

包之间引用使用 `workspace:*` 协议，例如：
```json
"imcore": "workspace:*"
```

## 目录结构映射

```
TangSengDaoDaoWeb/               imweb/
├── apps/web/                → ├── web/
│   ├── src/                 →     ├── src/
│   │   ├── index.tsx        →     │   ├── main.tsx        (入口文件改名)
│   │   ├── App/             →     │   ├── App.tsx         (简化为单文件)
│   │   ├── Layout/          →     │   ├── Layout/
│   │   └── Pages/Main/      →     │   └── Pages/Main/
│   ├── public/              →     ├── public/
│   ├── package.json         →     ├── package.json        (webpack→vite)
│   ├── craco.config.js      →     ×  (删除，改用 vite.config.ts)
│   └── tsconfig.json        →     └── tsconfig.json
├── packages/
│   ├── tsdaodaobase/        → ├── packages/imcore/
│   ├── tsdaodaologin/       →     packages/imlogin/
│   ├── tsdaodaocontacts/    →     packages/imcontacts/
│   ├── tsdaodaodatasource/  →     packages/imdatasource/
│   ├── tsconfig/            →     packages/tsconfig/
│   └── eslint-config-custom/ →    packages/eslint-config-custom/
├── turbo.json               → ×  (删除，pnpm 原生 workspace)
└── yarn.lock                → pnpm-lock.yaml
```

## WK 命名重命名规则

### 原则
- 所有 `WK` 前缀（大写）统一改为 `im`（小写）
- 目录名 `WKXxx` → `imXxx`（首字母小写的 camelCase）
- 类名/接口名 `WKXxx` → `IMXxx`（大写 IM 前缀，保持 PascalCase）
- 变量名/实例名 `wkXxx` → `imXxx`
- `WKApp` 是核心单例，改为 `IMApp`

### 具体映射表

**类 / 接口**

| 原名称 | 新名称 |
|--------|--------|
| `WKApp` | `IMApp` |
| `WKConfig` | `IMConfig` |
| `WKRemoteConfig` | `IMRemoteConfig` |
| `WKBaseContext` | `IMBaseContext` |
| `WKBase` | `IMBase` |

**组件目录**

| 原目录 | 新目录 |
|--------|--------|
| `Components/WKLayout/` | `Components/imLayout/` |
| `Components/WKAvatar/` | `Components/imAvatar/` |
| `Components/WKAvatarEditor/` | `Components/imAvatarEditor/` |
| `Components/WKBase/` | `Components/imBase/` |
| `Components/WKNavHeader/` | `Components/imNavHeader/` |
| `Components/WKViewQueue/` | `Components/imViewQueue/` |
| `Components/WKViewQueueHeader/` | `Components/imViewQueueHeader/` |

**组件导出名**

| 原导出 | 新导出 |
|--------|--------|
| `WKLayout` | `IMLayout` |
| `WKAvatar` | `IMAvatar` |
| `WKAvatarEditor` | `IMAvatarEditor` |
| `WKBase` | `IMBase` |
| `WKNavMainHeader` | `IMNavMainHeader` |
| `WKViewQueueHeader` | `IMViewQueueHeader` |

**注意：** `WKSDK` 来自外部包 `wukongimjssdk`，**不做重命名**，保持原样使用。

## 工程配置迁移

### 构建工具：Webpack → Vite

原 `apps/web/package.json` 使用 `react-scripts` + `craco`，迁移后改为 vite：

```json
{
  "name": "web",
  "scripts": {
    "dev": "vite",
    "build": "tsc && vite build",
    "preview": "vite preview"
  },
  "devDependencies": {
    "@vitejs/plugin-react": "^4.x",
    "vite": "^5.x"
  }
}
```

`apps/web/vite.config.ts`:
```typescript
import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react()],
  server: {
    port: 3000,
    proxy: {
      '/api': { target: 'http://localhost:8080', changeOrigin: true },
      '/v1': { target: 'http://localhost:8080', changeOrigin: true }
    }
  },
  resolve: { alias: { '@': '/src' } }
})
```

入口文件从 `index.tsx` 改为 `main.tsx`，并增加 `apps/web/index.html`：
```html
<!DOCTYPE html>
<html lang="zh-CN">
  <head><meta charset="UTF-8" /><title>IM</title></head>
  <body>
    <div id="root"></div>
    <script type="module" src="/src/main.tsx"></script>
  </body>
</html>
```

### 包管理器：yarn + turbo → pnpm workspace

根目录 `package.json`：
```json
{
  "name": "imweb",
  "private": true,
  "scripts": {
    "dev": "pnpm -r --parallel run dev",
    "build": "pnpm -r run build",
    "clean": "pnpm -r run clean"
  }
}
```

`pnpm-workspace.yaml`：
```yaml
packages:
  - 'apps/*'
  - 'packages/*'
```

删除 `turbo.json`，不需要 turbo。

### TypeScript 配置

原项目使用 `packages/tsconfig/` 共享配置，迁移后保持相同结构。`apps/web/tsconfig.json` extends 共享配置：
```json
{
  "extends": "tsconfig/react.json",
  "include": ["src"],
  "compilerOptions": { "baseUrl": "." }
}
```

## 源包结构迁移

### tsdaodaobase → imcore

源 `packages/tsdaodaobase/src/` 内容完整迁移到 `packages/imcore/src/`，结构不变，仅重命名 WK 组件目录和符号。

核心文件：
- `App.tsx` → 保留（`WKApp` 类改为 `IMApp`）
- `Service/` → 保留全部服务文件
- `Components/` → 保留，WK 开头目录改为 im 开头
- `Messages/` → 保留全部消息类型
- `Pages/Chat/` → 保留聊天页面
- `Utils/` → 保留工具函数

`packages/imcore/package.json`：
```json
{
  "name": "imcore",
  "version": "1.0.0",
  "main": "./src/index.ts",
  "dependencies": {
    "wukongimjssdk": "^1.x",
    "@douyinfe/semi-ui": "^2.x",
    "axios": "^1.x",
    "mitt": "^3.x"
  },
  "peerDependencies": {
    "react": "^18.x",
    "react-dom": "^18.x"
  }
}
```

### tsdaodaologin → imlogin

源 `packages/tsdaodaologin/src/` → `packages/imlogin/src/`，内容照搬，更新包引用 `@tsdaodao/base` → `imcore`。

### tsdaodaocontacts → imcontacts

源 `packages/tsdaodaocontacts/src/` → `packages/imcontacts/src/`，更新包引用。

### tsdaodaodatasource → imdatasource

源 `packages/tsdaodaodatasource/src/` → `packages/imdatasource/src/`，更新包引用。

## 迁移步骤（按顺序）

1. **初始化 pnpm workspace 结构**（参考 `pnpm-workspace-web` skill）
2. **迁移 `packages/imcore`**（最核心，其他包依赖它）
   - 复制 `tsdaodaobase/src/` 到 `imcore/src/`
   - 重命名 WK 目录和符号
   - 更新 `package.json`（去掉 `@tsdaodao/base`，改为 `imcore`）
3. **迁移 `packages/imlogin`**
4. **迁移 `packages/imcontacts`**
5. **迁移 `packages/imdatasource`**
6. **迁移 `apps/web`**
   - 删除 craco 配置，新建 vite.config.ts
   - 入口 index.tsx → main.tsx，新建 index.html
   - 更新所有包引用
7. **验证构建**：`pnpm install && pnpm dev`

## 常见替换模式

迁移代码时，以下是高频替换：

```typescript
// 导入替换
import WKApp from "@tsdaodao/base"       → import IMApp from "imcore"
import { WKApp } from "@tsdaodao/base"   → import { IMApp } from "imcore"

// 类使用
WKApp.shared                → IMApp.shared
WKApp.loginInfo             → IMApp.loginInfo
WKApp.apiClient             → IMApp.apiClient
WKApp.dataSource            → IMApp.dataSource
WKApp.config                → IMApp.config
WKApp.endpointManager       → IMApp.endpointManager
WKApp.registerModule(m)     → IMApp.registerModule(m)

// 组件使用
<WKLayout>                  → <IMLayout>
<WKAvatar>                  → <IMAvatar>
<WKBase>                    → <IMBase>

// 注意：以下不改，来自外部 wukongimjssdk
WKSDK.shared()              → 保持不变
```

## 依赖版本升级

| 依赖 | 原版本 | 新版本 |
|------|--------|--------|
| React | 17.0.2 | 19.x |
| TypeScript | 5.0.4 | 5.x |
| wukongimjssdk | ^1.2.11 | ^1.x（保持最新） |
| @douyinfe/semi-ui | ^2.24.2 | ^2.x |
| axios | ^0.25.0 | ^1.x |

## 注意事项

1. `WKSDK` 不重命名，它来自 `wukongimjssdk` 外部包
2. 重命名时使用全局搜索替换，避免漏掉内联字符串中的引用
3. CSS 类名中如有 `wk-` 前缀，一并改为 `im-`
4. Electron 相关代码（`src-election/`）暂不迁移，可按需处理
5. Tauri 相关代码（`src-tauri/`）暂不迁移，可按需处理
6. 迁移后在 `apps/web` 运行 `pnpm dev` 验证
