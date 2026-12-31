# mc-swiper 轮播图组件

轮播图组件,支持自动播放、指示器、点击跳转等功能。

## 基本用法

### 1. 引入组件

```json
{
  "usingComponents": {
    "mc-swiper": "/components/mc-swiper/mc-swiper"
  }
}
```

### 2. 使用组件

```xml
<mc-swiper data="{{bannerList}}" ua_page="home" idx="{{0}}"></mc-swiper>
```

### 3. 数据格式

```javascript
Page({
  data: {
    bannerList: [
      {
        imageUrl: 'https://example.com/banner1.jpg',
        url: '/views/product/detail?id=123',
        title: '活动1'
      },
      {
        imageUrl: 'https://example.com/banner2.jpg',
        url: 'https://example.com/activity',
        title: '活动2'
      }
    ]
  }
})
```

## 属性说明

| 属性 | 类型 | 默认值 | 必填 | 说明 |
|-----|------|--------|------|------|
| data | Array | null | 是 | 轮播图数据列表 |
| ua_page | String | '' | 否 | 埋点页面标识 |
| idx | Number | 0 | 否 | 组件索引 |

### data 数据格式

| 属性 | 类型 | 说明 |
|-----|------|------|
| imageUrl | String | 图片地址 |
| url | String | 跳转链接 |
| title | String | 标题(可选) |

## 使用示例

### 基础轮播

```xml
<mc-swiper data="{{bannerList}}"></mc-swiper>
```

### 带埋点的轮播

```xml
<mc-swiper data="{{bannerList}}" ua_page="home" idx="{{0}}"></mc-swiper>
```

### 动态数据

```javascript
Page({
  data: {
    bannerList: []
  },
  
  onLoad() {
    this.loadBanners()
  },
  
  async loadBanners() {
    const res = await common.invokeAPI('getBanners', {})
    this.setData({ bannerList: res.data })
  }
})
```

## 注意事项

1. 组件集成 `baseBehavior`,支持自动埋点
2. 点击轮播图会自动跳转到对应 URL
3. 使用 `ua_page` 和 `idx` 进行埋点统计
4. 支持自动播放和指示器显示

## 相关组件

- [`mc-marquee`](marquee.md) - 跑马灯组件