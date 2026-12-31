# 组件行为 (commonBehavior)

集成所有工具函数、自动埋点、消息订阅的组件行为。

## 导入方式

```javascript
import commonBehavior from '../../custom/定制通用文件夹/extra/components/commonBehavior'
```

## 功能特性

- ✅ 集成所有 common 工具函数
- ✅ 自动处理跳转 (gotoPage)
- ✅ 自动处理埋点 (tapProxy)
- ✅ 自动处理消息订阅
- ✅ 封装图片处理方法

## 使用示例

```javascript
import commonBehavior from '../../custom/定制通用文件夹/extra/components/commonBehavior'

Component({
  behaviors: [commonBehavior],
  
  methods: {
    handleClick() {
      // 可直接使用 common 中的所有方法
      this.showToast('点击成功')
      const uid = this.getUid()
      
      // 图片处理
      const img = this.dealWidthImage(imgUrl, {width: 200, height: 200})
    }
  }
})
```

## WXML 中使用

### 基础跳转

```xml
<view bindtap="gotoPage" data-url="/pages/detail">
  跳转详情页
</view>
```

### 带埋点的跳转

```xml
<view bindtap="tapProxy" data-url="/pages/detail" data-eventarg="{{ {eventName: 'click_detail'} }}">
  带埋点的跳转
</view>
```

### 消息订阅

```xml
<button bindtap="tapProxy" data-msgkey="order_success">
  订阅消息
</button>
```

### 需要登录的跳转

```xml
<view bindtap="tapProxy" data-url="/pages/order" data-need-auth="true">
  我的订单
</view>
```

### 图片处理

```xml
<image src="{{ dealWidthImage(imgUrl, {width: 200, height: 200}) }}"></image>
```

## 完整示例

```javascript
import commonBehavior from '../../custom/定制通用文件夹/extra/components/commonBehavior'

Component({
  behaviors: [commonBehavior],
  
  properties: {
    productId: String
  },
  
  data: {
    productUrl: ''
  },
  
  lifetimes: {
    attached() {
      // 使用集成的方法
      const urls = this.getPageUrl([
        { name: 'product', pre: 'shopping', next: 'product/detail' }
      ])
      this.setData({ ...urls })
    }
  },
  
  methods: {
    handleCustom() {
      // 自定义逻辑
      if (!this.isLogin()) {
        this.goAuthPage()
        return
      }
      
      // 其他逻辑
      this.saAddEventArg({
        eventName: 'custom_action',
        productId: this.data.productId
      })
    }
  }
})
```

## 可用方法

所有 `common` 中的方法都可以直接通过 `this` 调用:

- `this.showToast()`
- `this.copy()`
- `this.isLogin()`
- `this.getUid()`
- `this.goRoutePage()`
- `this.saAddEventArg()`
- `this.dealWidthImage()`
- ... 等等

## 相关文件

- **行为实现**: `custom/定制通用文件夹/extra/components/commonBehavior.js`