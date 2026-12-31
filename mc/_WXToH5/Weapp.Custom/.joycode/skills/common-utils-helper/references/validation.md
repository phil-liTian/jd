# 数据验证

微信小程序数据验证函数完整指南。

## 导入方式

```javascript
const common = require('../../utils/common.js')
```

## 快速参考

| 函数 | 用途 | 返回值 |
|-----|------|-------|
| `checkIDCard(cardNo)` | 综合身份证验证 | boolean |
| `isCardNo(cardNo)` | 验证身份证号 | boolean |
| `isCardNoForHK(cardNo)` | 验证香港身份证 | boolean |
| `isMobile(mobile)` | 验证手机号 | boolean |
| `isEmail(email)` | 验证邮箱 | boolean |
| `isPwd(pwd)` | 验证密码强度 | boolean |
| `isSpecialChars(str)` | 验证特殊字符 | boolean |
| `isHKMacaoCard(cardNo)` | 验证港澳通行证 | boolean |
| `isPassPortCard(cardNo)` | 验证护照 | boolean |
| `isTaiwanCard(cardNo)` | 验证台湾通行证 | boolean |
| `isOfficerCard(cardNo)` | 验证军官证 | boolean |

## 使用示例

### 身份证验证

```javascript
const isValid = common.checkIDCard('110101199001011234')
// 输出: true/false

// 单独验证大陆身份证
const isMainland = common.isCardNo('110101199001011234')

// 验证香港身份证
const isHK = common.isCardNoForHK('A123456(7)')
```

### 手机号验证

```javascript
const isMobile = common.isMobile('***********')
// 输出: true/false
```

### 邮箱验证

```javascript
const isEmail = common.isEmail('****************')
// 输出: true/false
```

### 密码强度验证

```javascript
const isStrong = common.isPwd('Password123')
// 验证密码是否包含字母和数字,长度至少6位
```

### 特殊字符验证

```javascript
const hasSpecial = common.isSpecialChars('text@#$')
// 验证是否包含特殊字符
```

### 证件验证

```javascript
// 港澳通行证
const isHKMacao = common.isHKMacaoCard('C12345678')

// 护照
const isPassport = common.isPassPortCard('P12345678')

// 台湾通行证
const isTaiwan = common.isTaiwanCard('T12345678')

// 军官证
const isOfficer = common.isOfficerCard('军字第123号')
```

## 使用场景

### 表单验证

```javascript
Page({
  data: {
    form: {
      mobile: '',
      email: '',
      idCard: ''
    }
  },
  
  validateForm() {
    const { mobile, email, idCard } = this.data.form
    
    if (!common.isMobile(mobile)) {
      common.showToast('请输入正确的手机号', 'none')
      return false
    }
    
    if (!common.isEmail(email)) {
      common.showToast('请输入正确的邮箱', 'none')
      return false
    }
    
    if (!common.checkIDCard(idCard)) {
      common.showToast('请输入正确的身份证号', 'none')
      return false
    }
    
    return true
  }
})
```

## 最佳实践

```javascript
// ✅ 推荐: 使用综合验证函数
const isValid = common.checkIDCard(cardNo)

// ✅ 推荐: 提供友好提示
if (!common.isMobile(mobile)) {
  common.showToast('请输入正确的手机号', 'none')
  return
}
```

## 相关文件

- **工具函数**: `Mall/utils/common.js`
- **验证工具**: `Mall/utils/util/util.js`
- **身份证验证**: `Mall/utils/util/checkIDCard.js`