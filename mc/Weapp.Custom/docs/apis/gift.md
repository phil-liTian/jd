# 积分换礼接口

## 接口信息

- **接口路径**: `api/gift/giftmanager/GetGiftInfoList`
- **请求方式**: POST
- **调用位置**: `custom/新天地V3/extra/apis/gift.js` → `getGiftInfoList`

## 请求参数

| 参数名 | 类型 | 必填 | 说明 |
|--------|------|------|------|
| pi | number | 否 | 页码 (pageIndex)，默认 1 |
| ps | number | 否 | 每页数量 (pageSize)，默认 10 |
| cid | number | 否 | 分类ID (GiftCategoryID)，0 表示全部分类 |
| bs | string | 否 | 搜索关键词 (keyword) |

## 响应数据

### 返回结构

```typescript
{
  d: GiftItem[]  // 商品列表
}
```

### 商品项字段 (GiftItem)

| 字段 | 类型 | 说明 |
|------|------|------|
| id | number | 商品ID |
| n | string | 商品名称 |
| p | string | 商品图片地址（大图） |
| tn | string | 缩略图地址 |
| b | number | 积分值（Bonus） |
| sc | number | 库存数量 |
| ec | number | 已兑换数量 |
| rc | number | 剩余库存 |
| mcc | number | 最大兑换次数 |
| iht | boolean | 是否热卖 |
| OrderRank | number | 排序权重 |
| GiftCategoryID | number | 分类ID |
| OnlineTime | string | 上线时间 |
| OfflineTime | string | 下线时间 |
| IsNeedCard | boolean | 是否需要会员卡 |
| MPPrice | number | 市场价（元） |
| IsMPGiftUseNow | boolean | 是否支持即时兑换 |
| Status | number | 状态：1=上架 |
| Labels | array | 标签列表 |
| MallCardTypeList | array | 适用卡级列表 |
| ExchangeStartTime | string | 兑换开始时间 |
| ExchangeEndTime | string | 兑换结束时间 |

### MallCardTypeList 子项

| 字段 | 类型 | 说明 |
|------|------|------|
| ID | number | 卡级ID |
| Name | string | 卡级名称 |
| IsVipCard | boolean | 是否VIP卡 |

## 使用示例

```js
import { getGiftInfoList } from './apis/gift'

// 拉取全部分类的积分商品
getGiftInfoList({
  pi: 1,
  ps: 10,
  cid: 0,
}).then(res => {
  const list = res.d || []
  // list 为 GiftItem[] 数组
})
```

## 数据归一化

### home-member-zone 组件

将原始接口数据归一化为 `points-item` 子组件期望的字段：

```js
{
  id: item.id,           // 商品ID
  image: item.p || item.tn,  // 图片（优先大图）
  title: item.n,         // 商品名称
  points: item.b,        // 积分值
  path: `a/gift/{mallId}/detail?gid=${item.id}`  // 详情页跳转路径
}
```

### 会员中心 center 页 → points-list 组件

调用位置：`custom/新天地V3/views/memberRights/center/index.js`

`points-list` 组件期望字段：`{ id, name, image, pointsText, enough, tagName, tagLocked }`

**核心机制**：调用 `getGiftInfoList` 时**已登录用户传 `ce: true`**，后端按 `getMallCard.Bonus` 过滤，只返回能兑换的商品；前端 `enough` 恒为 `true`，不需要再读 `getMallCard.Bonus`。

```js
// normalizePointsGood(item)
// - 后端 ce=true 时返回的 item 全部可兑换，enough 直接写 true
// - 未传 ce（未登录）也保持 true，由详情页二次校验
const normalizePointsGood = (item = {}) => {
  const points = Number(item.b) || 0
  return {
    id: item.id || '',
    name: item.n || item.Name || '',
    image: item.tn || item.p || '',
    pointsText: points ? `${points.toLocaleString('en-US')}积分` : '0积分',
    points,                       // 保留原始数值
    enough: true,                 // 后端 ce=true 已过滤；未传 ce 时交给详情页校验
    tagName: '',                  // 卡级专享标签文案
    tagLocked: false,             // 标签是否带锁标（卡级不足时显示）
  }
}

// 调用方：已登录时透传 ce=true
this._loadPointsGoods('0', common.isLogin())
// → getGiftInfoList({ pi: 1, ps: 10, cid: 0, bs: '', ce: true | undefined })
```

**字段映射表**

| points-list 字段 | 原始 GiftItem 字段 | 备注 |
|-----------------|-------------------|------|
| id | id | 商品 ID |
| name | n ｜ Name | 商品名称 |
| image | tn ｜ p | 缩略图优先，无则用大图 |
| pointsText | b | 格式 `${n.toLocaleString('en-US')}积分` |
| points | b | 数值（用于展示） |
| enough | — | **恒为 `true`**（后端 `ce=true` 已过滤；未传 `ce` 时由详情页校验） |
| tagName | — | 预留，由 MallCardTypeList 派生（待接入） |
| tagLocked | — | 预留：当前卡级不在 MallCardTypeList 时为 true |

> **`enough` 走后端过滤**：详细原理见 `docs/apis/api-docs.md` §1.1.1「会员积分兑换列表 — `ce` 参数用法」。本场景下 `getMallCard` 仍由 `initCardLevels` 用于取 `CardLevel`，不再为列表 `enough` 服务。

## 相关页面

- **积分换礼列表页**: `/views/gift/index/index` (路由: `a/gift/{mallId}`)
- **积分换礼详情页**: `/views/gift/detail/detail` (路由: `a/gift/{mallId}/detail?gid=xxx`)
- **使用组件**: `home-member-zone` → `points-item` 子组件
- **会员中心积分 Tab**: `custom/新天地V3/views/memberRights/center/index` → `points-list` 组件