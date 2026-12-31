# mc-empty 空状态组件

空状态提示组件,用于列表为空、加载失败等场景的友好提示。

## 基本用法

### 1. 引入组件

```json
{
  "usingComponents": {
    "mc-empty": "/components/mc-empty/mc-empty"
  }
}
```

### 2. 使用组件

```xml
<!-- 基础用法 -->
<mc-empty text="暂无数据"></mc-empty>

<!-- 自定义图片 -->
<mc-empty text="暂无数据" src="/static/images/empty.png"></mc-empty>

<!-- 设置上边距 -->
<mc-empty text="暂无数据" marginTop="100"></mc-empty>
```

## 属性说明

| 属性 | 类型 | 默认值 | 必填 | 说明 |
|-----|------|--------|------|------|
| text | String | '暂无数据' | 否 | 文字提示 |
| src | String | '' | 否 | 图片路径(绝对路径) |
| marginTop | String/Number | 0 | 否 | 组件到上一个元素的间距,单位rpx |

## 使用示例

### 空列表

```xml
<view class="page">
  <view wx:if="{{list.length > 0}}">
    <view wx:for="{{list}}" wx:key="id">{{item.name}}</view>
  </view>
  
  <mc-empty wx:else text="暂无数据" marginTop="200"></mc-empty>
</view>
```

### 搜索无结果

```xml
<mc-empty wx:if="{{searchResult.length === 0}}" text="未找到相关内容" marginTop="150"></mc-empty>
```

### 网络错误

```xml
<mc-empty 
  wx:if="{{netError}}" 
  text="网络异常,请稍后重试" 
  src="/static/images/net-error.png"
  marginTop="180"
></mc-empty>
```

### 自定义图片

```javascript
Page({
  data: {
    emptyImg: '/static/images/custom-empty.png'
  }
})
```

```xml
<mc-empty text="购物车是空的" src="{{emptyImg}}"></mc-empty>
```

### 动态控制

```javascript
Page({
  data: {
    list: [],
    loading: false,
    emptyText: '暂无数据'
  },
  
  async loadData() {
    this.setData({ loading: true })
    
    try {
      const res = await fetchData()
      this.setData({ 
        list: res.data,
        emptyText: res.data.length === 0 ? '暂无内容' : ''
      })
    } catch (error) {
      this.setData({ emptyText: '加载失败' })
    } finally {
      this.setData({ loading: false })
    }
  }
})
```

## 注意事项

1. `marginTop` 支持数字(自动添加rpx单位)或字符串
2. `src` 需要使用绝对路径,从 `/` 开始
3. 建议配合 `wx:if`/`wx:else` 使用,避免与正常内容同时显示
4. 可以根据不同场景设置不同的提示文本和图片

## 常见场景配置

| 场景 | text | 建议图片 |
|-----|------|---------|
| 空列表 | 暂无数据 | 空盒子图标 |
| 搜索无结果 | 未找到相关内容 | 放大镜图标 |
| 网络错误 | 网络异常,请稍后重试 | 断网图标 |
| 购物车为空 | 购物车是空的 | 购物车图标 |
| 无订单 | 暂无订单 | 订单图标 |

## 相关组件

- [`mc-loading`](loading.md) - 加载提示组件
- [`mc-dialog`](dialog.md) - 对话框组件