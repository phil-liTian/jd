# 优惠活动列表接口

## 接口信息

- **接口路径**: `api/hui/Promotion/GetList?_type=3`
- **请求方式**: POST
- **调用位置**: `custom/新天地V3/extra/apis/promotion.js` → `getPromotionList`

## 请求参数

| 参数名 | 类型 | 必填 | 说明 |
|--------|------|------|------|
| Type | number | 否 | 1=活动 / 2=优惠 |
| CategoryID | number | 否 | 一级分类ID，-1 表示全部 |
| SubCategoryID | number | 否 | 二级分类ID（scid），null 表示不筛选 |
| pageIndex | number | 否 | 页码，默认 1 |
| pageSize | number | 否 | 每页条数，默认 10 |
| orderField | number | 否 | 排序字段，默认 6 |
| timeType | number | 否 | 时间类型，默认 0 |
| dataType | number | 否 | 数据类型，默认 0 |
| shopID | number | 否 | 店铺ID，默认 null |

## 响应数据

### 返回结构

```typescript
{
  d: {
    PromotionModelList: PromotionItem[]  // 优惠/活动列表
  }
}
```

### 优惠项字段 (PromotionItem)

| 字段 | 类型 | 说明 |
|------|------|------|
| ID | number | 优惠ID |
| Name | string | 优惠名称 |
| Photo | string | 优惠图片 |
| PayBonus | number | 支付积分 |
| PayAmount | number | 支付金额 |
| CategoryID | number | 所属一级分类ID |
| SubCategoryID | number | 所属二级分类ID |
| StartTime | string | 开始时间 |
| EndTime | string | 结束时间 |
| Status | number | 状态 |

## 使用示例

```js
import { getPromotionList } from './apis/promotion'

// 拉取全部分类的优惠列表
getPromotionList({
  Type: 2,
  CategoryID: -1,
  pageIndex: 1,
  pageSize: 10,
}).then(res => {
  const list = (res && res.d && res.d.PromotionModelList) || []
  // list 为 PromotionItem[] 数组
})

// 按一级分类 + 二级分类筛选
getPromotionList({
  Type: 2,
  CategoryID: 338,       // 一级分类ID
  SubCategoryID: 339,     // 二级分类ID（可选）
  pageIndex: 1,
  pageSize: 10,
}).then(res => {
  const list = (res && res.d && res.d.PromotionModelList) || []
})
```

## 配置中心分类ID格式

在 `home-member-zone` 组件中，配置中心 `promotionCategoryId` 支持**二级分类**，格式为 `一级分类|二级分类`（如 `338|339`），与 `newsCategoryIds` 模式一致。

### 配置解析规则

```js
// 配置中心原始值：promotionCategoryIdOffice = "338|339"
const rawPromo = cfg[promoKeyMap[tabType]] || cfg.promotionCategoryId || ''
const [promoCid, promoScid] = rawPromo.split('|').map(s => (s || '').trim())
// promoCid = "338"  → 一级分类ID
// promoScid = "339" → 二级分类ID（可选，为空则不传）
```

### 接口调用

```js
getPromotionList({
  Type: 2,
  CategoryID: Number(promoCid) || -1,
  SubCategoryID: promoScid ? Number(promoScid) : null,  // 二级分类
  pageIndex: 1,
  pageSize: PAGE_SIZE,
})
```

### 「更多」跳转链接

```js
// 跳转到优惠券列表页，携带 cateID 和 scid
const cateID = promoCid && promoCid !== '-1' ? `cateID=${promoCid}` : ''
const scidParam = promoScid ? `&scid=${promoScid}` : ''
goRoutePage(`a/hui/${mallId}/promotion/list?t=2&${cateID}${scidParam}`)
```

> **目标页面**: `Mall/views/promotion/list/list.js` 通过 `this.options.cateID` 和 `this.options.subCateID` 接收参数。

## 香港置地V2 活动首页专属列表

- 请求：`POST api/hui/Promotion/GetxgzdList`
- 调用页面：`custom/香港置地V2/views/promotion/index/index.js` 的 `getCurrentData`。
- 请求参数与原 `Promotion/GetList` 保持一致，包含 `ActSelLabel` 标签筛选。
- `ActSelLabel` 无值时，响应 `d` 新增 `ActSelLabelOptions: string[]`，与 `PromotionModelList` 同层。
- 首页使用该字段生成分类标签，并保留“所有”入口；筛选响应未返回该字段时保留已有选项。未获取该字段前仍用配置中心 `cateList` 兜底。

## 相关页面

- **优惠列表页**: `/views/promotion/list/list` (路由: `a/hui/{mallId}/promotion/list?t=2`)
- **优惠首页**: `/views/promotion/index/index` (路由: `a/hui/{mallId}/promotion/index?t=2`)
- **使用组件**: `home-member-zone` → `coupon-item` 子组件
