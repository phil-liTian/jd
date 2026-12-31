# 未发布项目清单

执行时间：2026-08-27
数据来源：
- 部署成功列表：`https://midendpub.mallcoo.cn/api/deployapply?isDel=false&customerId=57&deployStatus=Success`（基准版 customerId=57，状态 Success）
- 治理清单：`/Users/litian.phil/mc/_base/0/env_governance_list.md`

## 汇总

- 治理清单项目总数：62
- 部署成功记录总数：386 条（去重后 240 个 projectCode）
- 治理清单中已发布成功的项目：44
- 治理清单中未发布成功的项目：18

## 未发布项目清单

### A 类：完全无发布记录（连相关变体都未发布）

| 项目 | 治理清单中文件 | 备注 |
|---|---|---|
| crm.base | .env.development, .env.preview, .env.production | 部署列表中仅有 crm3.* / crmrisk3.*，无 crm.base |
| gift.a.mp | .env.development, .env.production | 部署列表中的 giftbag.* 为不同项目 |
| paas-custom.a.mp | mp-paas-custom: .env.development, .env.production, .env.test | 无任何发布记录 |
| pubapp.a.mp | .env.development, .env.production, .env.test | 无任何发布记录 |
| serviceconfig.a.mp | .env.development, .env.production, .env.simulation, .env.staging | 无任何发布记录 |

### B 类：前端 `.a.mp` 未发布，但同名后端 api/service 已发布

| 项目 | 已发布的同名变体 | 说明 |
|---|---|---|
| BI.IMS2 | ims.a.mp, ims.api.mp | 治理清单中的 `BI.IMS2` 疑为 BI 模块下 IMS2 子项，部署列表中的 `ims.a.mp` 是前端同名项目 |
| content.a.mp | content.api, content.api.mp, content.service | 前端未发布，后端已发布 |
| fun.a.mp | fun.api, fun.api.mp, fun.service | 前端未发布，后端已发布 |
| marketing.a.mp | marketing.api.mp | 前端未发布，后端已发布 |
| medal.a.mp | medal.api, medal.api.mp, medal.service | 前端未发布，后端已发布 |
| wecom.a.mp | wecom.api | 前端未发布，后端已发布 |

### C 类：命名规范差异（疑似同项目不同后缀，需人工核实）

| 项目 | 部署列表中近似项 | 说明 |
|---|---|---|
| custom.mpm | custom.a.mp | 治理清单为 `.mpm`，部署列表为 `.a.mp`，疑似同一项目命名规范差异 |
| liteapp2.mpm | liteapp2.api.mp, liteapp2.service | 前端 `.mpm` 形态未发布，仅后端 api/service 发布 |
| mp.base | mp.a.mp | 治理清单为 `mp.base`，部署列表为 `mp.a.mp`，疑似同项目不同分支命名 |
| mp.pay | mp.a.mp, pay.a.mp | `mp.pay` 既可能是 mp 子模块也可能是 pay 项目，需核实 |
| mpshoppingvue3 | shopping.a.mp, shopping.api.mp | 疑似重命名后发布，需核实 |
| msg-cdp.mpm | msg-cdp.a.mp | 后缀从 `.mpm` 改为 `.a.mp` |
| pms2.a.mp | pms.a.mp, pms.api.mp, pms.service | 部署列表中无 `pms2`，仅有 `pms`，疑似同项目不同版本 |

## 结论

**未发布项目共 18 个**，按确定性分组：

- **确定未发布（A 类，5 个）**：crm.base、gift.a.mp、paas-custom.a.mp、pubapp.a.mp、serviceconfig.a.mp
- **前端未发布但后端已发布（B 类，6 个）**：BI.IMS2、content.a.mp、fun.a.mp、marketing.a.mp、medal.a.mp、wecom.a.mp
- **命名差异需核实（C 类，7 个）**：custom.mpm、liteapp2.mpm、mp.base、mp.pay、mpshoppingvue3、msg-cdp.mpm、pms2.a.mp

## 备注

- 部署成功列表按 `projectCode` 字段去重，共 240 个独立项目
- 治理清单中的项目命名规范不统一（`.a.mp`、`.mpm`、`.base`、`.pay` 等），与部署列表中的 `projectCode` 存在差异
- A、B 类结论较确定，C 类需结合项目维护人员核实命名对应关系
- 数据拉取时间：2026-08-27，部署列表为实时数据
