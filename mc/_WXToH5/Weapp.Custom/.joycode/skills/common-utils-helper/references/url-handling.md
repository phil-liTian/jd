# URL处理

微信小程序URL处理函数完整指南。

## 导入方式

```javascript
const common = require('../../utils/common.js')
```

## 快速参考

| 函数 | 用途 | 示例 |
|-----|------|-----|
| `getQueryString(url, name)` | 获取URL参数 | `getQueryString('https://example.com?id=123', 'id')` → '123' |
| `queryStringToObj(queryString)` | 查询字符串转对象 | `queryStringToObj('name=张三&age=25')` → {name: '张三', age: '25'} |
| `objToQueryString(obj)` | 对象转查询字符串 | `objToQueryString({name: '张三'})` → 'name=张三' |
| `getShareUrl(page, params)` | 获取分享链接 | 返回完整分享URL |
| `matchUrl(url, regex)` | 匹配URL | 返回匹配结果 |

## 使用示例

### 获取URL参数

```javascript
const id = common.getQueryString('https://example.com?id=123&name=test', 'id')
// 输出: '123'

const name = common.getQueryString('https://example.com?id=123&name=test', 'name')
// 输出: 'test'
```

### 查询字符串转对象

```javascript
const obj = common.queryStringToObj('name=张三&age=25&city=北京')
// 输出: {name: '张三', age: '25', city: '北京'}
```

### 对象转查询字符串

```javascript
const query = common.objToQueryString({name: '张三', age: 25})
// 输出: 'name=张三&age=25'
```

### 获取分享链接

```javascript
const shareUrl = common.getShareUrl('/pages/index', {mallId: '001', from: 'share'})
// 输出: 完整的分享URL
```

### 匹配URL

```javascript
const result = common.matchUrl('https://example.com/shopping/10008', /shopping\/(\d+)/)
// 输出: 匹配结果
```

## 最佳实践

```javascript
// ✅ 推荐: 使用工具函数处理URL
const params = common.queryStringToObj(queryString)
const url = common.getShareUrl('/pages/index', params)

// ❌ 不推荐: 手动解析URL
const params = {}
queryString.split('&').forEach(item => {
  const [key, value] = item.split('=')
  params[key] = value
})
```

## 相关文件

- **工具函数**: `Mall/utils/common.js`
- **URL工具**: `Mall/utils/util/urlUtil.js`