<template>
  <div class="option-preview" v-if="hasPreview">
    <!-- 图片预览 -->
    <img
      v-if="previewType === 'image'"
      :src="formattedImageSrc"
      :style="imageStyle"
      class="preview-image"
      @error="handleImageError"
    >
    <!-- 文本预览 -->
    <el-tooltip
      v-else-if="previewType === 'text'"
      :content="previewContent"
      placement="right"
    >
      <i class="el-icon-info preview-icon"></i>
    </el-tooltip>
  </div>
</template>

<script>
import { formatImgUrl } from '@/utils'

export default {
  name: 'OptionPreview',
  props: {
    previewType: {
      type: String,
      default: '',
      validator: value => ['', 'image', 'text'].includes(value)
    },
    previewContent: {
      type: String,
      default: ''
    },
    maxWidth: {
      type: Number,
      default: 750
    }
  },
  computed: {
    hasPreview() {
      return this.previewType && this.previewContent
    },
    formattedImageSrc() {
      if (!this.previewContent || this.previewType !== 'image') return ''
      
      // 如果已经是完整URL，直接返回
      if (this.previewContent.indexOf('http') === 0 || this.previewContent.indexOf('https') === 0) {
        return this.previewContent
      }
      
      // 解析queryString参数获取宽高
      const queryStringIndex = this.previewContent.indexOf('?')
      let width = this.maxWidth
      let height = this.maxWidth
      let path = this.previewContent
      
      if (queryStringIndex !== -1) {
        path = this.previewContent.substring(0, queryStringIndex)
        const queryString = this.previewContent.substring(queryStringIndex + 1)
        const params = new URLSearchParams(queryString)
        width = parseInt(params.get('width')) || this.maxWidth
        height = parseInt(params.get('height')) || this.maxWidth
      }
      
      // 使用formatImgUrl格式化图片URL
      return formatImgUrl(path, width, height, 0, 90)
    },
    imageStyle() {
      if (!this.previewContent || this.previewType !== 'image') return {}
      
      // 解析queryString参数获取宽高
      const queryStringIndex = this.previewContent.indexOf('?')
      let width = this.maxWidth
      let height = this.maxWidth
      
      if (queryStringIndex !== -1) {
        const queryString = this.previewContent.substring(queryStringIndex + 1)
        const params = new URLSearchParams(queryString)
        width = parseInt(params.get('width')) || this.maxWidth
        height = parseInt(params.get('height')) || this.maxWidth
   
      }
      
      // 如果宽高超过最大限制，则按比例缩放
      const ratio = Math.min(this.maxWidth / width, this.maxWidth / height, 1)
      const displayWidth = Math.round(width * ratio)
      const displayHeight = Math.round(height * ratio)
           console.log('%c ===>', 'font-size:20px;color:#5c5c;', this.maxWidth , height, width)
      return {
        width: displayWidth + 'px',
        height: displayHeight + 'px',
        maxWidth: this.maxWidth + 'px',
        maxHeight: this.maxWidth + 'px',
        objectFit: 'contain'
      }
    }
  },
  methods: {
    handleImageError(event) {
      event.target.style.display = 'none'
    }
  }
}
</script>

<style scoped>
.option-preview {
  display: inline-flex;
  align-items: center;
  vertical-align: middle;
}

.preview-image {
  border-radius: 4px;
  border: 1px solid #e4e7ed;
  vertical-align: middle;
}

.preview-icon {
  color: #909399;
  font-size: 16px;
  cursor: help;
  margin-left: 8px;
}
</style>