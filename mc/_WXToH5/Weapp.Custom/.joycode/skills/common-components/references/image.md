# mc-image 增强图片组件

> **扩展组件路径**: `custom/定制通用文件夹/extra/components/mc-image`

增强图片组件，支持图片处理、懒加载、预览、错误处理等功能，推荐优先使用。

## 基本用法

### 1. 引入组件

```json
{
  "usingComponents": {
    "mc-image": "/custom/定制通用文件夹/extra/components/mc-image/index"
  }
}
```

### 2. 使用组件

```xml
<mc-image src="{{imageUrl}}" mode="aspectFill" height="200rpx"></mc-image>
```

### 3. 图片处理

```javascript
Page({
  data: {
    imageUrl: 'https://example.com/image.jpg'
  }
})
```

## 属性说明

| 属性 | 类型 | 默认值 | 必填 | 说明 |
|-----|------|--------|------|------|
| src | String | '' | 是 | 图片地址 |
| mode | String | 'aspectFill' | 否 | 图片裁剪、缩放模式 |
| height | String | 无 | 否 | 图片高度 |
| folder | String | '_row' | 否 | 图片处理文件夹参数 |
| defaultSrc | String | 'https://res.mallcoo.net/img/noimage1.png' | 否 | 默认图片 |
| borderRadius | String | 无 | 否 | 圆角 |
| noLazyLoad | Boolean | false | 否 | 是否禁用懒加载 |
| previewList | Array/String | 无 | 否 | 预览图片列表 |
| imageOptions | Object | {} | 否 | 图片处理选项 |

## 使用示例

### 基础用法

```xml
<mc-image src="{{imageUrl}}" height="300rpx"></mc-image>
```

### 自定义模式

```xml
<mc-image src="{{imageUrl}}" mode="widthFix" height="auto"></mc-image>
```

### 图片预览

```xml
<mc-image 
  src="{{imageUrl}}" 
  previewList="{{previewList}}"
  height="400rpx"
></mc-image>
```

```javascript
Page({
  data: {
    imageUrl: 'https://example.com/image1.jpg',
    previewList: [
      'https://example.com/image1.jpg',
      'https://example.com/image2.jpg',
      'https://example.com/image3.jpg'
    ]
  }
})
```

### 圆角图片

```xml
<mc-image 
  src="{{imageUrl}}" 
  borderRadius="50%"
  height="100rpx"
  width="100rpx"
></mc-image>
```

### 自定义默认图

```xml
<mc-image 
  src="{{imageUrl}}" 
  defaultSrc="/static/images/default.png"
  height="200rpx"
></mc-image>
```

### 图片处理选项

```xml
<mc-image 
  src="{{imageUrl}}" 
  imageOptions="{{imgOptions}}"
  folder="_thumb"
  height="200rpx"
></mc-image>
```

```javascript
Page({
  data: {
    imageUrl: 'https://example.com/image.jpg',
    imgOptions: {
      quality: 90,
      format: 'webp'
    }
  }
})
```

## 注意事项

1. 组件默认开启懒加载，提高页面性能
2. 图片加载失败会自动显示默认图片
3. 支持 `previewList` 属性实现图片预览功能
4. 组件会自动处理图片URL，添加裁剪参数
5. 支持通过 `imageOptions` 传递图片处理参数
6. 推荐优先使用此组件，功能比原生 `image` 更完善

## 常见问题

**Q: 如何实现图片预览?**
A: 设置 `previewList` 属性，点击图片即可预览

**Q: 如何自定义图片处理参数?**
A: 使用 `imageOptions` 属性传递处理参数，使用 `folder` 属性指定处理文件夹

**Q: 如何禁用懒加载?**
A: 设置 `noLazyLoad="{{true}}"`

## 相关组件

- [popup.md](popup.md) - 通用弹窗组件