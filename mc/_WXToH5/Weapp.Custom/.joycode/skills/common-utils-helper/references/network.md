# 网络请求

微信小程序网络请求函数完整指南。

## 导入方式

```javascript
const common = require('../../utils/common.js')
```

## 快速参考

| 函数 | 用途 | 返回值 |
|-----|------|-------|
| `invokeAPI(options)` | 统一API请求 | Promise |
| `isLogin()` | 判断是否登录 | boolean |
| `getUid()` | 获取用户ID | string |
| `getAuthToken()` | 获取认证token | string |
| `getNetType()` | 获取网络类型 | string |
| `setUserCookie(data)` | 设置用户cookie | - |
| `removeUserCookie()` | 删除用户cookie | - |

## 使用示例

### 判断登录状态

```javascript
const isLoggedIn = common.isLogin()
const uid = common.getUid()

if (isLoggedIn) {
  // 已登录逻辑
} else {
  // 未登录逻辑
}
```

### API请求 (回调方式)

```javascript
common.invokeAPI({
  url: '/api/user/info',
  method: 'GET',
  success: (res) => {
    console.log('请求成功:', res)
  },
  fail: (err) => {
    console.error('请求失败:', err)
  }
})
```

### API请求 (Promise方式)

```javascript
try {
  const res = await common.invokeAPI({
    url: '/api/data',
    method: 'GET'
  })
  console.log('请求成功:', res)
} catch (error) {
  common.logError(error)
  common.showToast('请求失败', 'none')
}
```

### POST请求

```javascript
const res = await common.invokeAPI({
  url: '/api/user/update',
  method: 'POST',
  data: {
    name: '张三',
    age: 25
  }
})
```

### 获取认证信息

```javascript
const token = common.getAuthToken()
const netType = common.getNetType() // wifi, 4g, 3g, 2g, none
```

### Cookie管理

```javascript
// 设置用户cookie
common.setUserCookie({
  token: 'xxx',
  uid: '123'
})

// 删除用户cookie
common.removeUserCookie()
```

## 最佳实践

### 错误处理

```javascript
try {
  const res = await common.invokeAPI({
    url: '/api/data',
    method: 'GET'
  })
  // 处理成功逻辑
} catch (error) {
  common.logError(error)
  common.showToast('请求失败', 'none')
}
```

### 登录检查

```javascript
if (!common.isLogin()) {
  common.goAuthPage()
  return
}
```

## 在项目中新增 API 方法

项目提供了标准的 API 方法定义规范，位于 `custom/{项目名称}/extra/apis` 目录下。

### 目录结构

```
custom/
└── {项目名称}/
    └── extra/
        └── apis/
            ├── apiConfig.js      # API 配置文件
            ├── instance.js       # 请求实例封装
            └── customv3.js       # 自定义 API 方法示例
```

### 新增 API 方法步骤

#### 1. 创建配置文件 (apiConfig.js)

```javascript
export const customV3BaseUrl = 'api/customv3';
export const customV3Options = {
    mallIdKey: 'MallID',
};
```

#### 2. 创建请求实例 (instance.js)

```javascript
const common = require('../../utils/common.js')

const instance = function (api, postData = {}, noShowError, mallIdKey = 'mallId') {
  let key = mallIdKey
  if(typeof mallIdKey === 'object') {
    key = mallIdKey.mallIdKey  || 'mallId'
  }
  const { domain: baseUrl, mallId } = getApp().globalData
  wx.showLoading({
    mask: true,
  })
  return new Promise(function (resolve, resolved) {
    common.invokeAPI(
      `${/^http/.test(api || '') ? '' : baseUrl}${api}`,
      {
        [key]: mallId,
        ...postData,
      },
      {
        successCallback: res => {
          wx.hideLoading()
          resolve(res)
        },
        errorCallback: err => {
          wx.hideLoading()
          resolved(err)
          !noShowError && common.showToast(err.e ? err.e : '网络异常,请重试')
        },
      }
    )
  })
}
export default instance
```

#### 3. 定义 API 方法 (customv3.js)

```javascript
import { customV3Options, customV3BaseUrl } from './apiConfig'
import instance from './instance'

/**
 * @describe: 员工领券
 * @user: holmes
 * @date: 2025/05/06 15:54:53
 * @params: data => 请求参数
 * @return: Promise
 */
export const receiveCouponByEmployee = data => 
  instance(`${customV3BaseUrl}/XTD/ReceiveCouponByEmployee`, data, false, customV3Options)

/**
 * @describe: 查询会员是否参与活动
 * @params: data => 请求参数
 * @return: Promise
 */
export const queryMemberHasJoinActivity = data => 
  instance(`${customV3BaseUrl}/XTD/queryMemberHasJoinActivity`, data, false, customV3Options)

/**
 * @describe: 同步会员到新天地
 * @params: data => 请求参数
 * @return: Promise
 */
export const syncMemberToXTD = data => 
  instance(`${customV3BaseUrl}/XTD/syncMemberToXTD`, data, false, customV3Options)

/**
 * @describe: 查询联通会员信息
 * @params: data => 请求参数
 * @return: Promise
 */
export const queryLTMemberInfo = data => 
  instance(`${customV3BaseUrl}/XTD/queryLTMemberInfo`, data, false, customV3Options)

/**
 * @describe: 添加会员标签
 * @params: data => 请求参数
 * @return: Promise
 */
export const addMemberTag = data => 
  instance(`${customV3BaseUrl}/XTD/addMemberTag`, data, true, customV3Options)
```

### 使用 API 方法

```javascript
import { receiveCouponByEmployee, queryMemberHasJoinActivity } from '../../custom/新天地V2/extra/apis/customv3'

// 在页面或组件中使用
async handleReceiveCoupon() {
  try {
    const res = await receiveCouponByEmployee({ couponId: '123' })
    console.log('领券成功:', res)
  } catch (error) {
    console.error('领券失败:', error)
  }
}
```

### 最佳实践

1. **统一管理**: 所有自定义 API 方法统一放在 `custom/{项目名称}/extra/apis` 目录下
2. **配置分离**: 将 baseUrl 和通用配置放在 `apiConfig.js` 中
3. **注释规范**: 使用 JSDoc 格式添加注释，包含描述、作者、日期、参数和返回值
4. **错误处理**: instance 函数已封装统一的错误提示，通过 `noShowError` 参数控制
5. **命名规范**: API 方法名使用小驼峰命名，清晰描述功能

## 相关文件

- **工具函数**: `Mall/utils/common.js`
- **网络工具**: `Mall/utils/util/netUtil.js`
- **API 配置**: `custom/{项目名称}/extra/apis/apiConfig.js`
- **请求实例**: `custom/{项目名称}/extra/apis/instance.js`
- **API 方法**: `custom/{项目名称}/extra/apis/customv3.js`
- **参考示例**: `custom/新天地V2/extra/apis/customv3.js`