---
name: migrate-gulp-to-vite
description: |
  将 mid-mpres 静态资源项目从 gulp 构建迁移到 Vite 构建的操作指南。
  适用于需要对多个客户分支（招商paas、大悦城、建发、交投、模板客户等）逐一执行迁移时使用。
  当用户提到 gulp 迁移 vite、mid-mpres 分支迁移、静态资源构建改造、环境变量替换迁移时触发此 skill。
metadata:
  short-description: mid-mpres 项目 gulp→Vite 分支迁移操作流程
---

# Gulp → Vite 迁移操作流程

## 前置信息

**Git 仓库**: `ssh://git@git.mallcoo.cn:33890/H5/mid-mpres.git`

**需要迁移的分支列表**:

| 客户 | 分支名 |
|------|--------|
| 招商paas | `master_zhaoshang_midend` |
| 生产-大悦城 | `master_dyc_midend` |
| 测试-大悦城 | (对应测试分支) |
| 厦门建发测试 | `master_jianfa_midend` |
| 厦门建发生产 | (对应生产分支) |
| 湖北交投 | `master_jiaotou_midend` |
| 模板客户 | `master_new` |

## 执行步骤

### Step 1: 切出个人开发分支

基于目标分支切出个人开发分支。

```bash
git checkout <目标分支>
git pull origin <目标分支>
git checkout -b feat/migrate-vite-<客户标识>
```

### Step 2: 准备 .env.local 用于反向编译 ⚠️ 需要人工介入

> **人工操作**: 需要从发布系统中获取该分支对应的真实环境变量值，填入 `.env.local` 文件。

操作说明：
1. 复制 `assets/.env.local` 到目标项目根目录
2. 登录发布系统，找到该分支对应的部署配置
3. 将 `.env.local` 中的 value 替换为该项目真实的客户域名值（即当前线上实际使用的域名）


### Step 3: 执行反向编译（gulp 还原）

在原分支上执行 gulp 脚本，将已被替换的环境变量还原为 mallcoo 原始变量。

```bash
# 确保当前分支源文件中的域名是 mallcoo 原始值
# 如果源文件已被 gulp 替换过，需要先还原
node -v  # 确认 Node 14.x 用于运行原 gulp
npm install
npx gulp  # 执行反向替换（将客户域名替换回 mallcoo 域名）
```

> **注意**: 这一步的目的是确保源文件中保留的是 `mallcoo.cn` 等原始域名，Vite 构建时再通过环境变量替换为客户域名。

### Step 4: 复制 assets 中的迁移文件

将本仓库 `assets/` 目录中的文件复制到目标项目中：

```bash
# 从 migrate-gulp-to-vite/assets/ 复制到目标项目根目录
cp assets/vite.config.js <目标项目>/vite.config.js
cp assets/vite-empty-entry.js <目标项目>/vite-empty-entry.js
cp assets/index.html <目标项目>/index.html
cp assets/.env.example <目标项目>/.env.example
cp assets/.gitignore <目标项目>/.gitignore
```

同时需要更新 `package.json`：
- 移除 `gulp`、`gulp-replace`、`fs-extra` 依赖
- 新增 `vite` (^5.x) 到 devDependencies
- 更新 scripts: `"build": "vite build"`, `"preview": "vite preview"`
- 更新 `volta.node` 为 `20.11.0`

### Step 5: 安装依赖并执行构建

```bash
# 切换 Node 版本到 20.x
nvm use 20  # 或 volta pin node@20.11.0

# 安装依赖
npm install

# 执行构建
npm run build
```

### Step 6: Diff 验证产物 ⚠️ 需要人工介入

> **人工操作**: 需要人工对比 `dist/` 目录产物与发布系统中该分支的现有产物，确保一致。

验证要点：
1. `dist/` 目录结构应与原部署产物一致
2. 域名替换结果正确（mallcoo 域名 → 客户域名）
3. 主题色替换正确
4. 无多余/缺失文件

```bash
# 快速验证替换结果
grep -r "mallcoo" dist/ | head -20
# 应无残留（或仅出现在不需替换的位置）

# 抽查关键文件
cat dist/mp/js/layout.js | grep -i "domain"
```

### Step 7: 提交代码

确认验证通过后，提交代码到个人分支：

```bash
git add .
git commit -m "feat: migrate build tool from gulp to vite"
git push origin feat/migrate-vite-<客户标识>
```

> **后续**: 提交 MR 到目标分支，等待 review 合并。

## 注意事项

- **顺序敏感**: `ENV_MAPPING` 中 `mallcoo.cn` 必须放在所有 `*.mallcoo.cn` 子域之后，否则子域中的 `mallcoo.cn` 子串会被先匹配
- **Node 版本**: Vite 5 需要 Node 18+，项目统一升级到 Node 20.11.0
- **发布系统配置**:部署路径从仓库根目录改为 `dist/` 目录，需与运维确认
- **环境变量未注入时**: 源文件保留原值（mallcoo 域名），不会报错
