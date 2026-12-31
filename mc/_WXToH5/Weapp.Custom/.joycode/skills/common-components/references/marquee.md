# mc-marquee 跑马灯组件

跑马灯组件，支持文字滚动、单循环和衔接循环模式，常用于公告、通知等场景。

## 基本用法

### 1. 引入组件

```json
{
  "usingComponents": {
    "mc-marquee": "/components/mc-marquee/mc-marquee"
  }
}
```

### 2. 使用组件

```xml
<mc-marquee 
  notice="{{noticeText}}"
  color="#F5A623"
  backgroundColor="rgba(245,166,35,0.1)"
></mc-marquee>
```

### 3. 配置数据

```javascript
Page({
  data: {
    noticeText: '这是一条公告信息，会自动滚动显示'
  }
})
```

## 属性说明

| 属性 | 类型 | 默认值 | 必填 | 说明 |
|-----|------|--------|------|------|
| notice | String | '' | 是 | 滚动文案 |
| orientation | String | 'left' | 否 | 滚动方向 |
| size | Number | 28 | 否 | 字体大小(rpx) |
| color | String | '#F5A623' | 否 | 字体颜色 |
| backgroundColor | String | 'rgba(245,166,35,0.1)' | 否 | 背景颜色 |
| interval | Number | 220 | 否 | 滚动每步时间(ms) |
| marqueePace | Number | 10 | 否 | 滚动每步距离(px) |
| marqueeType | Number | 1 | 否 | 滚动类型 |
| marqueeMargin | Number | 32 | 否 | 双文案循环时第二个文案的左边距(px) |
| hideMessageIcon | Boolean | false | 否 | 是否隐藏消息图标 |

### marqueeType 类型说明

| 值 | 说明 |
|----|------|
| 1 | 单文案循环（文案滚动完毕后从头开始） |
| 2 | 双文案衔接循环（无缝衔接，推荐） |
| 3 | 其他模式 |

## 事件说明

| 事件名 | 说明 | 回调参数 |
|--------|------|---------|
| bind:closeMarqueen | 关闭跑马灯时触发 | 无 |

## 使用示例

### 基础用法

```xml
<mc-marquee notice="{{noticeText}}"></mc-marquee>
```

```javascript
Page({
  data: {
    noticeText: '欢迎使用跑马灯组件'
  }
})
```

### 自定义样式

```xml
<mc-marquee 
  notice="{{noticeText}}"
  size="32"
  color="#ff6b6b"
  backgroundColor="rgba(255,107,107,0.1)"
></mc-marquee>
```

### 双文案衔接循环

```xml
<mc-marquee 
  notice="{{noticeText}}"
  marqueeType="2"
></mc-marquee>
```

```javascript
Page({
  data: {
    noticeText: '这是一条长公告信息，使用双文案衔接循环模式，滚动更流畅'
  }
})
```

### 公告通知

```xml
<view class="notice-bar">
  <mc-marquee 
    notice="{{announcement}}"
    color="#F5A623"
    backgroundColor="rgba(245,166,35,0.1)"
    marqueeType="2"
  ></mc-marquee>
</view>
```

```javascript
Page({
  data: {
    announcement: '系统升级公告：为了提供更好的服务，系统将于今晚22:00-24:00进行升级维护，届时部分功能可能无法使用，敬请谅解'
  }
})
```

### 活动推广

```xml
<mc-marquee 
  notice="{{promotion}}"
  color="#ff4757"
  backgroundColor="rgba(255,71,87,0.1)"
  interval="150"
></mc-marquee>
```

```javascript
Page({
  data: {
    promotion: '限时优惠活动进行中，全场商品低至5折，更有满减优惠等你来拿！'
  }
})
```

### 隐藏消息图标

```xml
<mc-marquee 
  notice="{{noticeText}}"
  hideMessageIcon="{{true}}"
></mc-marquee>
```

### 可关闭的跑马灯

```xml
<view class="marquee-wrapper">
  <mc-marquee 
    notice="{{noticeText}}"
    bind:closeMarqueen="handleClose"
  ></mc-marquee>
  <view class="close-btn" bindtap="closeMarquee">×</view>
</view>
```

```javascript
Page({
  data: {
    noticeText: '这是一条可以关闭的公告',
    showMarquee: true
  },
  
  closeMarquee() {
    this.setData({ showMarquee: false })
  },
  
  handleClose() {
    console.log('跑马灯已关闭')
  }
})
```

### 动态更新内容

```xml
<mc-marquee 
  notice="{{dynamicNotice}}"
  marqueeType="2"
></mc-marquee>
```

```javascript
Page({
  data: {
    dynamicNotice: ''
  },
  
  onLoad() {
    this.loadNotice()
  },
  
  async loadNotice() {
    const res = await common.invokeAPI('getNotice', {})
    this.setData({ dynamicNotice: res.data.content })
  }
})
```

### 控制滚动速度

```xml
<!-- 慢速滚动 -->
<mc-marquee 
  notice="{{noticeText}}"
  interval="300"
  marqueePace="5"
></mc-marquee>

<!-- 快速滚动 -->
<mc-marquee 
  notice="{{noticeText}}"
  interval="100"
  marqueePace="15"
></mc-marquee>
```

## 注意事项

1. `marqueeType` 为 2 时，推荐使用双文案衔接循环，滚动更流畅
2. `interval` 值越小，滚动速度越快
3. `marqueePace` 值越大，每步移动距离越大
4. 默认显示消息图标，可通过 `hideMessageIcon` 隐藏
5. 组件会自动计算文字长度和屏幕宽度
6. 支持动态更新 `notice` 内容

## 相关组件

- [swiper.md](swiper.md) - 轮播图组件
- [richtext.md](richtext.md) - 富文本组件