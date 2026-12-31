<template>
  <div class="video-upload-example">
    <h2>视频上传组件示例</h2>
    
    <div class="example-section">
      <h3>基础用法</h3>
      <p>支持上传单个视频文件，文件大小限制50MB</p>
      <VideoUpload
        :setting="basicSetting"
        @change="handleBasicChange"
      />
      <div v-if="basicFiles.length" class="result">
        <h4>上传结果：</h4>
        <pre>{{ JSON.stringify(basicFiles, null, 2) }}</pre>
      </div>
    </div>

    <div class="example-section">
      <h3>自定义配置</h3>
      <p>限制视频格式为MP4，大小不超过20MB，时长不超过2分钟</p>
      <VideoUpload
        :setting="customSetting"
        @change="handleCustomChange"
      />
      <div v-if="customFiles.length" class="result">
        <h4>上传结果：</h4>
        <pre>{{ JSON.stringify(customFiles, null, 2) }}</pre>
      </div>
    </div>

    <div class="example-section">
      <h3>多文件上传</h3>
      <p>支持上传最多3个视频文件</p>
      <VideoUpload
        :setting="multipleSetting"
        @change="handleMultipleChange"
      />
      <div v-if="multipleFiles.length" class="result">
        <h4>上传结果：</h4>
        <pre>{{ JSON.stringify(multipleFiles, null, 2) }}</pre>
      </div>
    </div>

    <div class="example-section">
      <h3>禁用状态</h3>
      <p>组件处于禁用状态，无法上传文件</p>
      <VideoUpload
        :setting="disabledSetting"
        @change="handleDisabledChange"
      />
    </div>
  </div>
</template>

<script lang="ts" setup>
import { ref } from 'vue'
import VideoUpload from './index.vue'

// 定义文件类型
interface FileItem {
  name: string
  url: string
  uid: number | string
  size?: number
  status?: string
  response?: Record<string, unknown>
  raw?: File
}

// 基础用法
const basicFiles = ref<FileItem[]>([])
const basicSetting = ref({
  fileList: [],
  size: 50,
  limit: 1,
  folder: 'sp_mall',
  tip: '支持 MP4、AVI、MOV 等格式，文件大小不超过50MB',
  disabled: false,
})

const handleBasicChange = (files: FileItem[]) => {
  basicFiles.value = files
  console.log('基础上传文件变化:', files)
}

// 自定义配置
const customFiles = ref<FileItem[]>([])
const customSetting = ref({
  fileList: [],
  size: 20, // 20MB限制
  duration: 120, // 2分钟时长限制
  formats: ['mp4'], // 只支持MP4格式
  limit: 1,
  folder: 'sp_mall',
  tip: '只支持MP4格式，文件大小不超过20MB，时长不超过2分钟',
  disabled: false,
})

const handleCustomChange = (files: FileItem[]) => {
  customFiles.value = files
  console.log('自定义上传文件变化:', files)
}

// 多文件上传
const multipleFiles = ref<FileItem[]>([])
const multipleSetting = ref({
  fileList: [],
  size: 30,
  limit: 3, // 最多3个文件
  folder: 'sp_mall',
  tip: '支持上传最多3个视频文件，每个文件不超过30MB',
  disabled: false,
})

const handleMultipleChange = (files: FileItem[]) => {
  multipleFiles.value = files
  console.log('多文件上传变化:', files)
}

// 禁用状态
const disabledFiles = ref<FileItem[]>([])
const disabledSetting = ref({
  fileList: [],
  size: 50,
  limit: 1,
  folder: 'sp_mall',
  tip: '组件已禁用，无法上传文件',
  disabled: true, // 禁用状态
})

const handleDisabledChange = (files: FileItem[]) => {
  disabledFiles.value = files
  console.log('禁用状态文件变化:', files)
}
</script>

<style lang="scss" scoped>
.video-upload-example {
  padding: 20px;
  max-width: 800px;
  margin: 0 auto;

  h2 {
    color: #303133;
    margin-bottom: 20px;
    text-align: center;
  }

  .example-section {
    margin-bottom: 40px;
    padding: 20px;
    border: 1px solid #e4e7ed;
    border-radius: 8px;
    background-color: #fff;

    h3 {
      color: #409eff;
      margin-bottom: 10px;
      font-size: 18px;
    }

    p {
      color: #606266;
      margin-bottom: 20px;
      font-size: 14px;
    }

    .result {
      margin-top: 20px;
      padding: 15px;
      background-color: #f5f7fa;
      border-radius: 4px;

      h4 {
        color: #303133;
        margin-bottom: 10px;
        font-size: 14px;
      }

      pre {
        background-color: #fff;
        padding: 10px;
        border-radius: 4px;
        border: 1px solid #e4e7ed;
        font-size: 12px;
        color: #606266;
        overflow-x: auto;
        max-height: 200px;
        overflow-y: auto;
      }
    }
  }
}
</style>