# 新天地V3 接口文档

> **Base URL：** `https://mp-t.mallcoo.cn`
> **请求方式：** POST
> **通用响应格式：**
> ```json
> { "m": 1, "d": { ... } }
> ```
> 成功判断：`res.m === 1`，取数：`res.d`

---

## 一、会员卡

### 1.1 获取会员卡信息

| 属性 | 值 |
|------|-----|
| 函数名 | `getMallCard` |
| URL | `api/user/MallCard/Get` |
| 用途 | 获取当前登录用户的会员卡详细信息，包含卡级、积分、头像等 |

**请求参数**

无额外参数，`mallID` 与用户 token 由请求拦截器自动注入。

**响应数据** `res.d`

| 字段 | 类型 | 说明 |
|------|------|------|
| ID | Long | 会员卡记录 ID |
| RefID | String | 关联 ID |
| MallID | Integer | 商场 ID |
| UID | Long | 用户 ID |
| CardTypeID | Integer | 卡类型 ID |
| CardLevel | Integer | 卡级数值（1=银卡 / 2=金卡 / 3=白金卡 / 4=黑金卡） |
| CardTitle | String | 卡级名称，如 `金卡` |
| CardTitleUP | String | 下一卡级名称，如 `星空卡` |
| CardCode | String | 卡类型编码 |
| CardNo | String | 会员卡号 |
| Mobile | String | 手机号（加密） |
| Bonus | Float | 可用积分 |
| CacheBonus | Float | 缓存积分 |
| TotalBonus | Float | 累计积分 |
| TotalConsume | Float | 累计消费金额 |
| QrCode | String | 二维码内容 |
| BarCode | String | 条形码内容 |
| CardPhoto | String | 会员卡图片路径 |
| Status | Integer | 卡状态：1=正常 |
| UserName | String | 用户昵称（加密，显示前需解密） |
| Gender | Integer | 性别：0=未知 / 1=男 / 2=女 |
| Age | Integer | 年龄 |
| Birthday | String | 生日，格式 `yyyy/MM/dd HH:mm:ss` |
| IDNum | String | 身份证号（加密） |
| ProvinceID | Integer | 省份 ID |
| CityID | Integer | 城市 ID |
| DistrictsID | Integer | 区县 ID |
| Address | String | 地址 |
| IsNeedPwd | Boolean | 是否需要密码 |
| IsBindCard | Boolean | 是否已绑卡 |
| IsCardAutoUpgrade | Boolean | 是否自动升级 |
| IsPostal | Boolean | 是否邮政卡 |
| RefreshTime | Integer | 刷新间隔（秒），0=不刷新 |
| IsCodeCustom | Integer | 是否自定义码：0=否 / 1=是 |
| SyncState | Integer | 同步状态 |
| SyncErrCode | Integer | 同步错误码 |
| BusinessSourceID | Integer | 业务来源 ID |
| BusinessSourceData | String | 业务来源附加数据 |
| DataSource | Integer | 数据来源 |
| SourceMallID | Integer | 来源商场 ID |
| ApplyTime | String | 开卡时间，格式 `yyyy/MM/dd HH:mm:ss` |
| CreateTime | String | 记录创建时间，格式 `yyyy/MM/dd HH:mm:ss` |
| BISyncTime | String | BI 同步时间 |
| UpdateBonus | Float | 升级所需积分增量 |
| CardDegreedeBonus | Float | 降级保级积分 |
| ChildrenCount | Integer | 子女数量 |
| Business | String | 行业 |

**响应示例**

```json
{
  "m": 1,
  "d": {
    "ID": 3237793,
    "MallID": 10232,
    "UID": 4923662,
    "CardTypeID": 2056,
    "CardLevel": 2,
    "CardTitle": "金卡",
    "CardTitleUP": "星空卡",
    "Bonus": 0.0,
    "CardNo": "20260000011141",
    "QrCode": "vic1329691194",
    "BarCode": "vic1329691194",
    "CardPhoto": "sp_mall/8b/bc/n0/05-e589-4144-8978-91a80910694c.png",
    "Status": 1,
    "UserName": "RNfMqQXY/VeE7T37cU8JAg==",
    "Gender": 1,
    "Birthday": "1985/01/01 08:00:00",
    "IsCardAutoUpgrade": true,
    "ApplyTime": "2026/07/14 19:46:34",
    "CreateTime": "2026/07/14 19:46:34"
  }
}
```

**组件使用**

```javascript
import { getMallCard } from '../../extra/apis/user/index'

getMallCard().then(res => {
  const card = (res && res.d) || {}
  // card.CardLevel  → 卡级数值（用于主题匹配）
  // card.CardTitle  → 卡级名称，如「金卡」
  // card.UserName   → 昵称（加密）
  // card.Bonus      → 可用积分
  // card.CardPhoto  → 卡面图
})
```

> **注意：** `UserName`、`Mobile`、`IDNum` 字段为加密字段，直接展示时需经后端或 SDK 解密。
> `CardLevel` 数值与配置中心 `memberCardBgMap[].cardLevel` select value 一致：1=银卡 / 2=金卡 / 3=白金卡 / 4=黑金卡。

### 1.1.1 会员积分兑换列表 — `ce` 参数用法

`getGiftInfoList` 支持 `ce: true` 参数，**后端会按 `getMallCard.Bonus` 过滤，只返回当前用户能兑换的积分商品**。
因此会员中心 `points-list` 组件的「可兑换」状态不需要前端再算，`enough` 直接写 `true` 即可。

**调用位置**：`custom/新天地V3/views/memberRights/center/index.js` → `onLoad` / `_loadPointsGoods`

**调用方式**：

```js
import { getGiftInfoList } from '../../extra/apis/gift'
import common from '.../utils/common' // 提供 isLogin()

// 已登录用户传 ce=true 让后端过滤可兑换商品；未登录不传 ce
this._loadPointsGoods('0', common.isLogin())
// → getGiftInfoList({ pi: 1, ps: 10, cid: 0, bs: '', ce: true | undefined })
```

**前端归一化**（`enough` 一律 `true`）：

```js
const normalizePointsGood = (item = {}) => {
  const points = Number(item.b) || 0
  return {
    id: item.id,
    name: item.n || item.Name,
    image: item.tn || item.p,
    pointsText: points ? `${points.toLocaleString('en-US')}积分` : '0积分',
    points,
    enough: true, // 后端 ce=true 已过滤；未传 ce 时交给详情页校验
  }
}
```

> **职责划分**：
> - 列表页：`enough` 恒为 `true`，按钮始终展示「立即兑换」
> - 详情页（`right-item-poster`）：拿到 `getMallCard.Bonus` 后做最终兑换校验
>
> 因此本场景下**不再需要在列表页拉 `getMallCard.Bonus`**——`getMallCard` 仍由 `initCardLevels` 用于取 `CardLevel`。
