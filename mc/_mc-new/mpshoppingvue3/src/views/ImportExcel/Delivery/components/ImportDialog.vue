<template>
  <el-dialog
    v-model="dialogVisible"
    title="批量导入"
    width="500px"
    :before-close="handleClose"
  >
    <el-upload
      ref="uploadRef"
      class="upload-demo"
      drag
      :auto-upload="false"
      :limit="1"
      :on-change="handleFileChange"
      :on-exceed="handleExceed"
      accept=".xlsx,.xls"
    >
      <el-icon class="el-icon--upload"><UploadFilled /></el-icon>
      <div class="el-upload__text">
        将文件拖到此处，或<em>点击上传</em>
      </div>
      <template #tip>
        <div class="el-upload__tip">
          只能上传 .xlsx 或 .xls 文件
        </div>
      </template>
    </el-upload>

    <template #footer>
      <el-button type="primary" :loading="uploading" @click="handleImport">
        导入Excel
      </el-button>
      <el-button @click="handleClose">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, watch, computed } from 'vue'
import { ElMessage } from 'element-plus'
import { UploadFilled } from '@element-plus/icons-vue'
import store from '@/store'
import {
  importExcelForMall,
  importExcelForPCL,
  importExcelForGroup,
} from '../api'

interface Props {
  show: boolean
}

interface Emits {
  (e: 'update:show', value: boolean): void
  (e: 'success'): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

const route = useRoute()
const queryMallId = Number(route.query.mallID || route.query.mallId || route.query.mallid || 0)
const queryShopId = Number(route.query.shopID || route.query.shopId || route.query.shopid || 0)

const uploadRef = ref()
const uploading = ref(false)
const selectedFile = ref<File | null>(null)

// 使用 v-model 处理弹框显示/隐藏
const dialogVisible = computed({
  get: () => props.show,
  set: (value: boolean) => emit('update:show', value),
})

// 监听弹框关闭,清空已选择的文件
watch(dialogVisible, (newVal) => {
  if (!newVal) {
    selectedFile.value = null
    uploadRef.value?.clearFiles()
  }
})

// 文件选择变化
const handleFileChange = (file: any) => {
  selectedFile.value = file.raw
}

// 超出文件数量限制
const handleExceed = () => {
  ElMessage.warning('只能选择一个文件')
}

// 关闭弹框
const handleClose = () => {
  dialogVisible.value = false
}

// 导入Excel
const handleImport = async () => {
  if (!selectedFile.value) {
    ElMessage.warning('请选择文件')
    return
  }

  // 验证文件类型
  const fileName = selectedFile.value.name
  const fileExt = fileName.substring(fileName.lastIndexOf('.')).toLowerCase()
  if (fileExt !== '.xlsx' && fileExt !== '.xls') {
    ElMessage.warning('请上传Excel文件')
    return
  }

  uploading.value = true
  try {
    const mallId = store.getters.mallId || queryMallId
    const shopId = store.getters.shopId || queryShopId || 0
    const groupId = store.getters.groupId || 0

    let result: null
    // 根据不同的层选择对应的API
    if (groupId) {
      // 集团层
      result = await importExcelForGroup(mallId, shopId, groupId, selectedFile.value)
    } else if (store.getters.isPCL) {
      // PCL层
      result = await importExcelForPCL(mallId, shopId, selectedFile.value)
    } else {
      // 商场层
      result = await importExcelForMall(mallId, shopId, selectedFile.value)
    }

    if (result?.Code === 1) {
      ElMessage.success('批量发货操作成功，稍后可刷新页面查看发货结果')
      emit('success')
      dialogVisible.value = false
    } else {
      ElMessage.error(result?.Message || '导入失败')
    }
  } catch (error) {
    ElMessage.error('导入失败')
  } finally {
    uploading.value = false
  }
}
</script>

<style scoped lang="scss">
.upload-demo {
  margin: 20px 0;
}
</style>