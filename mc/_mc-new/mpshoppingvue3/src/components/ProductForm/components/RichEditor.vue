<template>
  <div class="rich-editor">
    <el-form-item :label="label" :required="required">
      <mcEditor
        v-model="editorContent"
        :init="editorConfig"
        :disabled="disabled"
        style="width: 800px"
      />
    </el-form-item>
  </div>
</template>

<script lang="ts" setup>
import { ref, watch, computed } from 'vue'
import { mcEditor } from 'mc_editor_v3'
import store from '@/store'

interface Props {
  modelValue: string
  label?: string
  required?: boolean
  disabled?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  label: '商品详情：',
  required: false,
  disabled: false
})

const emit = defineEmits(['update:modelValue'])

const editorContent = ref(props.modelValue)

// 编辑器配置
const editorConfig = computed(() => {
  return {
    height: 500,
    width: 800,
    language: 'zh_CN',
    images_upload_url: config.upload ,
    images_upload_handler: (blobInfo: any, success: any, failure: any) => {
      const formData = new FormData()
      formData.append('file', blobInfo.blob(), blobInfo.filename())
      
      const token = localStorage.getItem('token') || ''
      
      fetch(config.upload , {
        method: 'POST',
        headers: {
          Authorization: `Bearer ${token}`
        },
        body: formData
      })
      .then(response => response.json())
      .then(result => {
        if (result.Code === 1) {
          success(result.Data)
        } else {
          failure(result.Message || '上传失败')
        }
      })
      .catch(error => {
        failure(error.message || '上传失败')
      })
    },
    // 富文本编辑器其他配置
    menubar: true,
    plugins: [
      'advlist', 'autolink', 'lists', 'link', 'image', 'charmap', 'preview',
      'anchor', 'searchreplace', 'visualblocks', 'code', 'fullscreen',
      'insertdatetime', 'media', 'table', 'help', 'wordcount'
    ],
    toolbar: 'undo redo | blocks | ' +
      'bold italic forecolor | alignleft aligncenter ' +
      'alignright alignjustify | bullist numlist outdent indent | ' +
      'removeformat | help | image | link | table | fullscreen',
    content_style: 'body { font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, "Noto Sans", sans-serif, "Apple Color Emoji", "Segoe UI Emoji", "Segoe UI Symbol", "Noto Color Emoji"; font-size: 14px }'
  }
})

// 监听modelValue变化
watch(() => props.modelValue, (newVal) => {
  if (newVal !== editorContent.value) {
    editorContent.value = newVal
  }
}, { immediate: true })

// 监听编辑器内容变化
watch(editorContent, (newVal) => {
  emit('update:modelValue', newVal || '')
})
</script>

<style scoped lang="scss">
.rich-editor {
  :deep(.tox-tinymce) {
    border: 1px solid #dcdfe6;
    border-radius: 4px;
  }
}
</style>