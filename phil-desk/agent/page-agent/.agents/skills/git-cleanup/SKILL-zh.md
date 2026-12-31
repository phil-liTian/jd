---
name: git-cleanup
description: 清理从PR审核积累的本地git分支和远程仓库。当用户要求清理分支、删除过期远程或整理本地git状态时使用。
---

# Git 清理

清理本地分支（除了 `main` 和当前分支）和非 origin 远程仓库。在审核多个PR后，这些PR会留下跟踪分支和贡献者远程仓库，此时使用此工具很有用。

## 工作流

### 1. 调查

并行运行这些命令：

```bash
git branch
git remote
git status --short
git stash list
```

展示将删除多少分支和远程仓库的摘要。

### 2. 安全检查 — 继续前询问

**如果以下任一情况为真，停止并请求确认：**

- 当前分支不是 `main`
- 工作区有未提交的更改或存储
- 有任何分支领先于其上游

单独列出未合并的分支，让用户决定。

### 3. 删除分支

```bash
# 首先安全删除（未合并分支会失败）
git branch | grep -v '^\*' | grep -v '^\s*main$' | xargs git branch -d 2>&1

# 只有获得用户明确批准后才强制删除
git branch -D <branch>
```

### 4. 删除远程

```bash
git remote | grep -v '^origin$' | xargs -I{} git remote remove {}
```

### 5. 确认

```bash
git branch && echo "---" && git remote
```

报告清理了哪些内容。

## 核心规则

- **绝不**删除 `main` 或当前检出的分支
- **绝不**在没有用户确认的情况下强制删除未合并分支
- 如有疑问，询问用户