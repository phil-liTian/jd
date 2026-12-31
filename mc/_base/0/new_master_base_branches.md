# 新建 master_base 分支列表

执行时间：2026-08-24
操作目录：`/Users/litian.phil/mc/_base/`
说明：以下 34 个项目远程原无 `master_base` 分支，基于当前分支创建本地 `master_base` 并推送到远程
## 新建 master_base 分支的项目（34）

| 项目 | 基于分支（原分支） | 远程仓库 |
|---|---|---|
| analysis.a.mp | master_cdp_pass | ssh://git@git.mallcoo.cn:33890/cdp/analysis-a-mp.git |
| bi.a.mp | masrer_cdp_pass（远程拼写错误，本应为 master） | ssh://git@git.mallcoo.cn:33890/cdp/bi-a-mp.git |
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
| vpay.a.mp | master_pass | ssh://git@git.mallcoo.cn:33890/H5/mp.pay.git |

## 按原分支分类汇总

| 原分支类型 | 数量 |
|---|---|
| master_pass | 17 |
| master_paas | 8 |
| master_cdp_pass | 4 |
| master_midbase | 4 |
| feature/master_pass | 1 |
| 合计 | 34 |

## 备注

- `bi.a.mp` 远程原分支名拼写为 `masrer_cdp_pass`（应为 master），基于该分支创建 master_base
- 所有 34 个新建 master_base 分支已成功推送到远程
- 创建方式：`git checkout -b master_base`（基于当前分支） + `git push -u origin master_base`
- `base.a.mp` 本地已是 master_base 分支，被脚本跳过，未包含在新建列表中
