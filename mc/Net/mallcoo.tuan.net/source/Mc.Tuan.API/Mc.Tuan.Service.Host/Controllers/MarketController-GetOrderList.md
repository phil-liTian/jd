# Market/GetOrderList 接口文档

## 基本信息

| 项目 | 说明 |
|------|------|
| 接口路径 | `POST /Market/GetOrderList` |
| 控制器 | `MarketController` |
| 描述 | 获取订单列表 |

---

## 请求参数

### 请求体 (JSON)

| 字段名 | 类型 | 必填 | 默认值 | 说明 |
|--------|------|------|--------|------|
| `MallId` | `long` | 是 | - | 商场ID |
| `UserId` | `long` | 是 | - | 用户ID |
| `Count` | `int` | 否 | `5` | 查询数量（每页条数） |
| `CutId` | `string` | 否 | - | 最后一条记录ID（用于分页游标） |
| `OrderStatus` | `string` | 否 | - | 订单状态过滤 |
| `DataSource` | `int?` | 否 | - | 数据来源（`10` = 微信小程序） |
| `PageIndex` | `int` | 否 | - | 第几页 |
| `_diag` | `bool` | 否 | `false` | 性能诊断标签 |

### 请求示例

```json
{
    "MallId": 10001,
    "UserId": 123456,
    "Count": 5,
    "PageIndex": 0
}
```

---

## 响应参数

### 响应体 (JSON)

| 字段名 | 类型 | 说明 |
|--------|------|------|
| `m` | `int` | 响应码（`1` = 成功） |
| `e` | `string` | 错误信息 |
| `d` | `List<OrderDto>` | 订单列表数据 |

### OrderDto 字段说明

| 字段名 | 类型 | 说明 |
|--------|------|------|
| `Id` | `string` | 订单号（支付单号） |
| `TuanId` | `long` | 团购ID |
| `TuanVersion` | `int` | 团购版本 |
| `TuanBigImage` | `string` | 团购大图 |
| `TuanSmallImage` | `string` | 团购小图 |
| `TuanName` | `string` | 团购名称 |
| `TuanType` | `int` | 团购类型，见 [TuanType 枚举](#tuantype) |
| `TuanBuyLimit` | `int` | 团购限购数量 |
| `MarketPrice` | `decimal` | 市场价 |
| `TuanPrice` | `decimal` | 团购价 |
| `Count` | `int` | 购买数量 |
| `TotalPrice` | `decimal` | 总价 |
| `PayCash` | `decimal` | 支付现金 |
| `OrderStatus` | `int` | 订单状态，见 [OrderStatus 枚举](#orderstatus) |
| `SystemRefundOrderId` | `string` | 系统退款单号 |
| `CashPayStatus` | `int` | 现金支付状态，见 [MoneyPayStatus 枚举](#moneypaystatus) |
| `CreateTimestamp` | `long` | 创建时间戳 |
| `ExpireTimestamp` | `long` | 过期时间戳 |
| `Channel` | `int` | 支付渠道 |
| `PayOrderCreated` | `bool` | 支付单是否已创建 |
| `PayOrderId` | `string` | 支付中心订单号 |
| `BuyerMsgTitle` | `string` | 买家留言标题 |
| `BuyerMsg` | `string` | 买家留言 |
| `IsCanRefund` | `bool` | 是否可退款 |
| `IsAllRefunded` | `bool` | 是否已全部退款 |
| `ServiceTimestamp` | `long` | 系统时间戳 |
| `GroupId` | `long` | 拼单ID |
| `GroupStatus` | `int` | 拼单状态，见 [GroupStatus 枚举](#groupstatus) |
| `ScorePrice` | `decimal` | 积分抵扣金额 |
| `UsedScore` | `decimal` | 使用的积分 |
| `GroupPrice` | `decimal` | 拼团价 |
| `ScoreStatus` | `int` | 积分/券状态，见 [OrderResourceStatus 枚举](#orderresourcestatus) |
| `GroupMasterPrice` | `decimal` | 拼主价 |
| `MemberDiscountPrice` | `decimal` | 会员优惠价格 |
| `PaidMemberDiscountPrice` | `decimal` | 付费会员优惠价格 |
| `IsGroupMaster` | `bool` | 是否拼主 |
| `IsAllowDynamicDeduct` | `bool` | 是否支持动态抵扣积分 |
| `IsCompatFullScore` | `bool` | 是否兼容全积分支付 |
| `SendCouponStatus` | `int` | 发券状态，见 [SendCouponStatus 枚举](#sendcouponstatus) |

### 响应示例

```json
{
    "m": 1,
    "e": null,
    "d": [
        {
            "Id": "TG01752651859443876011",
            "TuanId": 1001,
            "TuanVersion": 1,
            "TuanBigImage": "https://cdn.example.com/tuan/big/1001.jpg",
            "TuanSmallImage": "https://cdn.example.com/tuan/small/1001.jpg",
            "TuanName": "团购商品名称",
            "TuanType": 1,
            "TuanBuyLimit": 10,
            "MarketPrice": 199.00,
            "TuanPrice": 99.00,
            "Count": 1,
            "TotalPrice": 99.00,
            "PayCash": 99.00,
            "OrderStatus": 1,
            "SystemRefundOrderId": null,
            "CashPayStatus": 1,
            "CreateTimestamp": 1720000000,
            "ExpireTimestamp": 1720086400,
            "Channel": 1,
            "PayOrderCreated": true,
            "PayOrderId": "PO202401010001",
            "BuyerMsgTitle": null,
            "BuyerMsg": null,
            "IsCanRefund": true,
            "IsAllRefunded": false,
            "ServiceTimestamp": 1720000000,
            "GroupId": 0,
            "GroupStatus": 0,
            "ScorePrice": 0,
            "UsedScore": 0,
            "GroupPrice": 0,
            "ScoreStatus": 0,
            "GroupMasterPrice": 0,
            "MemberDiscountPrice": 0,
            "PaidMemberDiscountPrice": 0,
            "IsGroupMaster": false,
            "IsAllowDynamicDeduct": false,
            "IsCompatFullScore": false,
            "SendCouponStatus": 0
        }
    ]
}
```

---

## 错误码

| `m` 值 | 说明 |
|---------|------|
| `1` | 成功 |
| `0` | 参数错误（`UserId` 为空） |

---

## 枚举值说明

### TuanType

| 值 | 名称 | 说明 |
|----|------|------|
| `1` | `Common` | 团购 |
| `2` | `Group` | 拼团 |
| `3` | `Flash` | 秒杀 |

### OrderStatus

| 值 | 名称 | 说明 |
|----|------|------|
| `0` | `Init` | 初始化 |
| `10` | `Created` | 待支付 |
| `20` | `UserCanceled` | 已取消 |
| `30` | `Expire` | 已过期 |
| `40` | `Payed` | 已支付 |
| `50` | `WaitDelivery` | 等待发货 |
| `60` | `Deliveried` | 已完成 |
| `61` | `DeliveryFailed` | 发货失败 |
| `62` | `Delivering` | 发券中 |
| `63` | `Partial` | 部分发券 |
| `70` | `ScoreDeductFailed` | 积分抵扣失败 |
| `80` | `GroupExpire` | 拼团已过期 |
| `90` | `OpenGroupExpire` | 开团有效期已过 |
| `100` | `Paying` | 支付中 |

### MoneyPayStatus

| 值 | 名称 | 说明 |
|----|------|------|
| `10` | `WaitPay` | 等待支付 |
| `20` | `Payed` | 支付成功 |

### GroupStatus

| 值 | 名称 | 说明 |
|----|------|------|
| `0` | `None` | 空（非拼团） |
| `10` | `WaitOpen` | 待开团 |
| `20` | `Spelling` | 待拼单 |
| `30` | `SpellFailed` | 拼单失败 |
| `40` | `SpellSuccess` | 拼单成功 |

### OrderResourceStatus

| 值 | 名称 | 说明 |
|----|------|------|
| `0` | `None` | 空 |
| `10` | `WaitBook` | 等待预约 |
| `20` | `Booked` | 已经预约 |
| `30` | `BookFailed` | 预约失败 |
| `40` | `WaitReturnBook` | 等待取消预约 |
| `50` | `BookReturned` | 预约已取消 |
| `60` | `BookReturnFailed` | 预约取消失败 |
| `70` | `WaitConsume` | 等待消费 |
| `80` | `Consumed` | 已消费 |
| `90` | `ConsumeFailed` | 消费失败 |
| `100` | `WaitReturn` | 等待退回 |
| `110` | `Returned` | 已退回 |
| `120` | `ReturnFailed` | 退回失败 |
| `130` | `Returning` | 退还中 |

### SendCouponStatus

| 值 | 名称 | 说明 |
|----|------|------|
| `0` | `None` | 空 |
| `10` | `Waiting` | 未发券 |
| `20` | `Fail` | 发券失败 |
| `30` | `Success` | 已发券 |
| `40` | `Partial` | 部分发券 |
| `50` | `Delivering` | 发券中 |