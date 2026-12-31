# 新天地V3 会员权益模块接口文档

> **文件来源：** `src/api/xtd3-rights-api.js` 
> **Base URL 环境变量：** `https://mp-t.mallcoo.cn/api/customv3`
> **请求方式：** 全部 POST
> **通用响应格式：**
> ```json
> {
>   "m": 1,
>   "d": {
>     "bizCode": 1,
>     "msg": "",
>     "data": {}
>   }
> }
> ```
> 成功判断：`res.d && res.d.bizCode === 1`，取数：`res.d.data`

---

## 一、权益分类（Xtd3RightsCategory）

### 1.1 分类列表

| 属性 | 值 |
|------|-----|
| 函数名 | `queryCategoryList` |
| URL | `/Xtd3RightsCategory/QueryList` |
| 用途 | 获取当前商场的权益分类列表（不分页） |

**请求参数**

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| —    | —    | —    | 无额外参数，`mallID` 由请求拦截器自动注入 |

**响应数据** `res.d.data`

| 字段 | 类型 | 说明 |
|------|------|------|
| list | Array | 分类列表 |
| list[].id | Long | 分类 ID |
| list[].name | String | 分类名称 |
| list[].icon | String | 分类 icon 图片地址 |
| list[].sort | Integer | 排序（数字越小越靠前） |
| list[].status | Integer | 状态：1 启用 / 0 停用 |

---

### 1.2 新增 / 编辑分类

| 属性 | 值 |
|------|-----|
| 函数名 | `saveCategory` |
| URL | `/Xtd3RightsCategory/Save` |
| 用途 | 新增或编辑权益分类（id=0 时为新增） |

**请求参数**

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| id | Long | 编辑时必填 | 分类 ID，新增时传 `0` |
| name | String | 是 | 分类名称，最多 20 字 |
| icon | String | 否 | icon 图片地址 |
| sort | Integer | 否 | 排序权重，默认 `0` |
| status | Integer | 是 | 状态：1 启用 / 0 停用 |

**响应数据**

`res.d.data` 为空，以 `bizCode === 1` 判断成功。

---

### 1.3 分类启用 / 停用

| 属性 | 值 |
|------|-----|
| 函数名 | `changeCategoryStatus` |
| URL | `/Xtd3RightsCategory/ChangeStatus` |
| 用途 | 切换分类状态 |

**请求参数**

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| ID | Long | 是 | 分类 ID |
| Status | Integer | 是 | 目标状态：1 启用 / 0 停用 |

---

### 1.4 分类删除

| 属性 | 值 |
|------|-----|
| 函数名 | `deleteCategory` |
| URL | `/Xtd3RightsCategory/Delete` |
| 用途 | 软删除权益分类 |

**请求参数**

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| ID | Long | 是 | 分类 ID |

---

## 二、会员权益主表（Xtd3Rights）

### 2.1 权益分页查询

| 属性 | 值 |
|------|-----|
| 函数名 | `queryRightsPage` |
| URL | `/Xtd3Rights/QueryPage` |
| 用途 | 分页查询权益列表，支持多条件筛选 |

**请求参数**

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| PageIndex | Integer | 是 | 页码，从 1 开始 |
| PageSize | Integer | 是 | 每页条数，默认 20 |
| Name | String | 否 | 权益名称（模糊匹配） |
| Status | Integer | 否 | 状态筛选：1 启用 / 0 停用 |
| DisplayType | Integer | 否 | 展示期限：1 长期 / 2 时间段 |
| CardLevelID | String | 否 | 卡级 ID 筛选 |
| CategoryID | Long | 否 | 分类 ID 筛选 |

**响应数据** `res.d.data`

| 字段 | 类型 | 说明 |
|------|------|------|
| total | Integer | 总条数 |
| list | Array | 权益列表 |
| list[].id | Long | 权益 ID |
| list[].name | String | 权益名称 |
| list[].categoryName | String | 所属分类名称 |
| list[].type | Integer | 类型：1 海报 / 2 月月领券 / 3 积分换礼 |
| list[].status | Integer | 状态：1 启用 / 0 停用 |
| list[].displayType | Integer | 展示期限：1 长期 / 2 时间段 |
| list[].startTime | String | 起始时间（displayType=2 时有值） |
| list[].endTime | String | 结束时间（displayType=2 时有值） |
| list[].cardLevels | Array\<String\> | 适用卡级 ID 列表 |
| list[].weight | Integer | 权重（越大越靠前） |

---

### 2.2 新增 / 编辑权益

| 属性 | 值 |
|------|-----|
| 函数名 | `saveRights` |
| URL | `/Xtd3Rights/Save` |
| 用途 | 新增或编辑权益（含卡级图片、优惠、礼品、背景图等子数据） |

**请求参数**

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| ID | Long | 编辑时必填 | 权益 ID，新增传 `0` |
| Name | String | 是 | 权益名称，最多 30 字 |
| Status | Integer | 是 | 状态：1 启用 / 0 停用 |
| DisplayType | Integer | 是 | 展示期限：1 长期 / 2 时间段 |
| StartTime | String | DisplayType=2 时必填 | 起始时间，格式 `yyyy-MM-dd HH:mm:ss` |
| EndTime | String | DisplayType=2 时必填 | 结束时间，格式 `yyyy-MM-dd HH:mm:ss` |
| Weight | Integer | 是 | 权重，默认 0 |
| Type | Integer | 是 | 类型：1 海报 / 2 月月领券 / 3 积分换礼 |
| CategoryID | Long | 是 | 所属分类 ID |
| RedirectUrl | String | Type=1 时有值 | 跳转地址 |
| CardLevels | Array | Type=1 时必填 | 卡级图片列表（见下表） |
| MemberPromotions | Array | Type=2 时必填 | 会员优惠列表（见下表） |
| Gifts | Array | Type=3 时必填 | 礼品列表（见下表） |
| Backgrounds | Array | Type=2/3 时必填 | 背景图列表（见下表） |
| AdImage | String | Type=3 时有值 | 广告图（单张） |
| AdRedirectUrl | String | Type=3 时有值 | 广告跳转地址 |

**CardLevels 子项（Type=1）**

| 字段 | 类型 | 说明 |
|------|------|------|
| CardLevelID | String | 卡级 ID |
| Image | String | 该卡级对应的权益图片地址（建议尺寸 694×336） |

**MemberPromotions 子项（Type=2）**

| 字段 | 类型 | 说明 |
|------|------|------|
| PromotionID | Long | 会员优惠 ID |
| PromotionName | String | 会员优惠名称 |
| Images | Array | 各卡级对应的优惠图片，结构同 CardLevels |

**Gifts 子项（Type=3）**

| 字段 | 类型 | 说明 |
|------|------|------|
| GiftID | Long | 礼品 ID |
| GiftName | String | 礼品名称 |

**Backgrounds 子项（Type=2/3）**

| 字段 | 类型 | 说明 |
|------|------|------|
| CardLevelID | String | 卡级 ID |
| Image | String | 该卡级对应的背景图地址（建议尺寸 716×832） |

> **注意：** 统一图模式时，前端将 `CommonImage` / `CommonBackground` 展开到每个卡级的 `Image` 字段后再提交，接口始终接收按卡级展开后的列表。

---

### 2.3 权益启用 / 停用

| 属性 | 值 |
|------|-----|
| 函数名 | `changeRightsStatus` |
| URL | `/Xtd3Rights/ChangeStatus` |
| 用途 | 切换权益状态 |

**请求参数**

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| ID | Long | 是 | 权益 ID |
| Status | Integer | 是 | 目标状态：1 启用 / 0 停用 |

---

### 2.4 权益详情（编辑回显）

| 属性 | 值 |
|------|-----|
| 函数名 | `getRights` |
| URL | `/Xtd3Rights/Get` |
| 用途 | 编辑页加载时回显权益完整数据 |

**请求参数**

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| ID | Long | 是 | 权益 ID |

**响应数据** `res.d.data`

| 字段 | 类型 | 说明 |
|------|------|------|
| id | Long | 权益 ID |
| name | String | 权益名称 |
| status | Integer | 状态 |
| displayType | Integer | 展示期限类型 |
| startTime | String | 起始时间 |
| endTime | String | 结束时间 |
| weight | Integer | 权重 |
| type | Integer | 权益类型 |
| redirectUrl | String | 跳转地址（Type=1） |
| categoryID | Long | 所属分类 ID |
| cardLevels | Array | 卡级图片列表 |
| cardLevels[].cardLevelID | String | 卡级 ID |
| cardLevels[].image | String | 该卡级权益图片地址 |
| memberPromotions | Array | 会员优惠列表（Type=2） |
| memberPromotions[].promotionID | Long | 优惠 ID |
| memberPromotions[].promotionName | String | 优惠名称 |
| memberPromotions[].images | Array | 各卡级图片，字段同 cardLevels |
| gifts | Array | 礼品列表（Type=3） |
| gifts[].giftID | Long | 礼品 ID |
| gifts[].giftName | String | 礼品名称 |
| backgrounds | Array | 背景图列表（Type=2/3） |
| backgrounds[].cardLevelID | String | 卡级 ID |
| backgrounds[].image | String | 该卡级背景图地址 |
| adImage | String | 广告图（Type=3） |
| adRedirectUrl | String | 广告跳转地址（Type=3） |

---

## 三、卡级背景图全局配置（Xtd3CardLevelBg）

### 3.1 全局配置回显

| 属性 | 值 |
|------|-----|
| 函数名 | `getCardLevelBg` |
| URL | `/Xtd3CardLevelBg/Get` |
| 用途 | 全局配置页加载时获取所有卡级的背景图 |

**请求参数**

无额外参数，`mallID` 由请求拦截器自动注入。

**响应数据** `res.d.data`

| 字段 | 类型 | 说明 |
|------|------|------|
| list | Array | 卡级背景图配置列表 |
| list[].cardLevelID | String | 卡级 ID |
| list[].cardLevelName | String | 卡级名称 |
| list[].backgroundImage | String | 背景图地址（建议宽度 750px） |

---

### 3.2 保存卡级背景图配置

| 属性 | 值 |
|------|-----|
| 函数名 | `saveCardLevelBg` |
| URL | `/Xtd3CardLevelBg/Save` |
| 用途 | 一键保存所有卡级的背景图配置 |

**请求参数**

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| List | Array | 是 | 卡级背景图列表 |
| List[].CardLevelID | String | 是 | 卡级 ID |
| List[].BackgroundImage | String | 否 | 背景图地址，可为 `null` |

---

## 四、系统公共接口（来自 common.js）

以下接口在权益模块页面中使用，由系统公共 API 提供，非本模块维护。

### 4.1 获取卡级列表

| 属性 | 值 |
|------|-----|
| 函数名 | `getMemberCardConfig`（来自 `@/api/common`） |
| URL | `/Common/GetMemberCardConfig` |
| 用途 | 获取当前商场的会员卡级列表，用于适用卡级选择和图片配置 |

**响应数据** `res.d.data`（Array）

| 字段 | 类型 | 说明 |
|------|------|------|
| Code | String | 卡级 ID |
| Title | String | 卡级显示名称 |

---

## 五、图片规格汇总

| 用途 | 建议尺寸 | 说明 |
|------|---------|------|
| 分类 Icon | 100 × 100 px | 等比方形 |
| 权益图片（Type=1） | 694 × 336 px | 卡级权益图，按卡级或统一图 |
| 优惠图片（Type=2） | 154 × 244 px | 会员优惠卡片图 |
| 背景图（Type=2/3） | 716 × 832 px | 权益详情页背景，按卡级或统一图 |
| 全局卡级背景图 | 宽 750 px，高不限 | 小程序卡级 hero 背景图 |
| 广告图（Type=3） | — | 积分换礼广告图，单张 |
