# Design Document

## 1. 技术架构

### 1.1 技术选型

- **Skill 类型**: 项目级 skill (`.joycode/skills/config-driven-component/`)
- **脚本语言**: Python 3 (使用 `urllib.request` 标准库,无第三方依赖)
- **配置中心**: V2 configList2 (`api/customv3/CustomPage`)
- **小程序框架**: 微信原生小程序 (Component + Behavior)
- **API 封装**: 基于项目既有 `instance.js`

### 1.2 系统架构

```
┌─────────────────────────────────────────────┐
│  Skill 目录 (.joycode/skills/config-driven-component/) │
├─────────────────────────────────────────────┤
│  SKILL.md (使用指南)                          │
│  ├─ 概述与适用场景                            │
│  ├─ 配置后台说明                              │
│  ├─ 数据结构规范                              │
│  ├─ 接口调用示例                              │
│  ├─ 组件改造模板 (3种场景)                     │
│  ├─ 降级容错最佳实践                          │
│  └─ 联调验证清单                              │
├─────────────────────────────────────────────┤
│  scripts/ (脚本模板)                          │
│  ├─ init-config-template.js                  │
│  ├─ save-value-template.js                   │
│  ├─ verify-config.js                         │
│  └─ integration-checklist-template.md        │
├─────────────────────────────────────────────┤
│  examples/zhuguang-case/ (完整案例)           │
│  ├─ switchMall.js                            │
│  ├─ memberCard.js                            │
│  ├─ activity.js                              │
│  ├─ activity.wxml                            │
│  └─ README.md                                │
└─────────────────────────────────────────────┘
```

### 1.3 技术依赖

- Skill 本身无运行时依赖,仅为文档与模板集合
- 脚本模板依赖 Python 3 标准库 (`urllib.request`、`json`)
- 小程序端依赖项目既有的 `instance.js` 与 `getCustomConfig` 封装

## 2. 详细设计

### 2.1 SKILL.md 结构设计

#### 章节规划

```markdown
# config-driven-component Skill

## 概述
- 本 Skill 用于指导微信小程序定制项目接入配置中心(V2 configList2)
- 适用场景:需要后台可视化配置组件数据(Logo/背景/Tab/取数源等)

## 配置后台说明
- 列表页: /a/custom/common/ConfigList2/index
- 编辑结构: /a/custom/common/ConfigEdit2/:key
- 编辑值: /a/custom/common/ConfigDetail2/:key
- API saveConfig: POST /api/customv3/CustomPage/saveConfig
- API saveValue: POST /api/customv3/CustomPage/saveValue
- API getConfig: POST /api/customv3/CustomPage/getConfig

## V2 configList2 数据结构规范
### configItemsJson (结构定义)
{
  "tabs": [
    {
      "id": 1,
      "name": "Tab名称",
      "configItems": [
        { "id": 1, "key": "fieldName", "name": "字段名", "type": "input|image|list|select", ... }
      ]
    }
  ],
  "permissions": ""
}

### configValuesJson (默认值)
{
  "Tab名称_fieldName": "值或数组"
}

## 接口调用示例
### saveConfig (写入结构)
[提供 curl 与 Node 示例]

### saveValue (写入默认值)
[提供 curl 与 Node 示例]

### getConfig (读取配置)
[提供小程序端调用示例]

## 组件改造模板
### 场景1: switchMall (商场Logo列表)
[配置结构 + 读取代码 + 降级策略]

### 场景2: memberCard (会员卡背景图)
[配置结构 + 读取代码 + 降级策略]

### 场景3: activity (动态Tab + 多取数源)
[配置结构 + 读取代码 + UI复用规则 + 降级策略]

## 降级容错最佳实践
- 禁止 wx.showToast,使用 console.warn
- 先渲染默认数据,再异步合并配置
- getCustomConfig 的 isSavePromise 缓存机制

## 联调验证清单
[引用 scripts/integration-checklist-template.md]
```

### 2.2 脚本模板设计

#### init-config-template.js

```javascript
/**
 * 配置初始化脚本模板
 * 
 * 使用前需修改以下占位符:
 *   - HOST: 配置中心域名 (mp.mallcoo.cn 或 mp-t.mallcoo.cn)
 *   - MALL_ID: 目标商场ID
 *   - KEY: 配置唯一标识 (字母开头,字母/数字/下划线)
 *   - COOKIE: 登录后的 Cookie 字符串
 *   - configItems: 配置结构定义 (按下方示例修改)
 *   - configValues: 默认值 (按下方示例修改)
 */

const https = require('https')

// ============ 占位符 - 请根据项目修改 ============
const HOST = 'mp.mallcoo.cn' // 或 'mp-t.mallcoo.cn' (测试环境)
const PATH = '/api/customv3/CustomPage/saveConfig'
const MALL_ID = 12345 // 目标商场ID
const KEY = 'yourConfigKey' // 配置唯一标识
const COOKIE = 'your_cookie_here' // 登录后的 Cookie

// 配置结构定义 (示例: 2个Tab, 包含 list/image/select 类型)
const configItems = {
  tabs: [
    {
      id: 1,
      name: '公共配置',
      configItems: [
        {
          id: 1, key: 'logoList', name: 'Logo列表', type: 'list',
          description: '商场Logo配置',
          supportLink: false,
          children: [
            { id: 11, key: 'mallId', name: '商场ID', type: 'input', description: '' },
            { id: 12, key: 'logo', name: 'Logo', type: 'image', description: '' }
          ]
        },
        { id: 2, key: 'bgImage', name: '背景图', type: 'image', description: '' }
      ]
    },
    {
      id: 2,
      name: '活动配置',
      configItems: [
        {
          id: 3, key: 'tabs', name: 'Tab列表', type: 'list',
          description: '动态Tab配置',
          supportLink: false,
          children: [
            { id: 31, key: 'label', name: 'Tab文案', type: 'input', description: '' },
            {
              id: 32, key: 'sourceType', name: '取数来源', type: 'select',
              description: '',
              supportLink: false,
              options: [
                { label: '团购', value: 'promotion' },
                { label: '优惠', value: 'coupon' },
                { label: '活动', value: 'activity' }
              ]
            }
          ]
        }
      ]
    }
  ],
  permissions: ''
}

// 默认值 (示例)
const configValues = {
  '公共配置_logoList': [
    { mallId: '12345', logo: 'https://i1.mallcoo.cn/xxx.png' }
  ],
  '公共配置_bgImage': 'https://i1.mallcoo.cn/yyy.png',
  '活动配置_tabs': [
    { label: '促销团购', sourceType: 'promotion' },
    { label: '商圈活动', sourceType: 'activity' }
  ]
}

// ============ 以下代码无需修改 ============
const payload = {
  key: KEY,
  keyName: KEY + '配置',
  keyDescription: '由 config-driven-component skill 生成',
  configItemsJson: JSON.stringify(configItems),
  configValuesJson: JSON.stringify(configValues),
  permissionPoint: '',
  MallID: MALL_ID
}

const body = JSON.stringify(payload)
// ... 发送请求逻辑 (参考珠光集团 init-config.js)
```

#### save-value-template.js

结构与 init-config-template.js 类似,但仅调用 `/api/customv3/CustomPage/saveValue`,且只传 `key` + `configValuesJson` + `MallID`。

#### verify-config.js

参考珠光集团的 verify-config.js,增加通用性:
- 期望字段列表从命令行参数读取,或从 configValues 的 keys 自动推断

### 2.3 组件改造模板设计

#### 场景1: switchMall (商场Logo列表)

**配置结构:**
```json
{
  "id": 1, "key": "logoList", "name": "商场Logo列表", "type": "list",
  "children": [
    { "id": 11, "key": "mallId", "name": "商场ID", "type": "input" },
    { "id": 12, "key": "logo", "name": "Logo", "type": "image" }
  ]
}
```

**读取代码模板:**
```javascript
import { getZhuguangHomeConfig } from '../../apis/config'

_getMallInfoList () {
  const rawList = getApp().globalData.mallInfoList || []
  this.setData({ mallInfoList: rawList }) // 先渲染默认数据
  
  getZhuguangHomeConfig().then(cfg => {
    const cfgList = (cfg && cfg['公共配置_logoList']) || []
    const logoMap = {}
    cfgList.forEach(it => { if (it.mallId && it.logo) logoMap[String(it.mallId)] = it.logo })
    
    const merged = rawList.map(group => ({
      ...group,
      Mall: (group.Mall || []).map(mall => ({
        ...mall,
        Image: logoMap[String(mall.MallId)] || mall.Image
      }))
    }))
    this.setData({ mallInfoList: merged })
  }).catch(err => {
    console.warn('[switchMall] logoList 读取失败,保留默认', err)
  })
}
```

#### 场景2: memberCard (会员卡背景图)

**配置结构:**
```json
{ "id": 2, "key": "bgImage", "name": "会员卡背景图", "type": "image" }
```

**读取代码模板:**
```javascript
import { getZhuguangHomeConfig } from '../../apis/config'

data: { bgImage: '' },

attached () {
  getZhuguangHomeConfig().then(cfg => {
    if (cfg && cfg['公共配置_bgImage']) {
      this.setData({ bgImage: cfg['公共配置_bgImage'] })
    }
  }).catch(err => {
    console.warn('[memberCard] bgImage 读取失败,使用默认背景', err)
  })
}
```

**wxml 绑定:**
```xml
<view class="member-card {{bgImage ? 'member-card--has-bg' : ''}}"
      style="{{bgImage ? 'background-image: url(' + bgImage + ');' : ''}}">
```

#### 场景3: activity (动态Tab + 多取数源)

**配置结构:**
```json
{
  "id": 3, "key": "tabs", "name": "活动Tab列表", "type": "list",
  "children": [
    { "id": 31, "key": "label", "name": "Tab文案", "type": "input" },
    { "id": 32, "key": "sourceType", "name": "取数来源", "type": "select",
      "options": [
        { "label": "团购", "value": "promotion" },
        { "label": "优惠", "value": "coupon" },
        { "label": "活动", "value": "activity" },
        { "label": "积分换礼", "value": "gift" },
        { "label": "社群种草", "value": "sns" }
      ]
    }
  ]
}
```

**读取代码模板:**
```javascript
import { getZhuguangHomeConfig } from '../../apis/config'

const DEFAULT_TABS = [
  { label: '促销团购', key: 'promotion' },
  { label: '商圈活动', key: 'activity' }
]

attached () {
  getZhuguangHomeConfig().then(cfg => {
    const cfgTabs = (cfg && cfg['活动配置_tabs']) || []
    let tabs = DEFAULT_TABS
    if (Array.isArray(cfgTabs) && cfgTabs.length > 0) {
      tabs = cfgTabs.filter(t => t.label && t.sourceType)
                     .map(t => ({ label: t.label, key: t.sourceType }))
      if (tabs.length === 0) tabs = DEFAULT_TABS
    }
    this.setData({ tabs, currentSourceType: tabs[0].key })
    this.loadTabData(0)
  }).catch(err => {
    console.warn('[activity] tabs 读取失败,使用默认Tab', err)
    this.setData({ tabs: DEFAULT_TABS })
    this.loadTabData(0)
  })
}
```

**UI 复用规则:**
- promotion 与 gift 共用三列小卡片 wxml 区块
- coupon / activity / sns 各自独立区块
- 使用 `currentSourceType` 判断渲染哪种 UI

### 2.4 降级容错设计

**核心原则:**
1. 禁止 `wx.showToast`,仅 `console.warn`
2. 先渲染默认数据,再异步合并配置(避免空列表)
3. 配置读取失败时,保留既有数据,不报错、不白屏
4. 利用 `isSavePromise` 缓存,多组件共享一次请求

**代码模式:**
```javascript
// 模式1: 先渲染默认,再合并配置
const defaultData = [...]
this.setData({ list: defaultData })
getConfig().then(cfg => {
  this.setData({ list: merge(defaultData, cfg) })
}).catch(err => console.warn('配置读取失败', err))

// 模式2: 配置失败时使用默认
getConfig().then(cfg => {
  this.setData({ data: cfg.field || defaultValue })
}).catch(err => {
  console.warn('配置读取失败,使用默认', err)
  this.setData({ data: defaultValue })
})
```

### 2.5 目录结构

```
.joycode/skills/config-driven-component/
├── SKILL.md
├── scripts/
│   ├── init-config-template.js
│   ├── save-value-template.js
│   ├── verify-config.js
│   └── integration-checklist-template.md
└── examples/
    └── zhuguang-case/
        ├── switchMall.js
        ├── memberCard.js
        ├── activity.js
        ├── activity.wxml
        └── README.md
```

## 3. 质量保证

### 3.1 测试策略

- **脚本验证**: 每个模板脚本在珠光集团项目中已实际执行通过
- **案例验证**: 珠光集团完整案例已通过端到端联调
- **文档完整性**: SKILL.md 包含所有必需章节,无遗漏

### 3.2 可维护性

- 脚本顶部清晰的占位符注释,便于开发者快速修改
- 组件改造模板包含关键注释,说明改造点与字段映射
- 联调清单模板使用 checkbox 格式,便于逐项核对

### 3.3 可扩展性

- 配置结构模板支持任意数量的 Tab 与 configItem
- 组件改造模板可复制后按需修改,不限制特定场景
- 脚本模板可扩展为支持更多环境(测试/仿真/正式)