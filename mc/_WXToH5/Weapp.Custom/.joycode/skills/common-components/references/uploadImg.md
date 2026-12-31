# mc-uploadImg 图片上传组件

图片上传组件，支持多图上传、图片压缩、图片预览、图片删除等功能。

## 基本用法

### 1. 引入组件

```json
{
  "usingComponents": {
    "mc-uploadImg": "/components/mc-uploadImg/mc-uploadImg"
  }
}
```

### 2. 使用组件

```xml
<mc-uploadImg 
  imgCount="3" 
  initImgs="{{imgList}}"
  bind:uploadevent="handleUpload"
></mc-uploadImg>
```

### 3. 处理上传

```javascript
Page({
  data: {
    imgList: []
  },
  
  handleUpload(e) {
    const { pics, baseFilePaths, folderFilePaths } = e.detail
    this.setData({ imgList: pics })
    console.log('上传的图片:', pics)
    console.log('短地址:', baseFilePaths)
    console.log('完整地址:', folderFilePaths)
  }
})
```

## 属性说明

| 属性 | 类型 | 默认值 | 必填 | 说明 |
|-----|------|--------|------|------|
| imgCount | Number/String | 5 | 否 | 单次可选择图片数量 |
| autoUpload | Boolean | true | 否 | 选择图片后是否立即上传 |
| needCheck | Boolean | true | 否 | 是否需要校验图片 |
| folder | String | common.img_folder | 否 | 短路径前缀目录 |
| initImgs | Array | [] | 否 | 图片初始数据 |

### initImgs 数据格式

```javascript
[
  {
    path: '',         // 图片全地址
    filePath: '',     // 图片短地址
  }
]
```

## 事件说明

| 事件名 | 说明 | 回调参数 |
|--------|------|---------|
| bind:uploadevent | 图片上传/删除时触发 | e.detail = {pics, baseFilePaths, folderFilePaths} |

### uploadevent 回调参数说明

| 参数 | 类型 | 说明 |
|-----|------|------|
| pics | Array | 图片列表，包含 path 和 filePath |
| baseFilePaths | Array | 图片短地址列表 |
| folderFilePaths | Array | 图片完整地址列表（带 folder 前缀） |

## 使用示例

### 基础上传

```xml
<mc-uploadImg 
  imgCount="3" 
  bind:uploadevent="handleUpload"
></mc-uploadImg>
```

```javascript
Page({
  data: {
    imgList: []
  },
  
  handleUpload(e) {
    const { pics } = e.detail
    this.setData({ imgList: pics })
  }
})
```

### 显示初始图片

```xml
<mc-uploadImg 
  imgCount="5" 
  initImgs="{{imgList}}"
  bind:uploadevent="handleUpload"
></mc-uploadImg>
```

```javascript
Page({
  data: {
    imgList: [
      {
        path: 'https://example.com/image1.jpg',
        filePath: 'uploads/image1.jpg'
      },
      {
        path: 'https://example.com/image2.jpg',
        filePath: 'uploads/image2.jpg'
      }
    ]
  },
  
  handleUpload(e) {
    const { pics } = e.detail
    this.setData({ imgList: pics })
  }
})
```

### 单图上传

```xml
<mc-uploadImg 
  imgCount="1" 
  bind:uploadevent="handleUpload"
></mc-uploadImg>
```

```javascript
Page({
  data: {
    avatar: ''
  },
  
  handleUpload(e) {
    const { pics } = e.detail
    if (pics.length > 0) {
      this.setData({ avatar: pics[0].path })
    }
  }
})
```

### 手动上传

```xml
<mc-uploadImg 
  imgCount="3" 
  autoUpload="{{false}}"
  initImgs="{{imgList}}"
  bind:uploadevent="handleUpload"
></mc-uploadImg>
<button bindtap="submit">提交</button>
```

```javascript
Page({
  data: {
    imgList: []
  },
  
  handleUpload(e) {
    const { pics } = e.detail
    this.setData({ imgList: pics })
  },
  
  async submit() {
    const { imgList } = this.data
    
    // 手动上传所有图片
    const uploadedPics = []
    for (let img of imgList) {
      if (!img.filePath) {
        const res = await common.getUploadImageData(img.path)
        uploadedPics.push({
          path: img.path,
          filePath: res.filePath
        })
      } else {
        uploadedPics.push(img)
      }
    }
    
    // 提交数据
    await common.invokeAPI('submitForm', { images: uploadedPics })
    common.showToast('提交成功', 'success')
  }
})
```

### 自定义上传目录

```xml
<mc-uploadImg 
  imgCount="3" 
  folder="custom_folder"
  bind:uploadevent="handleUpload"
></mc-uploadImg>
```

### 跳过图片校验

```xml
<mc-uploadImg 
  imgCount="3" 
  needCheck="{{false}}"
  bind:uploadevent="handleUpload"
></mc-uploadImg>
```

### 提交表单

```xml
<view class="form">
  <mc-uploadImg 
    imgCount="3" 
    initImgs="{{imgList}}"
    bind:uploadevent="handleUpload"
  ></mc-uploadImg>
  <button bindtap="submitForm">提交</button>
</view>
```

```javascript
Page({
  data: {
    imgList: []
  },
  
  handleUpload(e) {
    const { pics, baseFilePaths } = e.detail
    this.setData({ imgList: pics })
  },
  
  async submitForm() {
    const { imgList } = this.data
    
    if (imgList.length === 0) {
      common.showToast('请至少上传一张图片', 'none')
      return
    }
    
    try {
      const { baseFilePaths } = this.formatUploadResult(imgList)
      await common.invokeAPI('submitForm', { images: baseFilePaths })
      common.showToast('提交成功', 'success')
    } catch (error) {
      common.showToast('提交失败', 'none')
    }
  }
})
```

## 组件方法

### initImg(pics)

通过方法设置图片初始数据。

```javascript
// 在页面中获取组件实例
const uploadImg = this.selectComponent('#uploadImg')

// 设置初始图片
uploadImg.initImg({
  pics: [
    {
      path: 'https://example.com/image1.jpg',
      filePath: 'uploads/image1.jpg'
    }
  ]
})
```

## 注意事项

1. 选择图片时会自动压缩图片
2. 支持图片预览功能，点击图片即可预览
3. `autoUpload` 为 true 时，选择图片后自动上传
4. `autoUpload` 为 false 时，需要手动调用上传方法
5. `needCheck` 为 true 时，会上传后校验图片是否合规
6. 图片数量达到 `imgCount` 时，上传按钮会自动隐藏

## 相关组件

- [image.md](image.md) - 增强图片组件