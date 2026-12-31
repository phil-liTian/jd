# 环境变量治理清单

执行时间：2026-08-24
操作目录：`/Users/litian.phil/mc/_base/`
分支：全部统一为 `master_base`
目的：简化环境变量配置，去除冗余

## 汇总

- 项目总数：62
- 含 env 文件项目：62（全部含 env 文件，含子目录中的 env）
- 根目录无 env 文件项目：3（invoicecenter.a.mp、paas-custom.a.mp、smscenter.a.mp，env 文件位于子目录）

## 环境文件分布

| 环境文件 | 出现次数 | 用途 |
|---|---|---|
| .env.development | 62 | 本地开发 |
| .env.production | 62 | 生产构建 |
| .env.simulation | 30 | 模拟环境 |
| .env.staging | 29 | 预发布环境 |
| .env.test | 16 | 测试环境 |
| .env.preview | 1 | 预览环境（crm.base） |
| .env.k8s | 1 | K8s 环境（liteapp.a.mp） |
| .env.development.local | 2 | 本地覆盖（memberight.a.mp、vpay.a.mp） |

## 治理清单

| 项目 | 当前 env 文件 | 待处理项 |
|---|---|---|
| ☐ BI.IMS2 | .env.development, .env.production, .env.test | 核对 test 是否冗余 |
| ☐ analysis.a.mp | .env.development, .env.production, .env.simulation, .env.test | test 与 simulation 去重 |
| ☐ bi.a.mp | .env.development, .env.production, .env.simulation, .env.test | test 与 simulation 去重 |
| ☐ bim.a.mp | .env.development, .env.production, .env.test | 核对 test 是否冗余 |
| ☐ catcoupon.a.mp | .env.development, .env.production | 无冗余 |
| ☐ commpage.a.mp | .env.development, .env.production, .env.simulation, .env.staging | simulation 与 staging 去重 |
| ☐ console.a.mp | .env.development, .env.production, .env.test | 核对 test 是否冗余 |
| ☐ content.a.mp | .env.development, .env.production | 无冗余 |
| ☐ cougethub.a.mp | .env.development, .env.production, .env.simulation, .env.staging | simulation 与 staging 去重 |
| ☐ coupon.a.mp | .env.development, .env.production | 无冗余 |
| ☐ couponcodeexport.a.mp | .env.development, .env.production, .env.simulation, .env.staging | simulation 与 staging 去重 |
| ☐ crm.base | .env.development, .env.preview, .env.production | 核对 preview 是否冗余 |
| ☐ crm3.a.mp | .env.development, .env.production, .env.simulation, .env.staging | simulation 与 staging 去重 |
| ☐ crmrisk3.a.mp | .env.development, .env.production, .env.simulation, .env.test | test 与 simulation 去重 |
| ☐ custom.mpm | .env.development, .env.production, .env.simulation, .env.staging | simulation 与 staging 去重 |
| ☐ customtools.a.mp | .env.development, .env.production, .env.staging | 核对 staging 是否冗余 |
| ☐ dashboard.a.mp | .env.development, .env.production, .env.simulation, .env.test | test 与 simulation 去重 |
| ☐ email.a.mp | .env.development, .env.production, .env.simulation, .env.staging | simulation 与 staging 去重 |
| ☐ fun.a.mp | .env.development, .env.production, .env.simulation, .env.staging | simulation 与 staging 去重 |
| ☐ general.a.mp | .env.development, .env.production, .env.test | 核对 test 是否冗余 |
| ☐ gift.a.mp | .env.development, .env.production, .env.test | 核对 test 是否冗余 |
| ☐ home.a.mp | .env.development, .env.production, .env.simulation, .env.staging | simulation 与 staging 去重 |
| ☐ hui.a.mp | .env.development, .env.production | 无冗余 |
| ☐ incentive.a.mp | .env.development, .env.production | 无冗余 |
| ☐ invite.a.mp | .env.development, .env.production | 无冗余 |
| ☐ invoicecenter.a.mp | mp.invoicecenter: .env.development, .env.production, .env.simulation, .env.staging | simulation 与 staging 去重 |
| ☐ liteapp.a.mp | .env.development, .env.k8s, .env.production | 核对 k8s 是否冗余 |
| ☐ liteapp2.mpm | .env.development, .env.production, .env.simulation, .env.staging | simulation 与 staging 去重 |
| ☐ mallcoopay.a.mp | .env.development, .env.production, .env.staging | 核对 staging 是否冗余 |
| ☐ map.a.mp | .env.development, .env.production | 无冗余 |
| ☐ marketing.a.mp | .env.development, .env.production, .env.simulation, .env.staging | simulation 与 staging 去重 |
| ☐ mdocs.a.mp | .env.development, .env.production, .env.test | 核对 test 是否冗余 |
| ☐ medal.a.mp | .env.development, .env.production, .env.simulation, .env.staging | simulation 与 staging 去重 |
| ☐ memberight.a.mp | .env.development, .env.development.local, .env.production, .env.simulation, .env.staging | development.local 删除；simulation 与 staging 去重 |
| ☐ mp.a.mp | .env.development, .env.production | 无冗余 |
| ☐ mp.base | .env.development, .env.production, .env.simulation, .env.staging | simulation 与 staging 去重 |
| ☐ mp.pay | .env.development, .env.production | 无冗余 |
| ☐ mpshoppingvue3 | .env.development, .env.production, .env.test | 核对 test 是否冗余 |
| ☐ mpv-coupon.a.mp | .env.development, .env.production | 无冗余 |
| ☐ msg-cdp.mpm | .env.development, .env.production, .env.simulation, .env.staging | simulation 与 staging 去重 |
| ☐ msg2.a.mp | .env.development, .env.production, .env.simulation, .env.staging | simulation 与 staging 去重 |
| ☐ opapp.a.mp | .env.development, .env.production, .env.staging | 核对 staging 是否冗余 |
| ☐ open2.a.mp | .env.development, .env.production, .env.simulation, .env.staging | simulation 与 staging 去重 |
| ☐ paas-custom.a.mp | mp-paas-custom: .env.development, .env.production, .env.test | 核对 test 是否冗余 |
| ☐ park.a.mp | .env.development, .env.production | 无冗余 |
| ☐ passport.a.mp | .env.development, .env.production, .env.simulation, .env.staging | simulation 与 staging 去重 |
| ☐ pms.a.mp | .env.development, .env.production, .env.simulation, .env.staging | simulation 与 staging 去重 |
| ☐ pms2.a.mp | .env.development, .env.production, .env.simulation, .env.staging | simulation 与 staging 去重 |
| ☐ pmsn-cdp.a.mp | .env.development, .env.production, .env.simulation, .env.staging | simulation 与 staging 去重 |
| ☐ pmsn.a.mp | .env.development, .env.production, .env.simulation, .env.staging | simulation 与 staging 去重 |
| ☐ pubapp.a.mp | .env.development, .env.production, .env.test | 核对 test 是否冗余 |
| ☐ publicpage.a.mp | .env.development, .env.production, .env.simulation, .env.staging | simulation 与 staging 去重 |
| ☐ serviceconfig.a.mp | .env.development, .env.production, .env.simulation, .env.staging | simulation 与 staging 去重 |
| ☐ skynet.a.mp | .env.development, .env.production, .env.test | 核对 test 是否冗余 |
| ☐ smscenter.a.mp | mc-sms-center-mp: .env.development, .env.production, .env.simulation, .env.staging | simulation 与 staging 去重 |
| ☐ transfer.a.mp | .env.development, .env.production | 无冗余 |
| ☐ tuan.a.mp | .env.development, .env.production | 无冗余 |
| ☐ user.a.mp | .env.development, .env.production | 无冗余 |
| ☐ userriskcontrol.a.mp | .env.development, .env.production, .env.test | 核对 test 是否冗余 |
| ☐ vip.a.mp | .env.development, .env.production | 无冗余 |
| ☐ vpay.a.mp | .env.development, .env.development.local, .env.production, .env.simulation, .env.staging | development.local 删除；simulation 与 staging 去重 |
| ☐ wecom.a.mp | .env.development, .env.production, .env.test | 核对 test 是否冗余 |

## 治理规则建议

### 统一环境模型

| 环境文件 | 保留 | 用途 |
|---|---|---|
| .env.development | ✅ | 本地开发 |
| .env.production | ✅ | 生产构建 |
| .env.simulation | ✅ | 模拟/预生产环境（线上联调） |
| .env.staging | ❌ 合并到 .env.simulation | 预发布与模拟语义重叠 |
| .env.test | ❌ 合并到 .env.simulation | 测试与模拟语义重叠 |
| .env.preview | ❌ 合并到 .env.simulation | 预览与模拟语义重叠 |
| .env.k8s | ❌ 合并到 .env.production | K8s 部署用生产配置 |
| .env.development.local | ❌ 删除 | 本地覆盖文件不应入库 |
| 无 env 文件 | — | 全部项目已含 env，无需补建 |

### 去重分类

| 分类 | 项目数 | 动作 |
|---|---|---|
| 无冗余 | 14 | 保持现状 |
| 删除 .development.local | 2 | memberight.a.mp、vpay.a.mp |
| test/simulation 去重 | 12 | 合并到 .env.simulation |
| staging/simulation 去重 | 26 | 合并到 .env.simulation |
| 单独 staging | 3 | 评估是否保留 |
| preview 合并 | 1 | crm.base 合并到 .env.simulation |
| k8s 合并 | 1 | liteapp.a.mp 合并到 .env.production |
| 子目录 env | 3 | invoicecenter.a.mp、paas-custom.a.mp、smscenter.a.mp（env 文件位于子目录，治理时需进入子目录操作） |

## 备注

- 所有项目当前分支为 `master_base`
- 本清单仅作梳理，未做任何文件修改
- 后续治理时建议按分类分批处理
