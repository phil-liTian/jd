# 香港置地优惠：C 端接口对接文档

更新日期：2026-10-30。

本次涉及两处：原优惠详情增加筛选标签；新增当前登录会员认证状态查询。使用现有优惠 API 域名和网关前缀，Content-Type 为 `application/json`。下面路径为 Controller 路径，拼接方式与现有优惠接口相同；若现有请求包含 `/api/hui` 前缀，新接口也沿用该前缀。

代码已推送至 Mallcoo.PromotionV1 的 `develop_new`，尚未确认部署和真实认证服务联调。本文描述当前代码契约。

## 1. 优惠详情：新增筛选标签

### 地址与请求

继续使用当前已对接的接口，无需切换：

| 方法 | 路径 | PromotionID 类型 |
| --- | --- | --- |
| POST | `/Promotion/Get` | 原有数值优惠 ID |
| POST | `/Promotion/GetDetail` | 原有加密优惠 ID 字符串 |

`/Promotion/Get` 请求示例：

```json
{
  "MallID": 10008,
  "PromotionID": 123456,
  "UserToken": "当前会员Token"
}
```

请求字段与原接口一致；详情的 `UserToken` 仍为原有可选参数。不要将普通数值 ID 直接传给要求加密 ID 的 `/Promotion/GetDetail`。

### 新增返回字段

在原响应的 `d` 下增加 `PromotionFilterList`，原有字段不变。下面仅展示相关字段，实际响应仍包含其他原有详情字段：

```json
{
  "m": 1,
  "d": {
    "PromotionFilterList": [
      { "Title": "办公专享", "ExternalCode": "OFFICE", "Sort": 3 },
      { "Title": "公寓专享", "ExternalCode": "APARTMENT", "Sort": 2 },
      { "Title": "精选优惠", "ExternalCode": "", "Sort": 1 }
    ]
  }
}
```

| 字段 | 类型 | 含义 |
| --- | --- | --- |
| `d.PromotionFilterList` | array | 优惠筛选标签；无配置返回 `[]` |
| `Title` | string | 展示名称，后台最多 10 字 |
| `ExternalCode` | string | 身份映射编号；非必填，后台最多 20 字 |
| `Sort` | integer | 排序值，返回列表已经按该值降序排列 |

- 所有商场都输出此字段，其他商场及历史优惠无配置时返回 `[]`。
- 最多配置 10 个标签，重复外部编号允许，空编号保留。
- 以 `ExternalCode` 映射身份，不以 `Title` 判断。名称可由运营修改。
- 此字段与原特殊标签、活动筛选标签独立，不替换原有字段。
- 详情接口仅返回配置，不查询当前会员认证状态。

## 2. 新增：查询当前会员认证状态

### 地址

`POST /Promotion/GetxgzdIdentityStatus`

需要登录，沿用现有 `UserToken` 鉴权。C 端调用优惠 API，由优惠后端访问认证 service；C 端不直接请求 `/zhongHuan/identity/getStatus`。

### 请求

```json
{
  "MallID": 10008,
  "UserToken": "当前会员Token"
}
```

| 字段 | 类型 | 必填 | 说明 |
| --- | --- | --- | --- |
| `MallID` | integer（Int64） | 是 | 当前商场 ID，必须大于 0 |
| `UserToken` | string | 是 | 当前登录会员 Token，沿用现有登录流程 |

不需要传优惠 ID、券 ID、标签编号、手机号、员工 ID 或 `userId`。后端从登录态取得会员 UID，不使用客户端提供的会员 ID。

### 成功响应

```json
{
  "m": 1,
  "d": {
    "apartmentAuthenticated": false,
    "officeAuthenticated": true
  }
}
```

| 字段 | 类型 | 说明 |
| --- | --- | --- |
| `m` | integer | 沿用现有结果码，`1` 为成功 |
| `e` | string，可省略 | 沿用现有错误信息字段；成功默认值为 null，当前 JSON 配置会省略 null 字段 |
| `d.apartmentAuthenticated` | boolean | 是否已完成公寓住户认证 |
| `d.officeAuthenticated` | boolean | 是否已完成办公员工认证 |

成功时两个状态字段都存在，均为真正的布尔值。认证状态按 service 查询结果返回，包括两项都为 false 的情况。前端读取 `d.apartmentAuthenticated` 和 `d.officeAuthenticated`，**不是 `d.data`**；认证 service 内部的 `bizCode/msg/data` 包装不会继续返回给 C 端。

### 失败处理

| 情况 | C 端处理 |
| --- | --- |
| Token 缺失、失效 | 沿用现有登录错误处理 |
| 商场参数无效 | 沿用现有参数错误处理 |
| 认证服务业务失败、字段缺失或类型错误 | 按查询失败处理，可展示接口提示并允许重试 |
| HTTP 失败、超时、响应无法解析 | 交现有请求异常处理，不保证响应一定为 JSON |

只有请求成功、`m === 1`、两个状态字段类型均为 boolean 时，才使用认证结果。查询失败、缺字段和未认证是三种不同情况；不要用 `!!value` 或默认 `false` 将失败当成未认证，也不要在查询失败时继续放行领取。

## 3. C 端映射和交互

### 身份映射

| 标签 ExternalCode | 对应认证字段 | 含义 |
| --- | --- | --- |
| `OFFICE` | `officeAuthenticated` | 需要办公员工认证 |
| `APARTMENT` | `apartmentAuthenticated` | 需要公寓住户认证 |
| 空字符串或无编号 | 无 | 该标签不附加身份要求 |

两种编号同时存在时，需要两项认证均通过；同一编号出现多次只表示存在该项要求，不重复发起查询。非空编号由管理端后端校验，当前只支持上述两个编号。
