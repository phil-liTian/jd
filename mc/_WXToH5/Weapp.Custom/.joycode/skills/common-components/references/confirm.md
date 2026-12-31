# mc-confirm 确认框组件

确认框组件，用于需要用户确认的操作，支持单按钮/双按钮模式。

## 基本用法

### 1. 引入组件

```json
{
  "usingComponents": {
    "mc-confirm": "/components/mc-confirm/mc-confirm"
  }
}
```

### 2. 使用组件

```xml
<mc-confirm 
  isShow="{{showConfirm}}" 
  title="提示"
  content="确认删除吗?"
  bind:confirm="handleConfirm"
  bind:cancel="handleCancel"
></mc-confirm>
```

### 3. 控制显示

```javascript
Page({
  data: {
    showConfirm: false
  },
  
  showConfirmDialog() {
    this.setData({ showConfirm: true })
  },
  
  handleConfirm() {
    console.log('确认')
    this.setData({ showConfirm: false })
  },
  
  handleCancel() {
    console.log('取消')
    this.setData({ showConfirm: false })
  }
})
```

## 属性说明

| 属性 | 类型 | 默认值 | 必填 | 说明 |
|-----|------|--------|------|------|
| isShow | Boolean | false | 是 | 是否显示确认框 |
| title | String | '提示标题' | 否 | 标题 |
| content | String | '提示内容' | 否 | 内容 |
| isShowTitle | Boolean | true | 否 | 是否显示标题 |
| modalType | String | 'normal' | 否 | 模态框类型 |
| btnType | Number/String | 2 | 否 | 按钮个数(1或2) |
| cancelText | String | '取消' | 否 | 取消按钮文字 |
| confirmText | String | '确定' | 否 | 确认按钮文字 |
| isShowMaskCancel | Boolean | true | 否 | 点击遮罩是否取消 |
| isCTBold | Boolean | false | 否 | 内容是否加粗 |
| hasBtn | Boolean | true | 否 | 是否显示按钮 |
| isShare | Boolean | false | 否 | 是否显示分享按钮 |
| useRichText | Boolean | false | 否 | 是否使用富文本 |
| IsGrayTheme | String | '' | 否 | 黑白主题 |
| confirmbtnDisable | Boolean | false | 否 | 确认按钮是否禁用 |

### modalType 类型说明

| 值 | 说明 |
|----|------|
| normal | 正常模式(默认) |
| customCon | 自定义内容模式 |
| customTC | 自定义标题内容模式 |
| customQuan | 自定义券模式 |
| customQuan1 | 自定义券模式1 |
| customToast | 自定义Toast模式 |
| storedCard | 储值卡模式 |
| interModal | 交互模式 |

## 事件说明

| 事件名 | 说明 | 回调参数 |
|--------|------|---------|
| bind:confirm | 点击确认按钮触发 | 无 |
| bind:cancel | 点击取消按钮触发 | 无 |

## 使用示例

### 单按钮确认框

```xml
<mc-confirm 
  isShow="{{show}}" 
  title="提示"
  content="操作成功"
  btnType="1"
  bind:confirm="handleConfirm"
></mc-confirm>
```

### 双按钮确认框

```xml
<mc-confirm 
  isShow="{{show}}" 
  title="删除确认"
  content="确认删除此项目吗?"
  cancelText="取消"
  confirmText="删除"
  bind:confirm="handleConfirm"
  bind:cancel="handleCancel"
></mc-confirm>
```

### 自定义按钮文字

```xml
<mc-confirm 
  isShow="{{show}}" 
  title="提示"
  content="是否保存修改?"
  cancelText="不保存"
  confirmText="保存"
  bind:confirm="handleConfirm"
></mc-confirm>
```

### 无标题确认框

```xml
<mc-confirm 
  isShow="{{show}}" 
  isShowTitle="{{false}}"
  content="确认提交吗?"
  bind:confirm="handleConfirm"
></mc-confirm>
```

### 自定义内容（使用 slot）

```xml
<mc-confirm 
  isShow="{{show}}" 
  title="自定义内容"
  modalType="customCon"
  bind:confirm="handleConfirm"
>
  <view class="custom-content">
    <view>自定义内容1</view>
    <view>自定义内容2</view>
  </view>
</mc-confirm>
```

### 内容加粗

```xml
<mc-confirm 
  isShow="{{show}}" 
  title="重要提示"
  content="此操作不可撤销"
  isCTBold="{{true}}"
  bind:confirm="handleConfirm"
></mc-confirm>
```

### 禁用确认按钮

```xml
<mc-confirm 
  isShow="{{show}}" 
  title="提示"
  content="请先完成操作"
  confirmbtnDisable="{{true}}"
  bind:cancel="handleCancel"
></mc-confirm>
```

### 富文本内容

```xml
<mc-confirm 
  isShow="{{show}}" 
  title="活动规则"
  content="{{richTextContent}}"
  useRichText="{{true}}"
  bind:confirm="handleConfirm"
></mc-confirm>
```

```javascript
Page({
  data: {
    richTextContent: '<p>活动规则内容</p><ul><li>规则1</li><li>规则2</li></ul>'
  }
})
```

## 注意事项

1. `btnType` 为 1 时只显示确认按钮
2. `modalType` 支持多种自定义模式
3. 点击遮罩可取消(根据 `isShowMaskCancel` 控制)
4. 支持 slot 自定义内容
5. 支持富文本内容展示
6. 确认按钮可禁用

## 相关组件

- [confirm-enhanced.md](confirm-enhanced.md) - 增强确认框组件(推荐)
- [dialog.md](dialog.md) - 对话框组件