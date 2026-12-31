<template>
  <el-dialog v-model="dialogVisible" :title="title" :width="620" :before-close="handleClose">
    <el-form ref="formRef" :model="form" :rules="rules" label-width="120px">
      <el-form-item label="素材名称" prop="name">
        <el-input v-model="form.name" placeholder="不对外展示，仅用于内部区分素材名称，不超过15个汉字" clearable class="wd-400" maxlength="15"></el-input>
      </el-form-item>
      <el-form-item v-if="props.type === 2" label="素材内容" prop="content">
        <el-input
          v-model="form.content"
          :rows="4"
          type="textarea"
          clearable
          class="wd-400"
          maxlength="2000"
          show-word-limit
          placeholder="不超过2000个汉字录入"
        />
      </el-form-item>
      <el-form-item v-if="props.type === 3" label="素材内容" prop="content">
        <Upload
          :setting="{
            fileList: fileList,
            size: 2,
            fileType: 1,
            accept: '.amr,.AMR',
            tip: '仅支持AMR格式，音频大小不超过2mb，播放长度不超过60s',
            autoUpload: true,
            limit: 1,
            folder: 'public',
          }"
          @change="handleUploadImg"
        ></Upload>
      </el-form-item>
      <el-form-item v-if="props.type === 4" label="素材内容" prop="content">
        <Upload
          :setting="{
            fileList: fileList,
            size: 10,
            fileType: 2,
            accept: '.mp4,.MP4',
            tip: '仅支持MP4格式，视频大小不超过10mb',
            autoUpload: true,
            limit: 1,
          }"
          @change="handleUploadImg"
        ></Upload>
      </el-form-item>
      <el-form-item v-if="props.type === 5" label="素材内容" prop="content">
        <Upload
          :setting="{
            fileList: fileList,
            size: 20,
            fileType: 1,
            accept: '.doc,.docx,.ppt,.pptx,.xls,.xlsx,.zip,.rar,.7z',
            tip: '可传入word、ppt、excel、压缩文件格式等，不超过20mb',
            autoUpload: true,
            limit: 1,
            folder: 'public',
          }"
          @change="handleUploadImg"
        ></Upload>
      </el-form-item>
    </el-form>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="handleClose">取消</el-button>
        <el-button type="primary" :disabled="isSubmit" @click="handleSubmit">确认</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { computed, reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import { useStore } from 'vuex'
import { addMaterialApi, updateMaterialApi } from '@/api/wecom/content'
import { ElMessage, UploadUserFile } from 'element-plus'
import Upload from '@/components/Upload/index.vue'

interface Props {
  mallId: number | string
  type: number
}
const props = withDefaults(defineProps<Props>(), {})
const emit = defineEmits<{
  (e: 'ok'): void
}>()

const router = useRouter()
const store = useStore()

// dialog显示隐藏
const dialogVisible = ref(false)
// dialog标题
const title = ref('')
// 表单ref
const formRef = ref()
// 表单对象
const form = reactive({
  id: undefined,
  name: '',
  content: '',
})
const fileList = ref<UploadUserFile[]>([])
// 表单校验规则
const rules = reactive({
  name: [{ required: true, message: '请填写素材名称', trigger: 'blur' }],
  content: [{ required: true, message: '请补充素材内容', trigger: 'change' }],
})
const isSubmit = ref(false)

/**
 * 打开弹窗
 */
const handleOpen = () => {
  dialogVisible.value = true
}

/**
 * 关闭弹窗
 */
const handleClose = () => {
  dialogVisible.value = false
  formRef.value.resetFields()
  fileList.value = []
}

/**
 * 文件上传
 */
const handleUploadImg = (e: any) => {
  if (e.length) {
    fileList.value = e
    form.content = e[0].filePath
  } else {
    fileList.value = []
    form.content = ''
  }
}

/**
 * 提交
 */
const handleSubmit = async () => {
  const valid = await formRef.value.validate()
  if (valid) {
    if(isSubmit.value) return
    isSubmit.value = true

    try {
      const para: any = {}
      para.mallId = props.mallId
      para.type = props.type
      para.id = form.id
      para.name = form.name
      para.content = form.content
      const api: any = form.id ? updateMaterialApi : addMaterialApi
      const res: any = await api(para)
      if (res.bizCode === 1) {
        emit('ok')
        handleClose()
        ElMessage({
          type: 'success',
          message: `${form.id ? '修改' : '添加'}成功`,
        })
      } else {
        ElMessage({
          type: 'error',
          message: res.msg,
        })
      }
    } catch(e) {}

    isSubmit.value = false
  }
}

defineExpose({
  title,
  form,
  fileList,
  handleOpen,
})
</script>
<style scoped lang="scss">
.el-form {
  .el-form-item {
    &:last-child {
      margin-bottom: 0;
    }
  }
}
</style>
