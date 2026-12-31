# 页面行为 (pageBehaviors)

自动处理下拉刷新和页面滚动的页面行为。

## 导入方式

```javascript
import pageBehaviors from '../../custom/定制通用文件夹/extra/behaviors/pageBehaviors'
```

## 功能特性

- ✅ 自动处理下拉刷新
- ✅ 动态改变导航栏背景透明度
- ✅ 使用防抖优化滚动性能
- ✅ 自动管理页面状态

## 使用示例

```javascript
import pageBehaviors from '../../custom/定制通用文件夹/extra/behaviors/pageBehaviors'

Page({
  behaviors: [pageBehaviors],
  
  data: {
    top: 0, // 滚动阈值(可选,默认为0)
  },
  
  async init(options) {
    // 页面初始化逻辑
    const data = await this.loadData()
    this.setData({ ...data })
  },
  
  async loadData() {
    // 加载数据
    const res = await common.invokeAPI({
      url: '/api/data',
      method: 'GET'
    })
    return res
  }
})
```

## 效果说明

### 导航栏背景变化

- **滚动超过 `top` 阈值**: 导航栏变白色
- **滚动 < 60px**: 导航栏完全透明
- **滚动 60px ~ 导航栏高度**: 背景渐变

### 下拉刷新

```javascript
// 自动触发 init 方法
// 无需手动调用 wx.stopPullDownRefresh()
// behavior 会自动处理
```

## WXML 配合

```xml
<view style="background: {{backgroundValue}}">
  <!-- 页面内容 -->
</view>
```

## 注意事项

1. 需要在页面 JSON 中启用下拉刷新:
```json
{
  "enablePullDownRefresh": true
}
```

2. `init` 方法会在下拉刷新时自动调用

3. 滚动事件已自动使用防抖优化

## 相关文件

- **行为实现**: `custom/定制通用文件夹/extra/behaviors/pageBehaviors.js`