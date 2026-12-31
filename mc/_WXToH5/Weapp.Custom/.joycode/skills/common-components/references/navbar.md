# mc-navbar 导航栏组件

自定义导航栏组件,支持标题、返回按钮、菜单按钮等功能。

## 基本用法

### 1. 引入组件

```json
{
  "usingComponents": {
    "mc-navbar": "/components/mc-navbar/mc-navbar"
  }
}
```

### 2. 使用组件

```xml
<mc-navbar headData="{{navData}}" bind:menutap="handleMenu"></mc-navbar>
```

### 3. 配置数据

```javascript
Page({
  data: {
    navData: {
      title: '页面标题',
      showBack: true,
      showMenu: false,
      naviLeftPhoto: '/static/images/logo.png'
    }
  },
  
  handleMenu() {
    console.log('菜单点击')
  }
})
```

## 属性说明

| 属性 | 类型 | 默认值 | 必填 | 说明 |
|-----|------|--------|------|------|
| headData | Object | null | 是 | 导航栏配置对象 |

### headData 对象属性

| 属性 | 类型 | 默认值 | 说明 |
|-----|------|--------|------|
| title | String | '' | 导航栏标题 |
| showBack | Boolean | false | 是否显示返回按钮 |
| showMenu | Boolean | false | 是否显示菜单按钮 |
| naviLeftPhoto | String | '' | 导航栏左侧图片 |
| background | String | '#fff' | 背景色 |
| titleColor | String | '#000' | 标题颜色 |

## 事件说明

| 事件名 | 说明 | 回调参数 |
|--------|------|---------|
| bind:menutap | 点击菜单按钮触发 | 无 |

## 使用示例

### 基础导航栏

```xml
<mc-navbar headData="{{navData}}"></mc-navbar>
```

```javascript
data: {
  navData: {
    title: '商品列表'
  }
}
```

### 带返回按钮

```javascript
data: {
  navData: {
    title: '商品详情',
    showBack: true
  }
}
```

### 带菜单按钮

```xml
<mc-navbar headData="{{navData}}" bind:menutap="handleMenu"></mc-navbar>
```

```javascript
data: {
  navData: {
    title: '首页',
    showMenu: true
  }
}
```

### 自定义背景和标题颜色

```javascript
data: {
  navData: {
    title: '活动页',
    background: '#ff6b6b',
    titleColor: '#fff',
    showBack: true
  }
}
```

### 左侧图片导航栏

```xml
<mc-navbar headData="{{navData}}"></mc-navbar>
```

```javascript
data: {
  navData: {
    naviLeftPhoto: '/static/images/logo.png',
    showMenu: true
  }
}
```

### 透明导航栏

```javascript
data: {
  navData: {
    title: '活动详情',
    background: 'transparent',
    titleColor: '#fff',
    showBack: true
  }
}
```

## 注意事项

1. 组件自动适配状态栏高度
2. 导航栏高度 = 状态栏高度 + 44px
3. 左侧图片会自动计算宽高比
4. 点击图片会触发 `gotoPage` 跳转
5. 组件支持扫码功能

## 页面配置

使用自定义导航栏需要在页面 JSON 中配置:

```json
{
  "navigationStyle": "custom",
  "usingComponents": {
    "mc-navbar": "/components/mc-navbar/mc-navbar"
  }
}
```

## 相关组件

- [`mc-search`](search.md) - 搜索框组件
- [`mc-float-navi`](float-navi.md) - 浮动导航组件