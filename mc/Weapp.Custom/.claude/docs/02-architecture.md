# 核心架构

```
weapp/
├── Mall/              # 标准版（Git 子模块，禁止直接修改）
│   ├── pages/         # 核心页面（identity/load/redirect）
│   ├── views/         # 功能分包（park/shopping/user/coupon 等 17 个）
│   ├── components/    # mc-* 通用组件（64 个）
│   └── utils/         # 工具函数（common.js / route / api / statistics）
├── custom/            # 定制目录
│   ├── 定制通用文件夹/    # 【通用基础层】每次构建都会合并到 dist/（不覆盖商场文件）
│   │   ├── extra/         # 通用组件/工具/API/Behavior，所有商场共用
│   │   │   ├── components/    # mc-image / mc-confirm / mc-switch 等
│   │   │   ├── extraUtils/    # extraUtils.js / auth.js / coupon.js 等
│   │   │   ├── apis/          # instance.js / common.js / userApi.js
│   │   │   ├── behaviors/     # pageBehaviors / paginationBehaviors
│   │   │   └── wxs/           # common.wxs
│   │   └── extraComponents/   # mc-popup / memberQrcode / userAvatar 等
│   └── {商场名}/          # 各商场定制目录
│       ├── config/
│       │   ├── route.js      # 路由覆盖规则
│       │   └── ext.json      # 商场配置（mallId/appId/domain）
│       ├── extra/            # 商场私有资源（覆盖通用层同名文件）
│       │   ├── _variables.scss
│       │   ├── extra.scss
│       │   ├── components/   # 商场专属组件
│       │   ├── apis/         # 商场专属 API
│       │   └── behaviors/    # 商场专属 Behavior
│       ├── views/            # 定制页面（覆盖或新增）
│       └── newPackage/       # 自建分包（可选）
├── dist/              # 构建产物（微信开发者工具打开此目录，不提交 git）
├── bin/               # 构建脚本（a.js 路由合并、setExtJson.js 等）
└── gulpfile.js        # 构建主入口
```

## 构建流程

1. 读取 `.env.local` 获取商场名
2. 复制 `Mall/` → `dist/`
3. 覆盖合并 `custom/{商场}/` → `dist/`（商场私有层，**会覆盖**同名文件）
4. 合并 `custom/定制通用文件夹/` → `dist/`（通用基础层，**不覆盖**已有文件，即商场文件优先）
5. 复制分包内 `components/` 目录
6. 合并路由配置生成 `dist/app.json`
7. 编译 SCSS，注入商场变量（`_variables.scss`）
8. 注入 `customapp.js` 到 `dist/app.js`

**优先级**：商场 `extra/` > `定制通用文件夹/extra/` > `Mall/`

## 命名规范

| 规则 | 说明 |
|------|------|
| `*_c` / `*_c/` | 定制版本文件/目录后缀 |
| `*_1` | 停车（park）模块定制页面 |
| `mc-*` | 标准组件前缀 |
| 2 空格缩进，单引号，无分号 | |

新商场开发参考 `custom/定制通用文件夹/` 模板；通用文件已在构建时自动合并，无需手动复制到商场目录。


