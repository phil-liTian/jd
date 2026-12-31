<template>
  <el-dialog v-model="showModel" :title="title" width="600px" :before-close="() => (showModel = false)">
    <div class="upload-file-box">
      <el-upload accept=".xls,.xlsx" :limit="1" action="#" :show-file-list="false" :http-request="handleUpload" :before-upload="handleBeforeUpload">
        <el-button :icon="Upload" :disabled="isSubmit">上传文件</el-button>
        <template #tip>
          <div class="el-upload__tip">
            <div>
              仅支持excel格式
              <el-button link type="primary" @click="handleDownload" :disabled="isSubmit1">（下载模板）</el-button>
            </div>
          </div>
        </template>
      </el-upload>
    </div>
    <div class="upload-file-result"></div>
    <template #footer>
      <span class="dialog-footer">
        <el-button size="default" type="default" @click="showModel = false">取消</el-button>
        <el-button type="primary" @click="handleConfirm">确定</el-button>
      </span>
    </template>
  </el-dialog>

  <el-dialog title="导入结果" v-model="showModel2" width="600px" :before-close="handleClose">
    <div>导入{{ uploadRes.uploadNum }}条，成功{{ uploadRes.successNum }}条，失败{{ uploadRes.failNum }}条</div>
    <el-table v-if="uploadRes.errorList?.length" :data="uploadRes.errorList" style="margin-top: 15px">
      <el-table-column label="问题" prop="question"></el-table-column>
      <el-table-column label="答复">
        <template v-slot="scope">
          {{ scope.row.answer && scope.row.answer.join('；') }}
        </template>
      </el-table-column>
      <el-table-column label="错误原因" prop="errorDesc"></el-table-column>
    </el-table>
    <template #footer>
      <span class="dialog-footer">
        <el-button size="default" type="default" @click="handleClose">关闭</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, computed } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Upload } from '@element-plus/icons-vue'
import type { UploadFile } from 'element-plus'
import { downLoadFile } from '@/utils'
import {
  uploadKnowledgeBaseListApi,
  replaceKnowledgeBaseListApi,
  exportKnowledgeBaseModelApi,
  uploadScriptLibraryListApi,
  replaceScriptLibraryListApi,
  exportScriptLibraryModelApi,
} from '@/api/wecom/content'

const route = useRoute()
const mallID = ref(route.query.mallID || 0)

const uploadRes = ref({
  errorList: [],
  failNum: 0,
  successNum: 0,
  uploadNum: 0,
})

interface Props {
  modelValue: boolean
  uploadType: number // 2:导入  3：替换
  type: number // 1：知识库  2：话术库
}

const emit = defineEmits<{
  (e: 'confirm', data?: any): void
  (e: 'update:modelValue'): void
}>()

const props = withDefaults(defineProps<Props>(), {
  modelValue: false,
  uploadType: 0,
  type: 0,
})

const isSubmit = ref(false)
const isSubmit1 = ref(false)
const showModel2 = ref(false)
const showModel = computed({
  get() {
    return props.modelValue
  },
  set(data: any) {
    emit('update:modelValue', data)
  },
})

const title = computed(() => {
  if (props.uploadType == 2) {
    return '批量导入'
  } else if (props.uploadType == 3) {
    return '批量替换'
  } else {
    return ''
  }
})

const handleConfirm = () => {
  emit('confirm')
  showModel.value = false
}

const handleBeforeUpload = (file: UploadFile) => {
  if (!file) return
  if (!/\.(xls|xlsx)$/.test(file.name.toLowerCase())) {
    ElMessage.error('上传文件格式不正确,仅支持xls、xlsx等格式，请重新选择！')
    return false
  }
  return true
}

const handleUpload = async (data: UploadFile) => {
  if (isSubmit.value) return
  isSubmit.value = true

  const param = new FormData()
  param.append('mallId', mallID.value + '')
  param.append('file', data.file)
  let res: any = null
  if (props.uploadType == 2) {
    if (props.type == 1) {
      res = await uploadKnowledgeBaseListApi(param)
    } else if (props.type == 2) {
      res = await uploadScriptLibraryListApi(param)
    }
  } else if (props.uploadType == 3) {
    if (props.type == 1) {
      res = await replaceKnowledgeBaseListApi(param)
    } else if (props.type == 2) {
      res = await replaceScriptLibraryListApi(param)
    }
  }
  if (res?.bizCode === 1 && res.data) {
    uploadRes.value = res.data
    showModel2.value = true
  }

  isSubmit.value = false
}

const handleDownload = async () => {
  if (isSubmit1.value) return
  isSubmit1.value = true

  let res: any = null
  if (props.type == 1) {
    res = await exportKnowledgeBaseModelApi({})
  } else if (props.type == 2) {
    res = await exportScriptLibraryModelApi({})
  }
  if (res) {
    downLoadFile({
      blobData: res,
      fileName: `${props.type == 1 ? '知识库-' : props.type == 2 ? '话术库-' : ''}导入模板`,
    })
  }

  isSubmit1.value = false
}

const handleClose = () => {
  showModel2.value = false
}
</script>

<style lang="scss" scoped>
.upload-file-box {
  min-height: 150px;
  max-height: 60vh;
  overflow-y: auto;
}
</style>
