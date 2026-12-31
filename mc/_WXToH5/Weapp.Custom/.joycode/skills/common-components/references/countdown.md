# mc-countdown 倒计时组件

倒计时组件，支持自定义格式、自动更新、结束回调等功能，常用于活动倒计时、限时抢购等场景。

## 基本用法

### 1. 引入组件

```json
{
  "usingComponents": {
    "mc-countdown": "/components/mc-countdown/mc-countdown"
  }
}
```

### 2. 使用组件

```xml
<mc-countdown 
  endTime="{{endTime}}"
  format="dd天hh:mm:ss"
  bind:end="handleEnd"
></mc-countdown>
```

### 3. 配置数据

```javascript
Page({
  data: {
    endTime: '2024-12-31 23:59:59'
  },
  
  handleEnd() {
    console.log('倒计时结束')
    common.showToast('活动已结束', 'none')
  }
})
```

## 属性说明

| 属性 | 类型 | 默认值 | 必填 | 说明 |
|-----|------|--------|------|------|
| endTime | String | 无 | 是 | 结束时间 |
| format | String | 'hh:mm:ss' | 否 | 显示格式 |
| autoStart | Boolean | true | 否 | 是否自动开始 |

## 事件说明

| 事件名 | 说明 | 回调参数 |
|--------|------|---------|
| bind:end | 倒计时结束时触发 | 无 |
| bind:tick | 每秒更新时触发 | e.detail = {days, hours, minutes, seconds} |

## 使用示例

### 基础用法

```xml
<mc-countdown endTime="{{endTime}}"></mc-countdown>
```

```javascript
Page({
  data: {
    endTime: '2024-12-31 23:59:59'
  }
})
```

### 自定义格式

```xml
<!-- 天时分秒 -->
<mc-countdown 
  endTime="{{endTime}}"
  format="dd天hh:mm:ss"
></mc-countdown>

<!-- 时分秒 -->
<mc-countdown 
  endTime="{{endTime}}"
  format="hh:mm:ss"
></mc-countdown>

<!-- 分秒 -->
<mc-countdown 
  endTime="{{endTime}}"
  format="mm:ss"
></mc-countdown>
```

### 限时抢购

```xml
<view class="flash-sale">
  <view class="title">限时抢购</view>
  <view class="countdown">
    <text>距结束：</text>
    <mc-countdown 
      endTime="{{saleEndTime}}"
      format="hh:mm:ss"
      bind:end="handleSaleEnd"
    ></mc-countdown>
  </view>
  <view class="products">
    <!-- 商品列表 -->
  </view>
</view>
```

```javascript
Page({
  data: {
    saleEndTime: '2024-12-31 22:00:00'
  },
  
  handleSaleEnd() {
    common.showToast('抢购已结束', 'none')
    // 刷新活动状态
    this.loadFlashSale()
  }
})
```

### 活动倒计时

```xml
<view class="activity-countdown">
  <text>活动倒计时：</text>
  <mc-countdown 
    endTime="{{activityEndTime}}"
    format="dd天hh时mm分ss秒"
    bind:end="handleActivityEnd"
  ></mc-countdown>
</view>
```

```javascript
Page({
  data: {
    activityEndTime: ''
  },
  
  onLoad() {
    this.loadActivity()
  },
  
  async loadActivity() {
    const res = await common.invokeAPI('getActivityInfo', {})
    this.setData({ activityEndTime: res.data.endTime })
  },
  
  handleActivityEnd() {
    common.showToast('活动已结束', 'none')
  }
})
```

### 倒计时样式

```xml
<view class="countdown-wrapper">
  <mc-countdown 
    endTime="{{endTime}}"
    format="dd:hh:mm:ss"
    bind:tick="handleTick"
  ></mc-countdown>
</view>
```

```javascript
Page({
  data: {
    endTime: '2024-12-31 23:59:59',
    countdown: {}
  },
  
  handleTick(e) {
    const { days, hours, minutes, seconds } = e.detail
    this.setData({ countdown: { days, hours, minutes, seconds } })
  }
})
```

### 多个倒计时

```xml
<view class="countdown-list">
  <view class="countdown-item">
    <text>活动A：</text>
    <mc-countdown endTime="{{activityA}}" format="dd天hh:mm:ss"></mc-countdown>
  </view>
  
  <view class="countdown-item">
    <text>活动B：</text>
    <mc-countdown endTime="{{activityB}}" format="dd天hh:mm:ss"></mc-countdown>
  </view>
</view>
```

```javascript
Page({
  data: {
    activityA: '2024-12-25 00:00:00',
    activityB: '2024-12-31 23:59:59'
  }
})
```

## 注意事项

1. `endTime` 格式支持：'YYYY-MM-DD HH:mm:ss' 或时间戳
2. `format` 支持的占位符：dd(天)、hh(时)、mm(分)、ss(秒)
3. 倒计时为 0 时会自动停止并触发 `end` 事件
4. 组件会自动处理时间格式转换
5. 支持多个倒计时同时运行

## 相关组件

- [datetime-picker.md](datetime-picker.md) - 日期时间选择器组件
- [calendar.md](calendar.md) - 日历组件