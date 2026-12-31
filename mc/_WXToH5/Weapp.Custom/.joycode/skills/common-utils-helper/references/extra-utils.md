# 额外工具函数 (extraUtils)

额外工具函数集合,提供防抖、节流、元素查询等高级功能。

## 导入方式

```javascript
import { 
  getRect, 
  debounce, 
  throttle, 
  dealWidthImage, 
  toChinesNum, 
  thousandSeparator, 
  getPageObj, 
  getPageUrl, 
  goBack 
} from '../../custom/定制通用文件夹/extra/extraUtils/extraUtils.js'
```

## 快速参考

| 函数 | 用途 | 示例 |
|-----|------|-----|
| `getRect(context, selector)` | 获取元素矩形信息 | `await getRect(this, '.box')` |
| `debounce(fn, delay)` | 防抖函数 | `debounce(fn, 300)` |
| `throttle(fn, delay)` | 节流函数 | `throttle(fn, 300)` |
| `dealWidthImage(src, options)` | 增强版图片处理 | `dealWidthImage(src, {width: 200})` |
| `toChinesNum(num, str)` | 数字转中文 | `toChinesNum(5)` → '五' |
| `thousandSeparator(num)` | 千分位分隔 | `thousandSeparator(1234567)` → '1,234,567' |
| `getPageObj(n)` | 获取页面实例 | `getPageObj(-1)` 获取上一页 |
| `getPageUrl(paths)` | 批量获取页面路径 | `getPageUrl([...])` |
| `goBack(url)` | 智能返回 | `goBack('/pages/index')` |

## 详细说明

### 1. getRect - 获取元素矩形信息

```javascript
const rect = await getRect(this, '.container')
console.log(rect.width, rect.height)
console.log(rect.top, rect.left)
```

### 2. debounce - 防抖函数

```javascript
const debouncedFn = debounce(() => {
  console.log('防抖执行')
}, 300)

// 在页面滚动中使用
onPageScroll: debounce(function(e) {
  // 处理滚动逻辑
}, 50)
```

### 3. throttle - 节流函数

```javascript
const throttledFn = throttle(() => {
  console.log('节流执行')
}, 300)

// 在频繁触发的事件中使用
onPageScroll: throttle(function(e) {
  // 处理滚动逻辑
}, 100)
```

### 4. dealWidthImage - 增强版图片处理

```javascript
const img = dealWidthImage('avatar.jpg', {
  width: 200,
  height: 200,
  type: 'jpg',
  quality: 80,
  folder: 'uploads',
  shape: 'circle'
})
```

### 5. toChinesNum - 数字转中文

```javascript
const num = toChinesNum(5) // '五'
const num2 = toChinesNum(10) // '十'
const num3 = toChinesNum(15) // '十五'
const floor = toChinesNum(-1, '地下') // '地下一'
```

### 6. thousandSeparator - 千分位分隔

```javascript
const price = thousandSeparator(1234567.89) // '1,234,567.89'
const num = thousandSeparator(987654321) // '987,654,321'
```

### 7. getPageObj - 获取页面实例

```javascript
// 获取上一页实例
const prevPage = getPageObj(-1)
prevPage.setData({ refresh: true })

// 获取上上一页实例
const prevPrevPage = getPageObj(-2)

// 获取当前页实例
const currentPage = getPageObj(0)
```

### 8. getPageUrl - 批量获取页面路径

详细用法请参考 [route-navigation.md](route-navigation.md)

### 9. goBack - 智能返回

```javascript
// 页面栈为空时跳转指定页面
goBack('/pages/index')

// 页面栈不为空时返回上一页
goBack()
```

## 使用场景

### 场景1: 页面滚动优化

```javascript
import { debounce } from '../../custom/定制通用文件夹/extra/extraUtils/extraUtils.js'

Page({
  onPageScroll: debounce(function(e) {
    const { scrollTop } = e
    // 处理滚动逻辑
  }, 50)
})
```

### 场景2: 跨页面数据传递

```javascript
import { getPageObj } from '../../custom/定制通用文件夹/extra/extraUtils/extraUtils.js'

Page({
  handleBack() {
    const prevPage = getPageObj(-1)
    if (prevPage) {
      prevPage.setData({ 
        refresh: true,
        newData: this.data.formData 
      })
    }
    wx.navigateBack()
  }
})
```

### 场景3: 楼层显示

```javascript
import { toChinesNum } from '../../custom/定制通用文件夹/extra/extraUtils/extraUtils.js'

Page({
  data: {
    floor: -1
  },
  
  onLoad() {
    const floorText = toChinesNum(this.data.floor, '地下')
    this.setData({
      floorText // '地下一'
    })
  }
})
```

## 相关文件

- **工具实现**: `custom/定制通用文件夹/extra/extraUtils/extraUtils.js`