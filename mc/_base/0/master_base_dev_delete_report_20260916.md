# 删除远程 master_base_dev 分支报告

**日期**：2026-09-16
**操作**：确认所有仓库 `master_base_dev` 已合并进 `master_base` 后，删除远程 `master_base_dev` 分支
**范围**：61 个 git 仓库（60 个有远程 dev + `crm.base` 无远程 dev）

---

## 一、合并确认（删除前置检查）

删除前对全部仓库做只读探测，确认远程 `master_base_dev` 是否已并入本地 `master_base`（`git rev-list --count master_base..FETCH_HEAD`）：

- **60 个仓库**：`DEV_MERGED`——远程 dev 已全部并入 `master_base`，无未合并提交，无进行中的 merge/rebase，工作区干净。
- **1 个跳过**：`crm.base`（无远程 `master_base_dev`）。

> 说明：此前有 5 个仓库探测到 dev 未完全合并（`home.a.mp` 17、`hui.a.mp` 9、`analysis.a.mp`/`mp.a.mp`/`passport.a.mp` 各 1），其中 `home.a.mp` 一度出现 `.env.development`、`.env.production`、`vue.config.js` 冲突。经用户手动解决全部冲突并合并后，本轮复核确认 60 个仓库均已 `DEV_MERGED`，方才执行删除。

## 二、备份（删除前）

删除属不可逆的远程写操作，删除前已将 60 个远程 dev 分支的 commit hash 备份到：

**`0/master_base_dev_delete_backup_20260916.md`**（含各仓库 hash、远程 URL 及恢复命令）。

恢复方式：进入对应仓库执行
```
git push origin <HASH>:refs/heads/master_base_dev
```

## 三、删除结果

逐个执行 `git push origin --delete master_base_dev`：

| 结果 | 数量 | 说明 |
|------|------|------|
| 删除成功 | 59 | 远程 `master_base_dev` 已删除 |
| 重复删除 | 1 | `msg2.a.mp` 报 `remote ref does not exist` |
| 跳过 | 1 | `crm.base` 无远程 dev |

**关于 `msg2.a.mp`**：它与 `msg-cdp.mpm` 指向同一远程仓库（`H5/mp.msg.git`，dev hash 同为 `c56ba7d4`）。`msg-cdp.mpm` 先删除了该共享分支，轮到 `msg2.a.mp` 时分支已不存在，故报错——属重复删除同一分支，**非真正失败**。

## 四、最终复核

对全部 60 个仓库重新执行 `git ls-remote --heads origin master_base_dev`：

**所有远程 `master_base_dev` 均已删除，无残留。**

---

## 五、备注

- 删除前已确认所有 dev 内容均已并入 `master_base`，未丢失任何合并内容。
- 删除的是**远程**分支；本地 `master_base_dev` 分支（如仍存在）未受影响。
- 如需恢复任意分支，使用第二节备份文件中的 hash 执行恢复命令即可。
