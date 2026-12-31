# mc-delinput 带删除按钮输入框组件

输入框组件，右侧带有删除按钮，支持输入时显示删除按钮，失焦隐藏，方便用户快速清空输入内容。

## 基本用法

### 1. 引入组件

```json
{
  "usingComponents": {
    "mc-delinput": "/components/mc-delinput/mc-delinput"
  }
}
```

### 2. 使用组件

```xml
<mc-delinput 
  placeholder="请输入内容" 
  value="{{inputValue}}"
  bind:inputCallBack="handleInput"
></mc-delinput>
```

### 3. 控制输入

```javascript
Page({
  data: {
    inputValue: ''
  },
  
  handleInput(e) {
    const { value, inputName } = e.detail
    this.setData({ inputValue: value })
    console.log('输入值:', value)
  }
})
```

## 属性说明

| 属性 | 类型 | 默认值 | 必填 | 说明 |
|-----|------|--------|------|------|
| value | String | '' | 否 | 输入框的值 |
| placeholder | String | '' | 否 | 输入框占位符 |
| type | String | 'text' | 否 | 输入框类型(text/number/idcard/digit) |
| fontSize | Number | 32 | 否 | 字体大小(单位rpx) |
| inputName | String | '' | 否 | 输入框名称，用于区分多个输入框 |

## 事件说明

| 事件名 | 说明 | 回调参数 |
|--------|------|---------|
| bind:inputCallBack | 输入时触发 | e.detail = {value, inputName} |

## 使用示例

### 基础用法

```xml
<mc-delinput 
  placeholder="请输入内容" 
  value="{{inputValue}}"
  bind:inputCallBack="handleInput"
></mc-delinput>
```

```javascript
Page({
  data: {
    inputValue: ''
  },
  
  handleInput(e) {
    this.setData({ inputValue: e.detail.value })
  }
})
```

### 数字输入框

```xml
<mc-delinput 
  placeholder="请输入手机号" 
  value="{{phone}}"
  type="number"
  bind:inputCallBack="handlePhoneInput"
></mc-delinput>
```

### 自定义字体大小

```xml
<mc-delinput 
  placeholder="请输入内容" 
  value="{{inputValue}}"
  fontSize="28"
  bind:inputCallBack="handleInput"
></mc-delinput>
```

### 多个输入框

```xml
<mc-delinput 
  placeholder="请输入用户名" 
  value="{{username}}"
  inputName="username"
  bind:inputCallBack="handleInput"
></mc-delinput>

<mc-delinput 
  placeholder="请输入密码" 
  value="{{password}}"
  type="password"
  inputName="password"
  bind:inputCallBack="handleInput"
></mc-delinput>
```

```javascript
Page({
  data: {
    username: '',
    password: ''
  },
  
  handleInput(e) {
    const { value, inputName } = e.detail
    this.setData({ [inputName]: value })
  }
})
```

### 表单验证

```xml
<mc-delinput 
  placeholder="请输入邮箱" 
  value="{{email}}"
  bind:inputCallBack="handleEmailInput"
></mc-delinput>
<view class="error-tip" wx:if="{{emailError}}">{{emailError}}</view>
```

```javascript
Page({
  data: {
    email: '',
    emailError: ''
  },
  
  handleEmailInput(e) {
    const value = e.detail.value
    this.setData({ email: value })
    
    // 验证邮箱格式
    if (value && !/^[\w-]+(\.[\w-]+)*@[\w-]+(\.[\w-]+)+$/.test(value)) {
      this.setData({ emailError: '邮箱格式不正确' })
    } else {
      this.setData({ emailError: '' })
    }
  }
})
```

### 结合搜索

```xml
<view class="search-bar">
  <mc-delinput 
    placeholder="搜索" 
    value="{{keyword}}"
    bind:inputCallBack="handleSearchInput"
  ></mc-delinput>
  <button bindtap="handleSearch">搜索</button>
</view>
```

```javascript
Page({
  data: {
    keyword: ''
  },
  
  handleSearchInput(e) {
    this.setData({ keyword: e.detail.value })
  },
  
  handleSearch() {
    const { keyword } = this.data
    if (keyword) {
      this.searchData(keyword)
    }
  },
  
  async searchData(keyword) {
    const res = await common.invokeAPI('search', { keyword })
    // 处理搜索结果
  }
})
```

## 注意事项

1. 删除按钮仅在输入框聚焦且有内容时显示
2. 失去焦点时删除按钮会自动隐藏
3. 点击删除按钮会清空输入框内容并触发 inputCallBack 事件
4. 可以通过 inputName 区分多个输入框
5. 支持所有原生 input 组件的类型

## 相关组件

- [search.md](search.md) - 搜索框组件