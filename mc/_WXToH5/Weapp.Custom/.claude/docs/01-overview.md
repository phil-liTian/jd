# 项目概述

多租户微信小程序白标平台（Mallcoo WeApp Mall）。单一代码库支持 180+ 商场定制版本，通过 Gulp 构建系统将标准版 `Mall/`（Git 子模块）与定制目录 `custom/` 合并，输出到 `dist/`。微信开发者工具始终打开 `dist/` 目录。

**技术栈**: 微信小程序原生 + TypeScript + SCSS + Gulp + Node 14

## 环境初始化

```bash
git submodule update --init --recursive   # 初始化 Mall 子模块
npm i                                      # 安装依赖
# 创建 .env.local（不提交 git）
echo '{ "MALL": "商场名称" }' > .env.local
```

## 常用命令

```bash
npm run gulp          # 监听 SCSS 变化，编译为 wxss（生产模式）
npm run gulp:dev      # 监听 SCSS（开发模式）
npm run gulp:ts       # 监听 TypeScript 编译
npm run build         # 完整构建 → dist/
npm run ext 10232     # 从服务端拉取并更新 ext.json（mallId）
npm run bin:local     # 生成本地商场列表
npm run clean         # 清空 dist/
npm run lint          # ESLint 检查（仅针对杭州复地活力广场目录）
npm run check         # 检查埋点配置
```

## 注意事项

- `Mall/` 是独立 git 仓库，**禁止直接修改**，定制通过 `custom/` 覆盖实现
- `dist/` 不提交 git
- `.env.local` 不提交 git
