# Design Document

## 1. 技术架构

### 1.1 技术选型

- **小程序框架**:微信原生小程序(Component + Behavior)
- **配置中心**:V2 configList2(后端 customv3),前端 SPA 由配置后台维护
- **API 调用层**:既有 `custom/珠光集团/extra/apis/instance.js` 封装(内部走 `common.invokeAPI`)
- **配置读取**:`custom/定制通用文件夹/extra/apis/common.js` 的 `getCustomConfig({key})`
- **配置写入**(初始化):Node 脚本调用 **正式环境** `https://mp.mallcoo.cn/api/customv3/CustomPage/saveConfig`,携带用户提供的正式环境 Cookie,目标 **MallID = 11916**(珠光集团)

### 1.2 系统架构

```
┌────────────────────────────────────┐
│  配置后台 (V2 configList2)          │
│  key = zhuguangHomeConfig          │
│   ├─ Tab1 公共组件                  │
│   │    ├─ logoList (list)          │
│   │    └─ bgImage  (image)         │
│   └─ Tab2 活动组件                  │
│        └─ tabs (list)              │
└────────────────┬───────────────────┘
                 │ saveConfig (一次性初始化)
                 │ getConfig / getValue (前端读取)
                 ▼
┌────────────────────────────────────┐
│  小程序 (珠光集团)                   │
│  app.js / 首页 onLoad 触发            │
│  getCustomConfig({key})  ◄── 共享 Promise 缓存  │
│         │                          │
│   ┌─────┼─────┬─────────┐          │
│   ▼     ▼     ▼         ▼          │
│  switchMall memberCard activity    │
│  (logo)   (bg)        (tabs)       │
└────────────────────────────────────┘
```

### 1.3 技术依赖

- `getCustomConfig` 已在通用文件夹中,直接 import,**无需新增 API 文件**。
- `instance.js` 自带 `isSavePromise` 短期缓存机制,三个组件多次调用可共享一次请求。
- 取数 API 在珠光集团目录下需补齐 (复用其他商场 API 实现):
  - `apis/tuan.js` → `getTuanCategoryList`
  - `apis/promotion.js` → `getPromotionList`(参考 [`Mall/utils/page/initPageData.js`](Mall/utils/page/initPageData.js:2462))
  - `apis/activity.js` → `getActivityList`
  - `apis/gift.js` → `getGiftInfoList`
  - `apis/sns.js` → `getCommunityContentList`

## 2. 详细设计

### 2.1 配置数据结构(V2 saveConfig payload)

#### configItemsJson(结构定义)

```json
{
  "tabs": [
    {
      "id": 1,
      "name": "公共组件",
      "configItems": [
        {
          "id": 1, "key": "logoList", "name": "商场Logo列表", "type": "list",
          "description": "switchMall 组件按 mallId 匹配 logo",
          "children": [
            { "id": 11, "key": "mallId", "name": "商场ID", "type": "input", "description": "" },
            { "id": 12, "key": "logo", "name": "商场Logo", "type": "image", "description": "" }
          ]
        },
        {
          "id": 2, "key": "bgImage", "name": "会员卡背景图", "type": "image",
          "description": "memberCard 组件背景图"
        }
      ]
    },
    {
      "id": 2,
      "name": "活动组件",
      "configItems": [
        {
          "id": 3, "key": "tabs", "name": "活动Tab列表", "type": "list",
          "description": "activity 组件 Tab 名称与取数来源",
          "children": [
            { "id": 31, "key": "label", "name": "Tab文案", "type": "input", "description": "" },
            {
              "id": 32, "key": "sourceType", "name": "取数来源", "type": "select",
              "description": "",
              "options": [
                { "label": "团购", "value": "promotion" },
                { "label": "优惠/领券", "value": "coupon" },
                { "label": "商圈活动", "value": "activity" },
                { "label": "积分换礼", "value": "gift" },
                { "label": "社群种草", "value": "sns" }
              ]
            }
          ]
        }
      ]
    }
  ],
  "permissions": ""
}
```

#### configValuesJson(默认值)

```json
{
  "公共组件_logoList": [
    { "mallId": "10653", "logo": "https://i1.mallcoo.cn/sp_mall/89a25332-6e21-4250-94ba-80135b1b749f.png" }
  ],
  "公共组件_bgImage": "https://i1.mallcoo.cn/sp_mall/8fac52db-2c33-4c86-a508-83157562bc47.png",
  "活动组件_tabs": [
    { "label": "促销团购", "sourceType": "promotion" },
    { "label": "积分兑换", "sourceType": "gift" },
    { "label": "商圈活动", "sourceType": "activity" },
    { "label": "推荐笔记", "sourceType": "sns" }
  ]
}
```

> 注:V2 的 `tabKey_fieldName` 拼接规则按 V1 SKILL 文档执行,实际拼接规则需对照后台 `ConfigDetail2.vue` 实现。如以英文 tab name 拼接,则改为 `commonComponents_xxx` / `activityComponents_xxx`。

### 2.2 后台初始化方式

由于后台 saveConfig 接口需要登录 Cookie,初始化采用如下方式:

1. 新增 Node 脚本 `custom/珠光集团/scripts/init-config.js`,调用 **正式环境** `https://mp.mallcoo.cn/api/customv3/CustomPage/saveConfig`。
2. 脚本顶部维护 `COOKIE`(用户提供的正式环境 cookie)与 `MALL_ID = 11916`(珠光集团商场 ID)。
3. POST 请求体包含:`key=zhuguangHomeConfig`、`keyName`、`keyDescription`、`configItemsJson`、`configValuesJson`、`permissionPoint`,并显式传入 `MallID: 11916`(覆盖自动注入)。
4. 命令:`node custom/珠光集团/scripts/init-config.js`,运行成功后控制台打印接口返回。
5. **环境注意**:小程序生产构建走 `mp.mallcoo.cn`,与初始化环境一致;无需另行同步到测试环境。如需测试环境,需另存一份 cookie 后重跑。

### 2.3 配置读取与共享

新增 `custom/珠光集团/extra/apis/config.js`,封装一次性读取并解析:

```js
import { getCustomConfig } from '../../../定制通用文件夹/extra/apis/common'

const CONFIG_KEY = 'zhuguangHomeConfig'

export const getZhuguangHomeConfig = () => {
  return getCustomConfig({ key: CONFIG_KEY }).then(res => {
    const raw = res?.d?.data?.configValuesJson
    return raw ? JSON.parse(raw) : {}
  }).catch(err => {
    console.warn('[zhuguangHomeConfig] 读取失败,使用默认值', err)
    return {}
  })
}
```

`getCustomConfig` 在 [`common.js`](custom/定制通用文件夹/extra/apis/common.js:91) 已启用 `isSavePromise`,5s 内多组件并发调用会共享同一次请求。

### 2.4 组件改造设计

#### switchMall 组件

```js
// 在 _getMallInfoList 中合并 logo
import { getZhuguangHomeConfig } from '../../apis/config'

_getMallInfoList () {
  const list = getApp().globalData.mallInfoList || []
  getZhuguangHomeConfig().then(cfg => {
    const logoMap = {}
    ;(cfg['公共组件_logoList'] || []).forEach(i => { logoMap[String(i.mallId)] = i.logo })
    const merged = list.map(m => ({
      ...m,
      logo: logoMap[String(m.MallId)] || m.MallLogo || ''
    }))
    this.setData({ mallInfoList: merged })
  })
}
```

#### memberCard 组件

```js
import { getZhuguangHomeConfig } from '../../apis/config'

attached () {
  getZhuguangHomeConfig().then(cfg => {
    if (cfg['公共组件_bgImage']) this.setData({ bgImage: cfg['公共组件_bgImage'] })
  })
}
```

wxml 中通过 `style="background-image: url({{bgImage}})"` 应用。

#### activity 组件(核心改造)

新增 data 字段:`tabsConfig`、`currentSourceType`、`listMap`(按 sourceType 分组缓存数据)。

```js
import { getZhuguangHomeConfig } from '../../apis/config'
import { getTuanCategoryList } from '../../apis/tuan'
import { getPromotionList } from '../../apis/promotion'
import { getActivityList } from '../../apis/activity'
import { getGiftInfoList } from '../../apis/gift'
import { getCommunityContentList } from '../../apis/sns'

attached () {
  getZhuguangHomeConfig().then(cfg => {
    const tabsCfg = cfg['活动组件_tabs']
    if (Array.isArray(tabsCfg) && tabsCfg.length) {
      this.setData({ tabs: tabsCfg.map(t => ({ label: t.label, key: t.sourceType })) })
    }
    this.loadTabData(0)
  })
}

loadTabData (index) {
  const tab = this.data.tabs[index]
  const fetcher = {
    promotion: () => getTuanCategoryList({Count: 6}).then(r => r.d?.Tuans || []),
    coupon:    () => getPromotionList({pi: 1, ps: 6}).then(r => r.d?.PromotionModelList || []),
    activity:  () => getActivityList({Type: '0', pageIndex: 1, pageSize: 6}).then(r => r.d?.PromotionModelList || []),
    gift:      () => getGiftInfoList({pi: 1, ps: 6, cid: 0}).then(r => r.d || []),
    sns:       () => getCommunityContentList({PageIndex:1, PageSize:6, IsRecommend:true}).then(r => r.d || [])
  }[tab.key]
  fetcher && fetcher().then(list => this.setData({ [`listMap.${tab.key}`]: list }))
}
```

UI 渲染:wxml 中根据当前 sourceType 选择卡片样式:
- `promotion` 与 `gift` → 三列小卡片(原 `promotions` 区块样式)
- `coupon` → 优惠券卡片
- `activity` → 单列大卡片(原 `businessActivities` 区块)
- `sns` → 双列种草卡(原 `notes` 区块)

### 2.5 目录结构

```
custom/珠光集团/
├── extra/
│   ├── apis/
│   │   ├── common.js         (已存在)
│   │   ├── config.js         ← 新增:封装 getZhuguangHomeConfig
│   │   ├── tuan.js           ← 新增
│   │   ├── promotion.js      ← 新增
│   │   ├── activity.js       ← 新增
│   │   ├── gift.js           ← 新增
│   │   └── sns.js            ← 新增
│   └── components/
│       ├── switchMall/index.js     (改造)
│       ├── memberCard/{js,wxml,scss}(改造)
│       └── activity/{js,wxml,scss} (改造)
└── scripts/
    └── init-config.js        ← 新增:一次性写入后台配置
```

## 3. 质量保证

### 3.1 测试策略

- **后台配置写入**:执行 `node custom/珠光集团/scripts/init-config.js`,在 **正式** 配置后台 `https://custom.mp.mallcoo.cn/a/custom/common/ConfigDetail2/zhuguangHomeConfig?MallID=11916` 验证可正常打开并显示两个 Tab。
- **小程序联调**:在微信开发者工具开启珠光集团构建,真机预览,核对:
  1. 商场切换列表 logo 是否对应。
  2. 个人中心会员卡背景。
  3. 活动 Tab 名称、Tab 切换后内容是否随取数源变化。

### 3.2 性能优化

- 三个组件共享 `getZhuguangHomeConfig` 一次请求(依赖 `isSavePromise`)。
- activity 组件按 Tab 切换懒加载数据,首次只加载第一个 Tab。

### 3.3 安全/容错

- 配置接口任何异常 → 全部组件降级使用默认数据。
- 不在用户界面 toast 报错,仅 console.warn。
- 后台 saveConfig 写入要求 MallID 隔离,避免影响其他商场。