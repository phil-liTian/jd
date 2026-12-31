<template>
  <el-dialog v-model="dialogVisible" title="图片素材库" width="56%" :close-on-click-modal="false">
    <template #title>
      <span>图片素材库</span>
      <span style="font-size:12px;color:#999;margin-left:10px;">（{{ sources.length }}/200）</span>
    </template>
    <div class="source-container" v-loading="loading">
      <el-row :gutter="16">
        <el-col :span="8" v-for="item in sources" :key="item.ID">
          <div class="source-item">
            <el-image :src="item.Url" fit="contain" style="width:120px;height:120px;" />
            <div v-if="!item.IsDefault || item.RID !== 0" class="delete-btn" @click="handleDeleteSource(item.ID)">
              删除
            </div>
          </div>
        </el-col>
      </el-row>
    </div>
    <template #footer>
      <el-button type="primary" :icon="Upload" @click="handleUpload">上传新素材</el-button>
      <el-button :icon="Check" @click="handleSave">保存</el-button>
    </template>
  </el-dialog>

  <!-- 上传素材对话框 -->
  <el-dialog v-model="uploadDialogVisible" title="素材上传" width="50%" :close-on-click-modal="false" append-to-body>
    <!-- <div style="text-align:center;padding:40px;"> -->
      <mcCropper  :options="uploadImageOptions" @submit="cropimageSubmit" key="1" />
    <!-- </div> -->
    <template #footer>
      <el-button type="primary" @click="handleSaveUpload">保存</el-button>
      <el-button @click="uploadDialogVisible = false">取消</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { Upload, Check } from '@element-plus/icons-vue'
import { LabelGetSourcesAPI, LabelAddSourceAPI, LabelDelSourcesAPI } from '../api'
import type { SourceItem } from '../etypes'
import { formatImgUrl } from '@/utils/img'
import { mcCropper } from 'mc_cropper_v3'

interface Props {
  visible: boolean
  mallId: number
}

interface Emits {
  (e: 'update:visible', value: boolean): void
  (e: 'refresh'): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

const dialogVisible = ref(false)
const uploadDialogVisible = ref(false)
const loading = ref(false)
const sources = ref<SourceItem[]>([])
const delSourceIds = ref<number[]>([])
const uploadImageOptions = ref<any>({
  uploadType: 'topBottom',
  content: '请上传宽、高不超过120PX,1M以内的图片',
  maxSize: 1,
  autoCrop: true,
  autoCropWidth: 120,
  autoCropHeight: 120,
  fixedNumber: [1, 1],
  initImgUrl: '',
  isShowDelBtn: true,
   uploadUrl:`${config.upload}/UpLoad/UpLoadBase64`

})
const uploadfile = ref('')
watch(() => props.visible, (newVal) => {
  dialogVisible.value = newVal
  if (newVal) {
    fetchSources()
  }
})

watch(dialogVisible, (newVal) => {
  emit('update:visible', newVal)
})

const fetchSources = async () => {
  try {
    loading.value = true
    delSourceIds.value = []
    const res = await LabelGetSourcesAPI({ mallID: props.mallId })
    if (res.Code === 1) {
      sources.value = res.Data || []
    }
  } catch (error) {
    ElMessage.error('获取素材列表失败')
  } finally {
    loading.value = false
  }
}

const handleDeleteSource = (id: number) => {
  delSourceIds.value.push(id)
  const index = sources.value.findIndex(item => item.ID === id)
  if (index > -1) {
    sources.value.splice(index, 1)
  }
}

const handleUpload = () => {
  uploadImageOptions.value.initImgUrl = ''
  uploadDialogVisible.value = true
}

//图片裁剪组件确定
const cropimageSubmit = (e: any) => {
  uploadImageOptions.value.initImgUrl = e.fullPath
  uploadfile.value = `sp_mall/${e.filePath}`
}

const handleSaveUpload = async () => {
  if (!uploadImageOptions.value.initImgUrl) {
    ElMessage.warning('请先上传素材')
    return
  }
  try {
    const res = await LabelAddSourceAPI({ mallId: props.mallId, imgUrl: uploadfile.value })
    if (res.Code === 1) {
      ElMessage.success('添加素材成功')
      sources.value.push(res.Data)
      uploadDialogVisible.value = false
    } else {
      ElMessage.error(res.Message || '添加失败')
    }
  } catch (error) {
    ElMessage.error('添加失败')
  }
}

const handleSave = async () => {
  if (delSourceIds.value.length === 0) {
    ElMessage.success('保存成功')
    emit('refresh')
    dialogVisible.value = false
    return
  }
  try {
    const res = await LabelDelSourcesAPI({ mallId: props.mallId, PhotoIds: delSourceIds.value })
    if (res.Code === 1) {
      ElMessage.success('保存成功')
      emit('refresh')
      dialogVisible.value = false
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error) {
    ElMessage.error('保存失败')
  }
}
</script>

<style scoped>
.source-container {
  max-height: 300px;
  overflow-y: auto;
}

.source-item {
  position: relative;
  border: 2px solid #e9e9e9;
  padding: 4px;
  margin-bottom: 10px;
  cursor: pointer;
}

.delete-btn {
  position: absolute;
  top: 4px;
  right: 4px;
  background-color: #999;
  color: white;
  padding: 2px 5px;
  font-size: 12px;
  cursor: pointer;
}

.delete-btn:hover {
  background-color: #666;
}
</style>