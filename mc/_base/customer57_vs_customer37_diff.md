# customerId=57 相比 customerId=37 缺失项目对比

> 数据来源：`https://midendpub.mallcoo.cn/api/app?isDel=false&pageIndex=1&pageSize=1000&customerId={id}&vsVersion=Vue&keyword=.a.mp`
> 查询日期：2026-08-25
> 匹配维度：projectCode 全等比对

## 概览

| 客户 | projectId | 项目总数（totalCount） |
|------|-----------|----------------------|
| customerId=37 | demo | 64 |
| customerId=57 | demo | 40 |
| **差异** | — | **57 比 37 少 24 个项目** |

- 仅在 customerId=37 中存在的项目：**24 个**
- 仅在 customerId=57 中存在的项目：**0 个**
- 57 的项目集合是 37 的子集

## customerId=57 缺失的项目（共 24 个）

| # | projectCode | 业务线 | 项目经理 | 仓库地址 | 访问路径 |
|---|-------------|--------|---------|---------|---------|
| 1 | `catcoupon.a.mp` | 猫管家发券 | 戴琦 | `ssh://git@git.mallcoo.cn:33890/NET/catcoupon.git` | `/a/catcoupon` |
| 2 | `commpage.a.mp` | 前端资源 | 李洋洋 | `ssh://git@git.mallcoo.cn:33890/H5/mp.common.page.git` | `/a/commpage` |
| 3 | `cougethub.a.mp` | 领券中心 | 张增科 | `ssh://git@git.mallcoo.cn:33890/H5/mp.cougethub.git` | `/a/cougethub` |
| 4 | `custom.a.mp`（projectName: custom.mpm） | 定制平台 | 刘鹏 | `ssh://git@git.mallcoo.cn:33890/H5/mp.custom.git` | `/a/custom` |
| 5 | `diagnoseassistant.a.mp` | 前端资源 | 黎田 | `ssh://git@git.mallcoo.cn:33890/litian/mc.diagnoseassistant.git` | `/a/diagnoseassistant` |
| 6 | `gift.a.mp` | 积分换礼 | 彭海青 | `ssh://git@git.mallcoo.cn:33890/H5/mp.gift.git` | `/a/gift` |
| 7 | `giftbag.a.mp` | 大礼包 | 彭海青 | `ssh://git@git.mallcoo.cn:33890/Mall/Mallcoo.PackageSpree.git` | `/a/giftbag` |
| 8 | `mallcoopay.a.mp` | 前台站点 | 朱宏达 | `ssh://git@git.mallcoo.cn:33890/H5/mp.mallcoopay.git` | `/a/mallcoopay` |
| 9 | `mdocs.a.mp` | 文档中心 | 汪涛华 | `ssh://git@git.mallcoo.cn:33890/H5/mp.doc.git` | `/a/mdocs` |
| 10 | `mp.a.mp` | mp通用功能 | 黎田 | `ssh://git@git.mallcoo.cn:33890/NET/mp.mall.git` | `/a/mp` |
| 11 | `mpv-coupon.a.mp` | 中台券基准版 | 张增科 | `ssh://git@git.mallcoo.cn:33890/H5/mp.midend.coupon.git` | `/a/mpv-coupon` |
| 12 | `msg-cdp.a.mp`（projectName: msg-cdp.mpm） | 消息中心 | 戴琦 | `ssh://git@git.mallcoo.cn:33890/cdp/mp.msg.git` | `/a/msg-cdp` |
| 13 | `opapp.a.mp` | opservice | 梁俊堂 | `ssh://git@git.mallcoo.cn:33890/ServiceProvider/mp.opapp.git` | `/a/opapp` |
| 14 | `paas-custom.a.mp` | 定制平台 | 刘晓庆 | `ssh://git@git.mallcoo.cn:33890/custom/mc-paas-custom.git` | `/a/paas-custom` |
| 15 | `park.a.mp` | 前台站点 | 朱宏达 | `ssh://git@git.mallcoo.cn:33890/NET/mp.park.git` | `/a/park` |
| 16 | `pay.a.mp` | 前台站点 | 朱宏达 | `ssh://git@git.mallcoo.cn:33890/NET/mp.pay.git` | `/a/pay` |
| 17 | `publicpage.a.mp` | 前端资源 | 李洋洋 | `ssh://git@git.mallcoo.cn:33890/H5/mp.public.page.git` | `/a/publicpage` |
| 18 | `serviceconfig.a.mp` | 前台站点 | 汪涛华 | `ssh://git@git.mallcoo.cn:33890/H5/mp.service.config.git` | `/a/serviceconfig` |
| 19 | `shopping.a.mp` | 电商 | 张增科 | `ssh://git@git.mallcoo.cn:33890/H5/mpshoppingvue3.git` | `/a/shopping` |
| 20 | `transfer.a.mp` | 付款中心 | 朱宏达 | `ssh://git@git.mallcoo.cn:33890/NET/mp.transfer.git` | `/a/transfer` |
| 21 | `vip.a.mp` | 付费会员 | 黎田 | `ssh://git@git.mallcoo.cn:33890/NET/mp.vip.git` | `/a/vip` |
| 22 | `vpay.a.mp` | 前台站点 | 朱宏达 | `ssh://git@git.mallcoo.cn:33890/H5/mp.pay.git` | `/a/vpay` |
| 23 | `wecom.a.mp` | 前台站点 | 朱宏达 | `ssh://git@git.mallcoo.cn:33890/H5/mp.wecom.git` | `/a/wecom` |
| 24 | `coupon.a.mp` | 前端资源 | 汪涛华 | `ssh://git@git.mallcoo.cn:33890/NET/cardvoucher.git` | `/a/coupon` |

## 按业务线分组统计

| 业务线 | 缺失数量 |
|--------|---------|
| 前台站点 | 6（mallcoopay / park / pay / serviceconfig / vpay / wecom） |
| 前端资源 | 4（commpage / publicpage / coupon / diagnoseassistant） |
| 定制平台 | 2（custom / paas-custom） |
| mp通用功能、消息中心、付款中心、领券中心、积分换礼、大礼包、付费会员、电商、猫管家发券、中台券基准版、opservice、文档中心 | 各 1 |

## 备注

- 数据接口需登录态，未登录返回 `请登录`，故使用浏览器 CDP 在已登录的页面上下文中调用接口获取完整数据。
- 比对基于 `projectCode` 字段全等匹配，未考虑同一项目的命名差异（如 `custom.a.mp` 的 `projectName` 为 `custom.mpm`，仍按 `projectCode` 参与比对）。
- 缺失项的 productUrl 均为 `mp-midend.mallcoo.net`，customerName 均为 `demo`。
