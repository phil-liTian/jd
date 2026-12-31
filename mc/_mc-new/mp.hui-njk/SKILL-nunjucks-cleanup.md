---
name: nunjucks-template-env-cleanup
description: Use when cleaning up Nunjucks render context or .env files in a Vite + Nunjucks project — to remove variables that the templates never actually consume. Triggers include: render calls passing dozens of unused keys, .env files referencing variables no source file imports, or stale standalone build scripts duplicating the Vite plugin's render call.
---

# Nunjucks 模板与 .env 清理

## 概述

Nunjucks 渲染上下文和 `.env*` 文件常堆积大量"看起来在用、其实没人消费"的变量。这个 skill 描述如何用证据驱动的方式安全清理，不靠记忆、不靠猜。

**核心原则：** 模板里 `{{ var }}` / `{% if var %}` 出现过，才算"被使用"。源码里 `process.env.X` / `envVars.X` 出现过，才算"被使用"。grep 是唯一判据。

## 何时使用

- `nunjucks.render(name, { ... })` 传入了几十个 key，怀疑大部分模板没用
- `.env.production` / `.env.development` 文件膨胀，变量来路不明
- 存在 `build-templates.js` 之类的独立构建脚本，与 Vite 插件 render 调用重复
- 重构模板后想清理遗留的注入变量

## 何时不要使用

- 模板数量很少（<3 个）且你能一眼看完 — 直接读模板更省事
- 变量被外部部署系统消费（如 CI/CD、k8s manifest），且这些文件不在仓库内 — 删之前必须确认

## 清理流程

### 第 1 步：提取模板中实际使用的标识符

```bash
find src/templates -name "*.njk" -exec cat {} + > /tmp/njk_all.txt
grep -oE '\{\{[^}]*\}\}|\{%[^%]*%\}' /tmp/njk_all.txt \
  | grep -oE '[a-zA-Z_][a-zA-Z0-9_]*' \
  | sort -u > /tmp/njk_used_words.txt
```

### 第 2 步：逐个验证 render 调用里的 key

```bash
for var in staticJs mpStaticJs siteDomain siteDomainMP siteDomainPassport ...; do
  count=$(grep -rE "\\b${var}\\b" src/templates/ | wc -l | tr -d ' ')
  echo "$var: $count"
done
```

**注意：** `appID` 这类名字可能在模板 JS 里以 `Tools.GetParam("appID")` 形式出现 — 那是 URL 参数字符串，不是注入变量。要排除：

```bash
grep -rEn '\{\{[^}]*\b(varName)\b' src/templates/ | grep -v 'Tools.GetParam'
```

### 第 3 步：清理 render 调用

只保留第 2 步里 count > 0 的 key。同时删除仅为 dead key 服务的局部变量（如计算 `applyTimeRange` 用的 `now` / `sevenDaysAgo` / `tomorrow`）。

### 第 4 步：清理 .env 文件

```bash
for var in VITE_SITE_DOMAIN_MP VITE_SITE_DOMAIN_PASSPORT ...; do
  count=$(grep -rE "\b${var}\b" \
    --include='*.ts' --include='*.js' --include='*.mjs' \
    --include='*.json' --include='*.njk' --include='*.html' \
    . | grep -v node_modules | grep -v '\.env' | wc -l | tr -d ' ')
  echo "$var: $count"
done
```

**关键：** 排除 `.env*` 自身（避免匹配到定义行），排除 `node_modules`。

### 第 5 步：留意独立构建脚本

仓库里若有 `build-templates.js` 这类独立脚本：
- 它会引用大量 VITE_* 变量来渲染 dead key
- 会让第 4 步的 count 变成 1，造成"还在用"的假象
- 检查是否被引用：`grep -rE "build-templates" --include='*.json' --include='*.ts' . | grep -v node_modules`
- 没有引用就是死代码，删掉它能解锁大量 .env 变量的清理

### 第 6 步：类型检查

```bash
rtk tsc --noEmit
```

清理 render 调用后跑一次类型检查，确认没把还在用的 key 误删。

## 常见陷阱

| 陷阱 | 后果 | 对策 |
|------|------|------|
| 把 `Tools.GetParam("appID")` 当成 `appID` 变量在用 | 误判 `appID` 被使用，留下一行死定义 | grep 时排除 `Tools.GetParam` |
| 忽略独立构建脚本 | .env 变量 count=1，看起来在用，其实只被死代码引用 | 先用 grep 确认脚本本身被引用 |
| 删除 .env 变量但忘了同步 render 调用 | render 时 `envVars.X` 变 undefined，`|| ''` 兜底但语义丢失 | 先改 render，再清 .env |
| 用 `git log` 判断"在不在用" | 历史提交只能证明曾经用过，不代表现在 | 只看当前代码 |
| 凭记忆判断变量名 | 大小写不同的变量（`siteDomain` vs `siteDomainRes`）容易混淆 | grep `\bvar\b` 用单词边界 |

## 真实案例（mp.hui-njk 项目）

### 清理前
- `nunjucks-build-plugin.ts` render 调用传 ~88 个 key
- `nunjucks-dev-plugin.ts` render 调用传 ~70 个 key
- `.env.production` 含 22 个变量
- `build-templates.js` 重复 render 调用，引用几乎所有 VITE_*

### 清理后
- 两个插件 render 调用各保留 15-16 个 key（`siteDomainRes`、`siteDomainCurrent`、`siteDomainClientUserMP`、`siteDomainHomeUrl`、`uploadBasePath`、`dynamicImagePath`、`imgFolder`、`defaultSrc`、`videoFilePath`、`domainPortUrl`、`environmentVersion`、`mallID`、`SiteDomain_MpRes`、`title`、`Dict`，dev 额外保留 `version`）
- `.env.production` 从 22 个变量降到 9 个
- 删除 `build-templates.js` 后才解锁 12 个 VITE_* 变量的清理

### 关键洞察
- "build-templates.js 没被任何 npm script 引用"是清理 .env 的前置条件 — 用户保留它时，所有 VITE_* 都得留着
- 模板里的标识符 ≠ 注入变量 — 必须区分 `{{ var }}` 和 JS 字符串里的同名参数
- 局部变量（`now` / `sevenDaysAgo` / `tomorrow`）只为 dead key 服务时，要随 dead key 一起删
