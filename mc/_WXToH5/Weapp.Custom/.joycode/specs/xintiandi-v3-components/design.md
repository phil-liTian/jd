# Design Document

## 1. Technical Architecture

### 1.1 Technology Selection

- 小程序框架：微信原生小程序（WXML / JS / SCSS）
- 数据驱动：配置中心 CustomPage V3 API（`api/customv3/CustomPage/getConfig`）
- 组件注册：mp-mcp customComponent 工具（env=dev）
- 参考项目：`custom/南湾华发商都`（commonBehavior、apis/config.js 模式）
- 公共能力：`custom/定制通用文件夹/extra/`（commonBehavior、mc-image、extraUtils 等已有，不重复复制）

### 1.2 目录结构设计

```
custom/新天地V3/
├── config/
│   ├── ext.json                       # 已有，mallId=10232
│   ├── bin.js                         # 已有
│   └── route.js                       # 已有
├── extra/
│   ├── apis/
│   │   └── config.js                  # 配置中心读取封装（新建）
│   ├── components/
│   │   ├── customHomeHeader/          # 首页业态Banner组件（新建）
│   │   │   ├── index.js
│   │   │   ├── index.wxml
│   │   │   ├── index.scss
│   │   │   └── index.json
│   │   └── customUserCenter/          # 个人中心会员信息组件（新建）
│   │       ├── index.js
│   │       ├── index.wxml
│   │       ├── index.scss
│   │       └── index.json
│   ├── page/
│   │   └── templateMapping_c.js       # 组件模板映射（新建）
│   └── templates/
│       ├── customHomeHeader.wxml      # 首页Banner模板（新建）
│       └── customUserCenter.wxml     # 个人中心模板（新建）
├── temp/
│   └── center/
│       └── init-all.py                # 配置中心初始化脚本（新建）
└── views/
    └── home/
        └── index_c/
            └── index.js               # 已有
```

---

## 2. Detailed Design

### 2.1 配置中心结构设计（xintiandiV3HomeConfig）

**configItems 结构：**

```json
{
  "tabs": [{
    "id": 1,
    "name": "首页配置",
    "configItems": [
      {
        "id": 1, "key": "socialList", "name": "社交业态图片列表", "type": "list",
        "children": [
          { "id": 11, "key": "photo", "name": "图片", "type": "image", "supportLink": false },
          { "id": 12, "key": "link", "name": "跳转链接", "type": "input", "supportLink": true }
        ]
      },
      {
        "id": 2, "key": "officeList", "name": "办公业态图片列表", "type": "list",
        "children": [
          { "id": 21, "key": "photo", "name": "图片", "type": "image", "supportLink": false },
          { "id": 22, "key": "link", "name": "跳转链接", "type": "input", "supportLink": true }
        ]
      },
      {
        "id": 3, "key": "lifeList", "name": "生活业态图片列表", "type": "list",
        "children": [
          { "id": 31, "key": "photo", "name": "图片", "type": "image", "supportLink": false },
          { "id": 32, "key": "link", "name": "跳转链接", "type": "input", "supportLink": true }
        ]
      }
    ]
  }]
}
```

**configValues 默认值：**

```json
{ "socialList": [], "officeList": [], "lifeList": [] }
```

---

### 2.2 apis/config.js 设计

基于南湾华发商都 `extra/apis/config.js` 模式，封装一个命名 getter：

```javascript
// custom/新天地V3/extra/apis/config.js
import instance from '/extra/apis/instance'

const CUSTOM_V3_BASE_URL = 'api/customv3'

const getCustomConfig = (data, config = {}) =>
  instance(`${CUSTOM_V3_BASE_URL}/CustomPage/getConfig`, data, true, {
    mallIdKey: 'MallID',
    isSavePromise: true,
    apiName: `getConfig_${data.key}`,
    ...config,
  })

function parseConfigValues(key, raw) {
  if (!raw) return {}
  try { return JSON.parse(raw) || {} }
  catch (e) { console.warn(`[${key}] JSON解析失败`, e); return {} }
}

function getAppConfig(key) {
  return getCustomConfig({ key })
    .then(res => {
      const raw = res && res.d && res.d.data && res.d.data.configValuesJson
      return parseConfigValues(key, raw)
    })
    .catch(err => { console.warn(`[${key}] 读取失败`, err); return {} })
}

const XTDV3_KEY = 'xintiandiV3HomeConfig'
export const getHomeConfig = () => getAppConfig(XTDV3_KEY)
```

---

### 2.3 customHomeHeader 组件设计

**属性（properties）：**
- `industryType`：String，值为 `social` / `office` / `life`，默认 `social`

**数据（data）：**
- `list`：前业态的图片列表 `[]`
- `current`：当前轮播索引 `0`

**逻辑：**
1. `lifetimes.attached()` 调用 `getHomeConfig()`，按 `industryType` 取对应 list
2. `observer` 监听 `industryType` 变化，重新过滤 list
3. `swiperChange` 更新 current
4. `tapProxy` + `gotoPage` 处理点击跳转

**WXML 结构：**
```xml
<view class="home-header" wx:if="{{list.length}}">
  <swiper current="{{current}}" autoplay circular bindchange="swiperChange">
    <block wx:for="{{list}}" wx:key="index">
      <swiper-item bindtap="tapProxy" data-tap="gotoPage" data-url="{{item.link}}">
        <mc-image src="{{item.photo}}" mode="aspectFill" />
      </swiper-item>
    </block>
  </swiper>
  <!-- 指示条 -->
  <view class="dots">
    <view class="dot {{index === current ? 'dot--active' : ''}}"
      wx:for="{{list}}" wx:key="index" />
  </view>
</view>
```

---

### 2.4 customUserCenter 组件设计

**属性（properties）：**
- `isLogin`：Boolean，observer 触发刷新

**数据（data）：**
- `userInfo`：用户信息对象（NickName, Avatar, Bonus, CardTitle）
- `couponCount`：卡券数量 String
- `pointListUrl`、`couponListUrl`：跳转链接（由 `getPageUrl` 生成）

**引用的公共能力（来自定制通用文件夹，不重复创建）：**
- `commonBehavior`：`/extra/components/commonBehavior`
- `getUserAndMallCard`：`/extra/apis/common`
- `getMyCouponCount`：`/extra/apis/userApi`（或内联调用 instance）
- `getPageUrl`：`/extra/extraUtils/extraUtils`

---

### 2.5 templateMapping_c.js 设计

```javascript
module.exports = {
  templates: [
    {
      key: '新天地V3-小程序-首页-业态Banner组件',
      value: 'customHomeHeader',
      convert: function(data) { return data },
    },
    {
      key: '新天地V3-小程序-个人中心-会员信息组件',
      value: 'customUserCenter',
      convert: function(data) { return data },
    },
  ],
}
```

---

### 2.6 MCP 注册参数

| 参数 | customHomeHeader | customUserCenter |
|------|-----------------|-----------------|
| name | 新天地V3-小程序-首页-业态Banner组件 | 新天地V3-小程序-个人中心-会员信息组件 |
| value | customHomeHeader | customUserCenter |
| usedForType | 1 | 2 |
| mallName | 新天地V3 | 新天地V3 |
| env | dev | dev |
| html/js/css/template | "" | "" |

---

## 3. Quality Assurance

### 降级容错
- 配置读取失败：`console.warn` + 返回空数组，组件不渲染（`wx:if="{{list.length}}"`）
- 接口失败：数据显示 `-` 兜底，不 showToast

### 关键约束
- 组件路径使用 `/extra/components/xxx/index`，不含 `/custom/新天地V3`
- SCSS 不超过 3 层嵌套
- `mc-image` 必须用 `view` 包裹（根据项目规范）
- `lifetimes.attached()` 加载配置，不用 `ready()`