---
name: common-utils-helper
description: Use when developing WeChat mini-programs and needing route navigation, date formatting, image processing, debounce/throttle, network requests, or data validation. Triggers include "跳转", "goRoutePage", "getPageUrl", "日期格式化", "图片处理", "防抖", "节流", "网络请求", "数据验证".
---

# Common Utils Helper

微信小程序项目工具函数、behaviors 和组件的完整参考指南。

## 重要提示

**在使用任何工具函数之前,务必先用 grep 确认不存在再创建:**
1. 检查函数是否已存在于 `Mall/utils/common.js`：`grep -rn "函数名" Mall/utils/common.js`
2. 检查函数是否已存在于 `custom/定制通用文件夹/extra/extraUtils/`：`grep -rn "函数名" custom/定制通用文件夹/extra/extraUtils/`
3. 检查路由配置: 优先查看 `config/route.js`（或 `node bin/wxa.js status` 看当前商场已注册路由），其次 `Mall/utils/route/routeConfig.js`
4. 避免重复创建已存在的工具函数

## 决策流程图

```mermaid
graph TD
    Start[需要工具函数] --> Check{已存在于项目中?}
    Check -->|是| Use[使用现有函数]
    Check -->|否| Which{什么功能?}
    
    Which -->|路由跳转| Route[查看 route-navigation.md]
    Which -->|日期时间| Date[查看 date-time.md]
    Which -->|图片处理| Image[查看 image-processing.md]
    Which -->|网络请求| Network[查看 network.md]
    Which -->|数据验证| Validation[查看 validation.md]
    Which -->|其他| Common[查看 common-tools.md]
    
    Route --> PreCheck[检查 config/route.js]
    Image --> ImgChoice{复杂度?}
    ImgChoice -->|简单| FormatUrl[formatImgUrl]
    ImgChoice -->|复杂| DealImg[dealWidthImage]
    
    Use --> Import[正确导入]
    FormatUrl --> Import
    DealImg --> Import
    PreCheck --> Import
    Date --> Import
    Network --> Import
    Validation --> Import
    Common --> Import
```

## 快速导航

### 核心工具函数 (Mall/utils/common.js)

| 功能分类 | 详细文档 | 主要函数 |
|---------|---------|---------|
| **路由跳转** ⭐ | [references/route-navigation.md](references/route-navigation.md) | goRoutePage, getPageUrl, goHomePage |
| 日期时间处理 | [references/date-time.md](references/date-time.md) | formatTime, dateFormat, getAgeByBirthday, getServerTime |
| 图片处理 | [references/image-processing.md](references/image-processing.md) | formatImgUrl, imgPreview, uploadBase64, getCompressWxImage |
| URL处理 | [references/url-handling.md](references/url-handling.md) | getQueryString, objToQueryString, getShareUrl |
| 通用工具 | [references/common-tools.md](references/common-tools.md) | showToast, copy, isMobile, throttle, hexToRgba |
| 网络请求 | [references/network.md](references/network.md) | invokeAPI, isLogin, getUid, getAuthToken |
| 数据验证 | [references/validation.md](references/validation.md) | checkIDCard, isEmail, isMobile, isCardNo |
| 统计埋点 | [references/tracking.md](references/tracking.md) | saSetPageData, saAddEventArg, saTrackOpts |

### 额外工具函数

| 功能 | 详细文档 | 主要函数 |
|-----|---------|---------|
| extraUtils 工具集 | [references/extra-utils.md](references/extra-utils.md) | getRect, debounce, throttle, dealWidthImage, toChinesNum, getPageObj, goBack |

### Behaviors

| 功能 | 详细文档 | 用途 |
|-----|---------|------|
| 页面行为 | [references/page-behaviors.md](references/page-behaviors.md) | 下拉刷新、页面滚动处理、动态导航栏 |
| 组件行为 | [references/component-behaviors.md](references/component-behaviors.md) | 集成工具函数、自动埋点、消息订阅 |

## 基础导入

> 相对路径深度取决于文件在 `dist/` 的最终位置（不是源码位置）。**优先用 `node bin/wxa.js scaffold component/page` 生成骨架，import 路径已固化。** 不要写源码路径 `../../custom/定制通用文件夹/...`——构建后 dist 里不存在该路径。

```javascript
// 核心工具函数
const common = require('../../utils/common.js')

// 额外工具函数 (ES6 导入)
import { 
  getRect, 
  debounce, 
  throttle,
  dealWidthImage,
  toChinesNum,
  thousandSeparator,
  getPageObj,
  getPageUrl,
  goBack
} from '../../extraUtils/extraUtils'
// ⚠️ 上为「组件」出发（extra/components/{name}/，2 级）；「页面」出发用 '../../../extra/extraUtils/extraUtils'（3 级）。
//    common.js：页面 require('../../utils/common.js')；组件 require('../../../utils/common.js')。.js 后缀可省。
```

## 最佳实践

### 1. 工具函数选择

- **日期处理**: `common.formatTime` 或 `common.dateFormat`
- **图片处理**: 简单用 `common.formatImgUrl`,复杂用 `dealWidthImage`
- **防抖节流**: 使用 `extraUtils` 中的版本,功能更完整
- **数据验证**: 使用 `common.isMobile`、`common.isEmail` 等

### 2. 路由跳转规范

```javascript
// ✅ 推荐: 使用 getPageUrl 批量生成
const urls = getPageUrl([
  { name: 'productList', pre: 'shopping', next: 'product/list' }
])

// ❌ 不推荐: 手动拼接
const url = `${domain}a/shopping/${mallId}/product/list`

// ✅ 推荐: 使用 commonBehavior
Component({
  behaviors: [commonBehavior]
})

// 在 WXML 中使用
<view bindtap="gotoPage" data-url="{{productListUrl}}">
```

### 3. 性能优化

```javascript
// ✅ 滚动事件必须使用防抖/节流
onPageScroll: debounce(function(e) {
  // 处理滚动
}, 50)

// ✅ 图片加载前检查
if (common.checkImageFit(src)) {
  // 加载图片
}

// ✅ 大图压缩
const compressed = await common.getCompressWxImage(tempFilePath, 80)
```

### 4. 错误处理

```javascript
try {
  await common.invokeAPI({
    url: '/api/data',
    method: 'GET'
  })
} catch (error) {
  common.logError(error)
  common.showToast('请求失败', 'none')
}
```

### 5. 跨页面数据传递

```javascript
// 获取上一页实例
const prevPage = getPageObj(-1)
prevPage.setData({ refresh: true })

// 或调用上一页方法
prevPage.refreshData()
```

### 6. 使用服务器时间

```javascript
// ✅ 推荐: 使用服务器时间(避免客户端时间不准确)
const serverTime = common.getServerTime()

// ❌ 不推荐: 使用客户端时间
const clientTime = new Date() // 用户可能修改了设备时间
```

## ⚠️ 常见错误 (Red Flags)

**如果你发现自己正在做以下事情,立即停止并使用正确的工具函数:**

### 🚫 错误1: 手动拼接路由 URL
```javascript
// ❌ 错误 - 不要这样做
const url = `${domain}a/shopping/${mallId}/product/list`
wx.navigateTo({ url })

// ✅ 正确 - 使用 getPageUrl
const urls = getPageUrl([
  { name: 'productList', pre: 'shopping', next: 'product/list' }
])
wx.navigateTo({ url: urls.productListUrl })
```

**合理化借口 vs 现实:**
| 借口 | 现实 |
|------|------|
| "时间紧迫,手动拼接更快" | 维护成本高,路由变更时需要全局搜索替换 |
| "旧代码都这么写" | 旧代码是技术债务,新代码应遵循规范 |
| "我知道路由结构,不需要工具" | 路由配置可能变化,工具函数自动适配 |

### 🚫 错误2: 滚动事件未使用防抖/节流
```javascript
// ❌ 错误 - 导致页面卡顿
onPageScroll(e) {
  this.setData({ scrollTop: e.scrollTop })
}

// ✅ 正确 - 使用防抖
onPageScroll: debounce(function(e) {
  this.setData({ scrollTop: e.scrollTop })
}, 50)

// ✅ 更好 - 使用 pageBehaviors
import { pageBehavior } from '../../custom/定制通用文件夹/extra/behaviors/pageBehaviors.js'
Page({
  behaviors: [pageBehavior]
  // 自动获得优化后的滚动处理
})
```

**合理化借口 vs 现实:**
| 借口 | 现实 |
|------|------|
| "防抖影响不大,用户感觉不出来" | 滚动时每秒触发60次setData,严重影响性能 |
| "自己写防抖更灵活" | extraUtils 中的防抖经过验证,功能更完整 |

### 🚫 错误3: 随机选择相似功能的函数
```javascript
// ❌ 错误 - 不了解区别,随机选择
const url = dealWidthImage(src, { w: 100 }) // 可能不符合需求

// ✅ 正确 - 根据场景选择
// 简单场景: 只需要处理域名和协议
const url = common.formatImgUrl(src)

// 复杂场景: 需要指定宽度、高度、形状、文件夹
const url = dealWidthImage(src, { w: 100, h: 100, shape: 'circle' })
```

**选择决策:**
- `formatImgUrl`: 快速处理图片URL(添加域名、HTTPS等)
- `dealWidthImage`: 需要CDN参数(宽高、形状、质量等)

### 🚫 错误4: 使用客户端时间而不是服务器时间
```javascript
// ❌ 错误 - 用户可能修改设备时间
const now = new Date()
const endTime = new Date('2025-12-31')
const diff = endTime - now

// ✅ 正确 - 使用服务器时间
const serverTime = common.getServerTime()
const endTime = new Date('2025-12-31')
const diff = endTime - serverTime
```

**为什么重要:** 倒计时、限时活动等功能依赖准确的时间判断,客户端时间不可信。

### 🚫 错误5: 不知道在哪里新增 API 方法
```javascript
// ❌ 错误 - 随意创建文件
// 在错误的位置: Mall/utils/api.js 或 pages/api.js

// ✅ 正确 - 在指定项目目录下
// custom/{项目名称}/extra/apis/customv3.js
export const newApiMethod = data => 
  instance(`${customV3BaseUrl}/XTD/newApiMethod`, data, false, customV3Options)
```

**规范:**
- 所有自定义 API 统一放在 `custom/{项目名称}/extra/apis/`
- 参考文档: [network.md](references/network.md) - "在项目中新增 API 方法"

### 🚫 错误6: 重复创建已存在的工具函数
```javascript
// ❌ 错误 - 自己实现防抖
function debounce(fn, delay) {
  let timer = null
  return function(...args) {
    clearTimeout(timer)
    timer = setTimeout(() => fn.apply(this, args), delay)
  }
}

// ✅ 正确 - 使用现有工具函数
import { debounce } from '../../extraUtils/extraUtils'  // 组件出发(2级);页面出发用 '../../../extra/extraUtils/extraUtils'
```

**避免重复:** 在创建新函数前,务必检查:
1. `Mall/utils/common.js`
2. `custom/定制通用文件夹/extra/extraUtils/extraUtils.js`

## 常见问题

**Q: formatImgUrl 和 dealWidthImage 如何选择?**
A: 简单场景用 `common.formatImgUrl`,需要更多参数(如形状、文件夹)时用 `dealWidthImage`。详见[常见错误3](#错误3-随机选择相似功能的函数)

**Q: 页面滚动卡顿怎么办?**
A: 使用 `pageBehaviors` 或手动添加防抖: `onPageScroll: debounce(fn, 50)`。详见[常见错误2](#错误2-滚动事件未使用防抖节流)

**Q: 如何判断用户是否登录?**
A: `common.isLogin()` 或检查 `common.getUid()` 是否存在

**Q: 如何处理跨页面数据传递?**
A: 使用 `getPageObj(-1)` 获取上一页实例,直接调用方法或设置数据

**Q: 如何找到页面的 pre 和 next 值?**
A: 查看 routeConfig.js 中对应页面的 rule 字段,格式为 `/a/{pre}/{mallId}/{next}`,提取即可

**Q: 为什么要使用服务器时间?**
A: 用户可能修改设备时间,导致倒计时、限时活动等功能不准确。使用服务器时间可以保证一致性。详见[常见错误4](#错误4-使用客户端时间而不是服务器时间)

## 相关文件

- **核心工具**: `Mall/utils/common.js`
- **项目路由配置(优先)**: `config/route.js`
- **全局路由配置**: `Mall/utils/route/routeConfig.js`
- **路由实现**: `Mall/utils/route/route.js`
- **额外工具**: `custom/定制通用文件夹/extra/extraUtils/extraUtils.js`
- **页面行为**: `custom/定制通用文件夹/extra/behaviors/pageBehaviors.js`
- **组件行为**: `custom/定制通用文件夹/extra/components/commonBehavior.js`