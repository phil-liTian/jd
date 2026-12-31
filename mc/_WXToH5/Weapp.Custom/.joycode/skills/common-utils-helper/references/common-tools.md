# 通用工具

微信小程序通用工具函数完整指南。

## 导入方式

```javascript
const common = require('../../utils/common.js')
```

## 快速参考

| 函数 | 用途 | 示例 |
|-----|------|-----|
| `showToast(title, icon, duration)` | 显示提示 | `showToast('操作成功', 'success')` |
| `copy(text)` | 复制到剪贴板 | `copy('复制的文本')` |
| `isNullOrEmpty(value)` | 判断是否为空 | 返回 boolean |
| `isMobile(mobile)` | 验证手机号 | 返回 boolean |
| `isEmail(email)` | 验证邮箱 | 返回 boolean |
| `throttle(fn, delay)` | 节流函数 | 返回节流后的函数 |
| `priceToYuan(price)` | 价格转元(分转元) | `priceToYuan(1999)` → 19.99 |
| `numFormat(num)` | 数字格式化(千分位) | `numFormat(1234567)` → '1,234,567' |
| `hexToRgba(hex, alpha)` | HEX转RGBA | `hexToRgba('#FF0000', 0.5)` → 'rgba(255, 0, 0, 0.5)' |
| `Guid()` | 生成GUID | 返回唯一ID字符串 |
| `scanQRCode()` | 扫码 | 返回扫码结果 |
| `getDistance(lat1, lng1, lat2, lng2)` | 计算两点距离 | 返回距离(米) |

## 使用示例

### 显示提示

```javascript
common.showToast('操作成功', 'success')
common.showToast('加载中...', 'loading')
common.showToast('提示信息', 'none', 2000)
```

### 复制到剪贴板

```javascript
common.copy('复制的文本')
// 会自动显示提示: "已复制"
```

### 验证函数

```javascript
const isValid = common.isMobile('***********') // true
const isEmail = common.isEmail('****************') // true
const isEmpty = common.isNullOrEmpty(value)
```

### 价格转换

```javascript
const price = common.priceToYuan(1999) // 19.99 (分转元)
```

### 数字格式化

```javascript
const formatted = common.numFormat(1234567) // '1,234,567'
```

### 颜色转换

```javascript
const color = common.hexToRgba('#FF0000', 0.5) // 'rgba(255, 0, 0, 0.5)'
```

### 节流函数

```javascript
const throttled = common.throttle(fn, 300)
```

### Cookie操作

```javascript
// 设置Cookie
common.setCookie('key', 'value', 7) // 7天

// 获取Cookie
const val = common.getCookie('key')

// 删除Cookie
common.removeCookie('key')
```

### 扫码

```javascript
const result = await common.scanQRCode()
console.log('扫码结果:', result)
```

### 计算距离

```javascript
const distance = common.getDistance(lat1, lng1, lat2, lng2)
console.log(`距离: ${distance}米`)
```

### 生成GUID

```javascript
const guid = common.Guid()
console.log('唯一ID:', guid)
```

## 最佳实践

### 提示信息

```javascript
// ✅ 推荐: 使用 showToast
common.showToast('操作成功', 'success')

// ❌ 不推荐: 直接使用 wx.showToast
wx.showToast({
  title: '操作成功',
  icon: 'success'
})
```

### 节流防抖

```javascript
// ✅ 推荐: 使用 extraUtils 中的版本
import { debounce, throttle } from '../../custom/定制通用文件夹/extra/extraUtils/extraUtils.js'

onPageScroll: debounce(function(e) {
  // 处理滚动
}, 50)

// 或使用 common 中的节流
const throttled = common.throttle(fn, 300)
```

## 相关文件

- **工具函数**: `Mall/utils/common.js`
- **通用工具**: `Mall/utils/util/util.js`