# mc-loading 加载提示组件

加载状态提示组件,用于数据加载时的等待状态展示。

## 基本用法

### 1. 引入组件

```json
{
  "usingComponents": {
    "mc-loading": "/components/mc-loading/mc-loading"
  }
}
```

### 2. 使用组件

```xml
<!-- 基础用法 -->
<mc-loading show="{{loading}}"></mc-loading>

<!-- 指定动画类型 -->
<mc-loading show="{{loading}}" mode="circle"></mc-loading>
```

### 3. 控制显示

```javascript
Page({
  data: {
    loading: false
  },
  
  async loadData() {
    this.setData({ loading: true })
    
    try {
      const res = await fetchData()
      // 处理数据
    } finally {
      this.setData({ loading: false })
    }
  }
})
```

## 属性说明

| 属性 | 类型 | 默认值 | 必填 | 说明 |
|-----|------|--------|------|------|
| show | Boolean | true | 否 | 是否显示加载状态 |
| mode | String | 'circle' | 否 | 动画类型 |

### mode 动画类型

| 值 | 说明 |
|----|------|
| circle | 圆形旋转动画(默认) |
| dots | 点状加载动画 |

## 使用示例

### 页面加载

```xml
<view class="page">
  <mc-loading show="{{pageLoading}}"></mc-loading>
  
  <view wx:if="{{!pageLoading && list.length > 0}}">
    <view wx:for="{{list}}" wx:key="id">{{item.name}}</view>
  </view>
</view>
```

### 局部加载

```xml
<view class="container">
  <mc-loading show="{{containerLoading}}" wx:if="{{containerLoading}}"></mc-loading>
  
  <view class="content" wx:else>
    内容区域
  </view>
</view>
```

### 配合请求使用

```javascript
Page({
  data: {
    loading: false
  },
  
  async fetchList() {
    this.setData({ loading: true })
    
    try {
      const res = await common.invokeAPI('getList', params)
      this.setData({ list: res.data })
    } catch (error) {
      common.showToast('加载失败', 'none')
    } finally {
      this.setData({ loading: false })
    }
  }
})
```

## 注意事项

1. 组件使用 `hidden` 属性控制显示,不会销毁组件实例
2. 默认显示状态,建议初始值设为 `false`
3. 可以配合 `wx:if` 使用,实现条件渲染
4. 不支持遮罩层,需要时可配合 `mc-dialog` 使用

## 相关组件

- [`mc-empty`](empty.md) - 空状态组件
- [`mc-dialog`](dialog.md) - 对话框组件