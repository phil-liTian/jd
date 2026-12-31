# mc-star 星级评分组件

星级评分组件，支持显示评分、选择评分等功能，常用于商品评价、店铺评分等场景。

## 基本用法

### 1. 引入组件

```json
{
  "usingComponents": {
    "mc-star": "/components/mc-star/mc-star"
  }
}
```

### 2. 使用组件

```xml
<!-- 显示评分 -->
<mc-star value="4.5"></mc-star>

<!-- 选择评分 -->
<mc-star value="{{rating}}" bind:change="handleRating"></mc-star>
```

### 3. 控制数据

```javascript
Page({
  data: {
    rating: 0
  },
  
  handleRating(e) {
    const value = e.detail.value
    this.setData({ rating: value })
    console.log('选择的评分:', value)
  }
})
```

## 属性说明

| 属性 | 类型 | 默认值 | 必填 | 说明 |
|-----|------|--------|------|------|
| value | Number | 0 | 是 | 评分值(0-5) |
| size | Number | 32 | 否 | 星星大小(rpx) |
| disabled | Boolean | false | 否 | 是否只读 |
| color | String | '#FFB800' | 否 | 激活星星颜色 |
| voidColor | String | '#E0E0E0' | 否 | 未激活星星颜色 |

## 事件说明

| 事件名 | 说明 | 回调参数 |
|--------|------|---------|
| bind:change | 选择评分时触发 | e.detail = {value} |

## 使用示例

### 基础用法

```xml
<mc-star value="4"></mc-star>
```

### 显示评分

```xml
<view class="rating">
  <mc-star value="{{productRating}}" disabled="{{true}}"></mc-star>
  <text>{{productRating}}分</text>
</view>
```

```javascript
Page({
  data: {
    productRating: 4.5
  }
})
```

### 选择评分

```xml
<view class="rating-input">
  <text>请评分：</text>
  <mc-star value="{{userRating}}" bind:change="handleRating"></mc-star>
</view>
```

```javascript
Page({
  data: {
    userRating: 0
  },
  
  handleRating(e) {
    this.setData({ userRating: e.detail.value })
  }
})
```

### 商品评价

```xml
<view class="review-form">
  <view class="form-item">
    <text>商品评分：</text>
    <mc-star value="{{productScore}}" bind:change="handleProductScore"></mc-star>
  </view>
  
  <view class="form-item">
    <text>物流评分：</text>
    <mc-star value="{{deliveryScore}}" bind:change="handleDeliveryScore"></mc-star>
  </view>
  
  <view class="form-item">
    <text>服务评分：</text>
    <mc-star value="{{serviceScore}}" bind:change="handleServiceScore"></mc-star>
  </view>
</view>
```

```javascript
Page({
  data: {
    productScore: 5,
    deliveryScore: 5,
    serviceScore: 5
  },
  
  handleProductScore(e) {
    this.setData({ productScore: e.detail.value })
  },
  
  handleDeliveryScore(e) {
    this.setData({ deliveryScore: e.detail.value })
  },
  
  handleServiceScore(e) {
    this.setData({ serviceScore: e.detail.value })
  }
})
```

### 自定义样式

```xml
<mc-star 
  value="{{rating}}"
  size="48"
  color="#ff6b6b"
  voidColor="#e0e0e0"
></mc-star>
```

### 店铺评分

```xml
<view class="store-rating">
  <view class="store-info">
    <text class="store-name">{{storeName}}</text>
    <mc-star value="{{storeRating}}" disabled="{{true}}" size="24"></mc-star>
    <text class="rating-text">{{storeRating}}分</text>
  </view>
</view>
```

```javascript
Page({
  data: {
    storeName: '某某店铺',
    storeRating: 4.8
  }
})
```

## 注意事项

1. `value` 范围为 0-5，支持小数
2. `disabled` 为 true 时，组件只读，不可点击
3. 支持半星显示
4. 可以通过 `size` 调整星星大小
5. 支持自定义激活和未激活颜色

## 相关组件

- [swiper.md](swiper.md) - 轮播图组件