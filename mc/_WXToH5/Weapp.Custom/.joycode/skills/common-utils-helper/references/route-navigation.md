# 路由跳转详细指南

微信小程序页面路由跳转和URL生成的完整指南。

## 核心概念

### 路由配置文件

**查找顺序:**
1. **优先**: 项目文件夹下的 `config/route.js`
2. **其次**: `Mall/utils/route/routeConfig.js`

路由配置定义了 H5 风格的路由规则:

```javascript
{
  rule: '/a\\/shopping\\/\\d*\\/product\\/list',  // 正则匹配规则
  path: '/views/shopping/product/list/list',      // 小程序页面路径
  auth: true,                                      // 是否需要登录
  meta: {
    businessSrc: 3,                                // 业务来源ID
    hasRef: true,                                  // 是否有关联
    businessSrcKey: 'id'                          // 业务来源参数key
  }
}
```

**关键字段说明:**
- `rule`: H5 地址正则匹配规则 (例如: `/a/shopping/10008/product/list`)
- `path`: 小程序实际页面路径
- `auth`: 是否需要授权登录
- `meta`: 埋点和业务来源配置

### 路由组成部分

从 routeConfig.js 中的 rule 提取:
- **pre**: 前缀部分 (如: `shopping`, `coupon`, `user`)
- **next**: 后缀部分 (如: `product/list`, `order/confirm`)
- **完整路径**: `{domain}a/{pre}/{mallId}/{next}`

**示例:**
```javascript
// routeConfig.js 中的规则
rule: '/a\\/shopping\\/\\d*\\/product\\/list'

// 提取后:
pre: 'shopping'
next: 'product/list'

// 生成的完整URL
const url = `${domain}a/shopping/${mallId}/product/list`
```

## 工具函数

### 1. goRoutePage - 统一路由跳转

**导入:**
```javascript
const common = require('../../utils/common.js')
```

**函数签名:**
```javascript
common.goRoutePage(url, routeType, useH5, needAuth)
```

**参数说明:**
- `url`: 页面地址
  - H5 风格: `https://m.mallcoo.cn/a/shopping/10008/product/list?id=123`
  - 小程序路径: `/pages/detail/detail?id=123`
- `routeType`: 跳转方式
  - `'navigateTo'`: 保留当前页,跳转到应用内的某个页面
  - `'redirectTo'`: 关闭当前页,跳转到应用内的某个页面
  - `'reLaunch'`: 关闭所有页面,打开到应用内的某个页面
  - `'switchTab'`: 跳转到 tabBar 页面,并关闭其他所有非 tabBar 页面
- `useH5`: 是否强制使用H5模式 (默认 false)
- `needAuth`: 是否需要登录授权 (可选)

**自动处理逻辑:**
1. 页面栈超过9层时,自动切换为 `reLaunch`
2. 自动匹配 routeConfig.js 中的路由规则
3. 检查是否需要登录授权
4. 处理第三方小程序跳转
5. 处理插件调用
6. 处理隐私协议授权

**使用示例:**

```javascript
// 示例1: 跳转到商品列表页(H5风格)
common.goRoutePage(
  'https://m.mallcoo.cn/a/shopping/10008/product/list?categoryId=123',
  'navigateTo'
)

// 示例2: 跳转到需要登录的页面
common.goRoutePage(
  'https://m.mallcoo.cn/a/shopping/10008/order/confirm',
  'navigateTo',
  false,
  true
)

// 示例3: 跳转到h5链接
common.goRoutePage('https://www.example.com/detail?id=123', 'navigateTo')

// 示例4: 关闭当前页跳转h5链接
common.goRoutePage('https://www.example.com/login', 'redirectTo')

// ❌ mistake: 链接必须是h5格式，不能使用小程序页面路径
// common.goRoutePage('/pages/detail/detail?id=123', 'navigateTo') // 错误：使用了小程序页面路径
// common.goRoutePage('/pages/login/login', 'redirectTo') // 错误：使用了小程序页面路径

// 示例5: 返回首页
common.goHomePage()

// 示例6: 跳转授权页
common.goAuthPage()
```

### 2. getPageUrl - 批量生成页面URL

**导入:**
```javascript
import { getPageUrl } from '../../custom/定制通用文件夹/extra/extraUtils/extraUtils.js'
```

**函数签名:**
```javascript
const urls = getPageUrl(paths)
```

**参数说明:**
- `paths`: 路径配置数组
  ```javascript
  [
    { name: 'productList', pre: 'shopping', next: 'product/list' },
    { name: 'orderConfirm', pre: 'shopping', next: 'order/confirm' },
    { name: 'home', pre: 'shopping', next: '' }
  ]
  ```

**返回值:**
```javascript
{
  productListUrl: 'https://m.mallcoo.cn/a/shopping/10008/product/list',
  orderConfirmUrl: 'https://m.mallcoo.cn/a/shopping/10008/order/confirm',
  homeUrl: 'https://m.mallcoo.cn/a/shopping/10008'
}
```

**使用示例:**

```javascript
// 在页面 onLoad 中生成URL
import { getPageUrl } from '../../custom/定制通用文件夹/extra/extraUtils/extraUtils.js'

Page({
  onLoad() {
    const urls = getPageUrl([
      { name: 'productList', pre: 'shopping', next: 'product/list' },
      { name: 'orderList', pre: 'shopping', next: 'order/list' },
      { name: 'couponList', pre: 'coupon', next: 'list' }
    ])
    
    this.setData({
      ...urls
    })
  }
})

// 生成的data:
// {
//   productListUrl: 'https://m.mallcoo.cn/a/shopping/10008/product/list',
//   orderListUrl: 'https://m.mallcoo.cn/a/shopping/10008/order/list',
//   couponListUrl: 'https://m.mallcoo.cn/a/coupon/10008/list'
// }
```

### 3. 在 WXML 中使用

**步骤1: 在 JS 中生成 URL**
```javascript
import { getPageUrl } from '../../custom/定制通用文件夹/extra/extraUtils/extraUtils.js'
import commonBehavior from '../../custom/定制通用文件夹/extra/components/commonBehavior'

Page({
  behaviors: [commonBehavior], // 使用 commonBehavior 自动获得 gotoPage 方法
  
  onLoad() {
    const urls = getPageUrl([
      { name: 'productList', pre: 'shopping', next: 'product/list' },
      { name: 'orderList', pre: 'shopping', next: 'order/list' }
    ])
    
    this.setData({ ...urls })
  }
})
```

**步骤2: 在 WXML 中使用**
```xml
<!-- 方式1: 使用 data-url -->
<view bindtap="gotoPage" data-url="{{productListUrl}}">
  商品列表
</view>

<!-- 方式2: 添加埋点 -->
<view bindtap="tapProxy" data-url="{{productListUrl}}" data-eventarg="{{ {eventName: 'click_product_list'} }}">
  商品列表(带埋点)
</view>

<!-- 方式3: 添加登录检查 -->
<view bindtap="tapProxy" data-url="{{orderListUrl}}" data-eventarg="{{ {eventName: 'click_order_list'} }}" data-type="navigateTo" data-need-auth="true">
  我的订单
</view>
```

### 4. 其他路由函数

```javascript
// 跳转首页
common.goHomePage()

// 跳转授权页
common.goAuthPage()

// 添加登录和开卡参数
const url = common.addParametsForLoginAndOpencard(currentPage, redirectUrl, options)
```

## 查找路由配置

### 方法1: 查看 routeConfig.js

```bash
# 优先查看项目文件夹下的 config/route.js
cat config/route.js

# 如果不存在,再查看全局配置
cat Mall/utils/route/routeConfig.js
```

### 方法2: 搜索特定页面

```javascript
// 优先在 config/route.js 中搜索
// 如果没有找到,再在 Mall/utils/route/routeConfig.js 中搜索
// 例如搜索 "商品详情"
{
  rule: '/a\\/shopping\\/\\d*\\/product\\/detail',
  shortRule: '\\d*\\/shpg\\/det',
  path: '/views/shopping/product/detail/detail',
  auth: false,
  meta: {
    hasRef: true,
    businessSrc: 3,
    businessSrcKey: 'id'
  }
}

// 提取:
// pre: 'shopping'
// next: 'product/detail'
```

### 方法3: 使用 findRouter 函数

```javascript
const route = require('../../utils/route/route.js')

// 通过小程序路径查找配置
const config = route.findRouter('views/shopping/product/detail/detail')
console.log(config.rule)  // '/a\\/shopping\\/\\d*\\/product\\/detail'
```

## 最佳实践

### 1. 使用 getPageUrl 批量生成URL

```javascript
// ✅ 推荐: 批量生成,代码清晰
const urls = getPageUrl([
  { name: 'productList', pre: 'shopping', next: 'product/list' },
  { name: 'orderList', pre: 'shopping', next: 'order/list' }
])

// ❌ 不推荐: 手动拼接
const productListUrl = `${domain}a/shopping/${mallId}/product/list`
const orderListUrl = `${domain}a/shopping/${mallId}/order/list`
```

### 2. 使用 commonBehavior 简化跳转

```javascript
// ✅ 推荐: 使用 commonBehavior
Component({
  behaviors: [commonBehavior],
  methods: {
    handleClick() {
      // 自动处理跳转、埋点、授权
    }
  }
})

// ❌ 不推荐: 手动处理
Component({
  methods: {
    handleClick() {
      common.goRoutePage(url, 'navigateTo', false, true)
      common.saAddEventArg({ eventName: 'click' })
    }
  }
})
```

### 3. 检查路由配置是否存在

**在创建新路由之前,务必按顺序检查:**
1. **项目文件夹下的 `config/route.js`** (优先)
2. `Mall/utils/route/routeConfig.js`
3. 是否已有相同的路由规则

### 4. 处理页面栈溢出

```javascript
// goRoutePage 会自动处理
// 当页面栈 > 9 层时,自动使用 reLaunch
common.goRoutePage(url, 'navigateTo') // 内部会自动判断
```

### 5. 权限控制

```javascript
// 方式1: 在 routeConfig.js 中配置 auth 字段
{
  rule: '/a\\/shopping\\/\\d*\\/order\\/confirm',
  path: '/views/shopping/order/confirm/index',
  auth: true  // 需要登录
}

// 方式2: 在调用时指定
common.goRoutePage(url, 'navigateTo', false, true)

// 方式3: 在 WXML 中指定
<view bindtap="tapProxy" data-url="{{orderUrl}}" data-need-auth="true">
  我的订单
</view>
```

## 常见问题

**Q: 如何找到页面的 pre 和 next 值?**
A: 查看 routeConfig.js 中对应页面的 rule 字段,格式为 `/a/{pre}/{mallId}/{next}`,提取即可。

**Q: 什么时候使用 getPageUrl?**
A: 当需要生成多个页面链接时使用,避免手动拼接URL。

**Q: goRoutePage 支持哪些类型的URL?**
A: 支持 H5 风格 (`https://...`) 和小程序路径 (`/pages/...`),推荐使用 H5 风格。

**Q: 如何处理需要登录的页面?**
A: 在 routeConfig.js 中配置 `auth: true`,goRoutePage 会自动检查并跳转到登录页。

**Q: 页面栈超过10层怎么办?**
A: goRoutePage 会自动检测并使用 reLaunch,无需手动处理。

## 相关文件

- **项目路由配置(优先)**: `config/route.js`
- **全局路由配置**: `Mall/utils/route/routeConfig.js`
- **路由实现**: `Mall/utils/route/route.js`
- **工具函数**: `Mall/utils/common.js`
- **额外工具**: `custom/定制通用文件夹/extra/extraUtils/extraUtils.js`
- **组件行为**: `custom/定制通用文件夹/extra/components/commonBehavior.js`