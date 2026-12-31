# mc-float-navi 浮动导航组件

浮动导航组件，支持可拖动的浮动按钮，常用于活动入口、客服入口等场景。

## 基本用法

### 1. 引入组件

```json
{
  "usingComponents": {
    "mc-float-navi": "/components/mc-float-navi/mc-float-navi"
  }
}
```

### 2. 使用组件

```xml
<mc-float-navi 
  buoy="{{floatNav}}"
  ua_page="home"
  idx="0"
></mc-float-navi>
```

### 3. 配置数据

```javascript
Page({
  data: {
    floatNav: {
      Photo: 'https://example.com/float-icon.png',
      Url: '/views/activity/index'
    }
  }
})
```

## 属性说明

| 属性 | 类型 | 默认值 | 必填 | 说明 |
|-----|------|--------|------|------|
| buoy | Object | {} | 是 | 浮动导航配置对象 |
| ua_page | String | '' | 否 | 埋点页面标识 |
| idx | Number | 0 | 否 | 组件索引 |

### buoy 对象属性

| 属性 | 类型 | 说明 |
|-----|------|------|
| Photo | String | 浮动按钮图片地址 |
| Url | String | 点击跳转的链接 |

## 使用示例

### 基础用法

```xml
<mc-float-navi 
  buoy="{{floatNav}}"
></mc-float-navi>
```

```javascript
Page({
  data: {
    floatNav: {
      Photo: 'https://res.mallcoo.net/float/activity.png',
      Url: '/views/activity/index'
    }
  }
})
```

### 活动入口

```xml
<mc-float-navi 
  buoy="{{activityFloat}}"
  ua_page="home"
  idx="0"
></mc-float-navi>
```

```javascript
Page({
  data: {
    activityFloat: {
      Photo: 'https://res.mallcoo.net/activity/icon.png',
      Url: '/views/activity/spring?id=123'
    }
  }
})
```

### 客服入口

```xml
<mc-float-navi 
  buoy="{{serviceFloat}}"
></mc-float-navi>
```

```javascript
Page({
  data: {
    serviceFloat: {
      Photo: '/static/images/customer-service.png',
      Url: '/views/service/index'
    }
  }
})
```

### 动态显示/隐藏

```xml
<mc-float-navi 
  buoy="{{floatNav}}"
  wx:if="{{showFloat}}"
></mc-float-navi>
```

```javascript
Page({
  data: {
    floatNav: {
      Photo: 'https://res.mallcoo.net/float-icon.png',
      Url: '/views/activity/index'
    },
    showFloat: true
  },
  
  hideFloat() {
    this.setData({ showFloat: false })
  },
  
  showFloatNav() {
    this.setData({ showFloat: true })
  }
})
```

### 多个浮动按钮

```xml
<mc-float-navi 
  buoy="{{activityFloat}}"
  ua_page="home"
  idx="0"
></mc-float-navi>

<mc-float-navi 
  buoy="{{serviceFloat}}"
  ua_page="home"
  idx="1"
></mc-float-navi>
```

```javascript
Page({
  data: {
    activityFloat: {
      Photo: 'https://res.mallcoo.net/activity.png',
      Url: '/views/activity/index'
    },
    serviceFloat: {
      Photo: 'https://res.mallcoo.net/service.png',
      Url: '/views/service/index'
    }
  }
})
```

### 从接口获取配置

```xml
<mc-float-navi 
  buoy="{{floatNav}}"
  ua_page="home"
></mc-float-navi>
```

```javascript
Page({
  data: {
    floatNav: {}
  },
  
  onLoad() {
    this.loadFloatNav()
  },
  
  async loadFloatNav() {
    try {
      const res = await common.invokeAPI('getFloatNavConfig', {})
      this.setData({ floatNav: res.data })
    } catch (error) {
      console.error('获取浮动导航配置失败:', error)
    }
  }
})
```

## 注意事项

1. 组件支持拖动，用户可以将浮动按钮拖动到屏幕任意位置
2. 点击浮动按钮会跳转到配置的 Url
3. 拖动和点击有区分：短时间触摸为点击，长时间触摸为拖动
4. 组件自动适配安全区域，不会超出屏幕边界
5. 支持埋点统计，通过 ua_page 和 idx 参数配置
6. 默认位置在屏幕右下角

## 相关组件

- [navbar.md](navbar.md) - 导航栏组件
- [floatnavi-global.md](floatnavi-global.md) - 全局浮动导航组件