# 分支切换报告 — 切到 `master_base_env`

> 任务：所有项目如当前不在 `master_base_env` 分支，则基于当前分支切到 `master_base_env` 分支开发。
> 执行日期：2026-08-25
> 工作目录：`/Users/litian.phil/mc/_base`

## 概览

| 项 | 数量 |
|----|------|
| `_base` 下的 git 仓库总数 | 64 |
| 执行前已在 `master_base_env` 分支 | 1（`tuan.a.mp`，保留未提交修改） |
| 本次新创建并切到 `master_base_env` | 63 |
| 失败 | 0 |
| 执行后不在 `master_base_env` 的仓库 | 0 |

**结论**：全部 64 个仓库现已位于 `master_base_env` 分支。新分支从各仓库原来的当前分支（均为 `master_base`）创建，未接触远程、未推送。

## 处理逻辑

1. 遍历 `_base` 下每个 `.git` 仓库：
   - 若当前分支已经是 `master_base_env`：跳过（保留未提交修改）。
   - 若本地已存在 `master_base_env` 分支：`git checkout master_base_env`。
   - 否则：`git checkout -b master_base_env`（从当前分支当前 HEAD 创建）。
2. **未推送**到远程（用户未要求）。
3. **未接触**远程 `master_base_env`（远程上不存在该分支）。

## 各仓库处理结果

| # | 仓库 | 执行前分支 | 处理方式 | 执行后分支 |
|---|------|-----------|---------|-----------|
| 1 | `BI.IMS2` | `master_base` | 新建 | `master_base_env` |
| 2 | `analysis.a.mp` | `master_base` | 新建 | `master_base_env` |
| 3 | `bi.a.mp` | `master_base` | 新建 | `master_base_env` |
| 4 | `bim.a.mp` | `master_base` | 新建 | `master_base_env` |
| 5 | `catcoupon.a.mp` | `master_base` | 新建 | `master_base_env` |
| 6 | `commpage.a.mp` | `master_base` | 新建 | `master_base_env` |
| 7 | `console.a.mp` | `master_base` | 新建 | `master_base_env` |
| 8 | `content.a.mp` | `master_base` | 新建 | `master_base_env` |
| 9 | `cougethub.a.mp` | `master_base` | 新建 | `master_base_env` |
| 10 | `coupon.a.mp` | `master_base` | 新建 | `master_base_env` |
| 11 | `couponcodeexport.a.mp` | `master_base` | 新建 | `master_base_env` |
| 12 | `crm.base` | `master_base` | 新建 | `master_base_env` |
| 13 | `crm3.a.mp` | `master_base` | 新建 | `master_base_env` |
| 14 | `crmrisk3.a.mp` | `master_base` | 新建 | `master_base_env` |
| 15 | `custom.mpm` | `master_base` | 新建 | `master_base_env` |
| 16 | `customtools.a.mp` | `master_base` | 新建 | `master_base_env` |
| 17 | `dashboard.a.mp` | `master_base` | 新建 | `master_base_env` |
| 18 | `email.a.mp` | `master_base` | 新建 | `master_base_env` |
| 19 | `fun.a.mp` | `master_base` | 新建 | `master_base_env` |
| 20 | `general.a.mp` | `master_base` | 新建 | `master_base_env` |
| 21 | `gift.a.mp` | `master_base` | 新建 | `master_base_env` |
| 22 | `home.a.mp` | `master_base` | 新建 | `master_base_env` |
| 23 | `hui.a.mp` | `master_base` | 新建 | `master_base_env` |
| 24 | `incentive.a.mp` | `master_base` | 新建 | `master_base_env` |
| 25 | `invite.a.mp` | `master_base` | 新建 | `master_base_env` |
| 26 | `invoicecenter.a.mp` | `master_base` | 新建 | `master_base_env` |
| 27 | `liteapp.a.mp` | `master_base` | 新建 | `master_base_env` |
| 28 | `liteapp2.mpm` | `master_base` | 新建 | `master_base_env` |
| 29 | `mallcoopay.a.mp` | `master_base` | 新建 | `master_base_env` |
| 30 | `map.a.mp` | `master_base` | 新建 | `master_base_env` |
| 31 | `marketing.a.mp` | `master_base` | 新建 | `master_base_env` |
| 32 | `mdocs.a.mp` | `master_base` | 新建 | `master_base_env` |
| 33 | `medal.a.mp` | `master_base` | 新建 | `master_base_env` |
| 34 | `memberight.a.mp` | `master_base` | 新建 | `master_base_env` |
| 35 | `mp.a.mp` | `master_base` | 新建 | `master_base_env` |
| 36 | `mp.base` | `master_base` | 新建 | `master_base_env` |
| 37 | `mp.pay` | `master_base` | 新建 | `master_base_env` |
| 38 | `mpshoppingvue3` | `master_base` | 新建 | `master_base_env` |
| 39 | `mpv-coupon.a.mp` | `master_base` | 新建 | `master_base_env` |
| 40 | `msg-cdp.mpm` | `master_base` | 新建 | `master_base_env` |
| 41 | `msg2.a.mp` | `master_base` | 新建 | `master_base_env` |
| 42 | `opapp.a.mp` | `master_base` | 新建 | `master_base_env` |
| 43 | `open2.a.mp` | `master_base` | 新建 | `master_base_env` |
| 44 | `paas-custom.a.mp` | `master_base` | 新建 | `master_base_env` |
| 45 | `park.a.mp` | `master_base` | 新建 | `master_base_env` |
| 46 | `passport.a.mp` | `master_base` | 新建 | `master_base_env` |
| 47 | `pms.a.mp` | `master_base` | 新建 | `master_base_env` |
| 48 | `pms2.a.mp` | `master_base` | 新建 | `master_base_env` |
| 49 | `pmsn-cdp.a.mp` | `master_base` | 新建 | `master_base_env` |
| 50 | `pmsn.a.mp` | `master_base` | 新建 | `master_base_env` |
| 51 | `pubapp.a.mp` | `master_base` | 新建 | `master_base_env` |
| 52 | `publicpage.a.mp` | `master_base` | 新建 | `master_base_env` |
| 53 | `serviceconfig.a.mp` | `master_base` | 新建 | `master_base_env` |
| 54 | `skynet.a.mp` | `master_base` | 新建 | `master_base_env` |
| 55 | `smscenter.a.mp` | `master_base` | 新建 | `master_base_env` |
| 56 | `transfer.a.mp` | `master_base` | 新建 | `master_base_env` |
| 57 | `tuan.a.mp` | `master_base_env` | 跳过（已在分支上） | `master_base_env` |
| 58 | `user.a.mp` | `master_base` | 新建 | `master_base_env` |
| 59 | `userriskcontrol.a.mp` | `master_base` | 新建 | `master_base_env` |
| 60 | `vip.a.mp` | `master_base` | 新建 | `master_base_env` |
| 61 | `vpay.a.mp` | `master_base` | 新建 | `master_base_env` |
| 62 | `wecom.a.mp` | `master_base` | 新建 | `master_base_env` |

## 验证结果

执行后遍历全部仓库，确认分支：
- 不在 `master_base_env` 的仓库数：**0**
- 全部 64 个仓库均在 `master_base_env` 分支。

## 特殊情况

- **`tuan.a.mp`**：执行前已位于 `master_base_env`，且有 6 项未提交修改（`.env.development`、`.env.production`、`.joycode/prompt.json`、`src/plugins/nunjucks-build-plugin.ts`、`src/plugins/nunjucks-dev-plugin.ts` 修改，`env-usage-report.md` 未跟踪）。本次跳过未动，修改完整保留。
- 其余 63 个仓库执行前工作区均干净，切换无影响。
- 远程 `origin` 上均不存在 `master_base_env` 分支（所有 64 个仓库 `ls-remote --heads origin master_base_env` 为空）。

## 待办（如需）

- 未推送新分支到远程。若需推送，可执行：
  ```bash
  cd /Users/litian.phil/mc/_base
  for d in */; do
    d="${d%/}"
    [ -d "$d/.git" ] && git -C "$d" push -u origin master_base_env
  done
  ```
  推送属于写远程操作，建议执行前确认。
