# 香港置地活动报名记录接口文档

**最后更新：** 2026-10-28  
**接口：** `Activity/GetXGZDSignList`  
**请求方式：** `POST`  
**Content-Type：** `application/json`  
**鉴权：** 需要登录，携带有效用户 Token

---

## 一、接口说明

分页查询当前用户在指定商场的香港置地活动报名记录，支持：

- 即将开始：全部、待支付、待审核、报名成功
- 活动记录：全部、报名成功、已取消、已退款
- 默认排序、活动时间升序、活动时间降序

活动时间的筛选、分组、排序和返回均使用订单表 `PromotionOrder` 中的：

- `SessionStartTime`：报名场次开始时间
- `SessionEndTime`：报名场次结束时间

接口不查询报名表。活动表仅用于补充活动名称、图片等展示信息。

只有通过香港置地报名接口产生、且订单中存在 `SessionStartTime`、`SessionEndTime` 的记录才会返回。

---

## 二、请求参数

请求模型：`XGZDSignListRequest`

| 字段 | 类型 | 必填 | 默认值 | 说明 |
|------|------|------|--------|------|
| `MallID` | long | 是 | - | 商场ID，必须大于0 |
| `DataType` | int | 否 | 1 | 列表类型：1即将开始；2活动记录 |
| `SearchType` | int | 否 | 0 | 状态筛选，具体取值见下表 |
| `OrderField` | int | 否 | 1 | 排序：1默认排序；2活动时间升序；3活动时间降序 |
| `PageIndex` | int | 否 | 1 | 页码，从1开始 |
| `PageSize` | int | 否 | 10 | 每页条数，必须大于0 |

### 2.1 SearchType取值

| SearchType | 状态 | 即将开始可用 | 活动记录可用 |
|------------|------|--------------|--------------|
| 0 | 全部 | 是 | 是 |
| 1 | 待支付 | 是 | 否 |
| 2 | 待审核 | 是 | 否 |
| 3 | 报名成功 | 是 | 是 |
| 4 | 已取消 | 否 | 是 |
| 5 | 已退款 | 否 | 是 |

传入与 `DataType` 不匹配的 `SearchType` 时返回参数异常。

### 2.2 时间分组规则

#### 即将开始（DataType=1）

同时满足：

- 订单未取消、未退款、未报名失败
- `SessionEndTime >= 当前时间`

因此，已经开始但尚未结束的活动仍归入“即将开始”。

#### 活动记录（DataType=2）

满足以下任意一项：

- `SessionEndTime < 当前时间`
- 订单已取消
- 订单已退款
- 报名失败

未来场次如果已经取消或退款，也会进入“活动记录”。

### 2.3 排序规则

| OrderField | 规则 |
|------------|------|
| 1 | 默认排序：即将开始按场次开始时间升序；活动记录按场次开始时间降序 |
| 2 | 按 `SessionStartTime`、`SessionEndTime` 升序 |
| 3 | 按 `SessionStartTime`、`SessionEndTime` 降序 |

相同场次时间下按订单ID倒序，保证分页排序稳定。

---

## 三、请求示例

### 3.1 查询即将开始的全部记录

```json
{
  "MallID": 1001,
  "DataType": 1,
  "SearchType": 0,
  "OrderField": 1,
  "PageIndex": 1,
  "PageSize": 10
}
```

### 3.2 查询即将开始的待支付记录

```json
{
  "MallID": 1001,
  "DataType": 1,
  "SearchType": 1,
  "OrderField": 2,
  "PageIndex": 1,
  "PageSize": 10
}
```

### 3.3 查询活动记录中的已退款记录

```json
{
  "MallID": 1001,
  "DataType": 2,
  "SearchType": 5,
  "OrderField": 3,
  "PageIndex": 1,
  "PageSize": 10
}
```

---

## 四、响应结构

响应模型：`XGZDSignListResponse : ResponseModel<XGZDActivitySignRecord>`

### 4.1 顶层字段

| JSON字段 | 类型 | 说明 |
|----------|------|------|
| `m` | int | 状态码，1表示成功 |
| `e` | string | 提示信息 |
| `d` | object | 返回数据 |

### 4.2 d字段

| 字段 | 类型 | 说明 |
|------|------|------|
| `IsSupportBilling` | bool | 当前活动总分类是否支持开票 |
| `SignList` | array | 报名记录列表；无数据时为空数组 |

### 4.3 SignList元素

| 字段 | 类型 | 说明 |
|------|------|------|
| `MallID` | long | 商场ID |
| `PromotionID` | long | 活动ID |
| `SessionID` | long | 场次ID |
| `OrderID` | long | 订单ID |
| `PromotionName` | string | 活动名称 |
| `Photo` | string | 活动列表图片 |
| `Version` | int | 活动版本 |
| `PayType` | int | 支付类型 |
| `PayAmount` | double | 应付金额 |
| `PayBonus` | double | 应付积分 |
| `ActualPayAmount` | decimal | 实际支付金额 |
| `BenefitAmout` | decimal | 优惠金额 |
| `SessionStartTime` | DateTime | 报名场次开始时间，取自订单表 |
| `SessionEndTime` | DateTime | 报名场次结束时间，取自订单表 |
| `RecordStatus` | int | 香港置地列表状态，前端展示状态应使用此字段 |
| `SignStatus` | int | 原报名状态，兼容旧报名列表 |
| `OrderStatus` | int | 原订单展示状态，兼容旧报名列表 |
| `ExpireTime` | DateTime/null | 待支付订单过期时间 |
| `CurrentTime` | DateTime | 服务器当前时间 |
| `OperationTime` | DateTime | 订单最后操作时间 |
| `RefundApplyTime` | string | 退款申请时间，无值时为空字符串 |
| `RefundComplateTime` | string | 退款完成时间，无值时为空字符串 |
| `CanChange` | bool | 场次是否允许修改 |
| `ChangeQuantity` | int | 已修改场次次数 |

### 4.4 RecordStatus取值

| RecordStatus | 状态 | 判定说明 |
|--------------|------|----------|
| 1 | 待支付 | 支付状态为待支付 |
| 2 | 待审核 | 报名状态为待审核且订单已支付/提交成功，或退款状态为退款待审核 |
| 3 | 报名成功 | 报名状态为报名成功，并且退款状态不是退款待审核 |
| 4 | 已取消 | 支付取消、未支付取消、订单过期、报名失败或其他异常/已关闭状态 |
| 5 | 已退款 | 支付退款成功或退款状态为已退款 |

> 前端展示香港置地列表状态时，应使用 `RecordStatus`，不要根据旧字段 `OrderStatus` 自行推导。

---

## 五、成功响应示例

```json
{
  "m": 1,
  "e": "成功",
  "d": {
    "IsSupportBilling": true,
    "SignList": [
      {
        "MallID": 1001,
        "PromotionID": 88001,
        "SessionID": 99001,
        "OrderID": 202610280001,
        "PromotionName": "香港置地亲子体验活动",
        "Photo": "https://cdn.example.com/activity/88001.jpg",
        "Version": 2,
        "PayType": 1,
        "PayAmount": 99.0,
        "PayBonus": 0.0,
        "ActualPayAmount": 99.0,
        "BenefitAmout": 0.0,
        "SessionStartTime": "2026/11/01 10:00:00",
        "SessionEndTime": "2026/11/01 12:00:00",
        "RecordStatus": 3,
        "SignStatus": 1,
        "OrderStatus": 3,
        "CurrentTime": "2026/10/28 14:00:01",
        "OperationTime": "2026/10/28 13:30:00",
        "RefundApplyTime": "",
        "RefundComplateTime": "",
        "CanChange": false,
        "ChangeQuantity": 0
      }
    ]
  }
}
```

无数据时：

```json
{
  "m": 1,
  "e": "成功",
  "d": {
    "IsSupportBilling": true,
    "SignList": []
  }
}
```

---

## 六、失败响应

### 6.1 参数异常

以下情况返回参数异常：

- 请求体为空
- `MallID <= 0`
- `DataType` 不是1或2
- `SearchType` 不在0至5范围内
- `SearchType` 与 `DataType` 不匹配
- `OrderField` 不是1、2、3
- `PageIndex < 1`
- `PageSize < 1`

```json
{
  "m": 2,
  "e": "参数异常"
}
```

### 6.2 活动总分类不存在

```json
{
  "m": 0,
  "e": "活动总分类不存在",
  "d": {
    "IsSupportBilling": false,
    "SignList": []
  }
}
```

### 6.3 登录失效

Token无效或过期时，由统一鉴权过滤器返回用户登录异常，客户端应引导用户重新登录。

---

## 七、注意事项

1. 接口没有返回总条数，分页方式与原 `Activity/GetSignListV2` 保持一致；当返回数量小于 `PageSize` 时可认为没有下一页。
2. 历史老订单如果没有 `SessionStartTime` 或 `SessionEndTime`，不会出现在该接口中。
3. 周期性活动、单场次活动和多场次活动统一读取订单中的场次时间，不读取活动主表的开始、结束时间。
4. 多场次订单拆单后返回具体子订单及其场次时间；待支付尚未拆单时，父订单时间可能覆盖多个所选场次。
5. 时间字段按服务端本地时间返回，当前项目DateTime JSON格式为 `yyyy/MM/dd HH:mm:ss`。
6. 查询主表为 `PromotionOrder`，不会查询或关联 `PromotionSign` 报名表。

---

## 八、相关代码

| 类型 | 文件 |
|------|------|
| API入口 | `source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.API.HostCore/Controllers/ActivityController.cs` |
| 请求/响应模型 | `source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.Service.ContractModel/Activity/ActivitySignInfoModel.cs` |
| 业务服务 | `source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.Service/ActivityService.cs` |
| 订单查询 | `source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.Repository/PromotionOrderRepo.cs` |
