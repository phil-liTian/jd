# 新天地V3 会员权益 C 端接口明细

## 我的权益 GetMemberRights

获取当前用户（或指定卡级）在某商场下的全部会员权益，按分类聚合、按当前卡级过滤图片资源。

- **接口地址**：`POST /Xtd3MemberRights/GetMemberRights`
- **登录校验**：`ON_DEMAND`（登录/未登录均可访问；未登录时按默认卡级兜底返回）
- **Content-Type**：`application/json`

### 请求头

| Header | 说明 |
|--------|------|
| Token | 格式 `userToken,projectType`（逗号拼接）。未登录可不传，服务端 `userId` 视为 0。 |

### 请求参数

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| MallID | Long | 是 | 商场 ID（从 body 传，不从 header 取） |
| CardLevelID | String | 否 | 卡级编码 code；用户切换卡级时传，不传则用当前用户卡级；未登录用默认卡级 |

请求示例：

```json
{
  "MallID": 10232,
  "CardLevelID": "295"
}
```

### 响应结构

```json
{
  "m": 1,
  "d": {
    "currentCardLevel": { "id": "103", "name": "优享" },
    "cardLevels": [
      { "id": "103", "name": "优享" },
      { "id": "295", "name": "白银" }
    ],
    "selectedCardLevelBg": "当前卡级背景图",
    "categories": [
      {
        "id": 1,
        "name": "专属礼遇",
        "icon": "分类图标",
        "sort": 1,
        "rights": [
          {
            "id": 1001,
            "name": "生日礼",
            "type": 1,
            "image": "海报图片（694×336）",
            "promotions": null,
            "gifts": null,
            "background": null,
            "adImage": null,
            "adImageRedirectUrl": null,
            "redirectUrl": "https://...",
            "weight": 100,
            "displayType": 1,
            "startTime": null,
            "endTime": null
          },
          {
            "id": 1002,
            "name": "月月好券",
            "type": 2,
            "image": null,
            "promotions": [
              { "promotionID": "P1", "promotionName": "满减券", "image": "优惠图（154×244）" }
            ],
            "gifts": null,
            "background": "当前卡级背景图（716×832）",
            "adImage": null,
            "adImageRedirectUrl": null,
            "redirectUrl": null,
            "weight": 95,
            "displayType": 1,
            "startTime": null,
            "endTime": null
          },
          {
            "id": 1003,
            "name": "积分好礼",
            "type": 3,
            "image": null,
            "promotions": null,
            "gifts": [
              { "giftID": "G1", "giftName": "精品礼物", "image": "礼品图（154×244）" }
            ],
            "background": "当前卡级背景图（716×832）",
            "adImage": "广告图",
            "adImageRedirectUrl": "https://...",
            "redirectUrl": null,
            "weight": 90,
            "displayType": 2,
            "startTime": "2026-01-01 00:00:00",
            "endTime": "2026-12-31 23:59:59"
          }
        ]
      }
    ]
  }
}
```

### 字段说明

顶层 `d`：

| 字段 | 类型 | 说明 |
|------|------|------|
| currentCardLevel | Object | 当前生效卡级 `{id: code, name: 名称}`；游客（未登录且无卡级）返回 null |
| cardLevels | Array | 可切换的卡级列表 |
| selectedCardLevelBg | String | 当前卡级背景图（全局卡级背景图配置，非权益级别） |
| categories | Array | 分类列表，按 sort 升序，内含过滤后的权益 |

`categories[].rights[]`（按 weight 降序）：

| 字段 | 类型 | 适用类型 | 说明 |
|------|------|----------|------|
| id | Long | 全部 | 权益 ID |
| name | String | 全部 | 权益名称 |
| type | Integer | 全部 | 类型：1海报 2月月领券 3积分换礼 |
| image | String | Type=1 | 当前卡级下的权益大图（694×336），其他类型为 null |
| promotions | Array | Type=2 | 当前卡级下的优惠图列表，见下；Type=1/3 为 null |
| gifts | Array | Type=3 | 当前卡级下的礼品图列表，见下；Type=1/2 为 null |
| background | String | Type=2/3 | 当前卡级背景图（716×832）；未命中当前卡级为 null |
| adImage | String | Type=3 | 广告图（单张，不分卡级）；其他类型为 null |
| adImageRedirectUrl | String | Type=3 | 广告图跳转地址；其他类型为 null |
| redirectUrl | String | Type=1 | 跳转地址；其他类型为 null |
| weight | Integer | 全部 | 权重（降序排列） |
| displayType | Integer | 全部 | 展示期限：1长期 2时间段 |
| startTime / endTime | String | 全部 | 时间段类型下的起止时间（格式 `yyyy-MM-dd HH:mm:ss`），长期类型为 null |

`promotions[]`（Type=2）：

| 字段 | 类型 | 说明 |
|------|------|------|
| promotionID | String | 优惠 ID |
| promotionName | String | 优惠名称 |
| image | String | 当前卡级下该优惠的图片（154×244）；当前卡级无图时该优惠不返回 |

`gifts[]`（Type=3）：

| 字段 | 类型 | 说明 |
|------|------|------|
| giftID | String | 礼品 ID |
| giftName | String | 礼品名称 |
| image | String | 当前卡级下该礼品的图片（154×244）；当前卡级无图时该礼品不返回 |

### 卡级过滤规则

- 按 `CardLevelID`（= 会员卡字典 code）精确匹配权益的卡级关联并集：命中才返回该权益。
- Type=1：返回该卡级关联的 `image`。
- Type=2：`promotions` 只保留在当前卡级下配了图的优惠；`background` 取当前卡级的背景图。
- Type=3：`gifts` 只保留在当前卡级下配了图的礼品；`background` 取当前卡级的背景图；`adImage` / `adImageRedirectUrl` 为全局广告图（不分卡级）。

### 异常返回

| m | 说明 |
|---|------|
| 1 | 成功 |
| 2 | 参数异常（如 MallID 无卡级配置、卡级字典缺失）|
| 其他 | 登录态/权限相关，具体见 `e` 字段 |

---

## 卡级全局背景配置 GetCardLevelBgConfig

获取某商场下各卡级的全局背景图配置（由后台「卡级背景图全局配置」统一维护，与权益级别背景图无关）。

- **接口地址**：`POST /Xtd3MemberRights/GetCardLevelBgConfig`
- **登录校验**：`ON_DEMAND`（登录/未登录均可访问）
- **Content-Type**：`application/json`

### 请求参数

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| MallID | Long | 是 | 商场 ID |

请求示例：

```json
{
  "MallID": 10232
}
```

### 响应结构

```json
{
  "m": 1,
  "d": {
    "items": [
      { "cardLevelID": "103", "cardLevelName": "优享", "backgroundImage": "https://..." },
      { "cardLevelID": "295", "cardLevelName": "白银", "backgroundImage": "https://..." },
      { "cardLevelID": "296", "cardLevelName": "黄金", "backgroundImage": "https://..." }
    ]
  }
}
```

### 字段说明

`d.items[]`：

| 字段 | 类型 | 说明 |
|------|------|------|
| cardLevelID | String | 卡级编码（MemberCardConfig.code） |
| cardLevelName | String | 卡级名称（取自卡级字典 title）；字典中不存在时为 null |
| backgroundImage | String | 背景图地址；未配置时该卡级不出现在列表中 |

### 说明

- 返回的是后台「全局配置」中已配置背景图的卡级，未配置的卡级不返回。
- 此接口返回全量卡级背景，适用于前端切换卡级时预加载所有背景图，无需重复请求。
- `GetMemberRights` 中的 `selectedCardLevelBg` 仍是当前卡级的单张背景（两者数据源相同，均来自 `Xtd3CardLevelBg` 集合）。
