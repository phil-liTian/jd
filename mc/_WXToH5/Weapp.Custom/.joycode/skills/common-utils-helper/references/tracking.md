# 统计埋点

微信小程序统计埋点函数完整指南。

## 导入方式

```javascript
const common = require('../../utils/common.js')
```

## 快速参考

| 函数 | 用途 | 参数说明 |
|-----|------|---------|
| `saSetPageData(data)` | 设置页面数据 | { pageName, pageType, ... } |
| `saAddEventArg(data)` | 添加事件参数 | { eventName, ...其他参数 } |
| `saSetUtmData(data)` | 设置UTM数据 | { source, medium, campaign, ... } |
| `saTrackOpts(options)` | 追踪选项 | options对象 |

## 使用示例

### 页面埋点

```javascript
Page({
  onLoad() {
    // 设置页面数据
    common.saSetPageData({
      pageName: '商品详情',
      pageType: 'detail',
      categoryId: '123'
    })
  }
})
```

### 事件埋点

```javascript
Page({
  handleClick() {
    // 添加事件参数
    common.saAddEventArg({
      eventName: 'click_buy_button',
      productId: this.data.productId,
      productName: this.data.productName,
      price: this.data.price
    })
  }
})
```

### 设置UTM数据

```javascript
// 设置渠道追踪数据
common.saSetUtmData({
  source: 'wechat',
  medium: 'miniprogram',
  campaign: 'spring_sale',
  content: 'banner_1'
})
```

### 追踪选项

```javascript
// 高级追踪配置
common.saTrackOpts({
  pageName: '订单确认',
  eventName: 'submit_order',
  properties: {
    orderId: '123456',
    amount: 99.99
  }
})
```

## 使用场景

### 商品详情页埋点

```javascript
Page({
  data: {
    productId: '',
    productName: ''
  },
  
  onLoad(options) {
    // 页面埋点
    common.saSetPageData({
      pageName: '商品详情',
      pageType: 'detail',
      productId: options.id
    })
    
    // 加载商品信息
    this.loadProduct(options.id)
  },
  
  handleBuy() {
    // 点击购买按钮埋点
    common.saAddEventArg({
      eventName: 'click_buy_button',
      productId: this.data.productId,
      productName: this.data.productName
    })
    
    // 跳转到订单确认页
    common.goRoutePage('/pages/order/confirm')
  }
})
```

## 最佳实践

```javascript
// ✅ 推荐: 页面进入时埋点
onLoad() {
  common.saSetPageData({
    pageName: '商品详情',
    pageType: 'detail'
  })
}

// ✅ 推荐: 关键操作埋点
handleClick() {
  common.saAddEventArg({
    eventName: 'click_buy_button',
    productId: this.data.productId
  })
}
```

## 相关文件

- **工具函数**: `Mall/utils/common.js`
- **统计工具**: `Mall/utils/statistics/statistics.js`