# VideoUpload 视频上传组件

一个功能完整的Vue3视频上传组件，基于Element Plus构建，支持视频文件验证、预览和自定义配置。

## 功能特性

- ✅ 支持多种视频格式（MP4、AVI、MOV、WMV、FLV、WebM）
- ✅ 文件大小验证
- ✅ 视频时长验证
- ✅ 视频尺寸验证
- ✅ 实时视频预览
- ✅ 视频缩略图生成
- ✅ 多文件上传支持
- ✅ 拖拽上传
- ✅ 上传进度显示
- ✅ 完整的TypeScript支持

## 安装依赖

确保项目已安装以下依赖：

```bash
npm install element-plus @element-plus/icons-vue
```

## 基础用法

```vue
<template>
  <VideoUpload
    :setting="uploadSetting"
    @change="handleVideoChange"
  />
</template>

<script lang="ts" setup>
import { ref } from 'vue'
import VideoUpload from '@/components/VideoUpload/index.vue'

const uploadSetting = ref({
  fileList: [],
  size: 50, // 文件大小限制（MB）
  limit: 1, // 上传数量限制
  folder: 'sp_mall', // 上传文件夹
  tip: '支持 MP4、AVI、MOV 等格式，文件大小不超过50MB',
  disabled: false,
})

const handleVideoChange = (files) => {
  console.log('上传的视频文件:', files)
}
</script>
```

## 配置选项

### VideoUploadSetting 接口

| 参数 | 类型 | 默认值 | 说明 |
|------|------|--------|------|
| fileList | UploadFile[] | [] | 已上传的文件列表 |
| size | number | 50 | 文件大小限制（MB） |
| duration | number | 300 | 视频时长限制（秒） |
| width | number | - | 视频宽度要求（像素） |
| height | number | - | 视频高度要求（像素） |
| formats | string[] | ['mp4', 'avi', 'mov', 'wmv', 'flv', 'webm'] | 支持的视频格式 |
| limit | number | 1 | 上传数量限制 |
| folder | string | 'sp_mall' | 上传文件夹 |
| tip | string | - | 提示文本 |
| disabled | boolean | false | 是否禁用 |

## 事件

| 事件名 | 说明 | 回调参数 |
|--------|------|----------|
| change | 文件列表变化时触发 | (files: UploadFile[]) => void |

## 使用示例

### 1. 基础上传

```vue
<VideoUpload
  :setting="{
    fileList: [],
    size: 50,
    limit: 1,
    tip: '支持上传单个视频文件，大小不超过50MB'
  }"
  @change="handleChange"
/>
```

### 2. 限制视频格式和时长

```vue
<VideoUpload
  :setting="{
    fileList: [],
    size: 20,
    duration: 120, // 2分钟
    formats: ['mp4'], // 只支持MP4
    limit: 1,
    tip: '只支持MP4格式，时长不超过2分钟，大小不超过20MB'
  }"
  @change="handleChange"
/>
```

### 3. 多文件上传

```vue
<VideoUpload
  :setting="{
    fileList: [],
    size: 30,
    limit: 3, // 最多3个文件
    tip: '支持上传最多3个视频文件'
  }"
  @change="handleChange"
/>
```

### 4. 限制视频尺寸

```vue
<VideoUpload
  :setting="{
    fileList: [],
    size: 50,
    width: 1920, // 要求宽度1920px
    height: 1080, // 要求高度1080px
    limit: 1,
    tip: '视频尺寸必须为1920x1080'
  }"
  @change="handleChange"
/>
```

### 5. 禁用状态

```vue
<VideoUpload
  :setting="{
    fileList: [],
    disabled: true,
    tip: '组件已禁用'
  }"
  @change="handleChange"
/>
```

## API 说明

### 工具函数

组件内部使用了以下工具函数，也可以单独导入使用：

```typescript
import { 
  uploadVideo, 
  validVideo, 
  getVideoThumbnail,
  type VideoOption 
} from '@/utils/img'

// 验证视频文件
const isValid = await validVideo(file, {
  size: 50,
  duration: 300,
  formats: ['mp4', 'avi']
})

// 上传视频文件
const result = await uploadVideo(
  { file },
  { size: 50 },
  { folder: 'sp_mall', type: '2' }
)

// 获取视频缩略图
const thumbnail = await getVideoThumbnail(file, 1) // 1秒处截图
```

### VideoOption 接口

```typescript
interface VideoOption {
  size?: number // 文件大小限制（MB）
  duration?: number // 视频时长限制（秒）
  width?: number // 视频宽度
  height?: number // 视频高度
  formats?: string[] // 支持的视频格式
}
```

## 样式自定义

组件使用了SCSS，可以通过覆盖CSS变量来自定义样式：

```scss
.video-upload-container {
  // 自定义上传区域样式
  .upload-area {
    background-color: #f0f9ff;
    border-color: #0ea5e9;
  }
  
  // 自定义视频项样式
  .video-item {
    border-radius: 12px;
    box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  }
}
```

## 注意事项

1. **文件格式验证**：组件会验证文件扩展名和MIME类型
2. **视频信息获取**：需要浏览器支持HTML5 Video API
3. **上传接口**：需要确保后端上传接口支持视频文件
4. **性能考虑**：大文件上传时建议显示进度条
5. **兼容性**：需要现代浏览器支持（IE11+）

## 开发和调试

查看完整的使用示例：

```bash
# 在项目中查看示例文件
src/components/VideoUpload/example.vue
```

## 更新日志

- v1.0.0: 初始版本，支持基础视频上传功能
- 支持视频格式验证、大小限制、时长限制
- 支持视频预览和缩略图生成
- 完整的TypeScript支持