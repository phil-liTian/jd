# API Documentation

## 恒隆

---
### 分页查询优惠券列表

> BASIC

**Path:** m.mallcoo.cn/api/customv3/HL/GetCoupons

**Method:** POST

**Desc:**

分页查询优惠券列表


> REQUEST

**Headers:**

| name | value | required | desc |
| ------------ | ------------ | ------------ | ------------ |
| Content-Type | application/json | NO |  |

**Request Body:**

| name | type | desc |
| ------------ | ------------ | ------------ |
| MallID | long | 商场ID |
| mobileNumber | string | 手机号（不带国家代码） |
| couponModelType | string | 优惠券类型：1-代金券 2-折扣券 3-礼品兑换券 4-停车券 5-第三方礼品券 |
| couponModelName | string | 优惠券模板名称（模糊匹配） |
| pageIndex | int | 页码，默认1 |
| pageSize | int | 每页条数，默认10 |

**Request Demo:**

```json
{
  "MallID": 0,
  "mobileNumber": "",
  "couponModelType": "",
  "couponModelName": "",
  "pageIndex": 0,
  "pageSize": 0
}
```

> RESPONSE

**Body:**

| name | type | desc |
| ------------ | ------------ | ------------ |

**Response Demo:**

```json
{}
```
