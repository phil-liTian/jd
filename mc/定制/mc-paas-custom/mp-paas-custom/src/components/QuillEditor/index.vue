<template>
  <div class="quill-editor-wrapper">
    <div :id="editorId" ref="editorRef" class="quill-editor"></div>
    <input
      type="file"
      accept="image/gif,image/jpeg,image/jpg,image/png,image/svg"
      hidden
      ref="fileInput"
      @change="handleImageUpload"
    />
  </div>
</template>

<script setup>
import { ref, onMounted, onUnmounted, watch, defineProps, defineEmits } from 'vue'
import Quill from 'quill'
import 'quill/dist/quill.snow.css'
import { ElMessage } from 'element-plus'

// Props
const props = defineProps({
  id: {
    type: String,
    default: () => `quill-editor-${Date.now()}`
  },
  modelValue: {
    type: String,
    default: ''
  },
  value: {
    type: String,
    default: ''
  },
  placeholder: {
    type: String,
    default: '请输入内容'
  },
  height: {
    type: Number,
    default: 400
  },
  disabled: {
    type: Boolean,
    default: false
  },
  maxlength: {
    type: Number,
    default: 4000
  }
})

// Emits
const emit = defineEmits(['update:modelValue', 'input', 'change', 'focus', 'blur'])

// Refs
const editorRef = ref(null)
const fileInput = ref(null)
const quillInstance = ref(null)

// Computed
const editorId = ref(props.id)

// Quill 配置
const quillOptions = {
  theme: 'snow',
  placeholder: props.placeholder,
  modules: {
    toolbar: [
      ['bold', 'italic', 'underline', 'strike'],
      ['blockquote', 'code-block'],
      [{ 'header': 1 }, { 'header': 2 }],
      [{ 'list': 'ordered' }, { 'list': 'bullet' }],
      [{ 'script': 'sub' }, { 'script': 'super' }],
      [{ 'indent': '-1' }, { 'indent': '+1' }],
      [{ 'direction': 'rtl' }],
      [{ 'size': ['small', false, 'large', 'huge'] }],
      [{ 'header': [1, 2, 3, 4, 5, 6, false] }],
      [{ 'color': [] }, { 'background': [] }],
      [{ 'font': [] }],
      [{ 'align': [] }],
      ['clean'],
      ['link', 'image']
    ]
  }
}

// 初始化编辑器
const initQuill = () => {
  if (editorRef.value) {
    quillInstance.value = new Quill(editorRef.value, quillOptions)
    
    // 设置初始内容
    const initialContent = props.modelValue || props.value || ''
    if (initialContent) {
      quillInstance.value.root.innerHTML = initialContent
    }
    
    // 设置高度
    editorRef.value.style.height = `${props.height}px`
    
    // 监听内容变化
    quillInstance.value.on('text-change', () => {
      const html = quillInstance.value.root.innerHTML
      emit('update:modelValue', html)
      emit('input', html)
      emit('change', {
        editor: quillInstance.value,
        html: html,
        text: quillInstance.value.getText()
      })
    })
    
    // 监听焦点事件
    quillInstance.value.on('selection-change', (range) => {
      if (range) {
        emit('focus', range)
      } else {
        emit('blur')
      }
    })
    
    // 自定义图片上传处理
    const toolbar = quillInstance.value.getModule('toolbar')
    toolbar.addHandler('image', () => {
      fileInput.value?.click()
    })
    
    // 设置禁用状态
    if (props.disabled) {
      quillInstance.value.disable()
    }
  }
}

// 处理图片上传
const handleImageUpload = (event) => {
  const file = event.target.files[0]
  if (!file) return
  
  // 验证文件类型
  if (!file.type.startsWith('image/')) {
    ElMessage.error('请选择图片文件')
    return
  }
  
  // 验证文件大小 (5MB)
  if (file.size > 5 * 1024 * 1024) {
    ElMessage.error('图片大小不能超过5MB')
    return
  }
  
  // 创建 FileReader 来读取图片
  const reader = new FileReader()
  reader.onload = (e) => {
    const range = quillInstance.value.getSelection(true)
    quillInstance.value.insertEmbed(range.index, 'image', e.target.result)
    quillInstance.value.setSelection(range.index + 1)
  }
  reader.readAsDataURL(file)
  
  // 清空文件输入
  event.target.value = ''
}

// 监听 props 变化
watch(() => props.modelValue, (newValue) => {
  if (quillInstance.value && newValue !== quillInstance.value.root.innerHTML) {
    quillInstance.value.root.innerHTML = newValue || ''
  }
})

watch(() => props.value, (newValue) => {
  if (quillInstance.value && newValue !== quillInstance.value.root.innerHTML) {
    quillInstance.value.root.innerHTML = newValue || ''
  }
})

watch(() => props.disabled, (newValue) => {
  if (quillInstance.value) {
    if (newValue) {
      quillInstance.value.disable()
    } else {
      quillInstance.value.enable()
    }
  }
})

// 生命周期
onMounted(() => {
  initQuill()
})

onUnmounted(() => {
  if (quillInstance.value) {
    quillInstance.value = null
  }
})

// 暴露方法给父组件
defineExpose({
  getQuill: () => quillInstance.value,
  getHTML: () => quillInstance.value?.root.innerHTML || '',
  getText: () => quillInstance.value?.getText() || '',
  setContent: (content) => {
    if (quillInstance.value) {
      quillInstance.value.root.innerHTML = content
    }
  }
})
</script>

<style lang="scss" scoped>
.quill-editor-wrapper {
  .quill-editor {
    background: white;
    
    :deep(.ql-editor) {
      min-height: 200px;
      font-size: 14px;
      line-height: 1.6;
    }
    
    :deep(.ql-toolbar) {
      border-top: 1px solid #ccc;
      border-left: 1px solid #ccc;
      border-right: 1px solid #ccc;
    }
    
    :deep(.ql-container) {
      border-bottom: 1px solid #ccc;
      border-left: 1px solid #ccc;
      border-right: 1px solid #ccc;
    }
  }
}
</style>
