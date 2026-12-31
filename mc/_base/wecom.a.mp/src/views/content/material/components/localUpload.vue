<template>
  <el-dialog v-model="dialogVisible" :title="title" :width="620" :before-close="handleClose">
    <el-form ref="formRef" :model="form" :rules="rules" label-width="120px">
      <el-form-item label="素材名称" prop="name">
        <el-input v-model="form.name" placeholder="不对外展示，仅用于内部区分素材名称，不超过15个汉字" clearable class="wd-400" maxlength="15"></el-input>
      </el-form-item>
      <el-form-item label="图片分类" prop="category">
        <el-select v-model="form.category" class="wd-400" clearable>
          <el-option v-for="(item, index) in categorys" :key="index" :value="item.value" :label="item.label"></el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="素材内容" prop="content">
        <Upload
          :setting="{
            fileList: fileList,
            size: 10,
            fileType: 1,
            listType: 'picture-card',
            accept: '.jpg,.png,.jpeg,.JPG,.JPEG,.gif',
            tip: '仅支持PNG\\JPEG\\JPG\\GIF格式，图片大小不超过10mb',
            autoUpload: true,
            limit: 1,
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
import { categorys } from '../util/index'
import { addMaterialApi } from '@/api/wecom/content'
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
const title = '图片素材'
// 表单ref
const formRef = ref()
// 表单对象
const form = reactive({
  name: '',
  category: undefined,
  content: '',
})
const fileList = ref<UploadUserFile[]>([])
// 表单校验规则
const rules = reactive({
  name: [{ required: true, message: '请填写素材名称', trigger: 'blur' }],
  category: [{ required: true, message: '请选择图片分类', trigger: 'change' }],
  content: [{ required: true, message: '请上传素材内容', trigger: 'change' }],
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
    if (isSubmit.value) return
    isSubmit.value = true

    try {
      const para: any = {}
      para.mallId = props.mallId
      para.type = props.type
      para.name = form.name
      para.category = form.category
      para.content = form.content
      const res: any = await addMaterialApi(para)
      if (res.bizCode === 1) {
        emit('ok')
        handleClose()
        ElMessage({
          type: 'success',
          message: '添加成功',
        })
      } else {
        ElMessage({
          type: 'error',
          message: res.msg,
        })
      }
    } catch (e) {}

    isSubmit.value = false
  }
}

defineExpose({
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
