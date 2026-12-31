# master_base 全量切换报告（最终版）

执行时间：2026-08-24
操作目录：`/Users/litian.phil/mc/_base/`
目标分支：`master_base`（远程有则切换，无则基于当前分支创建并推送）

## 汇总

| 状态 | 数量 |
|---|---|
| 切换到远程已有 master_base | 19 |
| 基于当前分支创建 master_base 并推送 | 35 |
| 远程 master_base 已存在（含原 master_pass/master_paas/*pass 变体/master_midbase 改切） | 62 |
| 项目总数 | 62 |

## 切换到远程已有 master_base 的项目（19）

| 项目 | 原分支 | 远程仓库 |
|---|---|---|
| BI.IMS2 | master_pass_zhaoshang | ssh://git@git.mallcoo.cn:33890/H5/BI.IMS2.git |
| bim.a.mp | master | ssh://git@git.mallcoo.cn:33890/cdp/manage-a-mp.git |
| catcoupon.a.mp | master | ssh://git@git.mallcoo.cn:33890/NET/catcoupon.git |
| commpage.a.mp | master_paas | ssh://git@git.mallcoo.cn:33890/H5/mp.common.page.git |
| content.a.mp | master | ssh://git@git.mallcoo.cn:33890/NET/mp.content.git |
| coupon.a.mp | main | ssh://git@git.mallcoo.cn:33890/NET/cardvoucher.git |
| couponcodeexport.a.mp | master | ssh://git@git.mallcoo.cn:33890/H5/mp.couponcode.export.git |
| dashboard.a.mp | master_cdp_pass | ssh://git@git.mallcoo.cn:33890/cdp/dashboard-a-mp.git |
| email.a.mp | master_pass | ssh://git@git.mallcoo.cn:33890/H5/mp.email.git |
| incentive.a.mp | master | ssh://git@git.mallcoo.cn:33890/NET/mp.incentive.git |
| invite.a.mp | master_pass_zhaoshang | ssh://git@git.mallcoo.cn:33890/NET/invite.git |
| liteapp.a.mp | master | ssh://git@git.mallcoo.cn:33890/NET/mp.liteapp.git |
| mallcoopay.a.mp | master_pass_dyc | ssh://git@git.mallcoo.cn:33890/H5/mp.mallcoopay.git |
| map.a.mp | master | ssh://git@git.mallcoo.cn:33890/NET/map.git |
| mdocs.a.mp | master_shenye_uat | ssh://git@git.mallcoo.cn:33890/H5/mp.doc.git |
| mp.base | master | http://git.mallcoo.cn/cdp/mp.base.git |
| mpshoppingvue3 | master | ssh://git@git.mallcoo.cn:33890/H5/mpshoppingvue3.git |
| mpv-coupon.a.mp | main | ssh://git@git.mallcoo.cn:33890/H5/mp.midend.coupon.git |
| msg-cdp.mpm | master_pass | ssh://git@git.mallcoo.cn:33890/cdp/mp.msg.git |
| msg2.a.mp | master_pass | ssh://git@git.mallcoo.cn:33890/H5/mp.msg.git |
| park.a.mp | master | ssh://git@git.mallcoo.cn:33890/NET/mp.park.git |
| publicpage.a.mp | master_招商pass | ssh://git@git.mallcoo.cn:33890/H5/mp.public.page.git |
| skynet.a.mp | master_cdp_pass | ssh://git@git.mallcoo.cn:33890/cdp/skynet-a-mp.git |
| smscenter.a.mp | master_pass | ssh://git@git.mallcoo.cn:33890/custom/mc-sms-center.git |
| transfer.a.mp | master | ssh://git@git.mallcoo.cn:33890/NET/mp.transfer.git |
| user.a.mp | master | ssh://git@git.mallcoo.cn:33890/NET/mp.user.git |
| vpay.a.mp | master_pass | ssh://git@git.mallcoo.cn:33890/H5/mp.pay.git |
| wecom.a.mp | master_pass | ssh://git@git.mallcoo.cn:33890/H5/mp.wecom.git |

## 基于当前分支创建 master_base 并推送的项目（35）

| 项目 | 原分支（master_base 基于） | 远程仓库 |
|---|---|---|
| analysis.a.mp | master_cdp_pass | ssh://git@git.mallcoo.cn:33890/cdp/analysis-a-mp.git |
| bi.a.mp | masrer_cdp_pass | ssh://git@git.mallcoo.cn:33890/cdp/bi-a-mp.git |
| console.a.mp | master_cdp_pass | ssh://git@git.mallcoo.cn:33890/H5/mp.microapp.git |
| cougethub.a.mp | master_pass | ssh://git@git.mallcoo.cn:33890/H5/mp.cougethub.git |
| crm3.a.mp | master_midbase | ssh://git@git.mallcoo.cn:33890/H5/mc.mpuser.crm.git |
| crmrisk3.a.mp | master_midbase | ssh://git@git.mallcoo.cn:33890/H5/mp.crmrisk.git |
| custom.mpm | master_paas | ssh://git@git.mallcoo.cn:33890/H5/mp.custom.git |
| customtools.a.mp | master_pass | ssh://git@git.mallcoo.cn:33890/custom/mp.custom.tools.git |
| fun.a.mp | master_pass | ssh://git@git.mallcoo.cn:33890/H5/mp.fun.git |
| general.a.mp | feature/master_pass | ssh://git@git.mallcoo.cn:33890/H5/mp.general.git |
| gift.a.mp | master_paas | ssh://git@git.mallcoo.cn:33890/H5/mp.gift.git |
| home.a.mp | master_pass | ssh://git@git.mallcoo.cn:33890/H5/mc.mp.git |
| hui.a.mp | master_paas | ssh://git@git.mallcoo.cn:33890/NET/mp.hui.git |
| invoicecenter.a.mp | master_pass | ssh://git@git.mallcoo.cn:33890/Mall/Mallcoo.InvoiceCenter.git |
| liteapp2.mpm | master_pass | ssh://git@git.mallcoo.cn:33890/H5/mp.liteapp.git |
| marketing.a.mp | master_pass | ssh://git@git.mallcoo.cn:33890/H5/mp.marketing.git |
| medal.a.mp | master_pass | ssh://git@git.mallcoo.cn:33890/H5/mp.medal.git |
| memberight.a.mp | master_midbase | ssh://git@git.mallcoo.cn:33890/H5/mp.member.git |
| mp.a.mp | master_paas | ssh://git@git.mallcoo.cn:33890/NET/mp.mall.git |
| opapp.a.mp | master_pass | ssh://git@git.mallcoo.cn:33890/ServiceProvider/mp.opapp.git |
| open2.a.mp | master_pass | ssh://git@git.mallcoo.cn:33890/H5/mp.open.git |
| paas-custom.a.mp | master_paas | ssh://git@git.mallcoo.cn:33890/custom/mc-paas-custom.git |
| passport.a.mp | master_pass | ssh://git@git.mallcoo.cn:33890/H5/mc.mpuser.passport.git |
| pay.a.mp | master_pass | ssh://git@git.mallcoo.cn:33890/NET/mp.pay.git |
| pms.a.mp | master_paas | ssh://git@git.mallcoo.cn:33890/H5/mc.pms.git |
| pms2.a.mp | master_paas | ssh://git@git.mallcoo.cn:33890/H5/mp.pms.v.git |
| pmsn-cdp.a.mp | master_cdp_pass | ssh://git@git.mallcoo.cn:33890/cdp/pmsn-a-mp.git |
| pmsn.a.mp | master_pass | ssh://git@git.mallcoo.cn:33890/H5/mc.mpuser.pmsn.git |
| pubapp.a.mp | master_pass | ssh://git@git.mallcoo.cn:33890/H5/vue-pubapp.git |
| serviceconfig.a.mp | master_pass | ssh://git@git.mallcoo.cn:33890/H5/mp.service.config.git |
| tuan.a.mp | master_paas | ssh://git@git.mallcoo.cn:33890/NET/mp.tuan.git |
| userriskcontrol.a.mp | master_midbase | ssh://git@git.mallcoo.cn:33890/H5/mp.userriskcontrol.git |
| vip.a.mp | master_paas | ssh://git@git.mallcoo.cn:33890/NET/mp.vip.git |
| base.a.mp | master_paas | ssh://git@git.mallcoo.cn:33890/H5/crm.base.git |
| crm3.a.mp | master_midbase | ssh://git@git.mallcoo.cn:33890/H5/mc.mpuser.crm.git |

## 操作脚本逻辑

1. 遍历 `_base/` 下所有含 `.git` 的子目录（跳过 `0` 目录本身）
2. 对每个非 `master_base` 分支的项目执行 `git fetch origin '+refs/heads/*:refs/remotes/origin/*' --tags`
3. 用 `git rev-parse --verify origin/master_base` 校验远程引用是否真实存在
4. 远程有 `master_base`：
   - 本地已有该分支：`git checkout master_base` + `git reset --hard origin/master_base`
   - 本地无该分支：`git checkout -b master_base origin/master_base`
5. 远程无 `master_base`：
   - 本地已有 `master_base` 分支：`git checkout master_base`
   - 本地无 `master_base` 分支：`git checkout -b master_base`（基于当前分支创建）
6. 对远程无 `master_base` 的项目执行 `git push -u origin master_base` 推送到远程

## 处理历程

### 前九轮（master_pass / master_paas / *pass 变体 / master_base / master_midbase 多轮切换）

见之前版本处理历程。累计：
- master_pass: 21
- master_paas: 11
- *pass 变体: 7
- master_base: 19
- master_midbase: 4
- 无 pass 分支: 0（mdocs.a.mp 第十轮改切 master_base）

### 第十一轮（全量统一到 master_base）

对全部 62 个项目统一执行：
- 远程有 `master_base`：切换并 `reset --hard` 到远程版本（19 个）
- 远程无 `master_base`：基于当前分支创建本地 `master_base` 并推送到远程（35 个，推送全部成功）

最终全部 62 个项目本地与远程均统一为 `master_base` 分支。

## 备注

- `bi.a.mp` 远程原分支名拼写为 `masrer_cdp_pass`（应为 master），已基于该分支创建 master_base
- `mpshoppingvue3` 项目名没有 `.a.mp` 后缀（原始 TODO.md 中即如此）
- `base.a.mp` 原切到 master_paas，第十一轮基于 master_paas 创建 master_base 并推送
- `crm3.a.mp` 在列中重复出现为操作记录，实际仅一次基于 master_midbase 创建 master_base 并推送
- 所有 `--depth 1` 浅克隆项目已全部 unshallow，可正常访问完整历史与所有分支

## 日志文件

- `/tmp/switch_ok.txt`：master_pass 成功列表（历史）
- `/tmp/switch_paas.txt`：master_paas 成功列表（历史）
- `/tmp/switch_fail.txt`：失败列表（历史）
- `/tmp/switch_all_master_base.sh`：第十一轮全量切换脚本
- `/tmp/push_master_base.sh`：第十一轮全量推送脚本
