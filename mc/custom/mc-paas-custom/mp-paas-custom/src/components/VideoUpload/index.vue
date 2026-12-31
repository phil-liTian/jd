<template>
  <div class="video-upload-container">
    <el-upload
      v-loading="loading"
      action="#"
      :limit="props.setting.limit"
      v-model:file-list="list"
      :http-request="handleUpload"
      :accept="videoAccept"
      :before-upload="handleBeforeUpload"
      :on-change="handleChange"
      :on-remove="handleRemove"
      :class="{ hide: list?.length >= props.setting.limit }"
      :disabled="props.setting.disabled"
      class="video-upload"
    >
      <div class="upload-area">
        <el-icon class="upload-icon">
          <VideoPlay />
        </el-icon>
        <div class="upload-text">点击上传视频</div>
        <div v-if="props.setting.tip" class="upload-tip">{{ props.setting.tip }}</div>
      </div>
      
      <template #file="{ file }">
        <!-- 获取完整的文件信息 -->
        <div>
          <!-- 查找完整的文件信息 -->
          <div v-if="findCompleteFileInfo(file)">
            <!-- 将完整的文件信息传递给外部插槽 -->
            <slot name="file" :file="findCompleteFileInfo(file)">
              <div class="video-item">
                <div class="video-preview" @click="handleVideoPreview(findCompleteFileInfo(file) as any)">
                  <video
                    v-if="findCompleteFileInfo(file)?.url"
                    :src="findCompleteFileInfo(file)?.url"
                    class="video-thumbnail"
                    preload="metadata"
                    muted
                  />
                  <div class="video-overlay">
                    <el-icon class="play-icon">
                      <VideoPlay />
                    </el-icon>
                  </div>
                </div>
                
                <div class="video-info">
                  <div class="video-name">{{ findCompleteFileInfo(file)?.name }}</div>
                  <div v-if="findCompleteFileInfo(file)?.size" class="video-size">
                    {{ formatFileSize(findCompleteFileInfo(file)?.size || 0) }}
                  </div>
                </div>
                
                <div class="video-actions">
                  <el-button
                    type="primary"
                    size="small"
                    @click="handleVideoPreview(findCompleteFileInfo(file) as any)"
                  >
                    预览
                  </el-button>
                  <el-button
                    type="danger"
                    size="small"
                    @click="handleRemove(findCompleteFileInfo(file) as any)"
                  >
                    删除
                  </el-button>
                </div>
              </div>
            </slot>
          </div>
        </div>
      </template>
    </el-upload>

    <!-- 视频预览对话框 -->
    <el-dialog
      v-model="dialogVisible"
      title="视频预览"
      width="80%"
      :before-close="handleCloseDialog"
    >
      <div class="video-dialog">
        <video
          v-if="dialogVideoUrl"
          :src="dialogVideoUrl"
          controls
          class="preview-video"
          @loadedmetadata="onVideoLoaded"
        />
        <div v-if="videoInfo.duration" class="video-meta">
          <p>时长: {{ formatDuration(videoInfo.duration) }}</p>
          <p>尺寸: {{ videoInfo.width }} × {{ videoInfo.height }}</p>
        </div>
      </div>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import { ref, computed, watch } from 'vue'
import { ElMessage } from 'element-plus'
import type { UploadFile, UploadProps, UploadRawFile } from 'element-plus'
import { VideoPlay } from '@element-plus/icons-vue'
import { uploadVideo, validVideo, getVideoThumbnail, type VideoOption } from './img'

interface VideoUploadSetting {
  fileList: UploadFile[]
  size?: number // 文件大小限制（MB）
  duration?: number // 视频时长限制（秒）
  width?: number // 视频宽度要求
  height?: number // 视频高度要求
  formats?: string[] // 支持的视频格式
  limit: number // 上传数量限制
  folder?: string // 上传文件夹
  tip?: string // 提示文本
  disabled: boolean // 是否禁用
}

const props = withDefaults(defineProps<{ setting: VideoUploadSetting }>(), {
  setting: () => ({
    fileList: [],
    size: 50,
    duration: 300,
    formats: ['mp4', 'avi', 'mov', 'wmv', 'flv', 'webm'],
    limit: 1,
    folder: 'sp_mall',
    tip: '支持 MP4、AVI、MOV 等格式，文件大小不超过50MB',
    disabled: false,
  }),
})

const emit = defineEmits<{
  (e: 'change', value: UploadFile[]): void
}>()

const loading = ref(false)
const list = ref<UploadFile[]>([])
const dialogVisible = ref(false)
const dialogVideoUrl = ref('')
const videoInfo = ref({
  duration: 0,
  width: 0,
  height: 0,
})

// 计算视频文件接受的格式
const videoAccept = computed(() => {
  const formats = props.setting.formats || ['mp4', 'avi', 'mov', 'wmv', 'flv', 'webm']
  return formats.map(format => `.${format}`).join(',')
})

// 监听文件列表变化
watch(
  () => props.setting.fileList,
  (newList) => {
    list.value = [...newList]
  },
  {
    immediate: true,
    deep: true,
  }
)

// 文件变化处理
const handleChange = (file: UploadFile) => {
  if (props.setting.disabled) return
  console.log('视频文件变化:', file)
}

// 上传前验证
const handleBeforeUpload: UploadProps['beforeUpload'] = async (rawFile: UploadRawFile) => {
  if (props.setting.disabled) return false

  const videoOption: VideoOption = {
    size: props.setting.size,
    duration: props.setting.duration,
    width: props.setting.width,
    height: props.setting.height,
    formats: props.setting.formats,
  }

  try {
    const valid = await validVideo(rawFile, videoOption)
    if (valid !== true) {
      ElMessage.error(valid as string)
      return false
    }
    return true
  } catch (error) {
    ElMessage.error('视频文件验证失败')
    return false
  }
}

// 自定义上传
const handleUpload = async (uploadFile: { file: File }) => {
  if (props.setting.disabled) return

  loading.value = true
  
  try {
    const videoOption: VideoOption = {
      size: props.setting.size,
      duration: props.setting.duration,
      width: props.setting.width,
      height: props.setting.height,
      formats: props.setting.formats,
    }

    const res = await uploadVideo(
      { file: uploadFile.file },
      videoOption,
      { folder: props.setting.folder, type: '2' }
    )

    // 获取视频缩略图
    let thumbnail = ''
    try {
      thumbnail = await getVideoThumbnail(uploadFile.file)
    } catch (error) {
      console.warn('获取视频缩略图失败:', error)
    }

    // 查找当前上传文件在list中的索引
    // 注意：el-upload内部的文件对象有自己的uid，我们需要找到对应的对象
    const fileIndex = list.value.findIndex((f: UploadFile) => {
      // 优先通过raw对象匹配，因为文件对象是唯一的
      return f.raw === uploadFile.file || 
             // 如果raw对象不可用，尝试通过文件名和大小匹配
             (f.name === uploadFile.file.name && f.size === uploadFile.file.size)
    })
    
    // 获取el-upload内部文件对象的uid
    const internalFile = list.value[fileIndex]
    
    const videoFile: UploadFile = {
      name: uploadFile.file.name,
      url: res.fullPath || res.prev,
      uid: internalFile?.uid || uploadFile.file.uid || Date.now(),
      size: uploadFile.file.size,
      status: 'success',
      response: res,
      raw: uploadFile.file,
    }

    // 如果有缩略图，添加到文件信息中
    if (thumbnail) {
      (videoFile as UploadFile & { thumbnail?: string }).thumbnail = thumbnail
    }

    // 如果找到了索引，替换list中的文件对象，否则添加新对象
    if (fileIndex > -1) {
      list.value[fileIndex] = videoFile
    } else {
      list.value.push(videoFile)
    }
    
    emit('change', list.value)
    
    ElMessage.success('视频上传成功')
  } catch (error) {
    ElMessage.error(typeof error === 'string' ? error : '视频上传失败')
  } finally {
    loading.value = false
  }
}

// 删除文件
const handleRemove = (file: UploadFile) => {
  if (props.setting.disabled) return
  
  const fileIndex = list.value.findIndex((f: UploadFile) => f.uid === file.uid)
  if (fileIndex > -1) {
    list.value.splice(fileIndex, 1)
    emit('change', list.value)
  }
}

// 视频预览
const handleVideoPreview = (file: UploadFile) => {
  dialogVideoUrl.value = file.url || ''
  dialogVisible.value = true
}

// 视频加载完成
const onVideoLoaded = (event: Event) => {
  const video = event.target as HTMLVideoElement
  videoInfo.value = {
    duration: video.duration,
    width: video.videoWidth,
    height: video.videoHeight,
  }
}

// 关闭对话框
const handleCloseDialog = () => {
  dialogVisible.value = false
  dialogVideoUrl.value = ''
  videoInfo.value = { duration: 0, width: 0, height: 0 }
}

// 格式化文件大小
const formatFileSize = (bytes: number): string => {
  if (bytes === 0) return '0 B'
  const k = 1024
  const sizes = ['B', 'KB', 'MB', 'GB']
  const i = Math.floor(Math.log(bytes) / Math.log(k))
  return parseFloat((bytes / Math.pow(k, i)).toFixed(1)) + ' ' + sizes[i]
}

// 根据 file 对象查找完整的文件信息
const findCompleteFileInfo = (file: UploadFile): UploadFile | undefined => {
  // 优先根据 uid 匹配
  if (file.uid) {
    return list.value.find(f => f.uid === file.uid)
  }
  // 如果没有 uid，尝试根据文件名和大小匹配
  return list.value.find(f => f.name === file.name && f.size === file.size)
}

// 格式化视频时长
const formatDuration = (seconds: number): string => {
  const minutes = Math.floor(seconds / 60)
  const remainingSeconds = Math.floor(seconds % 60)
  return `${minutes}:${remainingSeconds.toString().padStart(2, '0')}`
}
</script>

<style lang="scss" scoped>
.video-upload-container {
  .video-upload {
    :deep(.el-upload) {
      border: 2px dashed #d9d9d9;
      border-radius: 6px;
      cursor: pointer;
      position: relative;
      overflow: hidden;
      transition: border-color 0.3s;

      &:hover {
        border-color: #409eff;
      }
    }

    :deep(.el-upload-list) {
      margin-top: 10px;
    }

    &.hide {
      :deep(.el-upload) {
        display: none;
      }
    }
  }

  .upload-area {
    padding: 40px 20px;
    text-align: center;
    background-color: #fafafa;

    .upload-icon {
      font-size: 48px;
      color: #c0c4cc;
      margin-bottom: 16px;
    }

    .upload-text {
      font-size: 16px;
      color: #606266;
      margin-bottom: 8px;
    }

    .upload-tip {
      font-size: 12px;
      color: #909399;
      line-height: 1.4;
    }
  }

  .video-item {
    display: flex;
    align-items: center;
    padding: 12px;
    border: 1px solid #e4e7ed;
    border-radius: 6px;
    margin-bottom: 8px;
    background-color: #fff;

    .video-preview {
      position: relative;
      width: 80px;
      height: 60px;
      margin-right: 12px;
      cursor: pointer;
      border-radius: 4px;
      overflow: hidden;
      background-color: #f5f7fa;

      .video-thumbnail {
        width: 100%;
        height: 100%;
        object-fit: cover;
      }

      .video-overlay {
        position: absolute;
        top: 0;
        left: 0;
        right: 0;
        bottom: 0;
        display: flex;
        align-items: center;
        justify-content: center;
        background-color: rgba(0, 0, 0, 0.3);
        transition: opacity 0.3s;

        .play-icon {
          font-size: 24px;
          color: #fff;
        }
      }

      &:hover .video-overlay {
        opacity: 0.8;
      }
    }

    .video-info {
      flex: 1;
      margin-right: 12px;

      .video-name {
        font-size: 14px;
        color: #303133;
        margin-bottom: 4px;
        word-break: break-all;
      }

      .video-size {
        font-size: 12px;
        color: #909399;
      }
    }

    .video-actions {
      display: flex;
      gap: 8px;
    }
  }

  .video-dialog {
    text-align: center;

    .preview-video {
      width: 100%;
      max-height: 60vh;
      border-radius: 6px;
    }

    .video-meta {
      margin-top: 16px;
      padding: 12px;
      background-color: #f5f7fa;
      border-radius: 4px;
      text-align: left;

      p {
        margin: 4px 0;
        font-size: 14px;
        color: #606266;
      }
    }
  }
}
</style>