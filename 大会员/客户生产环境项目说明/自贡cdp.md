# 自贡cdp生产环境全部项目说明

本文覆盖该客户 `/api/app` 返回的全部 K8s 应用，不按关键词过滤，也不只总结当前工作区相关仓库。应用即部署项目；一个 Git 仓库可能对应 MP、API、service、task 等多个应用，以下逐应用列出版本，不做跨应用合并或借用。

应用与发布记录查询日期：2026-12-22（Asia/Shanghai）；Git 分支全量复核时间：2026-12-24T15:28:10+08:00；报告生成时间：2026-12-24T15:28:23+08:00。应用查询条件为 `isDel=false&isK8s=true`，未限制关键词。

Git 权限开通后已对全部仓库重新核验：原先标记“无权限或仓库不存在”的 31 个项目现已全部读取，本次未发现无权限项目。

“最新发布”采用最新成功生产代码发布的口径：精确匹配客户和应用，筛选 `environmentType=2`（Product）、`deployStatus=3`（Success），按申请时间降序选择。接口没有实际部署完成时间，发布结果不能直接等同于当前容器镜像。

Git tag 通过远端引用核验。分支核验先比对分支当前 tip，再在可读仓库历史中查找包含发布提交的分支。发布 tag 常是历史提交，分支继续前进后 tip 可能不再指向它，因此“包含候选”只说明分支包含该提交，不能唯一证明打 tag 时使用的分支。

## 客户信息

| 客户 | 生产客户名称 | code | customerId | K8s 应用数 | Git 仓库数 | 有成功代码发布 | 无成功发布 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 自贡 | 自贡cdp | `zigongcdp` | 31 | 82 | 47 | 70 | 12 |

## 项目情况总览

| 指标 | 数量 |
| --- | --- |
| K8s 应用 | 82 |
| Git 仓库 | 47 |
| 有成功生产代码发布 | 70 |
| 无成功生产发布 | 12 |
| 分支指向发布提交 | 28 |
| 分支包含发布提交（候选） | 40 |
| 分支已删除或超出可读历史 | 0 |
| 分支未确定或其他待核实 | 0 |
| 无权限或仓库不存在 | 0 |
| Git 地址未配置 | 2 |

### 业务线分布

| 业务线 / 用途 | 应用数 | Git 仓库数 | 有成功代码发布 | 无成功发布 | 分支指向 | 包含候选 | 已删除 | 待核实/未配置 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| MA | 5 | 2 | 5 | 0 | 0 | 5 | 0 | 0 |
| mp通用功能 | 7 | 6 | 7 | 0 | 3 | 4 | 0 | 0 |
| 前端资源 | 3 | 3 | 3 | 0 | 2 | 1 | 0 | 0 |
| 后台账号权限体系 | 3 | 1 | 3 | 0 | 1 | 2 | 0 | 0 |
| 图片服务 | 3 | 1 | 3 | 0 | 0 | 3 | 0 | 0 |
| 基础数据服务 | 2 | 2 | 2 | 0 | 1 | 1 | 0 | 0 |
| 开放平台 | 1 | 1 | 1 | 0 | 1 | 0 | 0 | 0 |
| 开放平台后台接口 | 1 | 1 | 1 | 0 | 1 | 0 | 0 | 0 |
| 开放平台对外接口 | 1 | 1 | 1 | 0 | 1 | 0 | 0 | 0 |
| 数据 | 19 | 15 | 19 | 0 | 10 | 8 | 0 | 1 |
| 文档中心 | 2 | 2 | 2 | 0 | 2 | 0 | 0 | 0 |
| 消息中心 | 6 | 2 | 6 | 0 | 2 | 4 | 0 | 0 |
| 短信平台 | 4 | 1 | 4 | 0 | 0 | 4 | 0 | 0 |
| 组件 | 13 | 5 | 13 | 0 | 4 | 8 | 0 | 1 |

## 已成功发布项目的分支情况

本节列出有成功生产发布、且 Git 仓库可访问的项目。无成功生产发布的项目在下一节单独列出；无权限或仓库不存在的项目统一放在文末。本次复核所有仓库均可读取。

### MA（5 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `ims.a.mp` | `ssh://git@git.mallcoo.cn:33890/cdp/ma-a-mp.git` | MA | `Web` | `Vue` | `release_20260526_zigongcdp_a` | `master_cdp_zggxsd`（包含候选） | `582d680b` | 应用启用；有成功代码发布；分支包含发布提交 |
| `ims.api.mp` | `ssh://git@git.mallcoo.cn:33890/zhouhuan/mc-ims.git` | MA | `Web` | `Java` | `release_20260112_zigongcdp_a` | `master_zigong`（包含候选） | `11816de3` | 应用启用；有成功代码发布；分支包含发布提交 |
| `imscommon3.task` | `ssh://git@git.mallcoo.cn:33890/zhouhuan/mc-ims.git` | MA | `Web` | `Java` | `release_20250825_zigongcdp_v3` | `master_zigong`（包含候选） | `7e3c06b5` | 应用启用；有成功代码发布；分支包含发布提交 |
| `imsengine3.task` | `ssh://git@git.mallcoo.cn:33890/zhouhuan/mc-ims.git` | MA | `Web` | `Java` | `release_20260112_zigongcdp_a` | `master_zigong`（包含候选） | `11816de3` | 应用启用；有成功代码发布；分支包含发布提交 |
| `imssend3.service` | `ssh://git@git.mallcoo.cn:33890/zhouhuan/mc-ims.git` | MA | `Web` | `Java` | `release_20260112_zigongcdp_a` | `master_zigong`（包含候选） | `11816de3` | 应用启用；有成功代码发布；分支包含发布提交 |

### mp通用功能（7 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `dawn.service` | `ssh://git@git.mallcoo.cn:33890/cdp/mp.dawn.api.git` | mp通用功能 | `Web` | `Node.js` | `release_20251118_midend_2` | `master_cdp_liantou`（包含候选） | `288324e5` | 应用启用；有成功代码发布；分支包含发布提交 |
| `home.api.mp` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-mall-platform.git` | mp通用功能 | `Web` | `Java` | `release_20250730_zigongcdp_v2` | `master_zigongcdp_CDP`、`release_20250811_zigongcdp_v2`（包含候选） | `13e929f9` | 应用启用；有成功代码发布；分支包含发布提交 |
| `mall2.service` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-mall-service.git` | mp通用功能 | `Web` | `Java` | `release_20250725_zigongcdp_update182003` | `master_zigong` | `1606d250` | 应用启用；有成功代码发布；分支指向发布提交 |
| `mp.service` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-mall-platform.git` | mp通用功能 | `Web` | `Java` | `release_20250814_zigongcdp_v2` | `master_zigongcdp_CDP` | `63a3fdb1` | 应用启用；有成功代码发布；分支指向发布提交 |
| `org.a.mp` | `ssh://git@git.mallcoo.cn:33890/cdp/mp.base.git` | mp通用功能 | `Web` | `Vue` | `release_20250829_zigongcdp_1` | `master_base`、`master_cdp`、`master_cdp_lt`、`master_cdp_pass`、`master_cdp_pass_jizhun`、`master_cdp_shenye`、`master_nanchong`（包含候选） | `202c16b1` | 应用启用；有成功代码发布；分支包含发布提交 |
| `org.api.mp` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-localmall.git` | mp通用功能 | `Web` | `Java` | `release_20250827_zigongcdp_b` | `master_zigongcdp_CDP` | `890edf44` | 应用启用；有成功代码发布；分支指向发布提交 |
| `org.mp` | `ssh://git@git.mallcoo.cn:33890/Mall/mallcoo.mall.core.git` | mp通用功能 | `Web` | `.NET` | `release_20250820_zigongcdp_a` | `master_zigong`（包含候选） | `fec979b9` | 应用启用；有成功代码发布；分支包含发布提交 |

### 前端资源（3 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `commpage.a.mp` | `ssh://git@git.mallcoo.cn:33890/cdp/commpage-a-mp.git` | 前端资源 | `Web` | `Vue` | `release_20250825_zigongcdp_e` | `master_cdp` | `07a87f46` | 应用启用；有成功代码发布；分支指向发布提交 |
| `console.a.mp` | `ssh://git@git.mallcoo.cn:33890/cdp/mp.microapp.git` | 前端资源 | `Web` | `Vue` | `release_20251113_zigongcdp_1` | `master_cdp_zigong` | `7fb2809b` | 应用启用；有成功代码发布；分支指向发布提交 |
| `dawn.api.mp` | `ssh://git@git.mallcoo.cn:33890/cdp/mp.dawn.api.git` | 前端资源 | `Web` | `Node.js` | `release_20250827_zigongcdp_6` | `master_base`、`master_cdf_jiaotou`、`master_cdp_liantou`、`master_cdp_pass`、`master_cdp_zg`（包含候选） | `4ca6628a` | 应用启用；有成功代码发布；分支包含发布提交 |

### 后台账号权限体系（3 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `mpauth.service` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-mp-user-identity.git` | 后台账号权限体系 | `Web` | `Java` | `release_20250808_zigongcdp_v1` | `master_zigongcdp_CDP`（包含候选） | `9a3ef9fb` | 应用启用；有成功代码发布；分支包含发布提交 |
| `passport.api.mp` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-mp-user-identity.git` | 后台账号权限体系 | `Web` | `Java` | `release_20250811_zigongcdp_v1` | `master_zigongcdp_CDP`（包含候选） | `9af7c9c6` | 应用启用；有成功代码发布；分支包含发布提交 |
| `pmsn.api.mp` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-mp-user-identity.git` | 后台账号权限体系 | `Web` | `Java` | `release_20260710_midend` | `master_zigongcdp_CDP` | `2abc4732` | 应用启用；有成功代码发布；分支指向发布提交 |

### 图片服务（3 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `i1` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-multimedia.git` | 图片服务 | `Web` | `Java` | `release_20250721_zigongcdp_v1` | `master_jianfa`、`master_jiaotou`、`master_liantou`、`master_midbase`、`master_pass`、`master_shenye`、`master_shenye_origin`、`feature_shenye_20260410_hongmengfix` 等 12 个（包含候选） | `1cd24772` | 应用启用；有成功代码发布；分支包含发布提交 |
| `oss` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-multimedia.git` | 图片服务 | `Web` | `Java` | `release_20250721_zigongcdp_v1` | `master_jianfa`、`master_jiaotou`、`master_liantou`、`master_midbase`、`master_pass`、`master_shenye`、`master_shenye_origin`、`feature_shenye_20260410_hongmengfix` 等 12 个（包含候选） | `1cd24772` | 应用启用；有成功代码发布；分支包含发布提交 |
| `upload3` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-multimedia.git` | 图片服务 | `Web` | `Java` | `release_20250721_zigongcdp_v1` | `master_jianfa`、`master_jiaotou`、`master_liantou`、`master_midbase`、`master_pass`、`master_shenye`、`master_shenye_origin`、`feature_shenye_20260410_hongmengfix` 等 12 个（包含候选） | `1cd24772` | 应用启用；有成功代码发布；分支包含发布提交 |

### 基础数据服务（2 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `common.service` | `ssh://git@git.mallcoo.cn:33890/ServiceProvider/Mallcoo.Common.Service.git` | 基础数据服务 | `Web` | `.NET` | `release_20250723_midend_env` | `招商pass`（包含候选） | `21dda905` | 应用启用；有成功代码发布；分支包含发布提交 |
| `mall.service` | `ssh://git@git.mallcoo.cn:33890/Mall/mallcoo.mall.service.git` | 基础数据服务 | `Web` | `.NET` | `release_20250730_zigongcdp_v1` | `master_zigong` | `33923e51` | 应用启用；有成功代码发布；分支指向发布提交 |

### 开放平台（1 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `open2.a.mp` | `ssh://git@git.mallcoo.cn:33890/cdp/mp.open.git` | 开放平台 | `Web` | `Vue` | `release_20260114_zigongcdp_a` | `master_cdp` | `a7fa7424` | 应用启用；有成功代码发布；分支指向发布提交 |

### 开放平台后台接口（1 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `open.api.mp` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-open-platform.git` | 开放平台后台接口 | `Web` | `Java` | `release_20260114_zigongcdp_a` | `master_zigongcdp_CDP` | `abcee647` | 应用启用；有成功代码发布；分支指向发布提交 |

### 开放平台对外接口（1 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `openapi` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-open-platform.git` | 开放平台对外接口 | `Web` | `Java` | `release_20260114_zigongcdp_a` | `master_zigongcdp_CDP` | `abcee647` | 应用启用；有成功代码发布；分支指向发布提交 |

### 数据（19 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `analysis.a.mp` | `ssh://git@git.mallcoo.cn:33890/cdp/analysis-a-mp.git` | 数据 | `Web` | `Vue` | `release_20261020_zigongcdp` | `master_cdp_zg` | `59b21926` | 应用启用；有成功代码发布；分支指向发布提交 |
| `autotrack.api.mp` | `ssh://git@git.mallcoo.cn:33890/cdp/mc-bi.git` | 数据 | `Web` | `Java` | `release_20251120_midend` | `master_cdp`、`master_cdp_cmsk`、`master_cdp_java`、`master_cdp_未圈选列表详情配置`、`master_grandjoy`、`master_jianfa`、`master_jianfatest`、`master_nanning` 等 18 个（包含候选） | `8e952558` | 应用启用；有成功代码发布；分支包含发布提交 |
| `bi.a.mp` | `ssh://git@git.mallcoo.cn:33890/cdp/bi-a-mp.git` | 数据 | `Web` | `Vue` | `release_20260227_zigongcdp_1` | `master_cdp_zg` | `7ff35187` | 应用启用；有成功代码发布；分支指向发布提交 |
| `bi.api.mp` | `ssh://git@git.mallcoo.cn:33890/cdp/Mallcoo.BI.git` | 数据 | `Web` | `.NET` | `release_20260507_zigongcdp` | `master_zigong` | `a310d7ca` | 应用启用；有成功代码发布；分支指向发布提交 |
| `bi2.api.mp` | `ssh://git@git.mallcoo.cn:33890/cdp/mc-bi.git` | 数据 | `Web` | `Java` | `release_20250827_zigongcdp_java4` | `master_cdp_zigongv2`、`master_cdp`、`master_cdp_cmsk`、`master_cdp_java`、`master_cdp_未圈选列表详情配置`、`master_grandjoy`、`master_hbci`、`master_hubeiliantou` 等 21 个（包含候选） | `fa5c8882` | 应用启用；有成功代码发布；分支包含发布提交 |
| `bim.a.mp` | `ssh://git@git.mallcoo.cn:33890/cdp/manage-a-mp.git` | 数据 | `Web` | `Vue` | `release_20251125_midend_4` | `master_base`、`master_cdp`、`master_cdp_liantou`、`master_cdp_shenye`、`master_cdp_uncirclemarks`、`master_jianfa_test_md`、`master_lt_未圈选列表配置`、`master_nanning` 等 10 个（包含候选） | `356c2593` | 应用启用；有成功代码发布；分支包含发布提交 |
| `bim.api.mp` | `ssh://git@git.mallcoo.cn:33890/cdp/mc-bi.git` | 数据 | `Web` | `Java` | `release_20250828_zigongcdp_1` | `master_cdp_zigongv2` | `be9f1357` | 应用启用；有成功代码发布；分支指向发布提交 |
| `biopenapi.service` | `ssh://git@git.mallcoo.cn:33890/cdp/Mallcoo.BI.OpenApi.git` | 数据 | `Web` | `.NET` | `release_20260810_zigongcdp` | `master_zigong` | `b6c9333b` | 应用启用；有成功代码发布；分支指向发布提交 |
| `biworker.service` | `ssh://git@git.mallcoo.cn:33890/cdp/Mallcoo.BI.Worker.git` | 数据 | `Web` | `.NET` | `release_20250820_zigongcdp` | `master_cdp`、`master_hbci`、`master_hubeiliantou`（包含候选） | `6cef9b66` | 应用启用；有成功代码发布；分支包含发布提交 |
| `dashboard.a.mp` | `ssh://git@git.mallcoo.cn:33890/cdp/dashboard-a-mp.git` | 数据 | `Web` | `Vue` | `release_20260515_zigongcdp_1` | `master_cdp_zg` | `2572166d` | 应用启用；有成功代码发布；分支指向发布提交 |
| `dataapi.service` | `ssh://git@git.mallcoo.cn:33890/cdp/dataaccess2.git` | 数据 | `Web` | `Java` | `release_20260509_zigongcdp` | `master_cdp_zigong` | `18671154` | 应用启用；有成功代码发布；分支指向发布提交 |
| `orca.service` | `ssh://git@git.mallcoo.cn:33890/cdp/ORCA.git` | 数据 | `Web` | `Java` | `release_20260722_zigongcdp` | `master_cdp_zigong` | `ad8d170e` | 应用启用；有成功代码发布；分支指向发布提交 |
| `skynet.a.mp` | `ssh://git@git.mallcoo.cn:33890/cdp/skynet-a-mp.git` | 数据 | `Web` | `Vue` | `release_20250822_zigongcdp_1` | `master_base`、`master_cdp`、`master_cdp_pass`、`master_cdp_pass_nanning`（包含候选） | `6e4db548` | 应用启用；有成功代码发布；分支包含发布提交 |
| `skynet.api.mp` | `ssh://git@git.mallcoo.cn:33890/cdp/mc-skynet.git` | 数据 | `Web` | `Java` | `release_20250808_zigongcdp_2` | `master_cdp_自贡` | `3773a878` | 应用启用；有成功代码发布；分支指向发布提交 |
| `skynet.service` | `ssh://git@git.mallcoo.cn:33890/cdp/mc-skynet.git` | 数据 | `Web` | `Java` | `release_20250729_zigongcdp` | `master_cdp`、`master_cdp_xxf`、`master_cdp_自贡`、`master_hubeiliantou`、`develop_cdp`、`feature_事件实体数据支持文件导入`、`feature_对接数据权限配置`（包含候选） | `6e231254` | 应用启用；有成功代码发布；分支包含发布提交 |
| `Telepathy` | — | 数据 | `Web` | `Ext JS` | — | 待核实 | — | 应用启用；有成功代码发布；Git 地址未配置 |
| `track` | `ssh://git@git.mallcoo.cn:33890/cdp/mc-track.git` | 数据 | `Web` | `Java` | `release_20251125_midend` | `master_cdp`、`master_jianfa`、`master_jianfatest`、`master_nanning`、`develop_cdp`（包含候选） | `f02bbb85` | 应用启用；有成功代码发布；分支包含发布提交 |
| `track.task` | `ssh://git@git.mallcoo.cn:33890/cdp/mc-track.git` | 数据 | `Web` | `Java` | `release_20260205_midend` | `master_cdp`、`master_jianfa`、`master_jianfatest`、`master_nanning`、`develop_cdp`（包含候选） | `e16bad14` | 应用启用；有成功代码发布；分支包含发布提交 |
| `workflow.task` | `ssh://git@git.mallcoo.cn:33890/BI2.0/mc-workflow.git` | 数据 | `Web` | `Java` | `release_20250812_zigongcdp` | `master_zggxsd` | `2293c157` | 应用启用；有成功代码发布；分支指向发布提交 |

### 文档中心（2 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `docs.api.mp` | `ssh://git@git.mallcoo.cn:33890/cdp/mp.doccenter.git` | 文档中心 | `Web` | `Node.js` | `release_20250805_zigongcdp_2` | `master_cdp_zg` | `30e58e06` | 应用启用；有成功代码发布；分支指向发布提交 |
| `mdocs.a.mp` | `ssh://git@git.mallcoo.cn:33890/cdp/docs-a-mp.git` | 文档中心 | `Web` | `Vue` | `release_20250725_zigongcdp_1` | `master_cdp` | `e1e6acf5` | 应用启用；有成功代码发布；分支指向发布提交 |

### 消息中心（6 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `msg-dispatcher.service` | `ssh://git@git.mallcoo.cn:33890/Mall/mc-msg.git` | 消息中心 | `Web` | `Java` | `release_20250821_zigongcdp_173101` | `zigong-cdp`（包含候选） | `c4d3c4a6` | 应用启用；有成功代码发布；分支包含发布提交 |
| `msg-send.service` | `ssh://git@git.mallcoo.cn:33890/Mall/mc-msg.git` | 消息中心 | `Web` | `Java` | `release_20251022_zigongcdp_201151` | `zigong-cdp` | `c347a3c2` | 应用启用；有成功代码发布；分支指向发布提交 |
| `msg.service` | `ssh://git@git.mallcoo.cn:33890/Mall/mc-msg.git` | 消息中心 | `Web` | `Java` | `release_20250826_zigongcdp_144233` | `zigong-cdp`（包含候选） | `2ad5d7ff` | 应用启用；有成功代码发布；分支包含发布提交 |
| `msg.task` | `ssh://git@git.mallcoo.cn:33890/Mall/mc-msg.git` | 消息中心 | `Web` | `Java` | `release_20260210_zigongcdp_171227` | `zigong-cdp` | `c347a3c2` | 应用启用；有成功代码发布；分支指向发布提交 |
| `msg2.a.mp` | `ssh://git@git.mallcoo.cn:33890/cdp/mp.msg.git` | 消息中心 | `Web` | `Vue` | `release_20250822_zigongcdp_c` | `master_base`、`master_cdp`、`master_jt_cdp`（包含候选） | `858efd3d` | 应用启用；有成功代码发布；分支包含发布提交 |
| `msg2.api.mp` | `ssh://git@git.mallcoo.cn:33890/Mall/mc-msg.git` | 消息中心 | `Web` | `Java` | `release_20250826_zigongcdp_141847` | `zigong-cdp`（包含候选） | `e5d540af` | 应用启用；有成功代码发布；分支包含发布提交 |

### 短信平台（4 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `open.smscenter.openapi20` | `ssh://git@git.mallcoo.cn:33890/custom/mc-sms-center.git` | 短信平台 | `Web` | `Java` | `release_20251023_zigongcdp_a` | `master_cdp`（包含候选） | `9ab6b831` | 应用启用；有成功代码发布；分支包含发布提交 |
| `smscenter.a.mp` | `ssh://git@git.mallcoo.cn:33890/custom/mc-sms-center.git` | 短信平台 | `Web` | `Vue` | `release_20251022_zigongcdp_b` | `master_cdp`（包含候选） | `8f6440a4` | 应用启用；有成功代码发布；分支包含发布提交 |
| `smscenter.api.mp` | `ssh://git@git.mallcoo.cn:33890/custom/mc-sms-center.git` | 短信平台 | `Web` | `Java` | `release_20251022_zigongcdp_b` | `master_cdp`（包含候选） | `8f6440a4` | 应用启用；有成功代码发布；分支包含发布提交 |
| `smscenter.service` | `ssh://git@git.mallcoo.cn:33890/custom/mc-sms-center.git` | 短信平台 | `Web` | `Java` | `release_20251022_zigongcdp_b` | `master_cdp`（包含候选） | `8f6440a4` | 应用启用；有成功代码发布；分支包含发布提交 |

### 组件（13 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `alarm.monitor` | `ssh://git@git.mallcoo.cn:33890/MicroService/Tech/Mallcoo.Tech.AlarmCenter.git` | 组件 | `Web` | `.NET` | `release_20250725_midend_zigong` | `release_midend`、`release_midend_es`、`release_xinhongji_hk_20250522`（包含候选） | `adcce750` | 应用启用；有成功代码发布；分支包含发布提交 |
| `alarm2.service` | `ssh://git@git.mallcoo.cn:33890/MicroService/Tech/Mallcoo.Tech.AlarmCenter.git` | 组件 | `Web` | `.NET` | `release_20250725_midend_zigong` | `release_midend`、`release_midend_es`、`release_xinhongji_hk_20250522`（包含候选） | `adcce750` | 应用启用；有成功代码发布；分支包含发布提交 |
| `apollo` | — | 组件 | `Web` | `Ext JS` | — | 待核实 | — | 应用启用；有成功代码发布；Git 地址未配置 |
| `elastalert.handler.service` | `ssh://git@git.mallcoo.cn:33890/MicroService/Tech/Mallcoo.Tech.ElastAlert.git` | 组件 | `Web` | `.NET` | `release_20250725_midend_zigong_05` | `feature_midend` | `ff70c867` | 应用启用；有成功代码发布；分支指向发布提交 |
| `elastalert.monitor` | `ssh://git@git.mallcoo.cn:33890/MicroService/Tech/Mallcoo.Tech.ElastAlert.git` | 组件 | `Web` | `.NET` | `release_20250725_midend_zigong_05` | `feature_midend` | `ff70c867` | 应用启用；有成功代码发布；分支指向发布提交 |
| `monitor-tsp` | `ssh://git@git.mallcoo.cn:33890/MicroService/TSP/Mallcoo.TSP.git` | 组件 | `Web` | `.NET` | `release_20250725_zigongcdp_a` | `release_20250725_midend_zigong`、`develop`、`master`、`master_msg`、`master_public`、`master_public_bak`、`release_aws_20250523`、`release_midend` 等 13 个（包含候选） | `5410fd16` | 应用启用；有成功代码发布；分支包含发布提交 |
| `tracing` | `ssh://git@git.mallcoo.cn:33890/LiangYi/Raven.Tracing.LogsWatch.git` | 组件 | `Web` | `.NET` | `release_20250812_midend_v1` | `master_midend`（包含候选） | `12865c2e` | 应用启用；有成功代码发布；分支包含发布提交 |
| `tracing.service` | `ssh://git@git.mallcoo.cn:33890/Mall/Mallcoo.TracelogsReportQuartz.git` | 组件 | `Web` | `.NET` | `release_20250728_midend_v9` | `master_chudy`、`master_hubeiliantou`、`master_shenye`、`master_zggxsd` | `07066d47` | 应用启用；有成功代码发布；分支指向发布提交 |
| `tsp-assist-node.service` | `ssh://git@git.mallcoo.cn:33890/MicroService/TSP/Mallcoo.TSP.git` | 组件 | `Service` | `.NET` | `release_20251011_zigongcdp_a` | `master` | `d75c650c` | 应用启用；有成功代码发布；分支指向发布提交 |
| `tsp-flow-master-node.service` | `ssh://git@git.mallcoo.cn:33890/MicroService/TSP/Mallcoo.TSP.git` | 组件 | `Service` | `.NET` | `release_20250725_zigongcdp_a` | `release_20250725_midend_zigong`、`develop`、`master`、`master_msg`、`master_public`、`master_public_bak`、`release_aws_20250523`、`release_midend` 等 13 个（包含候选） | `5410fd16` | 应用启用；有成功代码发布；分支包含发布提交 |
| `tsp-flow-slave-node.service` | `ssh://git@git.mallcoo.cn:33890/MicroService/TSP/Mallcoo.TSP.git` | 组件 | `Service` | `.NET` | `release_20250725_zigongcdp_a` | `release_20250725_midend_zigong`、`develop`、`master`、`master_msg`、`master_public`、`master_public_bak`、`release_aws_20250523`、`release_midend` 等 13 个（包含候选） | `5410fd16` | 应用启用；有成功代码发布；分支包含发布提交 |
| `tsp-handle-node.service` | `ssh://git@git.mallcoo.cn:33890/MicroService/TSP/Mallcoo.TSP.git` | 组件 | `Service` | `.NET` | `release_20250725_zigongcdp_a` | `release_20250725_midend_zigong`、`develop`、`master`、`master_msg`、`master_public`、`master_public_bak`、`release_aws_20250523`、`release_midend` 等 13 个（包含候选） | `5410fd16` | 应用启用；有成功代码发布；分支包含发布提交 |
| `tsp.service` | `ssh://git@git.mallcoo.cn:33890/MicroService/TSP/Mallcoo.TSP.git` | 组件 | `Web` | `.NET` | `release_20250725_zigongcdp_a` | `release_20250725_midend_zigong`、`develop`、`master`、`master_msg`、`master_public`、`master_public_bak`、`release_aws_20250523`、`release_midend` 等 13 个（包含候选） | `5410fd16` | 应用启用；有成功代码发布；分支包含发布提交 |

## 无成功生产发布的项目

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 项目情况 |
| --- | --- | --- | --- | --- | --- |
| `alarm.handler` | `ssh://git@git.mallcoo.cn:33890/MicroService/Tech/Mallcoo.Tech.AlarmCenter.git` | 组件 | `Web` | `.NET` | 应用启用；无成功生产发布 |
| `email.a.mp` | `ssh://git@git.mallcoo.cn:33890/cdp/mp.email.git` | 消息中心 | `Web` | `Vue` | 应用启用；无成功生产发布 |
| `email.api.mp` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-email.git` | 消息中心 | `Web` | `Java` | 应用启用；无成功生产发布 |
| `email.service` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-email.git` | 消息中心 | `Web` | `Java` | 应用启用；无成功生产发布 |
| `fun.api` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-fun.git` | 营销插件 | `Web` | `Java` | 应用启用；无成功生产发布 |
| `fun.api.mp` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-fun.git` | 营销插件 | `Web` | `Java` | 应用启用；无成功生产发布 |
| `metacat.service` | `ssh://git@git.mallcoo.cn:33890/cdp/MetaCat.git` | 数据 | `Web` | `Java` | 应用启用；无成功生产发布 |
| `open.service` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-local-open.git` | 开放平台业务服务 | `Web` | `Java` | 应用启用；无成功生产发布 |
| `passport.a.mp` | `ssh://git@git.mallcoo.cn:33890/cdp/mc.mpuser.passport.git` | 后台账号权限体系 | `Web` | `Vue` | 应用启用；无成功生产发布 |
| `pmsn.a.mp` | `ssh://git@git.mallcoo.cn:33890/cdp/pmsn-a-mp.git` | 后台账号权限体系 | `Web` | `Vue` | 应用启用；无成功生产发布 |
| `tsp-schedule-node.service` | `ssh://git@git.mallcoo.cn:33890/MicroService/TSP/Mallcoo.TSP.git` | 组件 | `Service` | `.NET` | 应用启用；无成功生产发布 |
| `v1` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-multimedia.git` | 图片服务 | `Web` | `Java` | 应用启用；无成功生产发布 |

## 与 Java 迁移项目的关系

当前工作区文档记录：团购从 `mallcoo.tuan.net` 迁移至 Java 并完成前后端分离后，使用 `mc-tuan` 和 `mp.tuan`，两者使用 `master_base`。这些仓库若出现在上面的项目表中，仍以各应用自己的发布结果和 Git 核验为准；不能把工作区当前分支直接当成生产部署版本。

| 项目 | 工作区文档记录的分支 | Git 地址 |
| --- | --- | --- |
| `mc-tuan` | `master_base` | `http://git.mallcoo.cn/JavaWorkSpace/mc-tuan.git` |
| `mp.tuan` | `master_base` | `ssh://git@git.mallcoo.cn:33890/NET/mp.tuan.git` |

项目关系来源：[团购项目说明](../团购/项目说明.md)、[活动、优惠项目说明](../活动、优惠/项目说明.md)。

## 查询与核验说明

- 应用接口及发布历史均遍历完整分页，共取得 82 个应用。
- 本客户 82 个应用中，70 个有成功生产代码发布记录，12 个无成功生产发布记录。
- `branch` 字段作为“发布引用”处理；已验证它常保存 Git tag，不能直接命名为生产分支。`tagNames` 是应用分类标签，不能当发布版本。
- 本次 Git 权限已全量开通，所有仓库均可读取；未发现无权限或仓库不存在的项目。仍标“待核实”的项目，是因发布提交超出本次可读历史范围，或应用本身未配置 Git 地址，无法唯一确定来源分支。
- “未找到（同名分支已删除或历史超出范围）”表示当前所有远端分支都不包含该发布提交，常见于发布分支已删除或改名。
- “分支包含发布提交”只能作为候选来源分支；多个候选时无法唯一恢复打 tag 时的分支。
- “编译类型”取自应用接口的 `vsVersion` 字段：`JenkinsJava`→Java、`JenkinsDotnet`→.NET、`Vue`→Vue、`Ext`→Ext JS、`NodeService`→Node.js、`Html`→HTML；对应语言或运行时版本在接口的 `devLangVersion` 字段（如 Java 11、.NET 6.0、Node 14.16.0），本文未逐项展开。
- 版本列是部署提交前 8 位；需要完整提交号时再单独追溯。本文不包含 Cookie 或登录凭据。

查询流程来源：[mallcoo-release-lookup/SKILL.md](../mallcoo-release-lookup/SKILL.md)。格式参考：[湖北交投团购项目说明](../团购/湖北交投团购项目说明.md)。

## 无权限或仓库不存在的项目

未发现无权限或仓库不存在的项目。原 31 个受限项目已全部获得权限并完成核验。
