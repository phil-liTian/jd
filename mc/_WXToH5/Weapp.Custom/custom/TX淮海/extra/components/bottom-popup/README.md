# 底部弹窗组件 (bottom-popup)

## 组件介绍

这是一个微信小程序的底部弹窗组件，支持从底部滑出的动画效果，包含遮罩层、标题、关闭按钮、底部操作按钮等功能。

## 功能特性

- ✅ 从底部滑出的动画效果
- ✅ 可自定义高度和背景色
- ✅ 支持遮罩层点击关闭
- ✅ 可配置标题和关闭按钮
- ✅ 支持底部操作按钮
- ✅ 防止页面滚动穿透
- ✅ 暗黑模式适配
- ✅ 响应式设计

## 使用方法

### 1. 引入组件

在页面的 JSON 配置文件中引入组件：

```json
{
  "usingComponents": {
    "bottom-popup": "/components/bottom-popup/bottom-popup"
  }
}
```

### 2. 在页面中使用

```xml
<!-- 基础用法 -->
<bottom-popup show="{{showPopup}}" title="选择操作">
  <view>这里是弹窗内容</view>
</bottom-popup>

<!-- 高级用法 -->
<bottom-popup 
  show="{{showPopup}}" 
  title="确认操作"
  height="70%"
  bg-color="#f5f5f5"
  show-footer="{{true}}"
  confirm-text="确定"
  cancel-text="取消"
  bind:confirm="onConfirm"
  bind:cancel="onCancel"
  bind:close="onClose">
  
  <view class="popup-content">
    <text>确定要执行此操作吗？</text>
  </view>
</bottom-popup>
```

### 3. 页面 JS 逻辑

```javascript
Page({
  data: {
    showPopup: false
  },

  // 显示弹窗
  showPopup() {
    this.setData({ showPopup: true });
  },

  // 确认按钮点击
  onConfirm() {
    console.log('用户点击了确认');
    this.setData({ showPopup: false });
  },

  // 取消按钮点击
  onCancel() {
    console.log('用户点击了取消');
    this.setData({ showPopup: false });
  },

  // 关闭弹窗
  onClose() {
    console.log('弹窗已关闭');
  }
});
```

## 组件属性

| 属性 | 类型 | 默认值 | 说明 |
|------|------|--------|------|
| show | Boolean | false | 是否显示弹窗 |
| mask | Boolean | true | 是否显示遮罩层 |
| height | String | '50%' | 弹窗高度 |
| bg-color | String | '#fff' | 背景颜色 |
| radius | Number | 20 | 圆角大小（rpx） |
| show-header | Boolean | true | 是否显示头部 |
| title | String | '' | 标题文字 |
| show-close | Boolean | true | 是否显示关闭按钮 |
| show-footer | Boolean | false | 是否显示底部按钮区域 |
| show-cancel | Boolean | true | 是否显示取消按钮 |
| cancel-text | String | '取消' | 取消按钮文字 |
| confirm-text | String | '确定' | 确认按钮文字 |
| mask-closable | Boolean | true | 点击遮罩是否关闭 |

## 组件事件

| 事件名 | 说明 | 回调参数 |
|--------|------|----------|
| open | 弹窗打开时触发 | - |
| close | 弹窗关闭时触发 | - |
| confirm | 确认按钮点击时触发 | - |
| cancel | 取消按钮点击时触发 | - |

## 组件方法

| 方法名 | 说明 |
|--------|------|
| open() | 显示弹窗 |
| close() | 关闭弹窗 |

## 使用示例

### 示例1：基础底部弹窗

```xml
<bottom-popup show="{{showBase}}" title="基础弹窗">
  <view style="padding: 40rpx; text-align: center;">
    <text>这是一个基础底部弹窗</text>
  </view>
</bottom-popup>

<button bindtap="showBasePopup">显示基础弹窗</button>
```

```javascript
Page({
  data: {
    showBase: false
  },
  
  showBasePopup() {
    this.setData({ showBase: true });
  }
});
```

### 示例2：带操作按钮的弹窗

```xml
<bottom-popup 
  show="{{showAction}}" 
  title="操作确认"
  show-footer="{{true}}"
  bind:confirm="handleConfirm"
  bind:cancel="handleCancel">
  
  <view style="padding: 40rpx;">
    <text>确定要删除这个项目吗？</text>
  </view>
</bottom-popup>

<button bindtap="showActionPopup">显示操作弹窗</button>
```

```javascript
Page({
  data: {
    showAction: false
  },
  
  showActionPopup() {
    this.setData({ showAction: true });
  },
  
  handleConfirm() {
    wx.showToast({ title: '已确认' });
    this.setData({ showAction: false });
  },
  
  handleCancel() {
    wx.showToast({ title: '已取消' });
    this.setData({ showAction: false });
  }
});
```

### 示例3：自定义样式弹窗

```xml
<bottom-popup 
  show="{{showCustom}}" 
  title="自定义样式"
  height="60%"
  bg-color="#f8f8f8"
  radius="30"
  mask-closable="{{false}}">
  
  <view style="padding: 40rpx;">
    <view style="background: #fff; padding: 30rpx; border-radius: 20rpx; margin-bottom: 20rpx;">
      <text>自定义背景色和圆角</text>
    </view>
    <view style="background: #fff; padding: 30rpx; border-radius: 20rpx;">
      <text>点击遮罩不会关闭</text>
    </view>
  </view>
</bottom-popup>

<button bindtap="showCustomPopup">显示自定义弹窗</button>
```

## 注意事项

1. **层级问题**：组件的 z-index 设置为 999，确保在最上层显示
2. **滚动穿透**：组件内部已处理滚动穿透问题
3. **动画性能**：使用 CSS 动画，性能较好
4. **兼容性**：支持微信小程序基础库 2.0.0 及以上版本

## 更新日志

### v1.0.0
- 初始版本发布
- 支持基础底部弹窗功能
- 支持动画效果和自定义样式