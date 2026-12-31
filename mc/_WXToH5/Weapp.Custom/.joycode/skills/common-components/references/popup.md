# mc-popup 通用弹窗组件

> **扩展组件路径**: `custom/定制通用文件夹/extraComponents/mc-popup`

通用弹窗组件，支持多 slot、自定义样式、动画效果，功能完善，推荐优先使用。

## 基本用法

### 1. 引入组件

```json
{
  "usingComponents": {
    "mc-popup": "/custom/定制通用文件夹/extraComponents/mc-popup/index"
  }
}
```

### 2. 使用组件

```xml
<mc-popup 
  isShow="{{showPopup}}" 
  title="弹窗标题"
  bind:close="handleClose"
>
  <view slot="content">弹窗内容</view>
</mc-popup>
```

### 3. 控制显示

```javascript
Page({
  data: {
    showPopup: false
  },
  
  showPopup() {
    this.setData({ showPopup: true })
  },
  
  handleClose() {
    this.setData({ showPopup: false })
  }
})
```

## 属性说明

| 属性 | 类型 | 默认值 | 必填 | 说明 |
|-----|------|--------|------|------|
| isShow | Boolean | false | 是 | 是否显示弹窗 |
| title | String | '提示标题' | 否 | 弹窗标题 |
| showMask | Boolean | true | 否 | 是否显示遮罩层 |
| maskTapClose | Boolean | false | 否 | 点击遮罩是否关闭 |
| showClose | Boolean | true | 否 | 是否显示关闭按钮 |
| showSafeBottom | Boolean | true | 否 | 是否显示安全区域底部 |
| maxHeight | String | '70vh' | 否 | 弹窗最大高度 |
| panelStyle | String | '' | 否 | 弹窗面板自定义样式 |
| bottom | String | '0' | 否 | 弹窗距底部距离 |

## 事件说明

| 事件名 | 说明 | 回调参数 |
|--------|------|---------|
| bind:close | 关闭弹窗时触发 | 无 |

## 使用示例

### 基础弹窗

```xml
<mc-popup isShow="{{show}}" title="提示">
  <view slot="content">这是弹窗内容</view>
</mc-popup>
```

### 点击遮罩关闭

```xml
<mc-popup 
  isShow="{{show}}" 
  title="提示"
  maskTapClose="{{true}}"
  bind:close="handleClose"
>
  <view slot="content">点击遮罩可关闭</view>
</mc-popup>
```

### 自定义高度和样式

```xml
<mc-popup 
  isShow="{{show}}" 
  title="商品详情"
  maxHeight="80vh"
  panelStyle="background: #f5f5f5;"
>
  <view slot="content">商品详情内容</view>
</mc-popup>
```

### 无标题弹窗

```xml
<mc-popup isShow="{{show}}" showClose="{{true}}">
  <view slot="content">
    <view class="custom-title">自定义标题</view>
    <view class="custom-content">内容区域</view>
  </view>
</mc-popup>
```

### 多 Slot 使用

```xml
<mc-popup isShow="{{show}}" title="多内容弹窗">
  <view slot="content">
    <view>内容区域1</view>
    <view>内容区域2</view>
  </view>
  <view slot="footer">
    <button bindtap="handleConfirm">确认</button>
  </view>
</mc-popup>
```

## 外部样式类

组件支持外部样式类自定义样式:

| 样式类名 | 说明 |
|---------|------|
| panel-class | 弹窗面板样式 |
| title-class | 标题样式 |
| mask-class | 遮罩层样式 |
| safe-bottom-class | 安全区域底部样式 |

```xml
<mc-popup 
  isShow="{{show}}" 
  panel-class="custom-panel"
  title-class="custom-title"
>
  <view slot="content">自定义样式</view>
</mc-popup>
```

```scss
.custom-panel {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  border-radius: 32rpx 32rpx 0 0;
}

.custom-title {
  color: #fff;
  font-size: 36rpx;
}
```

## 注意事项

1. 组件支持多 slot，默认 slot 名称为 `content`
2. 弹窗显示时有动画效果，关闭时也有动画
3. `isShow` 变化时会自动处理动画和显示状态
4. 支持安全区域适配，自动处理 iPhone X 等机型
5. 推荐优先使用此组件，功能比 `mc-dialog` 更完善

## 相关组件

- [dialog.md](dialog.md) - 对话框组件
- [confirm-enhanced.md](confirm-enhanced.md) - 增强确认框