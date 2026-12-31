# 日期时间处理

微信小程序日期时间处理函数完整指南。

## 导入方式

```javascript
const common = require('../../utils/common.js')
```

## 快速参考

| 函数 | 用途 | 返回值示例 |
|-----|------|-----------|
| `formatTime(date)` | 格式化时间 | `'2024-01-15 14:30:25'` |
| `dateFormat(date, format)` | 自定义格式化 | `'2024/01/15'` |
| `getAgeByBirthday(birthday)` | 计算年龄 | `34` |
| `getTimePeriod()` | 获取时间段 | `'上午'`/`'下午'`/`'晚上'` |
| `getDay(date)` | 获取星期几 | `'星期一'` |
| `judgeDate(date1, date2)` | 比较日期 | `1`/`-1`/`0` |
| `setTimeDiff(diff)` | 设置服务器时间差 | - |
| `getServerTime()` | 获取服务器时间 | `Date` 对象 |

## 使用示例

### 格式化时间

```javascript
// 标准格式 (YYYY-MM-DD HH:mm:ss)
const time = common.formatTime(new Date())
// 输出: '2024-01-15 14:30:25'

// 自定义格式
const custom1 = common.dateFormat(new Date(), 'YYYY/MM/DD')
// 输出: '2024/01/15'

const custom2 = common.dateFormat(new Date(), 'YYYY-MM-DD HH:mm:ss')
// 输出: '2024-01-15 14:30:25'

const custom3 = common.dateFormat(new Date(), 'MM月DD日')
// 输出: '01月15日'
```

### 计算年龄

```javascript
// 根据生日计算年龄
const age = common.getAgeByBirthday('1990-05-20')
// 输出: 34

const age2 = common.getAgeByBirthday('2000-01-01')
// 输出: 24
```

### 获取时间段

```javascript
// 获取当前时间段
const period = common.getTimePeriod()
// 输出: '上午' (6:00-12:00) / '下午' (12:00-18:00) / '晚上' (18:00-24:00) / '凌晨' (0:00-6:00)

// 根据时间段显示不同问候语
const greeting = {
  '上午': '早上好',
  '下午': '下午好',
  '晚上': '晚上好',
  '凌晨': '夜深了'
}[period]
```

### 获取星期几

```javascript
const day = common.getDay(new Date())
// 输出: '星期一', '星期二', '星期三', '星期四', '星期五', '星期六', '星期日'
```

### 比较日期

```javascript
// 比较 date1 和 date2
const result = common.judgeDate('2024-01-15', '2024-01-20')
// 返回值: 1 (date1 > date2), -1 (date1 < date2), 0 (相等)

if (result < 0) {
  console.log('date1 在 date2 之前')
} else if (result > 0) {
  console.log('date1 在 date2 之后')
} else {
  console.log('两个日期相同')
}
```

### 服务器时间同步

```javascript
// 设置服务器时间差(客户端时间 - 服务器时间)
const clientTime = new Date().getTime()
const serverTime = 1705302000000 // 从接口获取的服务器时间戳
const diff = clientTime - serverTime
common.setTimeDiff(diff)

// 获取服务器时间
const serverTimeNow = common.getServerTime()
// 返回修正后的服务器时间 Date 对象

// 使用场景: 倒计时、限时活动等需要精确时间的场景
```

## 常见场景

### 场景1: 显示用户年龄

```javascript
Page({
  data: {
    ageText: ''
  },
  
  onLoad() {
    const birthday = '1990-05-20'
    const age = common.getAgeByBirthday(birthday)
    this.setData({
      ageText: `${age}岁`
    })
  }
})
```

### 场景2: 智能问候语

```javascript
Page({
  onLoad() {
    const period = common.getTimePeriod()
    const greetings = {
      '凌晨': '夜深了,注意休息',
      '上午': '早上好,新的一天开始了',
      '下午': '下午好,继续加油',
      '晚上': '晚上好,放松一下吧'
    }
    
    this.setData({
      greeting: greetings[period]
    })
  }
})
```

### 场景3: 倒计时(使用服务器时间)

```javascript
Page({
  data: {
    countdown: ''
  },
  
  onLoad() {
    // 从接口获取活动结束时间和服务器时间
    this.getActivityInfo()
  },
  
  async getActivityInfo() {
    const res = await common.invokeAPI({
      url: '/api/activity/info',
      method: 'GET'
    })
    
    // 设置服务器时间差
    const diff = new Date().getTime() - res.serverTime
    common.setTimeDiff(diff)
    
    // 开始倒计时
    this.startCountdown(res.endTime)
  },
  
  startCountdown(endTime) {
    const timer = setInterval(() => {
      const now = common.getServerTime().getTime()
      const remaining = endTime - now
      
      if (remaining <= 0) {
        clearInterval(timer)
        this.setData({ countdown: '活动已结束' })
        return
      }
      
      // 格式化剩余时间
      const hours = Math.floor(remaining / (1000 * 60 * 60))
      const minutes = Math.floor((remaining % (1000 * 60 * 60)) / (1000 * 60))
      const seconds = Math.floor((remaining % (1000 * 60)) / 1000)
      
      this.setData({
        countdown: `${hours}时${minutes}分${seconds}秒`
      })
    }, 1000)
  }
})
```

## 最佳实践

### 使用服务器时间

```javascript
// ✅ 推荐: 使用服务器时间(避免客户端时间不准确)
const serverTime = common.getServerTime()

// ❌ 不推荐: 使用客户端时间
const clientTime = new Date() // 用户可能修改了设备时间
```

### 格式化时间

```javascript
// ✅ 推荐: 使用 formatTime 获取标准格式
const time = common.formatTime(new Date())

// ✅ 推荐: 使用 dateFormat 自定义格式
const date = common.dateFormat(new Date(), 'YYYY年MM月DD日')

// ❌ 不推荐: 手动拼接
const date = `${year}-${month}-${day}` // 容易出错
```

### 时间比较

```javascript
// ✅ 推荐: 使用 judgeDate
if (common.judgeDate(date1, date2) < 0) {
  // date1 在 date2 之前
}

// ❌ 不推荐: 直接比较字符串
if (date1 < date2) { // 字符串比较可能不准确
  // ...
}
```

## 常见问题

**Q: 为什么要使用服务器时间?**
A: 用户可能修改设备时间,导致倒计时、限时活动等功能不准确。使用服务器时间可以保证一致性。

**Q: formatTime 和 dateFormat 有什么区别?**
A: `formatTime` 输出固定格式 (YYYY-MM-DD HH:mm:ss),`dateFormat` 可以自定义格式。

**Q: 如何处理时区问题?**
A: 项目中的时间处理函数已经考虑了时区,直接使用即可。

## 相关文件

- **工具函数**: `Mall/utils/common.js`
- **日期工具**: `Mall/utils/util/dateUtil.js`