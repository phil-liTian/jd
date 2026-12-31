# GetMarketList 接口对接文档

## 基本信息

| 项目 | 说明 |
|------|------|
| 接口名称 | 查询开启了适用范围的有效活动优惠数据 |
| 请求路径 | `/Market/GetMarketList` |
| 请求方式 | POST |
| Content-Type | application/json |

---

## 入参说明

**请求体：`GetMarketRequest`**

| 字段名 | 类型 | 必填 | 说明 |
|--------|------|------|------|
| MallID | long | 是 | 商场ID，必须 > 0 |
| MarketType | int | 是 | 促销类型：`1`=活动，`2`=优惠，范围 [1,2] |
| Name | string | 否 | 名称（模糊匹配） |
| ShopIdList | List\<long\> | 否 | 商户ID集合，不传则查询全部 |
| PageIndex | int | 否 | 页码，默认 `1` |
| PageSize | int | 否 | 每页条数，默认 `10` |

**请求示例：**
```json
{
  "MallID": 1001,
  "MarketType": 1,
  "Name": "",
  "ShopIdList": [2001, 2002],
  "PageIndex": 1,
  "PageSize": 10
}
```

---

## 出参说明

**响应体：`MarketResponse`（继承自 `ResponseModel<MarketModelItem>`）**

| 字段名 | 类型 | 说明 |
|--------|------|------|
| m（Code） | int | 状态码：`1`=成功，其他=失败 |
| e（Message） | string | 错误信息，成功时为空 |
| d（Data） | MarketModelItem | 业务数据 |

**MarketModelItem 说明：**

| 字段名 | 类型 | 说明 |
|--------|------|------|
| TotalCount | long | 总记录数量 |
| MarketModels | List\<MarketModel\> | 促销活动列表 |

**MarketModel 说明：**

| 字段名 | 类型 | 说明 |
|--------|------|------|
| ActType | int | 促销活动类型：`1`=活动，`2`=优惠，`3`=团购 |
| ActID | long | 促销活动ID |
| ActStatus | int | 状态：`1`=未开始，`2`=进行中 |
| Name | string | 活动名称 |
| PayType | int | 支付类型：`0`=免费，`1`=积分，`2`=金额，`3`=混合 |
| Amount | double | 金额 |
| Bonus | double | 积分 |
| StartTime | string | 开始时间 |
| EndTime | string | 结束时间 |
| Url | string | 活动详情地址 |
| Photo | string | 活动图片地址 |

**响应示例：**
```json
{
  "m": 1,
  "e": "",
  "d": {
    "TotalCount": 2,
    "MarketModels": [
      {
        "ActType": 1,
        "ActID": 10001,
        "ActStatus": 2,
        "Name": "夏季购物节",
        "PayType": 0,
        "Amount": 0,
        "Bonus": 0,
        "StartTime": "2026-06-01 00:00:00",
        "EndTime": "2026-06-30 23:59:59",
        "Url": "http://example.com/act/10001",
        "Photo": "http://example.com/img/10001.jpg"
      }
    ]
  }
}
```

---

## 参数校验规则

- `MallID` 必须 > 0，否则返回参数错误
- `MarketType` 必须为 1 或 2，否则返回参数错误
- 参数错误时 `m`（Code）返回参数错误枚举值，`e`（Message）返回对应错误描述