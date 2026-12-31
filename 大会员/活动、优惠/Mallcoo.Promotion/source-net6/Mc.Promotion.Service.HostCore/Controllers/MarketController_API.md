# 促销数据接口文档（MarketController）

## 接口：查询用户报名记录列表

**接口地址：** `POST /Market/GetSignList`

**描述：** 查询用户的活动报名记录列表。

---

### 请求参数

| 参数名 | 类型 | 必填 | 说明 |
|---|---|---|---|
| MallID | long | 是 | 商场ID |
| UserID | long | 是 | 用户ID |
| SearchType | int | 否 | 查询条件：`0`=全部，`1`=待审核，`2`=报名成功，`3`=报名失败，`4`=待支付 |
| PageIndex | int | 否 | 页码，默认 `1` |
| PageSize | int | 否 | 每页条数，默认 `10` |

### 请求示例

```json
{
  "MallID": 1001,
  "UserID": 888,
  "SearchType": 0,
  "PageIndex": 1,
  "PageSize": 10
}
```

---

### 响应参数

| 参数名 | 类型 | 说明 |
|---|---|---|
| Code | int | 状态码，`0` 表示成功 |
| Message | string | 返回描述 |
| Data | List\<GetSignListItem\> | 报名记录列表 |

**GetSignListItem 字段说明：**

| 参数名 | 类型 | 说明 |
|---|---|---|
| MallID | long | 商场ID |
| PromotionID | long | 活动ID |
| PromotionName | string | 活动名称 |
| PayType | int | 付款类型 |
| PayBonus | double | 支付积分 |
| PayAmount | double | 支付金额 |
| SignStatus | int | 报名状态：`1`=报名成功，`2`=报名失败 |
| OrderStatus | int | 订单状态：`1`=待支付，`2`=待审核，`3`=报名成功，`4`=报名失败，`5`=订单关闭(审核不通过)，`6`=订单关闭，`7`=退款待审核，`8`=退款审核驳回 |
| Photo | string | 活动头图地址 |

### 响应示例

```json
{
  "Code": 0,
  "Message": "成功",
  "Data": [
    {
      "MallID": 1001,
      "PromotionID": 5001,
      "PromotionName": "夏日亲子活动",
      "PayType": 2,
      "PayBonus": 0,
      "PayAmount": 99.00,
      "SignStatus": 1,
      "OrderStatus": 3,
      "Photo": "https://example.com/img/5001.jpg"
    }
  ]
}
```