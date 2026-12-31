<template>
  <div class="editor">
    <Toolbar
      style="border-bottom: 1px solid #ccc"
      :default-config="toolbarConfig"
      :editor="editorRef"
      mode="simple"
    />
    <Editor
      v-model="html"
      style="height: 500px; overflow-y: hidden"
      :default-config="editorConfig"
      @on-created="handleCreated"
    />
  </div>
</template>

<script setup>
import { ref, onBeforeUnmount, shallowRef } from 'vue'
import { Editor, Toolbar } from '@wangeditor/editor-for-vue'
import '@wangeditor/editor/dist/css/style.css'
import { ElMessage } from 'element-plus'
import { UpLoad } from '@/api/upload'
const props = defineProps({ value: { type: String }, disabled: { type: Boolean } })
const html = defineModel('value')
const toolbarConfig = ref({
  excludeKeys:['uploadVideo','insertVideo','fullScreen']
})
const editorConfig = ref({ 
  placeholder: '请输入内容...',
  readOnly: props.disabled,
    MENU_CONF:{
    uploadImage:{
       customUpload(file,insertFn){
        uploadFile(file,insertFn)
      }
    }
  }
 })
const editorRef = shallowRef(null)

onBeforeUnmount(() => {
  const editor = editorRef.value
  if (editor === null) return
  editor.destroy()
})

const handleCreated = (editor) => {
  editorRef.value = editor // 记录 editor 实例，重要！
}

const uploadFile = async (file,insertFn)=>{
  const isJPG = file.type === 'image/jpg' || file.type === 'image/jpeg' || file.type === 'image/png'
  if (!isJPG) {
    ElMessage.error('文件格式错误，请上传图片类型,如：JPG，PNG后缀的文件。')
  }
  const param = new FormData()
  param.append('file', file)
  param.append('folder', 'sp_mall')
  param.append('UpLoadFileType', '1')
  const res = await UpLoad(param)
  insertFn(res.fullPath)
}
</script>

<style scoped lang="scss">
.editor {
  border: 1px solid #ccc;
}
</style>
