# mc-dialog 对话框组件

对话框/模态框组件,用于展示重要信息或需要用户确认的操作。

## 基本用法

### 1. 引入组件

```json
{
  "usingComponents": {
    "mc-dialog": "/components/mc-dialog/mc-dialog"
  }
}
```

### 2. 使用组件

```xml
<mc-dialog isShow="{{dialogVisible}}" content="{{dialogContent}}" bind:HandleConfirm="handleConfirm" bind:HandleCanle="handleCancel">
  <view>对话框内容</view>
</mc-dialog>
```

### 3. 控制显示

```javascript
Page({
  data: {
    dialogVisible: false,
    dialogContent: {
      tit: '提示',
      subtit: '这是副标题',
      cancleBtn: '取消',
      confirmBtn: '确认',
      isShowBottomBtn: true,
      isShowClose: true,
      backgroundcolor: '#fff',
      height: '764'
    }
  },
  
  showDialog() {
    this.setData({ dialogVisible: true })
  },
  
  handleConfirm() {
    console.log('确认')
    this.setData({ dialogVisible: false })
  },
  
  handleCancel() {
    console.log('取消')
    this.setData({ dialogVisible: false })
  }
})
```

## 属性说明

| 属性 | 类型 | 默认值 | 必填 | 说明 |
|-----|------|--------|------|------|
| isShow | Boolean | false | 是 | 是否显示对话框 |
| content | Object | {} | 是 | 对话框配置对象 |

### content 对象属性

| 属性 | 类型 | 默认值 | 说明 |
|-----|------|--------|------|
| tit | String | '' | 标题 |
| subtit | String | '' | 副标题 |
| cancleBtn | String | '取消' | 取消按钮文字,为空不显示 |
| confirmBtn | String | '确认' | 确认按钮文字 |
| isShowBottomBtn | Boolean | true | 是否显示底部按钮 |
| isShowClose | Boolean | true | 是否显示关闭按钮 |
| backgroundcolor | String | '#fff' | 背景颜色 |
| background | String | '' | 背景样式 |
| height | String | '764' | 对话框高度(rpx) |

## 事件说明

| 事件名 | 说明 | 回调参数 |
|--------|------|---------|
| bind:HandleConfirm | 点击确认按钮触发 | 无 |
| bind:HandleCanle | 点击取消/关闭按钮触发 | 无 |

## 使用示例

### 自定义内容对话框

```xml
<mc-dialog isShow="{{showCustom}}" content="{{customContent}}" bind:HandleConfirm="confirmCustom">
  <view class="custom-content">
    <view>自定义内容区域</view>
    <view>支持任意组件</view>
  </view>
</mc-dialog>
```

### 无底部按钮对话框

```javascript
data: {
  noBtnContent: {
    tit: '提示',
    subtit: '3秒后自动关闭',
    isShowBottomBtn: false
  }
}
```

### 自定义高度和背景

```javascript
data: {
  customStyle: {
    tit: '活动规则',
    height: '800',
    backgroundcolor: '#f5f5f5'
  }
}
```

## 注意事项

1. 对话框显示时会阻止页面滚动
2. 点击遮罩层会触发 `HandleCanle` 事件
3. 组件使用 slot 插槽,支持自定义内容
4. 对话框高度包含安全区域高度

## 相关组件

- [`mc-confirm`](confirm.md) - 确认框组件
- [`mc-popad`](popad.md) - 广告弹窗组件