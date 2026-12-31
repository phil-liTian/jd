# mc-calendar 日历组件

日历组件，支持显示日历、选择日期、标记活动日期等功能。

## 基本用法

### 1. 引入组件

```json
{
  "usingComponents": {
    "mc-calendar": "/components/mc-calendar/mc-calendar"
  }
}
```

### 2. 使用组件

```xml
<mc-calendar 
  activeDays="{{activeDays}}"
  bind:select="handleSelect"
  bind:cancel="handleCancel"
></mc-calendar>

<button bindtap="showCalendar">显示日历</button>
```

### 3. 控制显示

```javascript
Page({
  data: {
    activeDays: ['2024-01-01', '2024-01-15', '2024-01-20']
  },
  
  showCalendar() {
    const calendar = this.selectComponent('#calendar')
    calendar.showCalendar()
  },
  
  handleSelect(e) {
    const { date } = e.detail
    console.log('选择的日期:', date)
  },
  
  handleCancel() {
    console.log('取消选择')
  }
})
```

## 属性说明

| 属性 | 类型 | 默认值 | 必填 | 说明 |
|-----|------|--------|------|------|
| activeDays | Array | [] | 否 | 可点击的日期列表 |
| initActiveDays | Boolean | false | 否 | 是否初始化活动日期 |

### activeDays 数据格式

```javascript
// 日期格式: 'YYYY-MM-DD'
['2024-01-01', '2024-01-15', '2024-01-20']
```

## 事件说明

| 事件名 | 说明 | 回调参数 |
|--------|------|---------|
| bind:select | 选择日期后触发 | e.detail = {date} |
| bind:cancel | 取消选择时触发 | 无 |

## 使用示例

### 基础用法

```xml
<mc-calendar 
  id="calendar"
  bind:select="handleSelect"
></mc-calendar>

<button bindtap="showCalendar">选择日期</button>
```

```javascript
Page({
  showCalendar() {
    const calendar = this.selectComponent('#calendar')
    calendar.showCalendar()
  },
  
  handleSelect(e) {
    const date = e.detail.date
    console.log('选择的日期:', date)
  }
})
```

### 标记可点击日期

```xml
<mc-calendar 
  id="calendar"
  activeDays="{{activeDays}}"
  bind:select="handleSelect"
></mc-calendar>
```

```javascript
Page({
  data: {
    activeDays: ['2024-01-05', '2024-01-10', '2024-01-15', '2024-01-20']
  },
  
  showCalendar() {
    const calendar = this.selectComponent('#calendar')
    calendar.showCalendar()
  },
  
  handleSelect(e) {
    const date = e.detail.date
    if (this.data.activeDays.includes(date)) {
      console.log('选择了活动日期:', date)
    }
  }
})
```

### 预约日期选择

```xml
<view class="appointment">
  <view class="selected-date">预约日期: {{selectedDate || '未选择'}}</view>
  <mc-calendar 
    id="calendar"
    activeDays="{{availableDays}}"
    bind:select="handleDateSelect"
  ></mc-calendar>
  <button bindtap="showCalendar">选择预约日期</button>
</view>
```

```javascript
Page({
  data: {
    availableDays: [],
    selectedDate: ''
  },
  
  onLoad() {
    this.loadAvailableDays()
  },
  
  async loadAvailableDays() {
    // 获取可用预约日期
    const res = await common.invokeAPI('getAvailableDays', {})
    const availableDays = res.data.map(item => item.date)
    this.setData({ availableDays })
  },
  
  showCalendar() {
    const calendar = this.selectComponent('#calendar')
    calendar.showCalendar()
  },
  
  handleDateSelect(e) {
    const date = e.detail.date
    this.setData({ selectedDate: date })
  }
})
```

### 活动签到日历

```xml
<mc-calendar 
  id="calendar"
  initActiveDays="{{true}}"
  bind:select="handleSignIn"
></mc-calendar>
```

```javascript
Page({
  showCalendar() {
    const calendar = this.selectComponent('#calendar')
    // 传入活动分类ID
    calendar.showCalendar(categoryID, subCategoryID)
  },
  
  handleSignIn(e) {
    const date = e.detail.date
    console.log('签到日期:', date)
    // 提交签到
    this.submitSignIn(date)
  }
})
```

### 日期范围选择

```xml
<view class="date-range">
  <view class="date-item">
    <text>开始日期: {{startDate}}</text>
    <mc-calendar 
      id="startCalendar"
      activeDays="{{rangeDays}}"
      bind:select="handleStartSelect"
    ></mc-calendar>
    <button bindtap="showStartCalendar">选择</button>
  </view>
  
  <view class="date-item">
    <text>结束日期: {{endDate}}</text>
    <mc-calendar 
      id="endCalendar"
      activeDays="{{rangeDays}}"
      bind:select="handleEndSelect"
    ></mc-calendar>
    <button bindtap="showEndCalendar">选择</button>
  </view>
</view>
```

```javascript
Page({
  data: {
    rangeDays: [],
    startDate: '',
    endDate: ''
  },
  
  showStartCalendar() {
    const calendar = this.selectComponent('#startCalendar')
    calendar.showCalendar()
  },
  
  showEndCalendar() {
    const calendar = this.selectComponent('#endCalendar')
    calendar.showCalendar()
  },
  
  handleStartSelect(e) {
    this.setData({ startDate: e.detail.date })
  },
  
  handleEndSelect(e) {
    this.setData({ endDate: e.detail.date })
  }
})
```

## 组件方法

### showCalendar(categoryID, subCategoryID)

显示日历组件。

```javascript
const calendar = this.selectComponent('#calendar')

// 基础显示
calendar.showCalendar()

// 带活动参数显示
calendar.showCalendar(categoryID, subCategoryID)
```

## 注意事项

1. 日历默认隐藏，需要调用 `showCalendar()` 方法显示
2. `activeDays` 用于标记可点击的日期，其他日期不可选
3. 日历支持左右滑动切换月份
4. 点击遮罩层会关闭日历并触发 `cancel` 事件
5. `initActiveDays` 为 true 时会自动获取活动日期

## 相关组件

- [datetime-picker.md](datetime-picker.md) - 日期时间选择器组件