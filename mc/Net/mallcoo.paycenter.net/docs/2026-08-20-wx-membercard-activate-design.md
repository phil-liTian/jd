# 微信会员卡激活事件通知处理设计文档

- 日期：2026-08-20
- 参照对象：`OffLineTradeService.WxOrder` / `WxAuthBusinessHandle`（OffLineTradeService.cs:995 / 1417）
- 方案：方案 A —— 新增 `tradeType=4` 分支 + 独立 `WxMemberCardActivateBusinessHandle` 方法 + 新建 `OfflineChannelCardFlow` 表
- 文档依据：https://pay.weixin.qq.com/doc/v3/partner/4012163936（会员卡激活事件通知，2025.02.19 版）

---

## 1. 背景与目标

### 背景

微信支付针对支付完成页半屏开卡场景，新增了 `MEMBERCARD.ACTIVATE_CARD` 会员卡激活事件通知。本次回调解密后新增三个字段：

1. **member_source_mchid**（入会来源商户号，选填）
   - 支付完成页半屏开卡的曝光交易来源于该商户号对应的子商圈
   - 如深圳湾万象城的扫码盒子产生的交易，回传深圳湾万象城子商圈的商户号
2. **member_source_appid**（入会来源 AppID，选填）
   - 支付即积分授权绑定的 appid
3. **member_source_openid**（入会来源 openid，选填）
   - 用户在此 appid 下的 openid
   - 解决部分商圈在会员卡模版中绑定的 appid 非积分小程序 appid 的问题
   - 用 `member_source_openid` 完成会员注册，可保障与积分推送的 openid 一致性

### 目标

在 `WxOrder` 通知处理流程中新增 `MEMBERCARD.ACTIVATE_CARD` 事件分支，落地：

- 解密 → 反查商场 → 注册会员 → 同步用户中心 → 写入开卡流水
- 新增 `OfflineChannelCardFlow` 实体/仓储，参考 `OfflineChannelSignFlow` 模式
- `member_source_*` 三字段完整保存到流水 `Extend` BsonDocument

### 场景确认（需求澄清结论）

- 与 `MALL_AUTH.ACTIVATE_CARD` 的关系：**并存分工**，两事件独立处理，不复用 `WxAuthBusinessHandle`
- 核心动作：会员注册 + 同步用户中心 + 写入开卡流水（不做积分授权）
- 幂等策略：**不做幂等检查**，对齐 `WxAuthBusinessHandle` 现状
- 字段存放：新建 `OfflineChannelCardFlow` 表，`member_source_*` 存 `Extend`，`member_source_mchid` 提升顶层

---

## 2. 接口瓶颈评估（已与用户确认）

### 风险分析

`WxOrder` 同步入参 → 同步执行消费/退款/授权/激活 4 类事件，每类都包含多个 RPC + DB 写入。

主要风险点：

1. **5 秒超时 + 11 次重试**（微信回调机制）
   任一事件处理超过 5 秒 → 微信触发重试 → 单次回调放大成 11 倍流量。会员卡激活链路包含 `GetMallIdByMchId`(查库) → `GetUserId`(RPC) → `UserOpenCardNotify`(RPC) → DB 写入。其中 `UserCenterClientWrap` 任一慢调用都能把单次处理顶到 5 秒以上。

2. **共享 ASP.NET 请求线程池**
   所有事件类型共用同一个 Controller Action 和线程池。会员卡激活事件如果出现集中半屏开卡（如商圈营销活动），慢调用会占住线程，把消费通知也拖慢，造成跨事件影响。

3. **幂等缺失放大效应**
   现有 `WxAuthBusinessHandle` 没做幂等检查，每次重试都 `InsertAsync` 一条新流水。新分支若照搬，重试流量会变成 DB 写入倍数，热点表压力叠加。

### 缓解方案

| 方案 | 描述 | 优点 | 缺点 | 适用 |
|---|---|---|---|---|
| 1 | 同步处理 + 强幂等 | 改动小 | 5 秒超时风险仍在 | 事件量低于消费通知一个数量级 |
| 2 | 同入口 + 事件级异步化 | 规避 5 秒超时 | 实时性下降 | QPS 高或链路慢 |
| 3 | 独立 notify_url + 独立入口 | 彻底隔离 | 需协调微信侧配置 | 多商圈接入、流量持续增长 |

### 本次采用：方案 1

- 新分支不做幂等检查（对齐 `WxAuthBusinessHandle`）
- `UserOpenCardNotify` 调用包 `try/catch` 吞异常（对齐 cs:1466-1471）
- 会员卡激活（开卡）频率本质低于消费通知，当前阶段风险可控

### 中期监控点

- `WxOrder` 的 p99 延迟
- `MEMBERCARD.ACTIVATE_CARD` 事件 QPS
- `UserOpenCardNotify` 失败率

任一指标恶化 → 升级到方案 2 或方案 3。

---

## 3. 详细设计

### 3.1 入口分流（修改 `WxOrder`）

文件：`source/Mc.PayCenter.Service/Mc.PayCenter.Service/OffLineTradeService.cs`

**改动 1**：`Event_Type` 判断链（cs:1010-1028 之后追加 `else if`）

```csharp
//消费
if (result.Event_Type.IndexOf("TRANSACTION.SUCCESS") > 0)
{
    tradeType = 1;
}
//退款
else if (result.Event_Type.Equals("MALL_REFUND.SUCCESS"))
{
    tradeType = 2;
}
//会员积分服务授权通知
else if (result.Event_Type.Equals("MALL_AUTH.ACTIVATE_CARD"))
{
    tradeType = 3;
}
//会员卡激活通知（支付完成页半屏开卡）
else if (result.Event_Type.Equals("MEMBERCARD.ACTIVATE_CARD"))
{
    tradeType = 4;
}
else
{
    _log.Info("微信商圈通知异常：交易失败，result.Event_Type为" + result.Event_Type + ",通知数据：" + request.NotifyStr);
    return new OffLineResponse();
}
```

**改动 2**：解密后路由（cs:1037-1044 调整为三路分流）

```csharp
if (tradeType == 3)
{
    await WxAuthBusinessHandle(result, dataString, tradeType);
}
else if (tradeType == 4)
{
    return await WxMemberCardActivateBusinessHandle(result, dataString);
}
else
{
    return await WxConsumeBusinessHandle(dataString, tradeType);
}
```

解密逻辑完全复用现有 `WxAesGcmUtil.AesGcmDecrypt(Associated_Data, Nonce, Ciphertext)`（cs:1034），无需新增密钥读取。

### 3.2 解密后数据模型

文件：`source/Mc.PayCenter.Shared/Mc.PayCenter.OffLineClient/Mc.PayCenter.OffLineContract/Response/WxPayTradeNoticeResponse.cs`

新增 `WxMemberCardActivateNoticeData` 类（与 `WxMallAuthNoticeData` 并列独立，**不**作为 `WxPayTradeNotice` 的嵌套字段，对齐现有 `WxTradeNoticeData` / `WxMallAuthNoticeData` 的处理模式）：

```csharp
/// <summary>
/// 会员卡激活通知解密后数据
/// </summary>
public class WxMemberCardActivateNoticeData
{
    /// <summary>事件类型，值为 MEMBER_CARD_ACTIVATE</summary>
    [HttpParameter("event_type")]
    public string Event_Type { get; set; }

    /// <summary>会员卡模板ID</summary>
    [HttpParameter("card_id")]
    public string Card_Id { get; set; }

    /// <summary>会员卡code</summary>
    [HttpParameter("code")]
    public string Code { get; set; }

    /// <summary>激活时间，rfc3339格式</summary>
    [HttpParameter("event_time")]
    public string Event_Time { get; set; }

    /// <summary>激活场景：NEW_ACTIVATE 新开卡 / RECOVER 重新激活</summary>
    [HttpParameter("activate_scene")]
    public string Activate_Scene { get; set; }

    /// <summary>用户标识</summary>
    [HttpParameter("openid")]
    public string OpenId { get; set; }

    /// <summary>用户统一标识</summary>
    [HttpParameter("unionid")]
    public string UnionId { get; set; }

    /// <summary>自定义场景值</summary>
    [HttpParameter("outer_str")]
    public string Outer_Str { get; set; }

    /// <summary>入会来源商户号（支付完成页半屏开卡的曝光交易子商圈商户号）</summary>
    [HttpParameter("member_source_mchid")]
    public string Member_Source_MchId { get; set; }

    /// <summary>入会来源AppID（积分小程序appid）</summary>
    [HttpParameter("member_source_appid")]
    public string Member_Source_AppId { get; set; }

    /// <summary>入会来源openid（积分推送用的openid）</summary>
    [HttpParameter("member_source_openid")]
    public string Member_Source_OpenId { get; set; }
}
```

### 3.3 文档字段 → 实体字段映射

| 微信文档字段 | 必填 | 存储位置 | 说明 |
|---|---|---|---|
| `event_type` (=`MEMBER_CARD_ACTIVATE`) | 是 | `Extend.EventType` | 固定值，仅记录不查询 |
| `card_id` | 是 | 顶层 `CardId` + `Extend.CardId` | 会员卡模板ID，常用于查询 → 顶层 |
| `code` | 否 | 顶层 `ChannelUserId` + `Extend.Code` | 会员卡code，对齐 `OfflineChannelSignFlow.ChannelUserId` 语义 → 顶层 |
| `event_time` | 是 | `Extend.EventTime` | rfc3339 字符串，不转 DateTime 避免时区问题，仅排查用 |
| `activate_scene` | 是 | 顶层 `ActivateScene` + `Extend.ActivateScene` | NEW_ACTIVATE/RECOVER，核心属性 → 顶层 |
| `openid` | 是 | `Extend.OpenId` | 注册会员时用 |
| `unionid` | 否 | `Extend.UnionId` | 备用，不单独查询 |
| `outer_str` | 否 | `Extend.OuterStr` | 自定义场景值 |
| `member_source_mchid` | 否 | 顶层 `MemberSourceMchId` + `Extend.MemberSourceMchId` | 反查 mallId 关键字段，为空时不推送用户中心 → 顶层 |
| `member_source_appid` | 否 | `Extend.MemberSourceAppId` | 不参与开卡注册逻辑，供后续积分推送对齐身份 |
| `member_source_openid` | 否 | `Extend.MemberSourceOpenId` | 注册会员优先用此 → Extend 即可 |

**顶层 vs Extend 划分原则**（参考 `OfflineChannelSignFlow` + `WxbcVTwoOfflineSignFlow` 既有模式）：
- **顶层**：会用于查询/反查的字段（`CardId`、`ChannelUserId`、`ActivateScene`、`MemberSourceMchId`）
- **Extend BsonDocument**：完整保存微信原始回调数据，顶层与 Extend 字段冗余但符合项目既有模式

### 3.4 实体 `OfflineChannelCardFlow`

文件：`source/Mc.PayCenter.Shared/Mc.PayCenter.Entity/OfflineAccount/OfflineChannelCardFlow.cs`（新建）

```csharp
using Mc.PayCenter.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 线下渠道开卡流水（MEMBERCARD.ACTIVATE_CARD 事件）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OfflineChannelCardFlow : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        /// <summary>商场ID</summary>
        public long MallId { get; set; }

        /// <summary>用户ID</summary>
        public long UserId { get; set; }

        /// <summary>渠道用户标识（会员卡code）</summary>
        public string ChannelUserId { get; set; }

        /// <summary>线下支付渠道</summary>
        public OffLinePayChannel OffLinePayChannel { get; set; }

        /// <summary>会员卡模板ID（card_id）</summary>
        public string CardId { get; set; }

        /// <summary>激活场景：NEW_ACTIVATE / RECOVER</summary>
        public string ActivateScene { get; set; }

        /// <summary>入会来源商户号（member_source_mchid，反查 mallId 用）</summary>
        public string MemberSourceMchId { get; set; }

        /// <summary>是否推送用户中心（member_source_mchid 非空为 true，为空为 false）</summary>
        public bool IsPush { get; set; }

        /// <summary>开卡扩展信息（完整保存微信原始回调数据）</summary>
        public BsonDocument Extend { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }

    /// <summary>
    /// 微信会员卡激活扩展信息（对应文档解密后所有字段）
    /// </summary>
    public class WxMemberCardActivateExtendInfo
    {
        public string EventType { get; set; }          // MEMBER_CARD_ACTIVATE
        public string CardId { get; set; }             // card_id
        public string Code { get; set; }               // code
        public string EventTime { get; set; }          // event_time (rfc3339)
        public string ActivateScene { get; set; }      // activate_scene
        public string OpenId { get; set; }             // openid
        public string UnionId { get; set; }            // unionid
        public string OuterStr { get; set; }           // outer_str
        public string MemberSourceMchId { get; set; }  // member_source_mchid
        public string MemberSourceAppId { get; set; } // member_source_appid
        public string MemberSourceOpenId { get; set; } // member_source_openid
    }
}
```

### 3.5 仓储层

**新增文件 1**：`source/Mc.PayCenter.Shared/Mc.PayCenter.Data/MongoRepositorys/OfflineAccount/IOfflineChannelCardFlowRepository.cs`

```csharp
using Mc.PayCenter.Entity;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 线下渠道开卡流水仓储
    /// </summary>
    public interface IOfflineChannelCardFlowRepository : IMongoRepository<OfflineChannelCardFlow, long>
    {

    }
}
```

**新增文件 2**：`source/Mc.PayCenter.Service/Mc.PayCenter.Repository/Mongo/OfflineAccount/OfflineChannelCardFlowRepository.cs`

```csharp
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.Mongo
{
    [DependencyIoc(typeof(IOfflineChannelCardFlowRepository))]
    public class OfflineChannelCardFlowRepository : PayCenterBaseRepository<OfflineChannelCardFlow, long>, IOfflineChannelCardFlowRepository
    {

    }
}
```

### 3.6 OffLineTradeService 注入

文件：`source/Mc.PayCenter.Service/Mc.PayCenter.Service/OffLineTradeService.cs`

**字段声明**（cs:46 之后追加，对齐现有 `_offlineChannelSignFlowRep` 模式）：

```csharp
//开卡流水
protected static IOfflineChannelCardFlowRepository _offlineChannelCardFlowRep;
```

**构造函数注入**（cs:66 之后追加）：

```csharp
_offlineChannelCardFlowRep = Util.ObjectFactory.GetInstance<IOfflineChannelCardFlowRepository>(_services);
```

### 3.7 业务处理方法 `WxMemberCardActivateBusinessHandle`

新增于 `OffLineTradeService.cs` 的 `#region 微信通知` 内（紧贴 `WxAuthBusinessHandle` 之后，cs:1494 `#endregion` 之前）。结构对齐 `WxAuthBusinessHandle`（cs:1417-1493），不做幂等检查。

```csharp
/// <summary>
/// 微信会员卡激活业务处理（MEMBERCARD.ACTIVATE_CARD 事件）
/// 对齐 WxAuthBusinessHandle 处理模式，不做幂等检查
/// </summary>
/// <param name="wxPayTradeNotice">通知原文（保留参数对齐 WxAuthBusinessHandle 签名，本方法未使用，激活时间取自解密后 Event_Time）</param>
/// <param name="dataString">解密后 JSON</param>
/// <returns></returns>
private async Task<OffLineResponse> WxMemberCardActivateBusinessHandle(
    WxPayTradeNotice wxPayTradeNotice, string dataString)
{
    //转换为对象
    var activateData = Newtonsoft.Json.JsonConvert
        .DeserializeObject<WxMemberCardActivateNoticeData>(dataString);

    //用户Id
    long userId = 0;

    //member_source_mchid 为 null 时不推送用户中心
    bool isPush = !string.IsNullOrEmpty(activateData.Member_Source_MchId);

    //通过入会来源商户号查询商场mallId（为空时返回 0）
    long mallId = await GetMallIdByMchId(activateData.Member_Source_MchId);

    //激活时间（取自解密后 Event_Time，不依赖外层 Create_Time）
    DateTime activateTime;
    if (!DateTime.TryParse(activateData.Event_Time, out activateTime))
    {
        activateTime = DateTime.Now;
    }

    //优先通过会员卡code获取用户Id（对齐 WxAuthBusinessHandle cs:1427-1432）
    if (!string.IsNullOrEmpty(activateData.Code))
    {
        userId = await GetUserId(mallId, 9, activateData.Code);
    }
    //其次通过 member_source_openid（保证与积分推送 openid 一致）
    else if (!string.IsNullOrEmpty(activateData.Member_Source_OpenId))
    {
        userId = await GetUserId(mallId, 7, activateData.Member_Source_OpenId);
    }

    //同步用户中心（仅当 member_source_mchid 非空时推送，try/catch 吞异常，对齐 WxAuthBusinessHandle cs:1466-1471）
    if (isPush)
    {
        try
        {
            await _userCenterClientWrap.UserOpenCardNotify(
                mallId, activateData.Code, activateData.OpenId, activateTime);
        }
        catch { }
    }

    //渠道扩展信息
    WxMemberCardActivateExtendInfo ext = new WxMemberCardActivateExtendInfo
    {
        EventType = activateData.Event_Type,
        CardId = activateData.Card_Id,
        Code = activateData.Code,
        EventTime = activateData.Event_Time,
        ActivateScene = activateData.Activate_Scene,
        OpenId = activateData.OpenId,
        UnionId = activateData.UnionId,
        OuterStr = activateData.Outer_Str,
        MemberSourceMchId = activateData.Member_Source_MchId,
        MemberSourceAppId = activateData.Member_Source_AppId,
        MemberSourceOpenId = activateData.Member_Source_OpenId
    };

    //写入开卡流水
    OfflineChannelCardFlow cardFlow = new OfflineChannelCardFlow()
    {
        MallId = mallId,
        UserId = userId,
        ChannelUserId = activateData.Code,
        OffLinePayChannel = OffLinePayChannel.WeiXinMallVTwo,
        CardId = activateData.Card_Id,
        ActivateScene = activateData.Activate_Scene,
        MemberSourceMchId = activateData.Member_Source_MchId,
        IsPush = isPush,
        CreateTime = DateTime.Now,
        UpdateTime = DateTime.Now,
        Extend = ext.ToBsonDocument()
    };
    await _offlineChannelCardFlowRep.InsertAsync(cardFlow);

    return new OffLineResponse();
}
```

### 3.8 关键设计决策

| 决策点 | 选择 | 理由 |
|---|---|---|
| `mallId` 反查字段 | `Member_Source_MchId` | 文档明确该字段对应曝光交易子商圈商户号 |
| 用户注册优先级 | `code` > `member_source_openid` | 对齐 `WxAuthBusinessHandle`（code 优先，openid 兜底）；openid 用 `member_source_openid` 保障与积分推送一致 |
| `OffLinePayChannel` | `WeiXinMallVTwo` | 与 `WxAuthBusinessHandle` 一致（cs:1486） |
| 幂等检查 | 不做 | 对齐 `WxAuthBusinessHandle` 现状 |
| `UserOpenCardNotify` 异常处理 | try/catch 吞掉 | 对齐 cs:1466-1471 |
| `member_source_mchid` 为空的处理 | `IsPush=false` 不推送用户中心，流水仍写入 | 避免向用户中心推送无 mallId 脏数据，同时保留原始回调数据供排查 |
| `AuthorizeState` | 不设 | 开卡事件无授权语义 |
| 解密后类层级 | 独立类，不嵌套到 `WxPayTradeNotice` | 对齐 `WxTradeNoticeData` / `WxMallAuthNoticeData` 模式 |

### 3.9 边界处理

- `Member_Source_MchId` 为 null/空：
  - `GetMallIdByMchId` 返回 0 → 流水 `MallId=0`
  - `IsPush = false` → 不调用 `UserOpenCardNotify`，避免向用户中心推送无 mallId 的脏数据
  - 流水仍正常写入（保留原始回调供排查），不阻断流程（返回 200 避免微信重试放大）
- `event_type` 解密后值为 `MEMBER_CARD_ACTIVATE`（文档明确），未做二次校验（对齐 `WxAuthBusinessHandle` 不校验 `Auth_Type` 的处理方式）

---

## 6. 字段语义补充说明（业务沟通结论）

### 6.1 member_source_appid / member_source_openid 的下游用途

- 用于保障"会员注册"与"积分推送"的用户身份一致性
- 背景：部分商圈会员卡模板绑定的 appid 并非当前积分小程序的 appid（可能是服务号或其他小程序的 appid）
- 若直接用会员卡模板绑定的 openid 做会员注册，后续积分推送时会出现"注册用户"和"积分推送用户"的 openid 不匹配，导致积分失败
- `member_source_appid` 和 `member_source_openid` 是实际负责"推送积分"的 appid 和 openid
- 开卡分支用 `member_source_openid` 注册会员（优先级最高），保障注册用户与积分推送用户指向同一身份
- `member_source_appid` 在开卡分支本身不参与注册逻辑（`GetUserId` 接口不接受 appid 参数），但完整保存到流水 `Extend`，供后续积分推送时对齐身份

### 6.2 member_source_mchid 与 MALL_AUTH mchid 的关系

- **语义一致**：`member_source_mchid` 与积分授权事件（`MALL_AUTH.ACTIVATE_CARD`）的 `mchid` 一致，都用于定位商圈商户、反查 mallId
- **场景差异**：会员开卡、积分授权事件的 mchid 统一（支付完成页半屏场景下的子商圈商户，如深圳湾万象城的 mchid 对应其子商圈属性）；用户后续在"万象天地"等其他场景消费时，每笔订单积分对应的 mchid 会切换为对应场景的 mchid
- **解密后字段差异**：MALL_AUTH 解密后有顶层 `mchid` 字段（`WxMallAuthNoticeData.MchId`），MEMBERCARD 解密后**没有**顶层 mchid，由 `member_source_mchid` 承担相同角色

---

## 4. 文件清单

### 新增文件（4 个）

| 路径 | 作用 |
|---|---|
| `source/Mc.PayCenter.Shared/Mc.PayCenter.Entity/OfflineAccount/OfflineChannelCardFlow.cs` | 实体 + `WxMemberCardActivateExtendInfo` 扩展类 |
| `source/Mc.PayCenter.Shared/Mc.PayCenter.Data/MongoRepositorys/OfflineAccount/IOfflineChannelCardFlowRepository.cs` | 仓储接口 |
| `source/Mc.PayCenter.Service/Mc.PayCenter.Repository/Mongo/OfflineAccount/OfflineChannelCardFlowRepository.cs` | 仓储实现 |

### 修改文件（2 个）

| 路径 | 改动 |
|---|---|
| `source/Mc.PayCenter.Shared/Mc.PayCenter.OffLineClient/Mc.PayCenter.OffLineContract/Response/WxPayTradeNoticeResponse.cs` | 追加 `WxMemberCardActivateNoticeData` 类（已有文件） |
| `source/Mc.PayCenter.Service/Mc.PayCenter.Service/OffLineTradeService.cs` | 字段声明 + 构造函数注入 + `WxOrder` 入口分流 + 新增 `WxMemberCardActivateBusinessHandle` 方法 |

### 改动行数估算

- 新增实体/仓储/接口：~100 行
- `OffLineTradeService.cs` 新增方法 + 入口分流：~80 行
- 总计：~180 行

---

## 5. 验证清单（实现阶段对照）

- [ ] `WxOrder` 收到 `MEMBERCARD.ACTIVATE_CARD` 事件能正确路由到 `WxMemberCardActivateBusinessHandle`
- [ ] `member_source_mchid` 为空时 `IsPush=false`，不调用 `UserOpenCardNotify`，流水正常写入
- [ ] `member_source_mchid` 非空时 `IsPush=true`，正常推送用户中心
- [ ] `member_source_openid` 优先级最高，命中时用其注册会员
- [ ] `UserOpenCardNotify` 异常被吞，不影响流水写入
- [ ] 流水 `Extend` BsonDocument 包含全部 11 个字段
- [ ] 流水 `IsPush` 顶层字段正确落库
- [ ] `WxMemberCardActivateNoticeData` 与 `WxMallAuthNoticeData` 并列独立，不嵌套到 `WxPayTradeNotice`
