# 组件改造模板

已有配置 key 后，用这些模板改造组件 JS / WXML / SCSS。

---

## 场景 1：图片字段（memberCard 背景图）

**配置项：** `image` 类型，key = `bgImage`

```javascript
import { getMemberCardConfig } from '../../apis/config'

Component({
  data: { bgImage: '' },
  lifetimes: {
    attached() {
      getMemberCardConfig().then(cfg => {
        if (cfg.bgImage) this.setData({ bgImage: cfg.bgImage })
      }).catch(err => console.warn('[memberCard] bgImage 读取失败', err))
    },
  },
})
```

```xml
<!-- wxml -->
<view class="member-card {{bgImage ? 'member-card--has-bg' : ''}}"
  style="{{bgImage ? 'background-image: url(' + bgImage + ');' : ''}}">
</view>
```

```scss
.member-card {
  background: linear-gradient(147deg, rgba(255,245,226,1) 0%, rgba(235,241,255,1) 100%);
}
.member-card--has-bg {
  background-size: cover; background-position: center; background-repeat: no-repeat;
}
```

---

## 场景 2：列表字段合并默认数据（switchMall Logo）

**配置项：** `list` 类型，key = `logoList`，子项 `mallId` + `logo`

```javascript
import { getSwitchMallConfig } from '../../apis/config'

Component({
  data: { mallInfoList: [] },
  lifetimes: {
    attached() {
      const rawList = getApp().globalData.mallInfoList || []
      this.setData({ mallInfoList: rawList })
      if (rawList.length === 0) return

      getSwitchMallConfig().then(cfg => {
        const cfgList = Array.isArray(cfg.logoList) ? cfg.logoList : []
        if (cfgList.length === 0) return

        const logoMap = {}
        cfgList.forEach(it => {
          if (it.mallId && it.logo) logoMap[String(it.mallId)] = it.logo
        })

        const merged = rawList.map(group => ({
          ...group,
          Mall: (group.Mall || []).map(mall => ({
            ...mall,
            Image: logoMap[String(mall.MallId)] || mall.Image
          }))
        }))
        this.setData({ mallInfoList: merged })
      }).catch(err => console.warn('[switchMall] logoList 读取失败', err))
    },
  },
})
```

降级：配置读取失败时保留 `globalData.mallInfoList`，不报错不白屏。

---

## 场景 3：动态 Tab（activity 多取数源）

**配置项：** `list` 类型，key = `list`，子项 `label` + `sourceType`

```javascript
import { getActivityConfig } from '../../apis/config'

const DEFAULT_TABS = [
  { label: '促销团购', key: 'promotion' },
  { label: '商圈活动', key: 'activity' },
]

Component({
  data: {
    tabs: DEFAULT_TABS, currentTab: 0, currentSourceType: 'promotion',
    listMap: {}, loading: false, hasMore: true,
  },
  lifetimes: {
    attached() {
      getActivityConfig().then(cfg => {
        const cfgTabs = Array.isArray(cfg.list) ? cfg.list : []
        const mapped = cfgTabs.filter(t => t && t.label && t.sourceType)
          .map(t => ({ label: t.label, key: t.sourceType }))
        const tabs = mapped.length > 0 ? mapped : DEFAULT_TABS
        this.setData({ tabs, currentTab: 0, currentSourceType: tabs[0].key })
        this.loadTabData(0)
      }).catch(err => {
        console.warn('[activity] tabs 读取失败', err)
        this.setData({ tabs: DEFAULT_TABS })
        this.loadTabData(0)
      })
    },
  },
  methods: {
    loadTabData(index) {
      const tab = this.data.tabs[index]
      if (!tab) return
      // 按 tab.key 调用对应接口获取数据
      // 参考 examples/zhuguang-case/activity.js
    },
  },
})
```

---

## 场景 4：字段组合读取（group 单对象）

**配置项：** `group` 类型，key = `cardStyle`，子项 `bgColor` + `bgImage` + `title`

```javascript
import { getCardStyleConfig } from '../../apis/config'

Component({
  data: { bgColor: '#f7f7f7', bgImage: '', title: '' },
  lifetimes: {
    attached() {
      getCardStyleConfig().then(cfg => {
        const style = cfg.cardStyle || {}  // group 是对象，|| {} 兜底
        this.setData({
          bgColor: style.bgColor || '#f7f7f7',
          bgImage: style.bgImage || '',
          title: style.title || '',
        })
      }).catch(err => console.warn('[cardStyle] 配置读取失败', err))
    },
  },
})
```

```xml
<!-- wxml -->
<view class="card" style="background-color: {{bgColor}};{{bgImage ? 'background-image: url(' + bgImage + ');' : ''}}">
  <text class="card-title">{{title}}</text>
</view>
```

**与 list 的区别：**
- `list`：`cfg.list` 是数组 → `Array.isArray()` 判断 + `forEach` 遍历
- `group`：`cfg.cardStyle` 是对象 → `|| {}` 兜底 + 逐字段取值
- 嵌套 group：`(cfg.cardStyle || {}).inner || {}` 再逐字段取值
