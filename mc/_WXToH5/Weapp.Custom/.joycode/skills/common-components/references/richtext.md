# mc-richtext 富文本组件

富文本组件，用于渲染富文本内容，支持 HTML 标签解析和样式展示。

## 基本用法

### 1. 引入组件

```json
{
  "usingComponents": {
    "mc-richtext": "/components/mc-richtext/mc-richtext"
  }
}
```

### 2. 使用组件

```xml
<mc-richtext text="{{richTextContent}}"></mc-richtext>
```

### 3. 配置数据

```javascript
Page({
  data: {
    richTextContent: '<p>这是<strong>富文本</strong>内容</p><ul><li>列表项1</li><li>列表项2</li></ul>'
  }
})
```

## 属性说明

| 属性 | 类型 | 默认值 | 必填 | 说明 |
|-----|------|--------|------|------|
| text | String | '' | 是 | 富文本内容 |

## 使用示例

### 基础用法

```xml
<mc-richtext text="{{content}}"></mc-richtext>
```

```javascript
Page({
  data: {
    content: '<p>欢迎使用富文本组件</p>'
  }
})
```

### 活动规则

```xml
<mc-richtext text="{{rules}}"></mc-richtext>
```

```javascript
Page({
  data: {
    rules: `
      <h3>活动规则</h3>
      <ol>
        <li>活动时间：2024年1月1日-12月31日</li>
        <li>参与对象：所有会员用户</li>
        <li>活动奖励：积分、优惠券等</li>
      </ol>
    `
  }
})
```

### 商品详情

```xml
<view class="product-detail">
  <view class="title">商品详情</view>
  <mc-richtext text="{{productDetail}}"></mc-richtext>
</view>
```

```javascript
Page({
  data: {
    productDetail: '<p><strong>商品特点：</strong></p><p>1. 高品质材料</p><p>2. 精美设计</p>'
  },
  
  async onLoad() {
    const res = await common.invokeAPI('getProductDetail', { id: 123 })
    this.setData({ productDetail: res.data.detail })
  }
})
```

## 注意事项

1. 支持常见的 HTML 标签
2. 样式需要在富文本内容中内联定义
3. 图片链接需要使用完整 URL
4. 复杂的 HTML 结构可能需要额外处理

## 相关组件

- [marquee.md](marquee.md) - 跑马灯组件