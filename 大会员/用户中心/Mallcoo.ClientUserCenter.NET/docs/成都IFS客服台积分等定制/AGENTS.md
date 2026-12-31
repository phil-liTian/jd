# 成都IFS 客服台积分等定制 — 需求唯一入口

> **文档位置（2026-11-18 起）**：本目录位于 UC 仓  
> `Mallcoo.ClientUserCenter.NET/docs/成都IFS客服台积分等定制/`（git 统一管理）。  
> 工作区旧路径 `E:\git-SaaS定制-成都IFS\docs\成都IFS客服台积分等定制\` **已废弃，不作索引**；若仍有残留文件仅为冷归档。

成都IFS（客户，生产 MallID=**13399**）对 UC 标准后台「会员客服台、拍照积分审核」等页面定制，前后端分离：接口迁入 HostApi，页面进 mp.custom。**动本需求相关代码（UC 后端 / mp.custom）前必读本目录文档。**

> **新会话/重启后先读**：`7. 会话交接-当前进度与环境手册.md`，再按需打开下表。

## 强制规则：变更后严禁提交/推送/合并（2026-10-30 起永久生效）

- **任何代码变更完成后，严禁 `git commit`、严禁 `git push`、严禁 merge 到任何分支**——一律只保留在本地工作区，供用户 review。
- **唯一例外：用户在当前会话中明确给出提交/推送/合并指令时**，才可按指令执行；指令只对其点名的操作与仓库生效。
- 用户明确指令提交时，**只允许提交本轮点名的文件**；提交前必须 `git status` 核对暂存区。
- merge 到 develop / push 共享分支属于高风险操作，即使用户批准提交，也必须在执行前再次确认目标分支与范围。
- 历史教训：2026-10-30 曾未经指令自行 commit+push+merge develop，已按指示还原；教训写入本规则。

## 强制规则：变更前校验开发分支

- 本需求在两个仓库的**唯一开发分支：`feature_custom_261022_ifs`**（master 为主分支；develop 为提测合并分支）。
- **每次代码调整前**必须先校验 `git branch --show-current` 为该分支；git 操作后同样确认落回。
- 涉及仓库：`Mallcoo.ClientUserCenter.NET/` 与 `mp.custom/`。

## 文档导航

| 文档 | 什么时候该读 |
|---|---|
| `1. CRM相关_成都IFS积分业务产品方案确认文档_V0.6 20261102定稿.pdf` | 产品需求原文（定稿）。明确积分录入、审核、核查、模板、作废等业务规则 |
| `成都ifs定制功能清单（产研）-最终版.xlsx` | 范围归属：谁负责哪个模块、哪些不在范围 |
| `1、定制会员信息查询接口.docx.docx` | 会员信息查询产品口径（四选一入参/字段映射）。改/评 HostWeb GetMallCardInfo 前必读 |
| `2. 设计方案-成都IFS积分定制.md` | **开发/评审/排查本需求任何代码前必读**。架构、核查状态机、接口映射、前端清单；若与后文冲突，以文档 10 / 现网代码为准 |
| `4. 索引规划与评估.md` | 改/评新增集合查询或 DBA 建索引前必读 |
| `5. 提测部署清单.md` | **生产部署当晚执行**：索引、站点、appsettings、TSP、权限菜单、工单刷开关、冒烟 |
| `6. 前端开发规范-成都IFS定制.md` | 改/评 mp.custom `usercenter/points` 页前必读 |
| `9. UI交互与表单布局规范-成都IFS定制.md` | 改/评三区录入·审核·详情 UI 前必读 |
| `7. 会话交接-当前进度与环境手册.md` | 新会话恢复上下文：当前进度、分支、自测、提测规范 |
| `8. 内部对接-店铺小票模板批量查询接口.md` | HostWeb `GetShopReceiptTemplateList` 契约（猫管家等内网调用） |
| `10. 配置归位与去定制字眼-冻结方案.md` | AdvanceConfig 双开关、验真门控 β、缓存 60s、路径 usercenter；**开关启用方式见现网口径（工单刷库）** |
| `11. 测试清单.md` | 功能回归用例 |
| `12. 猫管家代传拍照积分对接.md` | 猫管家 HostApi 代传链路（`MgAddPosTicket`；登记不做 POS 预检） |
| `scripts/backfill_consume_bonus_check_enrich.py` | 仅存量核查单缺照片/模板时使用 |

**不进本仓、不建索引**：`3.1`～`3.4` 实施计划（开工过程稿，任务已完成）。若工作区旧目录仍有副本，仅作冷归档。

## 范围速览（王重飞）

- 2.1 客服台积分（列表/详情/录入/导出 + **商场小票 POS 验真**）
- 3.1 拍照积分审核（列表含消费金额、详情、审核、导出、快捷回复）+ **后台登记**
- 4.1 消费积分核查（MQ 进单、通过/退货/作废闭环）
- 5.1 小票模板管理、5.2 作废原因配置（WebSite 标准配置）
- HostWeb 会员信息查询 GetMallCardInfo（内网）
- **猫管家代传拍照积分**：权限 `MgAddPosTicket`；登记 `DataSource=MLG`，**不做 POS 预检**，验真在客服审核通过时按双开执行（详见文档 12）
- **不在范围**：C 端提交页（产品侧其它同事）、扫码积分（不进核查）、云 CRM 侧开关对接

## 关键决策速览（以现网代码为准，2026-11-19 校对；生产已上线）

1. 接口迁移 = 逐行复制 WebSite Controller 逻辑进 HostApi（MSDService 样板），标准页不动  
2. HostApi = user.api.mp.mallcoo.cn；前端网关 `/api/user`（mp / mp-t）  
3. 核查进单订 `user.consumebonus`（队列 `uc.check.consumebonus`）。两次反查不到流水则「数据补全中」+ TSP 实时任务 `POST /ConsumeBonusCheck/Dequeue`（非周期扫表）。退货订 `returnbonushistory`，作废订 `bonusinvalid`；终态须清 `ReturnProcessing`/`DiscardProcessing`。范围来源 **{3,4,6}**  
4. 核查作废走 HostWeb **ConsumeDiscard**；预标记区分核查发起 vs 其它途径「无需核查」  
5. ≥10 万 VIP 二次审核复用标准风控，不动  
6. POS 验真：`AdvanceConfig.PosSalesVerifyEnabled` ∧ 模板存在 ∧ `IsMallReceipt` 才预检+`CheckSalesExist`（3rd / MallCardHelper）。调用点：Cs 提交、Pos 审核通过；**后台登记与猫管家代传均不验真**（2026-12-08 按产品 V0.6 §5.1 校正）  
7. **两开关启用**：写 Mongo `AdvanceConfig`（默认 false）。**高级配置页不露出两开关**；页面保存外币等**不得覆盖**库内两字段。生产靠**线下工单刷库**（见文档 5）  
8. 新集合：ConsumeBonusCheckRecord / ShopReceiptTemplate / BonusDiscardReason；核查启用字段 `ConsumeBonusCheckEnabled`（废 Setting 表）  
9. HostApi 操作人一律 `this.CurrentCMSUser`，不信任入参操作人  
10. 核查列表/导出 `EsData_ConsumeBonusCheck` 默认 false 走 Mongo  
11. GetMallCardInfo：Mobile/CardNo/WXOpenID/OpenUserID 四选一 + UserID；OpenUserID 走 open2（`OpenUserServiceUrl`）  
12. 前端路径：`mp.custom` → `/a/custom/usercenter/points/*`（历史 `custom/ifs` 勋章等不动）  
13. 拍照审核确认文案「将校验 POS」仅当页内双开成立（`isMallReceipt` = 总开 ∧ 模板 ∧ IsMallReceipt）  
14. 权限新增含：`ReceiptTemplateList`、`BonusDiscardReasonConfig`、`CsTicketBonusForce`、`ConsumeBonusCheckList`/`Operate`、`MgAddPosTicket`（SiteID=5）  
15. **商场 query**：菜单与站内跳转统一 **`mallID`**（与标准站一致）；取值用 store.`mallId`（`ucRouteMall.js`），勿只读 `$route.query.mallid`

## 仓库与关键路径

| 仓库 | 角色 |
|---|---|
| `Mallcoo.ClientUserCenter.NET/` | UC 后端；**本需求文档即在本仓 `docs/成都IFS客服台积分等定制/`** |
| `mp.custom/` | 定制前端；积分页 `src/views/custom/usercenter/points/` + `src/api/usercenter-api.js` + `router/modules/usercenter.js` |

关键落点：HostApi（Cs/Pos/QuickReply/ConsumeBonusCheck/ReceiptTemplate/PosSalesVerify）；WebSite 模板+作废原因+高级配置（外币；两开关已隐藏）；HostWeb GetMallCardInfo/ConsumeDiscard/GetShopReceiptTemplateList；ts-usercenter 核查 MQ + Dequeue + 导出。
