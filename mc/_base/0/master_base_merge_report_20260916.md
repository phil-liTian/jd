# master_base 分支切换与合并报告

**日期**：2026-09-16
**操作目录**：`/Users/litian.phil/mc/_base`
**仓库总数**：60 个独立 git 仓库

---

## 一、操作目标

1. 将所有项目切换到 `master_base` 分支。
2. 将 `master_base_dev` 分支内容合并到 `master_base`。
3. 将远程 `master_base_dev` 批量 pull 一次，再合并进 `master_base`。

---

## 二、执行结果总览

| 阶段 | 成功 | 冲突 | 跳过 | 失败 |
| ---- | ---- | ---- | ---- | ---- |
| 切换到 master_base | 59 | — | 1（crm.base 已在该分支） | 0 |
| 本地 dev 合并到 master_base | 59 | 1（mp.midend.coupon，已解决） | 1（crm.base） | 0 |
| pull 远程 dev + 合并 | 60 | 0 | 1（crm.base） | 0 |

**最终状态：全部 60 个仓库均在 `master_base` 分支，且已并入远程 `master_base_dev` 最新内容。**

---

## 三、切换分支

- 切换前所有仓库工作区均干净，无未提交改动，无丢失风险。
- 58 个从 `master_base_dev` 切到本地 `master_base`。
- `mp.midend.coupon`：本地无 `master_base`，从 `origin/master_base` 新建并检出。
- `crm.base`：已在 `master_base`，跳过。

---

## 四、本地 dev 合并到 master_base

- 57 个仓库为 fast-forward 合并（`master_base` 是 `master_base_dev` 的祖先），无冲突。
- `cougethub.a.mp`：分叉合并（base 领先 1），自动合并成功，产生合并提交。
- `crm.base`：按约定跳过（其 `master_base` 领先 dev 达 76 个提交，未合并）。
- `mp.midend.coupon`：分叉合并（base 领先 6），产生冲突，已解决（见第六节）。

---

## 五、pull 远程 master_base_dev + 合并

一次 `git pull origin master_base_dev` = fetch 远程 dev + merge 到当前 `master_base`。

- 58 个仓库：远程 dev 已是最新（上一步本地合并已包含其内容），无新增。
- 2 个仓库有远程独有提交，已合并：
  - `home.a.mp` — 合并后 HEAD：`716ebed fix 增加导入枚举`
  - `passport.a.mp` — 合并后含 `37f50cf Merge ... origin/master_jizhun`、`7fef6c0 feat: 商场字样改成项目`
- `crm.base`：无远程 `master_base_dev`，跳过。
- 冲突 0，失败 0。

---

## 六、冲突处理明细（mp.midend.coupon）

合并 `master_base_dev` 时产生 2 个冲突文件，均已解决：

| 文件 | 冲突内容 | 处理方式 |
| ---- | -------- | -------- |
| `.ctx-projection.json` | `branch` 字段：`master_base` vs `master_base_dev` | 取当前分支值 `master_base` |
| `src/views/mpSend/List.vue` | `handleSenderConfirm` 两分支逻辑等价，dev 多包一层冗余 `if (items.length)` | 保留 HEAD 简洁写法 |

- 合并提交：`ffcac7e Merge branch 'master_base_dev' into master_base`。
- 提交时 pre-commit 钩子执行 prettier + eslint，均通过。

---

## 七、说明

- 全程未执行任何 `git push`，改动仅在本地。如需推送远程，请另行确认。
- 各仓库执行日志中出现的 `GVM_ROOT not set` 为 shell 启动脚本的无关报错，不影响 git 操作。
