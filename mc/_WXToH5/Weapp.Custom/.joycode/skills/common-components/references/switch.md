# mc-switch 开关组件

> **扩展组件路径**: `custom/定制通用文件夹/extra/components/mc-switch`

开关组件，支持自定义颜色、禁用状态、动画效果，功能完善，推荐优先使用。

## 基本用法

### 1. 引入组件

```json
{
  "usingComponents": {
    "mc-switch": "/custom/定制通用文件夹/extra/components/mc-switch/index"
  }
}
```

### 2. 使用组件

```xml
<mc-switch checked="{{switchValue}}" bind:change="handleSwitchChange"></mc-switch>
```

### 3. 控制开关

```javascript
Page({
  data: {
    switchValue: false
  },
  
  handleSwitchChange(e) {
    const value = e.detail
    this.setData({ switchValue: value })
    console.log('开关状态:', value)
  }
})
```

## 属性说明

| 属性 | 类型 | 默认值 | 必填 | 说明 |
|-----|------|--------|------|------|
| checked | Boolean | false | 否 | 是否选中 |
| color | String | 无 | 否 | 选中时的背景颜色 |
| unCheckColor | String | 无 | 否 | 未选中时的背景颜色 |
| disabled | Boolean | false | 否 | 是否禁用 |

## 事件说明

| 事件名 | 说明 | 回调参数 |
|--------|------|---------|
| bind:change | 开关状态改变时触发 | e.detail = Boolean |

## 使用示例

### 基础用法

```xml
<mc-switch checked="{{switchValue}}" bind:change="handleSwitchChange"></mc-switch>
```

```javascript
Page({
  data: {
    switchValue: false
  },
  
  handleSwitchChange(e) {
    this.setData({ switchValue: e.detail })
  }
})
```

### 自定义颜色

```xml
<mc-switch 
  checked="{{switchValue}}" 
  color="#07c160"
  unCheckColor="#e5e5e5"
  bind:change="handleSwitchChange"
></mc-switch>
```

### 禁用状态

```xml
<mc-switch 
  checked="{{switchValue}}" 
  disabled="{{true}}"
></mc-switch>
```

### 设置项开关

```xml
<view class="setting-item">
  <view class="setting-label">消息通知</view>
  <mc-switch 
    checked="{{notification}}" 
    bind:change="handleNotificationChange"
  ></mc-switch>
</view>

<view class="setting-item">
  <view class="setting-label">自动播放</view>
  <mc-switch 
    checked="{{autoPlay}}" 
    bind:change="handleAutoPlayChange"
  ></mc-switch>
</view>
```

```javascript
Page({
  data: {
    notification: true,
    autoPlay: false
  },
  
  handleNotificationChange(e) {
    this.setData({ notification: e.detail })
    // 保存设置
    this.saveSettings()
  },
  
  handleAutoPlayChange(e) {
    this.setData({ autoPlay: e.detail })
    // 保存设置
    this.saveSettings()
  },
  
  async saveSettings() {
    const { notification, autoPlay } = this.data
    await common.invokeAPI('saveSettings', { notification, autoPlay })
    common.showToast('设置已保存', 'success')
  }
})
```

### 条件开关

```xml
<mc-switch 
  checked="{{agree}}" 
  bind:change="handleAgreeChange"
></mc-switch>
<view class="tip">我已阅读并同意《用户协议》</view>
```

```javascript
Page({
  data: {
    agree: false
  },
  
  handleAgreeChange(e) {
    this.setData({ agree: e.detail })
  }
})
```

### 深色主题

```xml
<mc-switch 
  checked="{{darkMode}}" 
  color="#667eea"
  unCheckColor="#2d2d2d"
  bind:change="handleDarkModeChange"
></mc-switch>
```

```javascript
Page({
  data: {
    darkMode: false
  },
  
  handleDarkModeChange(e) {
    const darkMode = e.detail
    this.setData({ darkMode })
    // 切换主题
    wx.setStorageSync('darkMode', darkMode)
  }
})
```

## 注意事项

1. 组件包含动画效果，开关切换时有流畅的过渡动画
2. 动画期间不可重复点击，防止动画冲突
3. 禁用状态下无法切换开关状态
4. 可以通过 color 和 unCheckColor 自定义开关颜色
5. 组件支持双向数据绑定

## 相关组件

- [search.md](search.md) - 搜索框组件
- [delinput.md](delinput.md) - 删除输入框组件