# 南充CRM生产生产环境全部项目说明

本文覆盖该客户 `/api/app` 返回的全部 K8s 应用，不按关键词过滤，也不只总结当前工作区相关仓库。应用即部署项目；一个 Git 仓库可能对应 MP、API、service、task 等多个应用，以下逐应用列出版本，不做跨应用合并或借用。

应用与发布记录查询日期：2026-12-22（Asia/Shanghai）；Git 分支全量复核时间：2026-12-24T15:28:10+08:00；报告生成时间：2026-12-24T15:28:23+08:00。应用查询条件为 `isDel=false&isK8s=true`，未限制关键词。

Git 权限开通后已对全部仓库重新核验：原先标记“无权限或仓库不存在”的 31 个项目现已全部读取，本次未发现无权限项目。

“最新发布”采用最新成功生产代码发布的口径：精确匹配客户和应用，筛选 `environmentType=2`（Product）、`deployStatus=3`（Success），按申请时间降序选择。接口没有实际部署完成时间，发布结果不能直接等同于当前容器镜像。

Git tag 通过远端引用核验。分支核验先比对分支当前 tip，再在可读仓库历史中查找包含发布提交的分支。发布 tag 常是历史提交，分支继续前进后 tip 可能不再指向它，因此“包含候选”只说明分支包含该提交，不能唯一证明打 tag 时使用的分支。

## 客户信息

| 客户 | 生产客户名称 | code | customerId | K8s 应用数 | Git 仓库数 | 有成功代码发布 | 无成功发布 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 南充 | 南充CRM生产 | `nanchongcrmprod` | 62 | 79 | 43 | 64 | 15 |

## 项目情况总览

| 指标 | 数量 |
| --- | --- |
| K8s 应用 | 79 |
| Git 仓库 | 43 |
| 有成功生产代码发布 | 64 |
| 无成功生产发布 | 15 |
| 分支指向发布提交 | 49 |
| 分支包含发布提交（候选） | 7 |
| 分支已删除或超出可读历史 | 5 |
| 分支未确定或其他待核实 | 1 |
| 无权限或仓库不存在 | 0 |
| Git 地址未配置 | 2 |

### 业务线分布

| 业务线 / 用途 | 应用数 | Git 仓库数 | 有成功代码发布 | 无成功发布 | 分支指向 | 包含候选 | 已删除 | 待核实/未配置 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| CRM | 10 | 4 | 10 | 0 | 7 | 3 | 0 | 0 |
| mp通用功能 | 7 | 6 | 7 | 0 | 6 | 1 | 0 | 0 |
| 付费会员 | 1 | 1 | 1 | 0 | 1 | 0 | 0 | 0 |
| 会员权益 | 2 | 2 | 2 | 0 | 2 | 0 | 0 | 0 |
| 前端资源 | 2 | 2 | 2 | 0 | 1 | 1 | 0 | 0 |
| 后台账号权限体系 | 5 | 3 | 5 | 0 | 5 | 0 | 0 | 0 |
| 图片服务 | 3 | 1 | 3 | 0 | 3 | 0 | 0 | 0 |
| 基础数据服务 | 1 | 1 | 1 | 0 | 1 | 0 | 0 | 0 |
| 定制平台 | 3 | 1 | 3 | 0 | 2 | 1 | 0 | 0 |
| 开放平台 | 1 | 1 | 1 | 0 | 1 | 0 | 0 | 0 |
| 开放平台后台接口 | 1 | 1 | 1 | 0 | 1 | 0 | 0 | 0 |
| 开放平台对外接口 | 1 | 1 | 1 | 0 | 1 | 0 | 0 | 0 |
| 数据 | 1 | 1 | 1 | 0 | 0 | 0 | 0 | 1 |
| 文档中心 | 1 | 1 | 1 | 0 | 1 | 0 | 0 | 0 |
| 用户中心 | 10 | 3 | 10 | 0 | 4 | 1 | 5 | 0 |
| 短信平台 | 3 | 1 | 3 | 0 | 3 | 0 | 0 | 0 |
| 组件 | 12 | 5 | 12 | 0 | 10 | 0 | 0 | 2 |

## 已成功发布项目的分支情况

本节列出有成功生产发布、且 Git 仓库可访问的项目。无成功生产发布的项目在下一节单独列出；无权限或仓库不存在的项目统一放在文末。本次复核所有仓库均可读取。

### CRM（10 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `crm3-datasync` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-crm.git` | CRM | `Web` | `Java` | `release_20261112_nanchongcrmprod` | `master_nanchong`（包含候选） | `399321ba` | 应用启用；有成功代码发布；分支包含发布提交 |
| `crm3.a.mp` | `ssh://git@git.mallcoo.cn:33890/H5/mc.mpuser.crm.git` | CRM | `Web` | `Vue` | `release_20261209_midend` | `master_nanchong` | `c8f32325` | 应用启用；有成功代码发布；分支指向发布提交 |
| `crm3.api.mp` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-crm.git` | CRM | `Web` | `Java` | `release_20261113_nanchongcrmprod` | `master_nanchong`（包含候选） | `f3cd6372` | 应用启用；有成功代码发布；分支包含发布提交 |
| `crm3.service` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-crm.git` | CRM | `Web` | `Java` | `release_20261126_nanchongcrmprod` | `master_nanchong` | `ba172364` | 应用启用；有成功代码发布；分支指向发布提交 |
| `crm3.task` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-crm.git` | CRM | `Web` | `Java` | `release_20261112_nanchongcrmprod` | `master_nanchong`（包含候选） | `399321ba` | 应用启用；有成功代码发布；分支包含发布提交 |
| `crm3gateway.service` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-crm.git` | CRM | `Web` | `Java` | `release_20261126_nanchongcrmprod` | `master_nanchong` | `ba172364` | 应用启用；有成功代码发布；分支指向发布提交 |
| `crmdownload3.api.mp` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-crm.git` | CRM | `Web` | `Java` | `release_20261118_midend` | `master_nanchong` | `ba172364` | 应用启用；有成功代码发布；分支指向发布提交 |
| `crmrisk3.a.mp` | `ssh://git@git.mallcoo.cn:33890/H5/mp.crmrisk.git` | CRM | `Web` | `Vue` | `release_20261112_nanchongcrmprod_1619` | `master_nanchong` | `c324f81a` | 应用启用；有成功代码发布；分支指向发布提交 |
| `crmrisk3.api.mp` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-crm-risk-control.git` | CRM | `Web` | `Java` | `release_20261113_nanchongcrmprod` | `master_jiaotou`、`master_liantou`、`master_midbase`、`master_nanchong`、`master_pass`、`release_saas` | `11d0bdb1` | 应用启用；有成功代码发布；分支指向发布提交 |
| `crmrisk3.service` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-crm-risk-control.git` | CRM | `Web` | `Java` | `release_20261113_nanchongcrmprod` | `master_jiaotou`、`master_liantou`、`master_midbase`、`master_nanchong`、`master_pass`、`release_saas` | `11d0bdb1` | 应用启用；有成功代码发布；分支指向发布提交 |

### mp通用功能（7 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `auth.api.mp` | `ssh://git@git.mallcoo.cn:33890/Mall/Mallcoo.MPAuth.git` | mp通用功能 | `Web` | `.NET` | `release_20261112_nanchongcrmprod_1550` | `master_jiaotou`、`master_localstandard`、`master_nanchong`、`master_shenye_dev`、`master_shenye_prod` | `f428505b` | 应用启用；有成功代码发布；分支指向发布提交 |
| `home.a.mp` | `ssh://git@git.mallcoo.cn:33890/H5/mc.mp.git` | mp通用功能 | `Web` | `Vue` | `release_20261112_nanchongcrmprod_1552` | `master_nanchong` | `5273035f` | 应用启用；有成功代码发布；分支指向发布提交 |
| `home.api.mp` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-mall-platform.git` | mp通用功能 | `Web` | `Java` | `release_20261120_nanchongcrmprod` | `master_nanchong` | `04c35ff7` | 应用启用；有成功代码发布；分支指向发布提交 |
| `mall2.service` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-mall-service.git` | mp通用功能 | `Web` | `Java` | `release_20261026_nanchongcrmtest_2049` | `master_liantou`、`master_localstandard` | `48e5c934` | 应用启用；有成功代码发布；分支指向发布提交 |
| `mp.a.mp` | `ssh://git@git.mallcoo.cn:33890/NET/mp.mall.git` | mp通用功能 | `Web` | `Vue` | `release_20261125_nanchongcrmprod` | `master_nanchong` | `5944a99c` | 应用启用；有成功代码发布；分支指向发布提交 |
| `mp.api.mp` | `ssh://git@git.mallcoo.cn:33890/Mall/mallcoo.mall.core.git` | mp通用功能 | `Web` | `Java` | `release_20261124_nanchongcrmprod_3` | `master_nanchong` | `1fdb5a43` | 应用启用；有成功代码发布；分支指向发布提交 |
| `mp.service` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-mall-platform.git` | mp通用功能 | `Web` | `Java` | `release_20261112_nanchongcrmprod_1552` | `master_nanchong`（包含候选） | `0add62cc` | 应用启用；有成功代码发布；分支包含发布提交 |

### 付费会员（1 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `vip.service` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-memberpro-java.git` | 付费会员 | `Web` | `Java` | `release_20261209_nanchongcrmprod` | `master_midendbase` | `0b06b2f1` | 应用启用；有成功代码发布；分支指向发布提交 |

### 会员权益（2 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `memberight.a.mp` | `ssh://git@git.mallcoo.cn:33890/H5/mp.member.git` | 会员权益 | `Web` | `Vue` | `release_20261209_midend` | `master_nanchong` | `7e5d8b7e` | 应用启用；有成功代码发布；分支指向发布提交 |
| `memberight.api.mp` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-memberight.git` | 会员权益 | `Web` | `Java` | `release_20261113_nanchongcrmprod` | `master_nanchong` | `1c7a3505` | 应用启用；有成功代码发布；分支指向发布提交 |

### 前端资源（2 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `console.a.mp` | `ssh://git@git.mallcoo.cn:33890/cdp/mp.microapp.git` | 前端资源 | `Web` | `Vue` | `release_20261112_nanchongcrmprod_1537` | `master_nanchong`（包含候选） | `4c4c0005` | 应用启用；有成功代码发布；分支包含发布提交 |
| `mpres` | `ssh://git@git.mallcoo.cn:33890/H5/mid-mpres.git` | 前端资源 | `Web` | `Vue` | `release_20261112_nanchongcrmprod_1536` | `master_nanchong` | `5f8d81c1` | 应用启用；有成功代码发布；分支指向发布提交 |

### 后台账号权限体系（5 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `mpauth.service` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-mp-user-identity.git` | 后台账号权限体系 | `Web` | `Java` | `release_20261112_nanchongcrmprod_1147` | `master_nanchong` | `bfb20cde` | 应用启用；有成功代码发布；分支指向发布提交 |
| `passport.a.mp` | `ssh://git@git.mallcoo.cn:33890/H5/mc.mpuser.passport.git` | 后台账号权限体系 | `Web` | `Vue` | `release_20261103_nanchongcrmtest_1716` | `master_nanchong` | `7c85edad` | 应用启用；有成功代码发布；分支指向发布提交 |
| `passport.api.mp` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-mp-user-identity.git` | 后台账号权限体系 | `Web` | `Java` | `release_20261112_nanchongcrmprod_1147` | `master_nanchong` | `bfb20cde` | 应用启用；有成功代码发布；分支指向发布提交 |
| `pmsn.a.mp` | `ssh://git@git.mallcoo.cn:33890/H5/mc.mpuser.pmsn.git` | 后台账号权限体系 | `Web` | `Vue` | `release_20261112_nanchongcrmprod_1533` | `master_nanchong` | `94816a69` | 应用启用；有成功代码发布；分支指向发布提交 |
| `pmsn.api.mp` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-mp-user-identity.git` | 后台账号权限体系 | `Web` | `Java` | `release_20261112_nanchongcrmprod_1906` | `master_nanchong` | `bfb20cde` | 应用启用；有成功代码发布；分支指向发布提交 |

### 图片服务（3 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `i1` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-multimedia.git` | 图片服务 | `Web` | `Java` | `release_20261112_nanchongcrmprod_1601` | `master_midbase` | `83190742` | 应用启用；有成功代码发布；分支指向发布提交 |
| `oss` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-multimedia.git` | 图片服务 | `Web` | `Java` | `release_20261112_nanchongcrmprod_1601` | `master_midbase` | `83190742` | 应用启用；有成功代码发布；分支指向发布提交 |
| `upload3` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-multimedia.git` | 图片服务 | `Web` | `Java` | `release_20261112_nanchongcrmprod_1601` | `master_midbase` | `83190742` | 应用启用；有成功代码发布；分支指向发布提交 |

### 基础数据服务（1 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `mall.service` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mallcoo-mall-service-java.git` | 基础数据服务 | `Web` | `Java` | `release_20261209_nanchongcrmprod` | `master_base` | `a26eeefb` | 应用启用；有成功代码发布；分支指向发布提交 |

### 定制平台（3 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `paas-custom.a.mp` | `ssh://git@git.mallcoo.cn:33890/custom/mc-paas-custom.git` | 定制平台 | `Web` | `Vue` | `release_20261209_midend_6` | `nanchongcrm` | `a39b587c` | 应用启用；有成功代码发布；分支指向发布提交 |
| `paas-custom.api.mp` | `ssh://git@git.mallcoo.cn:33890/custom/mc-paas-custom.git` | 定制平台 | `Web` | `Java` | `release_20261209_midend_4` | `nanchongcrm`（包含候选） | `aeca4e09` | 应用启用；有成功代码发布；分支包含发布提交 |
| `paas-custom.service` | `ssh://git@git.mallcoo.cn:33890/custom/mc-paas-custom.git` | 定制平台 | `Web` | `Java` | `release_20261118_nanchongcrmprod_2` | `master_base` | `93dc0641` | 应用启用；有成功代码发布；分支指向发布提交 |

### 开放平台（1 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `open2.a.mp` | `ssh://git@git.mallcoo.cn:33890/H5/mp.open.git` | 开放平台 | `Web` | `Vue` | `release_20261112_nanchongcrmprod_1605` | `master_base`、`master_nanchong` | `b6f84391` | 应用启用；有成功代码发布；分支指向发布提交 |

### 开放平台后台接口（1 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `open.api.mp` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-open-platform.git` | 开放平台后台接口 | `Web` | `Java` | `release_20261116_nanchongcrmprod` | `master_nanchong` | `54f7e9b0` | 应用启用；有成功代码发布；分支指向发布提交 |

### 开放平台对外接口（1 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `openapi` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-open-platform.git` | 开放平台对外接口 | `Web` | `Java` | `release_20261116_nanchongcrmprod` | `master_nanchong` | `54f7e9b0` | 应用启用；有成功代码发布；分支指向发布提交 |

### 数据（1 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `Telepathy` | — | 数据 | `Web` | `Ext JS` | — | 待核实 | — | 应用启用；有成功代码发布；Git 地址未配置 |

### 文档中心（1 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `docs.api.mp` | `ssh://git@git.mallcoo.cn:33890/node/mp.doccenter.git` | 文档中心 | `Service` | `Node.js` | `release_20261208_nanchongcrmprod` | `master_base` | `8c10fb7d` | 应用启用；有成功代码发布；分支指向发布提交 |

### 用户中心（10 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `batchbonushf.service` | `ssh://git@git.mallcoo.cn:33890/Mall/Mallcoo.ClientUserCenter.NET.git` | 用户中心 | `Web` | `.NET` | `release_20260827_midend_2` | 未找到（同名分支已删除或历史超出范围） | `c4a4024d` | 应用启用；有成功代码发布；分支已删除或超出历史 |
| `memberight.service` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-memberight.git` | 用户中心 | `Web` | `Java` | `release_20261112_nanchongcrmprod_1655` | `feature_nanchong_20261027_custom`、`master_nanchong_dev` | `a226cf26` | 应用启用；有成功代码发布；分支指向发布提交 |
| `syncmember.task` | `ssh://git@git.mallcoo.cn:33890/Mall/Mallcoo.ClientUserCenter.NET.git` | 用户中心 | `Web` | `.NET` | `release_20261027_nanchongcrmtest_7` | `master_pass` | `5184697f` | 应用启用；有成功代码发布；分支指向发布提交 |
| `syncopencard.task` | `ssh://git@git.mallcoo.cn:33890/Mall/Mallcoo.ClientUserCenter.NET.git` | 用户中心 | `Web` | `.NET` | `release_20261027_nanchongcrmtest_6` | `master_pass` | `5184697f` | 应用启用；有成功代码发布；分支指向发布提交 |
| `ts-usercenter-crmevent.service` | `ssh://git@git.mallcoo.cn:33890/Mall/Mallcoo.ClientUserCenter.NET.git` | 用户中心 | `Web` | `.NET` | `release_20261027_nanchongcrmtest_5` | `master_pass` | `5184697f` | 应用启用；有成功代码发布；分支指向发布提交 |
| `ts-usercenter.service` | `ssh://git@git.mallcoo.cn:33890/Mall/Mallcoo.ClientUserCenter.NET.git` | 用户中心 | `Web` | `.NET` | `release_20261112_midend` | 未找到（同名分支已删除或历史超出范围） | `4907c82a` | 应用启用；有成功代码发布；分支已删除或超出历史 |
| `user.mp` | `ssh://git@git.mallcoo.cn:33890/Mall/Mallcoo.ClientUserCenter.NET.git` | 用户中心 | `Web` | `.NET` | `release_20261117_midend` | 未找到（同名分支已删除或历史超出范围） | `633a2650` | 应用启用；有成功代码发布；分支已删除或超出历史 |
| `user.service` | `ssh://git@git.mallcoo.cn:33890/Mall/Mallcoo.ClientUserCenter.NET.git` | 用户中心 | `Web` | `.NET` | `release_20261126_nanchongcrmprod` | 未找到（同名分支已删除或历史超出范围） | `633a2650` | 应用启用；有成功代码发布；分支已删除或超出历史 |
| `useragent.service` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-useragent.git` | 用户中心 | `Web` | `Java` | `release_20261215_midend` | `master_nanchong`、`master_nanchong_dev`、`feature_nanchong_1222_userstatus`（包含候选） | `703eef47` | 应用启用；有成功代码发布；分支包含发布提交 |
| `userhangfire.service` | `ssh://git@git.mallcoo.cn:33890/Mall/Mallcoo.ClientUserCenter.NET.git` | 用户中心 | `Web` | `.NET` | `release_20260827_midend_2` | 未找到（同名分支已删除或历史超出范围） | `c4a4024d` | 应用启用；有成功代码发布；分支已删除或超出历史 |

### 短信平台（3 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `smscenter.a.mp` | `ssh://git@git.mallcoo.cn:33890/custom/mc-sms-center.git` | 短信平台 | `Web` | `Vue` | `release_20261117_nanchongcrmprod_2` | `master_paas_nanchongcrm` | `f0986370` | 应用启用；有成功代码发布；分支指向发布提交 |
| `smscenter.api.mp` | `ssh://git@git.mallcoo.cn:33890/custom/mc-sms-center.git` | 短信平台 | `Web` | `Java` | `release_20261117_nanchongcrmprod` | `master_base` | `9e52998b` | 应用启用；有成功代码发布；分支指向发布提交 |
| `smscenter.service` | `ssh://git@git.mallcoo.cn:33890/custom/mc-sms-center.git` | 短信平台 | `Web` | `Java` | `release_20261117_nanchongcrmprod` | `master_base` | `9e52998b` | 应用启用；有成功代码发布；分支指向发布提交 |

### 组件（12 个应用）

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 发布 tag / 引用 | 对应分支 | 版本 | 项目情况 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `apollo` | — | 组件 | `Web` | `Ext JS` | — | 待核实 | — | 应用启用；有成功代码发布；Git 地址未配置 |
| `bizlog-consumer` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-data-monitor-service.git` | 组件 | `Web` | `Java` | `release_20261211_midend_4` | `master` | `65482ba3` | 应用启用；有成功代码发布；分支指向发布提交 |
| `db2es` | `ssh://git@git.mallcoo.cn:33890/InternalTool/mc-kafka-connect-elasticsearch.git` | 组件 | `Web` | `Ext JS` | — | — | — | 应用启用；有成功代码发布；发布记录未提供版本引用 |
| `monitor-tsp` | `ssh://git@git.mallcoo.cn:33890/MicroService/TSP/Mallcoo.TSP.git` | 组件 | `Web` | `.NET` | `release_20260821_midend_es713` | `release_midend_es7.13.2` | `afe1be18` | 应用启用；有成功代码发布；分支指向发布提交 |
| `tracing` | `ssh://git@git.mallcoo.cn:33890/LiangYi/Raven.Tracing.LogsWatch.git` | 组件 | `Web` | `.NET` | `release_20261116_midend` | `master_midend` | `f228123e` | 应用启用；有成功代码发布；分支指向发布提交 |
| `tracing.service` | `ssh://git@git.mallcoo.cn:33890/Mall/Mallcoo.TracelogsReportQuartz.git` | 组件 | `Web` | `.NET` | `release_20260821_midend` | `master_midend` | `9c26bf7d` | 应用启用；有成功代码发布；分支指向发布提交 |
| `tsp-assist-node.service` | `ssh://git@git.mallcoo.cn:33890/MicroService/TSP/Mallcoo.TSP.git` | 组件 | `Service` | `.NET` | `release_20260821_midend_es713` | `release_midend_es7.13.2` | `afe1be18` | 应用启用；有成功代码发布；分支指向发布提交 |
| `tsp-flow-master-node.service` | `ssh://git@git.mallcoo.cn:33890/MicroService/TSP/Mallcoo.TSP.git` | 组件 | `Service` | `.NET` | `release_20260821_midend_es713` | `release_midend_es7.13.2` | `afe1be18` | 应用启用；有成功代码发布；分支指向发布提交 |
| `tsp-flow-slave-node.service` | `ssh://git@git.mallcoo.cn:33890/MicroService/TSP/Mallcoo.TSP.git` | 组件 | `Service` | `.NET` | `release_20260821_midend_es713` | `release_midend_es7.13.2` | `afe1be18` | 应用启用；有成功代码发布；分支指向发布提交 |
| `tsp-handle-node.service` | `ssh://git@git.mallcoo.cn:33890/MicroService/TSP/Mallcoo.TSP.git` | 组件 | `Service` | `.NET` | `release_20260821_midend_es713` | `release_midend_es7.13.2` | `afe1be18` | 应用启用；有成功代码发布；分支指向发布提交 |
| `tsp-schedule-node.service` | `ssh://git@git.mallcoo.cn:33890/MicroService/TSP/Mallcoo.TSP.git` | 组件 | `Service` | `.NET` | `release_20260821_midend_es713` | `release_midend_es7.13.2` | `afe1be18` | 应用启用；有成功代码发布；分支指向发布提交 |
| `tsp.service` | `ssh://git@git.mallcoo.cn:33890/MicroService/TSP/Mallcoo.TSP.git` | 组件 | `Web` | `.NET` | `release_20260821_midend_es713` | `release_midend_es7.13.2` | `afe1be18` | 应用启用；有成功代码发布；分支指向发布提交 |

## 无成功生产发布的项目

| 项目名称 | Git 地址 | 用途 / 业务线 | 类型 | 编译类型 | 项目情况 |
| --- | --- | --- | --- | --- | --- |
| `base.a.mp` | `ssh://git@git.mallcoo.cn:33890/H5/crm.base.git` | 前端资源 | `Web` | `Vue` | 应用启用；无成功生产发布 |
| `common.service` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-common-service.git` | 基础数据服务 | `Web` | `Java` | 应用启用；无成功生产发布 |
| `commpage.a.mp` | `ssh://git@git.mallcoo.cn:33890/H5/mp.common.page.git` | 前端资源 | `Web` | `Vue` | 应用启用；无成功生产发布 |
| `export.a.mp` | `ssh://git@git.mallcoo.cn:33890/H5/mp.local.download.git` | mp通用功能 | `Web` | `Vue` | 应用启用；无成功生产发布 |
| `export.api.mp` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-local-download.git` | mp通用功能 | `Web` | `Java` | 应用启用；无成功生产发布 |
| `export.service` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-local-download.git` | mp通用功能 | `Web` | `Java` | 应用启用；无成功生产发布 |
| `mdocs.a.mp` | `ssh://git@git.mallcoo.cn:33890/H5/mp.doc.git` | 文档中心 | `Web` | `Vue` | 应用启用；无成功生产发布 |
| `open.service` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-open-platform.git` | 开放平台业务服务 | `Web` | `Java` | 应用启用；无成功生产发布 |
| `pms.api.mp` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-pms.git` | mp通用功能 | `Web` | `Java` | 应用启用；无成功生产发布 |
| `publicpage.a.mp` | `ssh://git@git.mallcoo.cn:33890/H5/mp.public.page.git` | 前端资源 | `Web` | `Vue` | 应用启用；无成功生产发布 |
| `ts-useragent.service` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-useragent.git` | 用户中心 | `Web` | `Java` | 应用启用；无成功生产发布 |
| `ucode.service` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-uniquecode.git` | 组件 | `Web` | `Java` | 应用启用；无成功生产发布 |
| `v.m` | `ssh://git@git.mallcoo.cn:33890/uni/uni-mall-cli.git` | 前端资源 | `Web` | `Vue` | 应用启用；无成功生产发布 |
| `v.view` | `ssh://git@git.mallcoo.cn:33890/H5/mallcoo.m.view.git` | 前端资源 | `Web` | `Vue` | 应用启用；无成功生产发布 |
| `v1` | `ssh://git@git.mallcoo.cn:33890/JavaWorkSpace/mc-multimedia.git` | 图片服务 | `Web` | `Java` | 应用启用；无成功生产发布 |

## 与 Java 迁移项目的关系

当前工作区文档记录：团购从 `mallcoo.tuan.net` 迁移至 Java 并完成前后端分离后，使用 `mc-tuan` 和 `mp.tuan`，两者使用 `master_base`。这些仓库若出现在上面的项目表中，仍以各应用自己的发布结果和 Git 核验为准；不能把工作区当前分支直接当成生产部署版本。

| 项目 | 工作区文档记录的分支 | Git 地址 |
| --- | --- | --- |
| `mc-tuan` | `master_base` | `http://git.mallcoo.cn/JavaWorkSpace/mc-tuan.git` |
| `mp.tuan` | `master_base` | `ssh://git@git.mallcoo.cn:33890/NET/mp.tuan.git` |

项目关系来源：[团购项目说明](../团购/项目说明.md)、[活动、优惠项目说明](../活动、优惠/项目说明.md)。

## 查询与核验说明

- 应用接口及发布历史均遍历完整分页，共取得 79 个应用。
- 本客户 79 个应用中，64 个有成功生产代码发布记录，15 个无成功生产发布记录。
- `branch` 字段作为“发布引用”处理；已验证它常保存 Git tag，不能直接命名为生产分支。`tagNames` 是应用分类标签，不能当发布版本。
- 本次 Git 权限已全量开通，所有仓库均可读取；未发现无权限或仓库不存在的项目。仍标“待核实”的项目，是因发布提交超出本次可读历史范围，或应用本身未配置 Git 地址，无法唯一确定来源分支。
- “未找到（同名分支已删除或历史超出范围）”表示当前所有远端分支都不包含该发布提交，常见于发布分支已删除或改名。
- “分支包含发布提交”只能作为候选来源分支；多个候选时无法唯一恢复打 tag 时的分支。
- “编译类型”取自应用接口的 `vsVersion` 字段：`JenkinsJava`→Java、`JenkinsDotnet`→.NET、`Vue`→Vue、`Ext`→Ext JS、`NodeService`→Node.js、`Html`→HTML；对应语言或运行时版本在接口的 `devLangVersion` 字段（如 Java 11、.NET 6.0、Node 14.16.0），本文未逐项展开。
- 版本列是部署提交前 8 位；需要完整提交号时再单独追溯。本文不包含 Cookie 或登录凭据。

查询流程来源：[mallcoo-release-lookup/SKILL.md](../mallcoo-release-lookup/SKILL.md)。格式参考：[湖北交投团购项目说明](../团购/湖北交投团购项目说明.md)。

## 无权限或仓库不存在的项目

未发现无权限或仓库不存在的项目。原 31 个受限项目已全部获得权限并完成核验。
