# 图片处理

微信小程序图片处理函数完整指南。

## 导入方式

```javascript
const common = require('../../utils/common.js')
```

## 快速参考

| 函数 | 用途 | 参数说明 |
|-----|------|---------|
| `formatImgUrl(src, width, height, type, quality, folder, shape)` | 格式化图片URL | src:图片路径, width:宽, height:高, quality:质量(1-100) |
| `imgPreview(urls, current)` | 图片预览 | urls:图片数组, current:当前索引 |
| `uploadBase64(base64Data)` | 上传base64图片 | 返回图片URL |
| `getCompressWxImage(tempFilePath, quality)` | 压缩微信图片 | quality:质量(1-100) |
| `checkImageFit(src)` | 检查图片是否存在 | 返回 boolean |
| `getAvatar(avatar)` | 获取用户头像 | 带默认头像 |
| `formatRichText(html)` | 处理富文本图片 | - |

## 使用示例

### 格式化图片URL

```javascript
const img = common.formatImgUrl('avatar.jpg', 200, 200, 'jpg', 80)

// 完整参数
const img2 = common.formatImgUrl(
  'photo.jpg',  // 图片路径
  300,          // 宽度
  300,          // 高度
  'jpg',        // 图片类型
  90,           // 质量 (1-100)
  'uploads',    // 文件夹
  'circle'      // 形状
)
```

### 图片预览

```javascript
// 预览单张图片
common.imgPreview(['https://example.com/img.jpg'], 0)

// 预览多张图片
common.imgPreview([
  'https://example.com/img1.jpg',
  'https://example.com/img2.jpg',
  'https://example.com/img3.jpg'
], 1) // 从第二张开始预览
```

### 上传base64图片

```javascript
// 将base64图片上传到服务器
const base64Data = 'data:image/png;base64,iVBORw0KGgo...'
const url = await common.uploadBase64(base64Data)
console.log('上传成功:', url)
```

### 压缩微信图片

```javascript
// 压缩图片质量
wx.chooseImage({
  success: async (res) => {
    const tempFilePath = res.tempFilePaths[0]
    const compressed = await common.getCompressWxImage(tempFilePath, 80)
    console.log('压缩后路径:', compressed)
  }
})
```

### 检查图片是否存在

```javascript
// 在加载图片前检查
if (common.checkImageFit(src)) {
  this.setData({
    imageUrl: src
  })
} else {
  this.setData({
    imageUrl: '/static/default.png'
  })
}
```

### 获取用户头像

```javascript
// 获取用户头像,如果为空则显示默认头像
const avatar = common.getAvatar(userInfo.avatar)
```

### 处理富文本图片

```javascript
// 处理富文本中的图片,自动适配样式
const richText = common.formatRichText(htmlContent)
this.setData({
  richText
})
```

## 最佳实践

### 图片加载优化

```javascript
// ✅ 推荐: 加载前检查图片是否存在
if (common.checkImageFit(src)) {
  // 加载图片
}

// ✅ 推荐: 大图压缩后上传
const compressed = await common.getCompressWxImage(tempFilePath, 80)
const url = await common.uploadBase64(compressed)
```

### 图片格式化选择

```javascript
// 简单场景: 使用 formatImgUrl
const img = common.formatImgUrl('avatar.jpg', 200, 200)

// 复杂场景: 使用 dealWidthImage (来自 extraUtils)
import { dealWidthImage } from '../../custom/定制通用文件夹/extra/extraUtils/extraUtils.js'

const img = dealWidthImage('photo.jpg', {
  width: 300,
  height: 300,
  type: 'jpg',
  quality: 90,
  folder: 'uploads',
  shape: 'circle'
})
```

## 常见问题

**Q: formatImgUrl 和 dealWidthImage 如何选择?**
A: 简单场景用 `formatImgUrl`,需要更多参数(如形状、文件夹)时用 `dealWidthImage`

**Q: 图片压缩后体积还是太大怎么办?**
A: 降低 quality 参数值,或使用 `getCompressWxImage` 多次压缩

## 相关文件

- **工具函数**: `Mall/utils/common.js`
- **图片工具**: `Mall/utils/util/imgUtil.js`