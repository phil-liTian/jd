# Implementation Reference — 代码模板

## 配置中心驱动组件（标准模式）

### index.js

```js
import commonBehavior from '../commonBehavior'
import getDataByTemplate2 from '../../extraUtils/getDataByTemplate2'

Component({
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
      value: false,
      observer (value) {
        if (value) this.loadData()
      },
    },
  },
  data: { show: false, list: [] },
  methods: {
    loadData () {
      getDataByTemplate2('{configKey}', '{name}', ['photo', 'link'])
        .then(list => {
          if (!list || !list.length) return
          this.setData({ show: true, list })
        })
        .catch(err => console.warn('[{name}]', err))
    },
  },
})
```

### index.json

```json
{
  "component": true,
  "usingComponents": {
    "mc-image": "/extra/components/mc-image/index"
  }
}
```

---

## 特殊组件模式

### Peek 轮播（左右相邻卡片可见）

```xml
<swiper previous-margin="56rpx" next-margin="56rpx"
  circular autoplay interval="5000"
  current="{{current}}" bindchange="onSwiperChange">
  <swiper-item wx:for="{{list}}" wx:key="index">
    <view class="card {{index === current ? 'card--active' : ''}}">
      <mc-image src="{{item.photo}}" />
    </view>
  </swiper-item>
</swiper>
```

```scss
.card { transform: scale(0.88); transition: transform 0.3s ease; }
.card--active { transform: scale(1); }
```

### 跑马灯通知栏

```scss
.bar-text {
  width: fit-content;
  white-space: nowrap;
  animation: marquee 15s linear infinite;
}
@keyframes marquee {
  0%   { transform: translate3d(100%, 0, 0); }
  100% { transform: translate3d(-100%, 0, 0); }
}
```

---

## 常用 API

```js
// 升级条件（monitorPeriod: 1=今日, 365=年度；金额单位：分）
export const getUpgradeCondition = data =>
  instance('api/customv2/YiDiGang/GetUpgradeCondition', data, true, { noShowLoading: true })

// 解析返回数据（分转元）
const conditions = (d.gradeRuleConditionDTOs || []).map(n => ({
  ...n,
  needConsumeAmount: parseFloat((n.needConsumeAmount / 100).toFixed(2)),
  consumeAmount:     parseFloat((n.consumeAmount / 100).toFixed(2)),
  progressRate:      Math.min(100, n.consumeAmount / (n.needConsumeAmount + n.consumeAmount) * 100),
}))
const dayCondition  = conditions.find(n => n.monitorPeriod === 1)
const yearCondition = conditions.find(n => n.monitorPeriod === 365)

// 过期积分
export const getUserExpiredBonus = data => instance('api/user/Bonus/GetUserExpiredBonus', data)

// 解析过期积分文本
const jifen = getApp().globalData.jifen || '积分'
const point = tips.match(new RegExp(`\\d+${jifen}`))?.[0]?.match(/\d+/)?.[0]
const date  = tips.match(/\d+年\d+月\d+日/)?.[0]

// Tab 内容数据源
export const getActivityList     = data => instance('api/hui/Promotion/GetList?_type=3', data, false, { mallIdKey: 'MallId' })
export const getTuanCategoryList = data => instance('api/tuan/Tuan/List?_type=3', data, false, { mallIdKey: 'MallId' })
export const getGiftInfoList     = data => instance('api/gift/giftmanager/GetGiftInfoList', data, false, { mallIdKey: 'mid' })
```

---

## 功能页面模板

```js
// index.js
const master = require('../../../utils/app/master.js')
Page(master.build({}))
```

```xml
<!-- index.wxml -->
<mc-head backdelta="1" homeurl="123123" title="{功能}" />
<view class="page-container"></view>
```

```scss
// index.scss
@import "../../../extra/_variables";
.page-container { width: 100vw; min-height: 100vh; }
```

```json
// index.json
{
  "usingComponents": {
    "mc-head": "/components/mc-head/mc-head",
    "mc-image": "/extra/components/mc-image/index"
  }
}
```

---

## 目录结构速查

```
custom/{商场}/
├── config/
│   ├── route.js       ← 主路由（合并所有子路由）
│   ├── bin.js         ← copy() 控制哪些目录复制到 dist
│   ├── {feature}.js   ← 功能子路由
│   └── ext.json       ← mallId/appId/domain
├── extra/
│   ├── _variables.scss   ← 主题色变量（必须有）
│   ├── components/{name}/index.{js,wxml,scss,json}
│   ├── templates/{name}.wxml
│   └── apis/
└── views/
    ├── home/index_c/  ← 首页
    ├── user/center/   ← 个人中心
    ├── index/         ← 自定义页（override Mall/views/index）
    └── {feature}/     ← 功能页面

dist 路径规律：
  /components/{name}/{name}      ← 标准组件
  /extra/components/{name}/index ← 扩展组件
  /extraComponents/{name}/index  ← extraComponents
```
