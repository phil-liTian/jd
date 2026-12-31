# 异步补差功能设计文档

- 日期：2026-08-07
- 参照对象：`SharingController.AsyncCreateShareOrder`（异步分账）
- 方案：方案 A —— 镜像异步分账，接口内自建单并同步返回补差单号

---

## 1. 背景与目标

### 现状（同步补差流程）

支付成功后，由 Job 链路自动创建补差单：

1. `MCPayProcessNew`（支付回调处理）插入 `SubsidyCombineOrderTask`（MCPayProcessNew.cs:139）。
2. `SubsidyCombineOrderJob.RunTask` 消费该任务：
   - **普通渠道**：内联创建 `SubsidyOrder` + `SubsidyOrderTask`（SubsidyCombineOrderJob.cs:109-168），后续由 `SubsidyOrderJob` 走 `ISubsidyProvider` 执行补差。
   - **通联合单**（`combinePaymentOrder.SharingChannel > 0`）：走 `AllinCombineSubsidyProvider.CreateSubsidyOrderInfo`，创建 `SubsidyOrder` + `SubsidyCombineCheckOrderTask`（检查任务），由检查 Job 消费。
3. 建单门槛条件：`SubsidyExtend.NeedSubsidy == true && SubsidyExtend.SubsidyDataStatus == DataComplete`
   - 普通：SubsidyCombineOrderJob.cs:99
   - 通联：AllinCombineSubsidyProvider.cs:86

补差平台字段 `SubsidyExtend.SubsidyPlatform` 在**支付下单环节**按渠道自动写入（如 WxPayProviderNew.cs:160 `GetSubsidyPlatform(combineOrder.Channel)`），业务方无需传入。

### 目标

支持“异步补差”：支付时补差信息虽已知，但标记为异步，支付成功后**不**自动建单；等业务方显式调用新接口 `AsyncCreateSubsidyOrder`（入参携带补差数据）后才创建对应的补差单和补差任务/补差聚合检查任务，并同步返回补差单号。

### 场景确认（需求澄清结论）

- 触发场景：支付时标记异步、延后建单。
- 补差数据来源：接口入参携带（非读取支付时已写入的值）。
- 异步标记位置：`SubsidyExtend.NeedAsyncSubsidy`（新增 bool 字段）。
- 接口位置：新建 `SubsidyController` + `ISubsidyService`/`SubsidyService`。
- 建单实现：方案 A，镜像 `AsyncCreateShareOrder`。

---

## 2. 与异步分账的对齐要点（关键设计约束）

经核对 `SharingService` 中异步分账的真实实现，异步补差必须遵循以下两点，避免凭推测偏离：

### 2.1 不清除异步标记

异步分账**全代码零处清除** `SharingExtend.NeedAsyncShare`。其“开启”依赖的是另一组动作：
- `SharingExtend.CanBeginSharing = true`（SharingService.cs:309）
- 分账单上打 `AsyncCreate = true`（SharingService.cs:701）

因此异步补差**保留 `NeedAsyncSubsidy` 不清**，建单开启门槛依旧靠 `SubsidyDataStatus == DataComplete`（与同步流程一致）。

### 2.2 通联路径是接口内部重写，而非复用 provider

`AllInAsyncCreateShareOrder`（SharingService.cs:474）中：
- `ObjectFactory.GetInstance<ICombineSharingProfitProvider>(...)` 仅用于 **null 校验**（判断渠道是否支持），`provider` 本身**从不被调用**。
- 真正的建单（基础单 + 分账单 + `SharingCombineCheckOrderTask`）全部**内联手写在 Service 里**（SharingService.cs:484-628）。

因此异步补差的通联路径同样**在 `SubsidyService` 内部重写建单**，`ICombineSubsidyProvider` 仅作渠道校验之用。字段填充照搬 `AllinCombineSubsidyProvider` 中 `CrateSubsidyOrder` / `CreateSubsidyCheckOrderTask` 的写法。

---

## 3. 详细设计

### 3.1 实体字段改动

在 `SubsidyExtend`（`Mc.PayCenter.Entity/PayOrderExtend.cs`，class 起始 line 371）新增：

```csharp
/// <summary>
/// 是否要异步补差。为 true 时支付成功后不自动建单，
/// 等业务方调用 AsyncCreateSubsidyOrder 触发建单
/// </summary>
public bool NeedAsyncSubsidy { get; set; }
```

配套的**跳过自动建单**改动（两处加 `&& !NeedAsyncSubsidy`）：

- `SubsidyCombineOrderJob.cs:99`（普通渠道自动建单门槛）
- `AllinCombineSubsidyProvider.cs:86`（通联合单自动建单门槛）

改动后，标记了异步补差的订单，在支付成功后不会被 Job / provider 自动建单。

### 3.2 接口契约（Protocol）

新增文件（镜像 `AsyncShareOrderRequest` / `AsyncShareOrderResult`）：

- `Mc.PayCenter.Protocol/Subsidy/request/AsyncSubsidyOrderRequest.cs`
- `Mc.PayCenter.Protocol/Subsidy/result/AsyncSubsidyOrderResult.cs`

```csharp
public class AsyncSubsidyOrderRequest : RequestModel, ISearchKey, IRequestValidate
{
    /// <summary>商场ID</summary>
    public long MallId { get; set; }
    /// <summary>应用类型（交易中心）</summary>
    public int PayTarget { get; set; }
    /// <summary>业务订单号</summary>
    public string OrderNo { get; set; }
    /// <summary>补差数据（入参携带）</summary>
    public AsyncSubsidyDataExtend SubsidyDataExtend { get; set; }

    public string GetSearchKey() => OrderNo;

    public bool Validate()
    {
        if (MallId <= 0) return false;
        if (string.IsNullOrEmpty(OrderNo)) return false;
        if (SubsidyDataExtend == null) return false;
        if (SubsidyDataExtend.SubsidyAmount <= 0) return false;
        if (SubsidyDataExtend.SubsidyBusiness == SubsidyBusiness.None) return false; // 按实际枚举默认值校验
        return true;
    }
}

public class AsyncSubsidyDataExtend
{
    /// <summary>补差金额，单位：分</summary>
    public long SubsidyAmount { get; set; }
    /// <summary>补差描述</summary>
    public string SubsidyDescription { get; set; }
    /// <summary>补差来源业务</summary>
    public SubsidyBusiness SubsidyBusiness { get; set; }
    /// <summary>是否补差冻结</summary>
    public bool SubsidyUnFreeze { get; set; }
}

public class AsyncSubsidyOrderResult
{
    public bool IsSuccess { get; set; }
    /// <summary>生成的补差单号</summary>
    public string SubsidyOrderId { get; set; }
    public string PayOrderId { get; set; }
}
```

**说明**：`SubsidyPlatform` 不由入参传入 —— 它在支付下单环节已按渠道写入 `SubsidyExtend`，建单时直接读取已存值。

### 3.3 Controller

新增 `Mc.PayCenter.ServerHost/Controllers/SubsidyController.cs`（镜像 SharingController 的校验 + 转发）：

```csharp
[HttpPost]
public async Task<PayResponse<AsyncSubsidyOrderResult>> AsyncCreateSubsidyOrder(AsyncSubsidyOrderRequest request)
{
    if (!request.Validate())
    {
        return new PayResponse<AsyncSubsidyOrderResult>
        {
            Code = (int)ResponseCode.InvalidParam,
            Message = ResponseCode.InvalidParam.Description(),
            Data = new AsyncSubsidyOrderResult { IsSuccess = false }
        };
    }
    return await subsidyService.AsyncCreateSubsidyOrder(request);
}
```

### 3.4 Service

新增：

- `Mc.PayCenter.IService/ISubsidyService.cs`
- `Mc.PayCenter.Service/SubsidyService.cs`

注入的仓储/依赖：`IPaymentOrderRepository`、`IPayOrderExtendRepository`、`IAppAccountRepository`（或 `IAppAccountService`）、`ISubsidyOrderRepository`、`ISubsidyOrderTaskRepository`、`ISubsidyCombineCheckOrderTaskRepository`、`ICombineOrderRepository`、`IShopMallPayChannelConfigRepository`、`ICacheService`，以及 `IServiceCollection services`（用于取 provider 做渠道校验）。

#### 主流程 `AsyncCreateSubsidyOrder(request)`

镜像 `AsyncCreateShareOrder` 结构：

```
1. 校验：
   - 订单存在（_paymentOrderRepository.Exists(OrderNo, PayTarget)），否则 PayOrderNotFound
   - paymentOrder.PayState == Success，否则 PayOrderStateError
   - orderExtend 存在且 orderExtend.SubsidyExtend != null，否则对应错误码
2. 取应用系统名称 appName（app.IdPre）
3. 幂等：按 PayOrderId 查已存补差单（_subsidyOrderRepository.GetSubsidyOrderByPayOrderId）
   已存则直接回填 SubsidyOrderId 返回 IsSuccess=true
4. 用入参写回 SubsidyExtend（不清 NeedAsyncSubsidy）：
   SubsidyExtend.SubsidyAmount            = request.SubsidyDataExtend.SubsidyAmount
   SubsidyExtend.SubsidyReturnableAmonut  = request.SubsidyDataExtend.SubsidyAmount
   SubsidyExtend.SubsidyDescription       = request.SubsidyDataExtend.SubsidyDescription
   SubsidyExtend.SubsidyBusiness          = request.SubsidyDataExtend.SubsidyBusiness
   SubsidyExtend.SubsidyUnFreeze          = request.SubsidyDataExtend.SubsidyUnFreeze
   SubsidyExtend.NeedSubsidy              = true
   SubsidyExtend.SubsidyDataStatus        = DataComplete   // 数据就绪门槛
   // SubsidyPlatform 保留支付时写入值，不动
   → _payOrderExtendRepository.InsertOrUpdateAsync(orderExtend, false)
5. 分流建单：
   if (paymentOrder.SharingChannel > 0)   // 通联合单
       → AllInAsyncCreateSubsidyOrder(...)
   else                                    // 普通渠道
       → 内联建 SubsidyOrder + SubsidyOrderTask
6. 回填 SubsidyOrderId，返回 IsSuccess=true
```

#### 普通渠道内联建单

字段填充照搬 `SubsidyCombineOrderJob.cs:109-168`：

- `SubsidyOrder`：`ID = GenerateId(SubsidyOrderPre, appName, IncByKey)`，`Amount/Channel/Description/PayOrderId/MallId` 等；`ShopMchId = orderExtend.SharingExtend.MchId`；`SubMchId = orderExtend.SharingExtend.MchNo`；`SPMchNo = orderExtend.SPMchNo`；`PayChannelSubsidy`（None）、`SettlementSubsidy`（Business/Platform 取自 SubsidyExtend，None 状态）；`CanReturnSubsidyAmount = SubsidyAmount`；调用 `SetCommonData()`。
- `SubsidyOrderTask`：`ID = subsidyOrder.ID`，`Channel/Amount/MallId/PayOrderId/MchNo/SubsidyBusiness/SubsidyPlatform/Transaction/Description/SPMchNo`；`Locked=true`、`LockedTime/NextExeTime = Now.AddSeconds(60)`。
- `InsertManyAsync` 落库；产出供 `SubsidyOrderJob` 消费。

#### 通联路径 `AllInAsyncCreateSubsidyOrder`（私有方法，内部重写）

镜像 `AllInAsyncCreateShareOrder`：

```
1. provider = ObjectFactory.GetInstance<ICombineSubsidyProvider>(services, (int)SharingChannel)
   仅做 null 校验：provider == null → ChannelNotSupportFund（不调用它建单）
2. 读通联配置：
   allinConfigId = $"{MallId}_{(int)ApplyCategories.AllInSharing}"
   allinPayAccount = _shopMallPayChannelConfigRep.GetAsync(allinConfigId)
   allinMallChannelConfig = BsonSerializer.Deserialize<AllInBaseExt>(...Extend)
   subsidyPeriod = allinMallChannelConfig.ShortestSubsidyPeriod（<=0 抛 ExceedShortestSubsidyPeriod）
3. 幂等：GetSubsidyOrderByPayOrderId 查已建补差单
4. 内联手写建单（字段照搬 AllinCombineSubsidyProvider.CrateSubsidyOrder + CreateSubsidyCheckOrderTask）：
   SubsidyOrder：ID=GenerateId(...)，PayOrderId/CombineOrderId/Channel/Amount/
       ShopMchId=SharingExtend.MchId、SubMchId=SharingExtend.MchNo、
       SharingChannel=paymentOrder.SharingChannel、
       PayChannelSubsidy(None)、SettlementSubsidy(Business/Platform, None)、
       SubsidyCombineStatus = SubsidyWait
   SubsidyCombineCheckOrderTask：ID=Guid.N，Channel/MallId/SubsidyOrderId/
       PaymentOrderId、SharingChannel、Interval=1800、
       NextExeTime = paymentOrder.PaymentTime.AddDays(subsidyPeriod)
5. InsertManyAsync 落库；回填 SubsidyOrderId
6. try/catch：McPayException → 回填 Code/Msg；Exception → "通联支付异步创建补差异常：" + ex.Message
```

---

## 4. 数据流对比

### 同步补差（现状）

```
支付回调(MCPayProcessNew) → SubsidyCombineOrderTask
  → SubsidyCombineOrderJob
       ├─ 普通: SubsidyOrder + SubsidyOrderTask → SubsidyOrderJob(ISubsidyProvider)
       └─ 通联: AllinCombineSubsidyProvider → SubsidyOrder + SubsidyCombineCheckOrderTask → 检查Job
  （门槛：NeedSubsidy && SubsidyDataStatus==DataComplete）
```

### 异步补差（新增）

```
支付时: SubsidyExtend.NeedAsyncSubsidy=true
  → 支付回调后 Job/provider 命中 (&& !NeedAsyncSubsidy) 跳过自动建单
业务方调用: SubsidyController.AsyncCreateSubsidyOrder(入参携带补差数据)
  → SubsidyService.AsyncCreateSubsidyOrder
       ├─ 写回 SubsidyExtend(NeedSubsidy=true, SubsidyDataStatus=DataComplete；不清 NeedAsyncSubsidy)
       ├─ 普通: 内联 SubsidyOrder + SubsidyOrderTask → SubsidyOrderJob
       └─ 通联: 内联 SubsidyOrder + SubsidyCombineCheckOrderTask → 检查Job
       └─ 同步返回 SubsidyOrderId
```

---

## 5. 错误处理

| 情况 | 处理 |
|------|------|
| 参数校验失败 | Controller 返回 `InvalidParam` |
| 订单不存在 | `PayOrderNotFound` |
| 订单未支付成功 | `PayOrderStateError` |
| SubsidyExtend 为空 | 返回补差基础数据错误码（参照 `ShareBaseDataError` 语义） |
| 通联渠道不支持 | `ChannelNotSupportFund` |
| 通联配置缺失/补差期限非法 | `ExceedShortestSubsidyPeriod` 等 `McPayException` |
| 已存在补差单（重复调用） | 幂等：直接回填已存单号返回成功 |
| 通联建单未知异常 | catch 后回填 "通联支付异步创建补差异常：" + message |

---

## 6. 幂等性

两条路径均以 `PayOrderId` 维度查已存补差单（`GetSubsidyOrderByPayOrderId`），重复调用不重复建单，直接回填已存单号返回成功。与同步流程中 `existPayOrderIds` 幂等语义一致。

---

## 7. 改动文件清单

**新增：**

- `Mc.PayCenter.Protocol/Subsidy/request/AsyncSubsidyOrderRequest.cs`
- `Mc.PayCenter.Protocol/Subsidy/result/AsyncSubsidyOrderResult.cs`
- `Mc.PayCenter.IService/ISubsidyService.cs`
- `Mc.PayCenter.Service/SubsidyService.cs`
- `Mc.PayCenter.ServerHost/Controllers/SubsidyController.cs`

**修改：**

- `Mc.PayCenter.Entity/PayOrderExtend.cs`（`SubsidyExtend` 新增 `NeedAsyncSubsidy`）
- `Mc.PayCenter.JobService/NewJob/Subsidy/SubsidyCombineOrderJob.cs`（line 99 加跳过条件）
- `Mc.PayCenter.PaymentProvider/SubsidyProvider/AllinCombineSubsidyProvider.cs`（line 86 加跳过条件）

**可能需要：**

- `ResponseCode` 枚举（若缺少补差相关错误码需补充）
- 若客户端 SDK 需暴露该接口，参照 `PayService_Sharing.cs` 补充客户端方法

---

## 8. 测试要点

- 普通渠道：标记异步 → 支付成功不自动建单 → 调接口 → 生成 `SubsidyOrder` + `SubsidyOrderTask`，返回单号。
- 通联合单：标记异步 → 支付成功不自动建单 → 调接口 → 生成 `SubsidyOrder` + `SubsidyCombineCheckOrderTask`，`NextExeTime` 按补差期限计算。
- 幂等：重复调接口不重复建单。
- 未标记异步的订单：仍走原同步自动建单，不受影响（回归）。
- 参数/状态校验：各错误码路径正确返回。
