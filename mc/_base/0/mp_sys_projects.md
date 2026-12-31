# mp.sys / Sysfunction 使用的 Vue 站点清单

> 统计范围：`/Users/litian.phil/mc/_base` 下所有 Vue 项目
> 关键信息：区分「依赖 mp.sys 包」还是「仅直接命中接口」，并保留各站点命中的接口名
> 接口名已省略公共前缀 `/api/Sysfunction/`（`corpKf/moduleList` 除外，其前缀为 `/api/enterprisewx/`）

## 10 个接口清单

| # | 接口 | /api/mp 路径 | 是否 | 用途 |
|---|------|--------------|------|------|
| 1 | `/api/Sysfunction/CommonSysfunction` | `/api/mp/Sysfunction/CommonSysfunction` | 是 | 初始化 |
| 2 | `/api/Sysfunction/SysfunctionList` | `/api/mp/Sysfunction/SysfunctionList` | 否 | 详情搜索 |
| 3 | `/api/enterprisewx/corpKf/moduleList` | `/api/mp/enterprisewx/corpKf/moduleList` | 否 | 详情搜索 |
| 4 | `/api/Sysfunction/GetSysfuncCategoryList` | `/api/mp/Sysfunction/GetSysfuncCategoryList` | 是 | 下拉数据 |
| 5 | `/api/Sysfunction/GetShopListByMallID` | `/api/mp/Sysfunction/GetShopListByMallID` | 是 | 下拉数据 |
| 6 | `/api/Sysfunction/GetChannelListByMallID` | `/api/mp/Sysfunction/GetChannelListByMallID` | 是 | 下拉数据 |
| 7 | `/api/Sysfunction/GetSysfunctionResList` | `/api/mp/Sysfunction/GetSysfunctionResList` | 是 | 回显 |
| 8 | `/api/Sysfunction/GetSysfunctionUrl` | `/api/mp/Sysfunction/GetSysfunctionUrl` | 是 | URL 解析 |
| 9 | `/api/Sysfunction/GetSysfunctionUrlByObj` | `/api/mp/Sysfunction/GetSysfunctionUrlByObj` | 是 | URL 解析 |
| 10 | `/api/Sysfunction/UpdateSysfunctionRes` | `/api/mp/Sysfunction/UpdateSysfunctionRes` | 是 | 保存 |

## Vue 站点总览（共 21 个）

| # | 项目 | Vue | 使用方式 | mp.sys 依赖 | 命中接口 |
|---|------|-----|----------|-------------|----------|
| 1 | commpage.a.mp | Vue2 | 依赖包 | ✅ mp.sys ^1.1.4 | CommonSysfunction、SysfunctionList、GetSysfuncCategoryList、GetShopListByMallID、GetChannelListByMallID、GetSysfunctionUrlByObj、corpKf/moduleList |
| 2 | custom.mpm | Vue2 | 依赖包 | ✅ mp.sys ^1.0.3 | CommonSysfunction、SysfunctionList、GetSysfuncCategoryList、GetShopListByMallID、GetChannelListByMallID、GetSysfunctionResList、GetSysfunctionUrlByObj、UpdateSysfunctionRes |
| 3 | general.a.mp | Vue3 | 依赖包 | ✅ mp.sys ^1.1.0 | CommonSysfunction、SysfunctionList、GetSysfuncCategoryList、GetShopListByMallID、GetChannelListByMallID、GetSysfunctionResList、UpdateSysfunctionRes |
| 4 | gift.a.mp | Vue3 | 依赖包 | ✅ mp.sys.vue3 ^1.0.1 | UpdateSysfunctionRes、GetSysfunctionUrlByObj |
| 5 | mdocs.a.mp | Vue3 | 依赖包 | ✅ mp.sys.vue3 ^1.0.1 | 无直接调用（仅依赖声明） |
| 6 | medal.a.mp | Vue2 | 依赖包 | ✅ mp.sys ^1.1.4-beta2.1 | CommonSysfunction、SysfunctionList、GetSysfuncCategoryList、GetShopListByMallID、GetChannelListByMallID、GetSysfunctionResList、UpdateSysfunctionRes |
| 7 | msg-cdp.mpm | Vue2 | 依赖包 | ✅ mp.sys ^1.1.4 | CommonSysfunction、GetSysfunctionUrlByObj、GetSysfunctionResList、UpdateSysfunctionRes |
| 8 | msg2.a.mp | Vue2 | 依赖包 | ✅ mp.sys ^1.1.4 | CommonSysfunction、GetSysfunctionUrlByObj、GetSysfunctionResList、UpdateSysfunctionRes |
| 9 | paas-custom.a.mp | Vue3 | 依赖包 | ✅ mp.sys.vue3 ^1.0.1 | CommonSysfunction、SysfunctionList、GetSysfuncCategoryList、GetShopListByMallID、GetChannelListByMallID、GetSysfunctionResList、GetSysfunctionUrlByObj、UpdateSysfunctionRes |
| 10 | analysis.a.mp | Vue2 | 依赖包（传递） | mp.msg → mp.sys | 无直接调用 |
| 11 | dashboard.a.mp | Vue2 | 依赖包（传递） | mp.msg → mp.sys | 无直接调用 |
| 12 | userriskcontrol.a.mp | Vue3 | 依赖包（仅类型声明） | mp.sys.vue3 声明 | 无直接调用（声明未生效） |
| 13 | couponcodeexport.a.mp | Vue2 | 直接命中接口 | ❌ | `/api/mp/Sysfunction/CommonSysfunction`、`/api/mp/Sysfunction/SysfunctionList`、`/api/mp/Sysfunction/GetSysfuncCategoryList`、`/api/mp/Sysfunction/GetShopListByMallID`、`/api/mp/Sysfunction/GetChannelListByMallID`、`/api/mp/Sysfunction/GetSysfunctionResList`、`/api/mp/Sysfunction/UpdateSysfunctionRes` |
| 14 | fun.a.mp | Vue2 | 直接命中接口 | ❌ | `/api/mp/Sysfunction/CommonSysfunction`、`/api/mp/Sysfunction/SysfunctionList`、`/api/mp/Sysfunction/GetSysfuncCategoryList`、`/api/mp/Sysfunction/GetShopListByMallID`、`/api/mp/Sysfunction/GetChannelListByMallID`、`/api/mp/Sysfunction/GetSysfunctionResList`、`/api/mp/Sysfunction/UpdateSysfunctionRes` |
| 15 | marketing.a.mp | Vue3 | 直接命中接口 | ❌ | `/api/mp/Sysfunction/SysfunctionList`、`/api/mp/Sysfunction/GetSysfuncCategoryList` |
| 16 | memberight.a.mp | Vue3 | 直接命中接口 | ❌ | `/api/mp/Sysfunction/SysfunctionList` |
| 17 | mp.base | Vue3 | 直接命中接口 | ❌ | `/api/mp/Sysfunction/SysfunctionList`、`/api/mp/Sysfunction/GetSysfuncCategoryList` |
| 18 | opapp.a.mp | Vue3 | 直接命中接口 | ❌ | `/api/mp/Sysfunction/CommonSysfunction`、`/api/mp/Sysfunction/SysfunctionList`、`/api/mp/Sysfunction/GetSysfuncCategoryList` |
| 19 | open2.a.mp | Vue2 | 直接命中接口 | ❌ | `/api/mp/Sysfunction/CommonSysfunction`、`/api/mp/Sysfunction/SysfunctionList`、`/api/mp/Sysfunction/GetSysfuncCategoryList`、`/api/mp/Sysfunction/GetShopListByMallID`、`/api/mp/Sysfunction/GetChannelListByMallID`、`/api/mp/Sysfunction/GetSysfunctionResList`、`/api/mp/Sysfunction/UpdateSysfunctionRes` |
| 20 | serviceconfig.a.mp | Vue2 | 直接命中接口 | ❌ | `/api/mp/Sysfunction/CommonSysfunction`、`/api/mp/Sysfunction/SysfunctionList`、`/api/mp/Sysfunction/GetSysfuncCategoryList`、`/api/mp/Sysfunction/GetShopListByMallID`、`/api/mp/Sysfunction/GetChannelListByMallID` |
| 21 | wecom.a.mp | Vue3 | 直接命中接口 | ❌ | `/api/mp/Sysfunction/CommonSysfunction`、`/api/mp/Sysfunction/SysfunctionList`、`/api/mp/Sysfunction/GetSysfuncCategoryList`、`/api/mp/Sysfunction/GetShopListByMallID`、`/api/mp/Sysfunction/GetChannelListByMallID`、`/api/mp/Sysfunction/GetSysfunctionResList`、`/api/mp/Sysfunction/UpdateSysfunctionRes` |

## 按使用方式分组

### A. 依赖 mp.sys / mp.sys.vue3 包（12 个）
- **直接依赖并 import（9 个）**：commpage.a.mp、custom.mpm、general.a.mp、gift.a.mp、mdocs.a.mp、medal.a.mp、msg-cdp.mpm、msg2.a.mp、paas-custom.a.mp
- **传递依赖（mp.msg → mp.sys，2 个）**：analysis.a.mp、dashboard.a.mp
- **仅类型声明，未实际调用（1 个）**：userriskcontrol.a.mp

### B. 不依赖包，仅直接命中 Sysfunction 接口（9 个）
couponcodeexport.a.mp、fun.a.mp、marketing.a.mp、memberight.a.mp、mp.base、opapp.a.mp、open2.a.mp、serviceconfig.a.mp、wecom.a.mp

> 说明：非 Vue 项目（content.a.mp、coupon.a.mp、mp.a.mp、user.a.mp、vip.a.mp，均为 nunjucks 模板站点）及目录缺失的 mpshoppingvue3 已从本清单剔除。
