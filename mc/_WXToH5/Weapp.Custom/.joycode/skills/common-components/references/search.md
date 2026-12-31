# mc-search 搜索框组件

搜索框组件,支持输入提示、取消按钮和搜索事件。

## 基本用法

### 1. 引入组件

```json
{
  "usingComponents": {
    "mc-search": "/components/mc-search/mc-search"
  }
}
```

### 2. 使用组件

```xml
<mc-search inputData="{{searchData}}" bind:search="handleSearch" bind:cancel="handleCancel"></mc-search>
```

### 3. 配置数据

```javascript
Page({
  data: {
    searchData: {
      txtInput: '',
      placeholder: '搜索商品',
      showCancle: true
    }
  },
  
  handleSearch(e) {
    const keyword = e.detail.value
    console.log('搜索:', keyword)
    this.searchProducts(keyword)
  },
  
  handleCancel() {
    this.setData({ 'searchData.txtInput': '' })
  }
})
```

## 属性说明

| 属性 | 类型 | 默认值 | 必填 | 说明 |
|-----|------|--------|------|------|
| inputData | Object | {} | 是 | 搜索框配置对象 |

### inputData 对象属性

| 属性 | 类型 | 默认值 | 说明 |
|-----|------|--------|------|
| txtInput | String | '' | 输入框值 |
| placeholder | String | '' | 占位符,为空时从配置获取默认值 |
| showCancle | Boolean | true | 是否显示取消按钮 |

## 事件说明

| 事件名 | 说明 | 回调参数 |
|--------|------|---------|
| bind:search | 点击搜索按钮触发 | e.detail.value |
| bind:cancel | 点击取消按钮触发 | 无 |
| bind:input | 输入时触发 | e.detail.value |
| bind:focus | 获得焦点触发 | 无 |
| bind:blur | 失去焦点触发 | e.detail.value |

## 使用示例

### 基础搜索

```xml
<mc-search inputData="{{searchData}}" bind:search="handleSearch"></mc-search>
```

### 无取消按钮

```javascript
data: {
  searchData: {
    placeholder: '搜索',
    showCancle: false
  }
}
```

### 动态占位符

```xml
<mc-search inputData="{{searchData}}" bind:search="handleSearch"></mc-search>
```

```javascript
// 如果 inputData.placeholder 为空,会从接口获取默认搜索词
data: {
  searchData: {
    txtInput: '',
    showCancle: true
  }
}
```

### 搜索历史

```xml
<view class="search-page">
  <mc-search inputData="{{searchData}}" bind:search="handleSearch"></mc-search>
  
  <view class="search-history" wx:if="{{historyList.length > 0}}">
    <view class="history-title">搜索历史</view>
    <view class="history-list">
      <view class="history-item" wx:for="{{historyList}}" bindtap="searchHistory" data-keyword="{{item}}">
        {{item}}
      </view>
    </view>
  </view>
</view>
```

```javascript
Page({
  data: {
    searchData: { placeholder: '搜索商品' },
    historyList: []
  },
  
  onLoad() {
    this.loadSearchHistory()
  },
  
  handleSearch(e) {
    const keyword = e.detail.value
    this.saveSearchHistory(keyword)
    this.searchProducts(keyword)
  },
  
  searchHistory(e) {
    const keyword = e.currentTarget.dataset.keyword
    this.setData({ 'searchData.txtInput': keyword })
    this.searchProducts(keyword)
  },
  
  saveSearchHistory(keyword) {
    let history = wx.getStorageSync('searchHistory') || []
    history = [keyword, ...history.filter(k => k !== keyword)].slice(0, 10)
    wx.setStorageSync('searchHistory', history)
    this.setData({ historyList: history })
  },
  
  loadSearchHistory() {
    const history = wx.getStorageSync('searchHistory') || []
    this.setData({ historyList: history })
  }
})
```

## 注意事项

1. 当 `placeholder` 为空时,会自动从接口获取默认搜索词
2. 组件内置取消按钮,可通过 `showCancle` 控制显示
3. 输入框自动获取焦点
4. 支持键盘搜索按钮触发 `search` 事件

## 相关组件

- [`mc-delinput`](delinput.md) - 带删除按钮输入框
- [`mc-navbar`](navbar.md) - 导航栏组件