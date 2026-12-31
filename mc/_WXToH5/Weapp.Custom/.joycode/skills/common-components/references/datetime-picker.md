# mc-datetime-picker 日期时间选择器组件

日期时间选择器组件，支持年月日时分秒的完整日期时间选择，使用 picker 多列选择器实现。

## 基本用法

### 1. 引入组件

```json
{
  "usingComponents": {
    "mc-datetime-picker": "/components/mc-datetime-picker/mc-datetime-picker"
  }
}
```

### 2. 使用组件

```xml
<mc-datetime-picker 
  defaultDateTime="{{defaultTime}}"
  bind:setdatetime="handleDateTimeChange"
>
  <view class="picker-btn">{{selectedTime || '选择日期时间'}}</view>
</mc-datetime-picker>
```

### 3. 处理选择

```javascript
Page({
  data: {
    defaultTime: [],
    selectedTime: ''
  },
  
  handleDateTimeChange(e) {
    const { time } = e.detail
    this.setData({ selectedTime: time })
    console.log('选择的日期时间:', time)
  }
})
```

## 属性说明

| 属性 | 类型 | 默认值 | 必填 | 说明 |
|-----|------|--------|------|------|
| defaultDateTime | Array | [] | 否 | 外部传入的时间 |

### defaultDateTime 数据格式

```javascript
// 格式: [year, month, day, hour, minute, seconds]
// 例如: [2019, 3, 15, 16, 59, 0]

[
  year,     // 年份
  month,    // 月份 (1-12)
  day,      // 日期 (1-31)
  hour,     // 小时 (0-23)
  minute,   // 分钟 (0-59)
  seconds   // 秒数 (0-59)
]
```

## 事件说明

| 事件名 | 说明 | 回调参数 |
|--------|------|---------|
| bind:setdatetime | 选择日期时间后触发 | e.detail = {time} |

### setdatetime 回调参数说明

| 参数 | 类型 | 说明 |
|-----|------|------|
| time | String | 日期时间字符串，格式：'YYYY-MM-DD HH:mm:ss' |

## 使用示例

### 基础用法

```xml
<mc-datetime-picker bind:setdatetime="handleDateTimeChange">
  <view class="picker-btn">{{selectedTime || '选择日期时间'}}</view>
</mc-datetime-picker>
```

```javascript
Page({
  data: {
    selectedTime: ''
  },
  
  handleDateTimeChange(e) {
    this.setData({ selectedTime: e.detail.time })
  }
})
```

### 设置默认时间

```xml
<mc-datetime-picker 
  defaultDateTime="{{defaultTime}}"
  bind:setdatetime="handleDateTimeChange"
>
  <view class="picker-btn">{{selectedTime || '选择日期时间'}}</view>
</mc-datetime-picker>
```

```javascript
Page({
  data: {
    defaultTime: [2024, 1, 1, 10, 30, 0],
    selectedTime: '2024-01-01 10:30:00'
  },
  
  handleDateTimeChange(e) {
    this.setData({ selectedTime: e.detail.time })
  }
})
```

### 预约时间选择

```xml
<view class="form-item">
  <view class="label">预约时间</view>
  <mc-datetime-picker 
    defaultDateTime="{{appointmentTime}}"
    bind:setdatetime="handleAppointmentChange"
  >
    <view class="picker-btn">
      <text>{{appointmentStr || '请选择预约时间'}}</text>
      <text class="arrow">></text>
    </view>
  </mc-datetime-picker>
</view>
```

```javascript
Page({
  data: {
    appointmentTime: [],
    appointmentStr: ''
  },
  
  handleAppointmentChange(e) {
    const { time } = e.detail
    this.setData({ appointmentStr: time })
    
    // 解析时间
    const date = new Date(time)
    this.setData({ appointmentTime: [
      date.getFullYear(),
      date.getMonth() + 1,
      date.getDate(),
      date.getHours(),
      date.getMinutes(),
      date.getSeconds()
    ]})
  }
})
```

### 活动时间设置

```xml
<view class="activity-form">
  <view class="form-item">
    <view class="label">开始时间</view>
    <mc-datetime-picker bind:setdatetime="handleStartTime">
      <view class="picker-btn">{{startTime || '选择开始时间'}}</view>
    </mc-datetime-picker>
  </view>
  
  <view class="form-item">
    <view class="label">结束时间</view>
    <mc-datetime-picker bind:setdatetime="handleEndTime">
      <view class="picker-btn">{{endTime || '选择结束时间'}}</view>
    </mc-datetime-picker>
  </view>
</view>
```

```javascript
Page({
  data: {
    startTime: '',
    endTime: ''
  },
  
  handleStartTime(e) {
    this.setData({ startTime: e.detail.time })
  },
  
  handleEndTime(e) {
    this.setData({ endTime: e.detail.time })
  }
})
```

### 格式化显示

```xml
<mc-datetime-picker bind:setdatetime="handleDateTimeChange">
  <view class="picker-btn">
    <text class="date-text">{{formatDate}}</text>
  </view>
</mc-datetime-picker>
```

```javascript
Page({
  data: {
    selectedTime: '',
    formatDate: '选择日期'
  },
  
  handleDateTimeChange(e) {
    const time = e.detail.time
    const date = new Date(time)
    
    // 格式化显示
    const formatDate = `${date.getFullYear()}年${date.getMonth() + 1}月${date.getDate()}日 ${date.getHours()}:${String(date.getMinutes()).padStart(2, '0')}`
    
    this.setData({ 
      selectedTime: time,
      formatDate
    })
  }
})
```

### 表单验证

```xml
<view class="form">
  <mc-datetime-picker bind:setdatetime="handleDateTimeChange">
    <view class="picker-btn">{{selectedTime || '选择日期时间'}}</view>
  </mc-datetime-picker>
  <view class="error" wx:if="{{error}}">{{error}}</view>
  <button bindtap="submitForm">提交</button>
</view>
```

```javascript
Page({
  data: {
    selectedTime: '',
    error: ''
  },
  
  handleDateTimeChange(e) {
    this.setData({ 
      selectedTime: e.detail.time,
      error: ''
    })
  },
  
  submitForm() {
    const { selectedTime } = this.data
    
    if (!selectedTime) {
      this.setData({ error: '请选择日期时间' })
      return
    }
    
    // 提交表单
    this.submitToServer()
  }
})
```

## 注意事项

1. 组件使用 slot 插槽，需要提供触发元素
2. 时间格式为字符串：'YYYY-MM-DD HH:mm:ss'
3. 年份范围：当前年份前 60 年到后 2 年
4. 选择时会自动处理月份天数（如 2 月 28/29 天）
5. 支持默认时间设置，传入数组格式

## 相关组件

- [calendar.md](calendar.md) - 日历组件