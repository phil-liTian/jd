---
name: release-push-procedure
description: Use when user asks to push a project's master_base_env branch to master_base_dev and create a release tag on master_base_dev. Triggers on phrases like "合并到 master_base_dev 推送" or "打一个 release tag".
---

# 发布推送流程

> 适用对象：基于 `master_base_env` 治理分支的 Vue / Vite 项目，发布到 `master_base_dev` 分支并打 release tag
> 治理分支：`master_base_env`（env 治理专用）→ 发布分支：`master_base_dev` → 远程 `origin`
> 配套治理 skill：`env-governance-procedure`（治理完成后调用本 skill 推送发布）

---

## 一、流程概览

```
1. 切回治理分支并确认已提交 → 2. 切到 master_base_dev 并拉取最新 → 3. 合并治理分支 → 4. 推送 master_base_dev → 5. 在 master_base_dev 上打 release tag → 6. 推送 tag → 7. 回填治理分支（可选）
```

跳步风险：未拉取直接合并 → 远程有新提交时 push 被拒；未切到 master_base_dev 就打 tag → tag 锚在错误分支。

---

## 二、前置条件

- 用户已明确同意执行 git 操作（会话规则默认禁止 git commit / push / merge）
- 治理分支 `master_base_env` 上所有改动已 commit（`git status` 干净）
- 已知发布日期（用于 tag 命名，如 `20260828`）
- 已知发布序号（同日多次发布的递增编号，从 1 开始；首次可省略或用 1）

---

## 三、详细步骤

### 步骤 1：切回治理分支并确认状态

```bash
git -C <project_dir> checkout master_base_env
git -C <project_dir> status --short
git -C <project_dir> log --oneline -3
```

- 工作树必须干净（`status --short` 无输出）
- 如有未提交改动，提醒用户先提交（不要自行 commit）

### 步骤 2：切到 master_base_dev 并拉取最新

```bash
git -C <project_dir> checkout master_base_dev
git -C <project_dir> pull origin master_base_dev
```

- 如远程有新提交，先 pull 再合并，避免 fast-forward 失败
- 如 pull 出现冲突，提示用户手动解决后再继续

### 步骤 3：合并治理分支

```bash
git -C <project_dir> merge master_base_env --no-edit
```

- 优先 fast-forward；如出现冲突，逐文件解决后 `git add` + `git commit`，不要用 `--no-verify` 跳过钩子
- 合并完成后 `git log --oneline -5` 确认治理分支的提交已并入

### 步骤 4：推送 master_base_dev 到远程

```bash
git -C <project_dir> push origin master_base_dev
```

- 推送失败不要 `--force`，先排查原因（如远程有新提交需先 `pull --rebase`）
- 远程返回的 MR URL 可附给用户参考

### 步骤 5：在 master_base_dev 上打 release tag

#### 5.1 tag 命名规则

格式：`release_<YYYYMMDD>[_<env>]_<seq>`

| 组成 | 说明 | 示例 |
|------|------|------|
| `release_` | 固定前缀 | `release_` |
| `YYYYMMDD` | 发布日期（8 位） | `20260828` |
| `_<env>` | 环境标识（可选） | `_base` / `_prod` / `_uat` |
| `_<seq>` | 同日同环境序号（可选，从 1 递增） | `_88` |

**拼接示例：**
- `release_20260828` （首日发布，无环境无序号）
- `release_20260828_base` （base 环境首次发布）
- `release_20260828_base_88` （base 环境第 88 次发布）
- `release_20260828_1` （同日第 2 次发布，序号 1）

#### 5.2 确认当前分支与日期

```bash
git -C <project_dir> branch --show-current   # 必须是 master_base_dev
date +%Y%m%d                                  # 确认日期
```

#### 5.3 查询已有 tag 避免重名

```bash
git -C <project_dir> tag -l "release_$(date +%Y%m%d)*"
```

如已有同名 tag，递增序号或与用户确认调整。

#### 5.4 创建 tag

```bash
git -C <project_dir> tag release_<YYYYMMDD>[_<env>]_<seq>
```

- 默认轻量 tag（lightweight），不附加 message
- 如需 annotated tag（含发布信息）：`git tag -a <name> -m "release <date> <env> #<seq>"`

### 步骤 6：推送 tag 到远程

```bash
git -C <project_dir> push origin release_<tag_name>
```

- 远程返回 `[new tag]` 即推送成功
- 推送失败排查：tag 名是否已存在远程、远程地址是否可达

### 步骤 7：回填治理分支（可选）

```bash
git -C <project_dir> checkout master_base_env
git -C <project_dir> merge master_base_dev --no-edit
git -C <project_dir> push origin master_base_env
```

- 让治理分支与 dev 分支同步，下次治理基于最新状态
- 如 `master_base_env` 已是最新可跳过

---

## 四、完整示例

项目 `BI.IMS2`，治理分支 `master_base_env` 已提交，发布日期 2026-08-28，base 环境第 88 次发布：

```bash
# 1. 确认治理分支状态
git -C /Users/litian.phil/mc/_base/BI.IMS2 checkout master_base_env
git -C /Users/litian.phil/mc/_base/BI.IMS2 status --short

# 2. 切到 master_base_dev 并拉取
git -C /Users/litian.phil/mc/_base/BI.IMS2 checkout master_base_dev
git -C /Users/litian.phil/mc/_base/BI.IMS2 pull origin master_base_dev

# 3. 合并治理分支
git -C /Users/litian.phil/mc/_base/BI.IMS2 merge master_base_env --no-edit

# 4. 推送 master_base_dev
git -C /Users/litian.phil/mc/_base/BI.IMS2 push origin master_base_dev

# 5. 打 tag（在 master_base_dev 上）
git -C /Users/litian.phil/mc/_base/BI.IMS2 tag release_20260828_base_88

# 6. 推送 tag
git -C /Users/litian.phil/mc/_base/BI.IMS2 push origin release_20260828_base_88

# 7. 回填治理分支（可选）
git -C /Users/litian.phil/mc/_base/BI.IMS2 checkout master_base_env
git -C /Users/litian.phil/mc/_base/BI.IMS2 merge master_base_dev --no-edit
git -C /Users/litian.phil/mc/_base/BI.IMS2 push origin master_base_env
```

---

## 五、常见坑与注意事项

### 5.1 tag 锚在错误分支

**现象：** 在 `master_base_env` 分支上打 tag，导致 tag 指向治理分支提交而非 dev 分支合并后的提交。

**对策：** 打 tag 前用 `branch --show-current` 确认当前在 `master_base_dev`。

### 5.2 未拉取直接合并导致 push 失败

**现象：** 远程 `master_base_dev` 有同事新提交，本地直接 merge 后 push 被拒（non-fast-forward）。

**对策：** 合并前先 `git pull origin master_base_dev`，如已合并未推送，用 `git pull --rebase` 修正。

### 5.3 tag 名重名

**现象：** `git tag release_20260828_base_88` 失败，提示 tag 已存在。

**对策：** 先 `git tag -l "release_$(date +%Y%m%d)*"` 查询当日已有 tag，递增序号或与用户确认改名。删除本地误打 tag：`git tag -d <name>`。

### 5.4 tag 未推送远程

**现象：** 本地有 tag 但 `git push origin <tag>` 漏执行，远程无该 tag，CI/CD 拉不到。

**对策：** 打 tag 后立即推送，推送后在 gitlab/github 远程 tags 页面确认可见。

### 5.5 治理分支与 dev 分支不一致

**现象：** 下次治理基于过期的 `master_base_env`，merge 到 dev 时出现历史冲突。

**对策：** 步骤 7 回填治理分支，保持 `master_base_env` 与 `master_base_dev` 同步。

### 5.6 force push 风险

**现象：** push 失败时用 `--force` 强推，覆盖远程历史，丢失同事提交。

**对策：** 任何情况下不要 `git push --force` 到 `master_base_dev`。推送失败先 `pull --rebase`，仍失败提示用户排查。

### 5.7 跳过钩子

**现象：** pre-commit / pre-push 钩子失败，用 `--no-verify` 跳过，绕过项目质量检查。

**对策：** 不要用 `--no-verify`。钩子失败排查根因（lint 报错 / 测试失败），修好再推送。

---

## 六、交付物

1. `master_base_env` 治理分支已合并到 `master_base_dev`
2. `master_base_dev` 已推送到 `origin`
3. `release_<YYYYMMDD>[_<env>]_<seq>` tag 已创建在 `master_base_dev` 上并推送到远程
4. （可选）`master_base_env` 已回填与 dev 同步并推送到远程

---

## 七、何时不启用

- 项目不在 `master_base_env` / `master_base_dev` 分支模型下（如用 `develop` / `main`）：分支名需调整，本流程不适用
- 单分支 git flow（无治理分支）：直接在主分支打 tag 即可，不需要合并步骤
- 用户明确要求「只推送不打 tag」：跳过步骤 5-6，但要在交付总结中提示「未打 release tag」
- 用户明确要求「本地打 tag 不推送」：跳过步骤 6，但要在交付总结中提示「tag 仅本地，远程无」
