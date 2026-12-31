# openapi20 · 美团点评会员注销通知对接契约

对接负责人：屈博（openapi20）  
用户中心提供方：本仓 `user.service`（`Mc.ClientUser.Service.HostWeb`）  
美团官方文档：https://developer.meituan.com/docs/msg/msg_ddzhkh_f34f7833-4633-4725-98ac-a3ee75ecd32e  
**实现状态（2026-11-27）：** 用户中心 Action **已定为** `CancelMember`（`MeiTuanNotifyController.CancelMemberAsync`），分支 `fea_saas_261127_batchreq`。变更 Action 名须双方书面确认并改本文 + 代码。

## 1. 背景

用户在美团/点评 App 取消会员身份后，美团下发注销通知。  
openapi20 作为统一外部入口，转发至用户中心内部 Notify 接口。  
用户中心**仅解绑关联关系（软删）**，不注销用户、不退登。

类比现网开卡：

```
美团 → openapi20 /op/meituan/notify/member/create
    → 用户中心 /MeiTuanNotify/CreateMember
```

注销：

```
美团 → openapi20（对外 notify，路径由 openapi20 定）
    → 用户中心 POST /MeiTuanNotify/CancelMember
```

## 2. 转发路径（已定）

| 项 | 值 |
|---|---|
| openapi20 对外 | 由对方定；建议与美团 msg 文档对齐；**须在美团/点评开放平台管理后台配置为注销回调 URL** |
| 用户中心内部 | **`POST /MeiTuanNotify/CancelMember`**（HostWeb 去掉 Async 后缀，与 CreateMember / MemberPointAuth 一致） |
| Host | 与现网 CreateMember / MemberPointAuth 同一 `user.service` 实例 |
| Content-Type | `application/json` |

## 3. 请求体（用户中心契约）

与 CreateMember / MemberPointAuth 风格一致，由 openapi20 解析美团报文后组装：

```json
{
  "MallId": 13128,
  "OpUserId": "ALINU0AU4ON0OS7M6JRAJM8SOBG",
  "Source": "DP",
  "MemberCard": "MT20261100000902644",
  "UniqueId": "可选-消息追踪ID"
}
```

| 字段 | 必填 | 说明 |
|---|---|---|
| MallId | **是** | 商场/项目 ID。美团原文若无此字段，须由 openapi20 按授权/门店映射解析后传入（同 CreateMember） |
| OpUserId | **是** | 平台用户 ID（混淆），对应绑定时 `UserSNSInfo.OauthID` |
| Source | **是** | `MT` 或 `DP`（决定走美团 / 点评 Observer） |
| MemberCard | 否 | 三方卡号；与本地 RefID **不一致时仍解绑并清理** |
| UniqueId | 否 | 消息唯一 ID，仅便于日志/Trace；**注销幂等不依赖此字段**（按关系软删，无关系仍成功） |

美团原文关键字段（供 openapi20 映射）：`opUserId`、`source`、`memberCard`（详见上方官方文档）。

契约模型：`MeiTuanMemberCardCancelRequest`。

## 4. 响应体

与现有 Notify 一致。线格式字段名为 **`m` / `e` / `d`**（`ResponseModel` 的 DataMember），**不是** Code/Message：

```json
{
  "m": 1,
  "e": null,
  "d": null
}
```

| m | 含义 |
|---|---|
| 1 | 成功（含：无绑定记录的幂等成功） |
| 非 1 | 参数错误等（如 MallId/OpUserId/Source 非法）；openapi20 按现有美团通知失败策略处理（重试/落日志） |

## 5. 用户中心行为摘要（对接方可只读）

- 仅处理请求中的 **当前 MallId**（美团为单项目，不解绑会员池其它商场）。  
- 软删：`UserSNSInfo`（写 LogicID）、`MallCardSNS`、`MallCardDistributeRecord`、该用户该平台下全部 Normal 积分授权 His（`UpdateTime`=解绑时间）。  
- 不删猫酷 User / MallCard，不清登录 Token；不发 SNS 解绑 MQ。  
- 解绑后允许用户再次开卡（关系 Get 仅 Normal；临时卡走 `GetNormalAsync`）。

## 6. 联调检查清单

- [ ] openapi20 能解析 MT/DP Source 并映射 MallId  
- [ ] 与美团确认**每次授权回调生成新 UniqueId**（现网 MemberPointAuth 防重查询不过滤 Status；若美团复用旧 UniqueId，注销后重新授权将被拒插、客服台仍显示已解绑）  
- [ ] 美团/点评管理后台已配置注销回调指向 openapi20 对外地址  
- [ ] 转发到测试环境 HostWeb `POST /MeiTuanNotify/CancelMember`  
- [ ] 成功响应 **`m=1`**（勿按 Code 字段断言）；用户中心侧关系变为软删  
- [ ] 重复通知仍成功（`m=1`）  
- [ ] 与 CreateMember、MemberPointAuth 同鉴权/超时配置  

## 7. 联系与变更

契约变更须同步用户中心与 openapi20；**以本文件 + 代码 `MeiTuanNotifyController.CancelMemberAsync` 为准**。  
用户中心实现分支：`fea_saas_261127_batchreq`。  
上线步骤见 [部署清单](./部署清单.md) §5.1。  
口径与专题入口：[评估确认与需求说明](./评估确认与需求说明.md)。
