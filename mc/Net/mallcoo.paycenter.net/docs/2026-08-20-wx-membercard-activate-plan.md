# 微信会员卡激活事件通知处理 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 在 `WxOrder` 通知处理流程中新增 `MEMBERCARD.ACTIVATE_CARD` 事件分支，落地开卡流水并按 `member_source_mchid` 是否为空决定是否推送用户中心。

**Architecture:** 方案 A —— 新增 `tradeType=4` 分支 + 独立 `WxMemberCardActivateBusinessHandle` 方法 + 新建 `OfflineChannelCardFlow` 实体/仓储（镜像 `OfflineChannelSignFlow` 模式）。解密后数据类 `WxMemberCardActivateNoticeData` 独立定义，不嵌套到 `WxPayTradeNotice`。

**Tech Stack:** C# / .NET / MongoDB / ASP.NET MVC / Newtonsoft.Json / 项目自研 IoC (`DependencyIoc` + `ObjectFactory.GetInstance`)

**Spec:** `docs/2026-08-20-wx-membercard-activate-design.md`

## Global Constraints

- 不做幂等检查（对齐 `WxAuthBusinessHandle` 现状）
- `UserOpenCardNotify` 调用包 try/catch 吞异常（对齐 cs:1466-1471）
- `member_source_mchid` 为空时 `IsPush=false`，不调用 `UserOpenCardNotify`，流水仍写入
- 用户注册优先级：`code` > `member_source_openid`（对齐 `WxAuthBusinessHandle` cs:1427-1432）
- `OffLinePayChannel` 固定为 `WeiXinMallVTwo`
- 解密复用现有 `WxAesGcmUtil.AesGcmDecrypt(Associated_Data, Nonce, Ciphertext)`，无需新增密钥读取
- 命名风格对齐既有代码：解密后数据类用下划线命名（`Event_Type`、`Member_Source_MchId`），实体与扩展类用 PascalCase（`EventType`、`MemberSourceMchId`）
- 测试不纳入本次实现范围（用户已确认）

---

## File Structure

### 新增文件（3 个）

| 路径 | 责任 |
|---|---|
| `source/Mc.PayCenter.Shared/Mc.PayCenter.Entity/OfflineAccount/OfflineChannelCardFlow.cs` | 开卡流水实体 + `WxMemberCardActivateExtendInfo` 扩展类 |
| `source/Mc.PayCenter.Shared/Mc.PayCenter.Data/MongoRepositorys/OfflineAccount/IOfflineChannelCardFlowRepository.cs` | 仓储接口（空壳，继承 `IMongoRepository`） |
| `source/Mc.PayCenter.Service/Mc.PayCenter.Repository/Mongo/OfflineAccount/OfflineChannelCardFlowRepository.cs` | 仓储实现（空壳，继承 `PayCenterBaseRepository`） |

### 修改文件（2 个）

| 路径 | 责任 |
|---|---|
| `source/Mc.PayCenter.Shared/Mc.PayCenter.OffLineClient/Mc.PayCenter.OffLineContract/Response/WxPayTradeNoticeResponse.cs` | 追加 `WxMemberCardActivateNoticeData` 解密后数据类 |
| `source/Mc.PayCenter.Service/Mc.PayCenter.Service/OffLineTradeService.cs` | 字段声明 + 构造函数注入 + `WxOrder` 入口分流 + 新增 `WxMemberCardActivateBusinessHandle` 方法 |

---

### Task 1: 新建开卡流水实体 `OfflineChannelCardFlow`

**Files:**
- Create: `source/Mc.PayCenter.Shared/Mc.PayCenter.Entity/OfflineAccount/OfflineChannelCardFlow.cs`

**Interfaces:**
- Produces: `OfflineChannelCardFlow` 实体类（`IAutoIncr<long>`），字段：`ID` / `MallId` / `UserId` / `ChannelUserId` / `OffLinePayChannel` / `CardId` / `ActivateScene` / `MemberSourceMchId` / `IsPush` / `Extend` / `CreateTime` / `UpdateTime`
- Produces: `WxMemberCardActivateExtendInfo` 扩展类，字段：`EventType` / `CardId` / `Code` / `EventTime` / `ActivateScene` / `OpenId` / `UnionId` / `OuterStr` / `MemberSourceMchId` / `MemberSourceAppId` / `MemberSourceOpenId`

- [ ] **Step 1: 创建实体文件**

创建 `source/Mc.PayCenter.Shared/Mc.PayCenter.Entity/OfflineAccount/OfflineChannelCardFlow.cs`，内容如下（镜像 `OfflineChannelSignFlow.cs` 结构，namespace 为 `Mc.PayCenter.Entity`）：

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

- [ ] **Step 2: 编译验证**

在 `source/Mc.PayCenter.Shared/Mc.PayCenter.Entity` 目录下执行编译（或在 Visual Studio 中 Build 该项目）。

Expected: 编译通过，无错误。若 `Mc.PayCenter.Enum` / `Repository.IEntity` / `MongoDB.Bson` 引用缺失，对照 `OfflineChannelSignFlow.cs` 顶部 using 补齐。

- [ ] **Step 3: Commit**

```bash
git add source/Mc.PayCenter.Shared/Mc.PayCenter.Entity/OfflineAccount/OfflineChannelCardFlow.cs
git commit -m "feat: 新增 OfflineChannelCardFlow 开卡流水实体"
```

---

### Task 2: 新建仓储接口 `IOfflineChannelCardFlowRepository`

**Files:**
- Create: `source/Mc.PayCenter.Shared/Mc.PayCenter.Data/MongoRepositorys/OfflineAccount/IOfflineChannelCardFlowRepository.cs`

**Interfaces:**
- Consumes: `OfflineChannelCardFlow`（Task 1 产出）、`IMongoRepository<T, long>`（既有接口，参考 `IOfflineChannelSignFlowRepository.cs`）
- Produces: `IOfflineChannelCardFlowRepository` 接口

- [ ] **Step 1: 创建仓储接口文件**

创建 `source/Mc.PayCenter.Shared/Mc.PayCenter.Data/MongoRepositorys/OfflineAccount/IOfflineChannelCardFlowRepository.cs`，内容如下（镜像 `IOfflineChannelSignFlowRepository.cs`）：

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

- [ ] **Step 2: 编译验证**

编译 `Mc.PayCenter.Data` 项目。

Expected: 编译通过。若 `IMongoRepository` 命名空间未引入，对照 `IOfflineChannelSignFlowRepository.cs` 补 using。

- [ ] **Step 3: Commit**

```bash
git add source/Mc.PayCenter.Shared/Mc.PayCenter.Data/MongoRepositorys/OfflineAccount/IOfflineChannelCardFlowRepository.cs
git commit -m "feat: 新增 IOfflineChannelCardFlowRepository 仓储接口"
```

---

### Task 3: 新建仓储实现 `OfflineChannelCardFlowRepository`

**Files:**
- Create: `source/Mc.PayCenter.Service/Mc.PayCenter.Repository/Mongo/OfflineAccount/OfflineChannelCardFlowRepository.cs`

**Interfaces:**
- Consumes: `IOfflineChannelCardFlowRepository`（Task 2 产出）、`PayCenterBaseRepository<T, long>`（既有基类，参考 `OfflineChannelSignFlowRepository.cs`）、`DependencyIoc`（既有 IoC 标记）
- Produces: `OfflineChannelCardFlowRepository` 仓储实现

- [ ] **Step 1: 创建仓储实现文件**

创建 `source/Mc.PayCenter.Service/Mc.PayCenter.Repository/Mongo/OfflineAccount/OfflineChannelCardFlowRepository.cs`，内容如下（镜像 `OfflineChannelSignFlowRepository.cs`）：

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

- [ ] **Step 2: 编译验证**

编译 `Mc.PayCenter.Repository` 项目。

Expected: 编译通过。若 `Mc.PayCenter.Util` / `Mc.PayCenter.BaseRepository.Mongo` 命名空间引入缺失，对照 `OfflineChannelSignFlowRepository.cs` 顶部 using 补齐。

- [ ] **Step 3: Commit**

```bash
git add source/Mc.PayCenter.Service/Mc.PayCenter.Repository/Mongo/OfflineAccount/OfflineChannelCardFlowRepository.cs
git commit -m "feat: 新增 OfflineChannelCardFlowRepository 仓储实现"
```

---

### Task 4: 新增解密后数据类 `WxMemberCardActivateNoticeData`

**Files:**
- Modify: `source/Mc.PayCenter.Shared/Mc.PayCenter.OffLineClient/Mc.PayCenter.OffLineContract/Response/WxPayTradeNoticeResponse.cs`

**Interfaces:**
- Consumes: `HttpParameter` 特性（既有，参考 `WxMallAuthNoticeData`）
- Produces: `WxMemberCardActivateNoticeData` 类，字段：`Event_Type` / `Card_Id` / `Code` / `Event_Time` / `Activate_Scene` / `OpenId` / `UnionId` / `Outer_Str` / `Member_Source_MchId` / `Member_Source_AppId` / `Member_Source_OpenId`

- [ ] **Step 1: 在文件末尾追加新类**

打开 `source/Mc.PayCenter.Shared/Mc.PayCenter.OffLineClient/Mc.PayCenter.OffLineContract/Response/WxPayTradeNoticeResponse.cs`，在文件末尾的 `WxMallAuthNoticeData` 类闭合大括号之后、文件最外层 namespace 闭合大括号之前，追加以下类：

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

- [ ] **Step 2: 编译验证**

编译 `Mc.PayCenter.OffLineClient` 项目。

Expected: 编译通过。`HttpParameter` 特性已在文件其他类中使用，无需补 using。

- [ ] **Step 3: Commit**

```bash
git add source/Mc.PayCenter.Shared/Mc.PayCenter.OffLineClient/Mc.PayCenter.OffLineContract/Response/WxPayTradeNoticeResponse.cs
git commit -m "feat: 新增 WxMemberCardActivateNoticeData 解密后数据类"
```

---

### Task 5: OffLineTradeService 注入开卡流水仓储

**Files:**
- Modify: `source/Mc.PayCenter.Service/Mc.PayCenter.Service/OffLineTradeService.cs`

**Interfaces:**
- Consumes: `IOfflineChannelCardFlowRepository`（Task 2 产出）、`Util.ObjectFactory.GetInstance`（既有）
- Produces: `_offlineChannelCardFlowRep` 静态字段（供 Task 6 使用）

- [ ] **Step 1: 字段声明**

打开 `source/Mc.PayCenter.Service/Mc.PayCenter.Service/OffLineTradeService.cs`，定位到 cs:46 现有 `_offlineChannelSignFlowRep` 字段声明：

```csharp
//签约流水
protected static IOfflineChannelSignFlowRepository _offlineChannelSignFlowRep;
```

在其之后追加：

```csharp
//开卡流水
protected static IOfflineChannelCardFlowRepository _offlineChannelCardFlowRep;
```

- [ ] **Step 2: 构造函数注入**

定位到 cs:66 现有 `_offlineChannelSignFlowRep` 注入语句：

```csharp
_offlineChannelSignFlowRep = Util.ObjectFactory.GetInstance<IOfflineChannelSignFlowRepository>(_services);
```

在其之后追加：

```csharp
_offlineChannelCardFlowRep = Util.ObjectFactory.GetInstance<IOfflineChannelCardFlowRepository>(_services);
```

- [ ] **Step 3: 补 using**

在文件顶部 using 区追加（若已存在则跳过）：

```csharp
using Mc.PayCenter.Data.MongoRepositorys;
```

- [ ] **Step 4: 编译验证**

编译 `Mc.PayCenter.Service` 项目。

Expected: 编译通过。`IOfflineChannelCardFlowRepository` 命名空间 `Mc.PayCenter.Data.MongoRepositorys` 应已被同目录下 `IOfflineChannelSignFlowRepository` 引入。

- [ ] **Step 5: Commit**

```bash
git add source/Mc.PayCenter.Service/Mc.PayCenter.Service/OffLineTradeService.cs
git commit -m "feat: OffLineTradeService 注入开卡流水仓储"
```

---

### Task 6: `WxOrder` 入口分流新增 `tradeType=4` 分支

**Files:**
- Modify: `source/Mc.PayCenter.Service/Mc.PayCenter.Service/OffLineTradeService.cs`（`WxOrder` 方法，cs:995-1057）

**Interfaces:**
- Consumes: `WxPayTradeNotice`（既有）、`WxAesGcmUtil.AesGcmDecrypt`（既有，cs:1034）
- Produces: `tradeType=4` 分支路由到 `WxMemberCardActivateBusinessHandle`（Task 7 产出，本任务先加调用，Task 7 补方法体）

- [ ] **Step 1: 新增 Event_Type 判断分支**

定位到 cs:1010-1028 的 `Event_Type` 判断链。现有代码：

```csharp
//会员积分服务授权通知
else if (result.Event_Type.Equals("MALL_AUTH.ACTIVATE_CARD"))
{
    tradeType = 3;
}
else
{
    _log.Info("微信商圈通知异常：交易失败，result.Event_Type为" + result.Event_Type + ",通知数据：" + request.NotifyStr);
    return new OffLineResponse();
}
```

在 `MALL_AUTH.ACTIVATE_CARD` 分支之后、`else` 之前，插入新分支：

```csharp
//会员卡激活通知（支付完成页半屏开卡）
else if (result.Event_Type.Equals("MEMBERCARD.ACTIVATE_CARD"))
{
    tradeType = 4;
}
```

- [ ] **Step 2: 新增解密后路由**

定位到 cs:1037-1044 的解密后路由代码。现有代码：

```csharp
if (tradeType == 3)
{
    await WxAuthBusinessHandle(result, dataString, tradeType);
}
else
{
    return await WxConsumeBusinessHandle(dataString, tradeType);
}
```

修改为三路分流：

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

- [ ] **Step 3: 编译验证（预期失败）**

编译 `Mc.PayCenter.Service` 项目。

Expected: 编译失败，错误信息类似 `'WxMemberCardActivateBusinessHandle' 当前上下文中不存在`。这是预期的——方法体在 Task 7 添加。

- [ ] **Step 4: 暂不提交**

本任务不单独 commit，与 Task 7 合并提交（Task 7 完成后编译才能通过）。

---

### Task 7: 新增 `WxMemberCardActivateBusinessHandle` 方法

**Files:**
- Modify: `source/Mc.PayCenter.Service/Mc.PayCenter.Service/OffLineTradeService.cs`

**Interfaces:**
- Consumes: `WxPayTradeNotice`（既有）、`WxMemberCardActivateNoticeData`（Task 4 产出）、`WxMemberCardActivateExtendInfo` + `OfflineChannelCardFlow`（Task 1 产出）、`_offlineChannelCardFlowRep`（Task 5 产出）、`GetMallIdByMchId` / `GetUserId` / `_userCenterClientWrap.UserOpenCardNotify`（既有，cs:1945 / 1974 / 106）
- Produces: `WxMemberCardActivateBusinessHandle` 私有方法（签名 `(WxPayTradeNotice, string) -> Task<OffLineResponse>`）

- [ ] **Step 1: 新增方法**

在 `OffLineTradeService.cs` 的 `#region 微信通知` 内，紧贴 `WxAuthBusinessHandle` 方法闭合大括号之后（cs:1493）、`#endregion`（cs:1496）之前，插入以下方法：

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

- [ ] **Step 2: 编译验证**

编译 `Mc.PayCenter.Service` 项目。

Expected: 编译通过。Task 6 引入的 `WxMemberCardActivateBusinessHandle` 调用现在有方法体，编译错误消除。若仍报错，检查：
- `WxMemberCardActivateNoticeData` 命名空间 `Mc.PayCenter.OffLineContract.Response` 是否已通过现有 using 引入（同文件已用 `WxMallAuthNoticeData`，应已引入）
- `WxMemberCardActivateExtendInfo` / `OfflineChannelCardFlow` 命名空间 `Mc.PayCenter.Entity` 是否已引入
- `Newtonsoft.Json` 是否已引入（同文件 cs:1420 已用，应已引入）

- [ ] **Step 3: Commit（合并 Task 6 + Task 7）**

```bash
git add source/Mc.PayCenter.Service/Mc.PayCenter.Service/OffLineTradeService.cs
git commit -m "feat: WxOrder 新增 MEMBERCARD.ACTIVATE_CARD 事件分支与处理方法"
```

---

### Task 8: 验证清单人工核对

**Files:**
- 无文件改动，对照 spec §5 验证清单逐项核对代码

- [ ] **Step 1: 核对入口分流**

打开 `OffLineTradeService.cs` 的 `WxOrder` 方法，确认：
- `result.Event_Type.Equals("MEMBERCARD.ACTIVATE_CARD")` 分支存在，设置 `tradeType = 4`
- 解密后路由含 `else if (tradeType == 4) return await WxMemberCardActivateBusinessHandle(result, dataString);`

- [ ] **Step 2: 核对 `member_source_mchid` 为空的处理**

打开 `WxMemberCardActivateBusinessHandle` 方法，确认：
- `bool isPush = !string.IsNullOrEmpty(activateData.Member_Source_MchId);`
- `UserOpenCardNotify` 调用包在 `if (isPush) { try {...} catch {} }` 内
- 流水写入 `IsPush = isPush` 顶层字段

- [ ] **Step 3: 核对用户注册优先级**

确认方法体内：
- 第一优先级：`activateData.Code` → `GetUserId(mallId, 9, activateData.Code)`
- 第二优先级：`activateData.Member_Source_OpenId` → `GetUserId(mallId, 7, activateData.Member_Source_OpenId)`
- 无 `openid` 单独注册分支

- [ ] **Step 4: 核对 Extend 完整性**

确认 `WxMemberCardActivateExtendInfo` 赋值含全部 11 个字段：`EventType` / `CardId` / `Code` / `EventTime` / `ActivateScene` / `OpenId` / `UnionId` / `OuterStr` / `MemberSourceMchId` / `MemberSourceAppId` / `MemberSourceOpenId`。

- [ ] **Step 5: 核对解密后类层级**

打开 `WxPayTradeNoticeResponse.cs`，确认 `WxMemberCardActivateNoticeData` 是与 `WxMallAuthNoticeData` 并列的独立类，**不**作为 `WxPayTradeNotice` 的嵌套字段。

- [ ] **Step 6: 完整 Build Solution**

在 Visual Studio 中 Build Entire Solution。

Expected: 全部项目编译通过，零错误零警告（警告可忽略，错误必须为 0）。

---

## Self-Review 总结

- **Spec 覆盖**：spec §3.1（入口分流）→ Task 6；§3.2（解密后数据类）→ Task 4；§3.4（实体）→ Task 1；§3.5（仓储）→ Task 2 + 3；§3.6（注入）→ Task 5；§3.7（处理方法）→ Task 7；§3.8 决策表 / §3.9 边界处理 / §5 验证清单 → Task 8。全部覆盖。
- **类型一致性**：`OfflineChannelCardFlow.IsPush`（Task 1）= `cardFlow.IsPush = isPush`（Task 7）；`WxMemberCardActivateNoticeData.Member_Source_MchId`（Task 4）= `activateData.Member_Source_MchId`（Task 7）；`_offlineChannelCardFlowRep`（Task 5 字段）= Task 7 调用对象。命名一致。
- **占位符扫描**：无 TBD / TODO / "implement later" / "add error handling" 等占位符。
