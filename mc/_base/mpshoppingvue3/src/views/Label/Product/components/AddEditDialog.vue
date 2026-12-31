<template>
  <el-dialog v-model="dialogVisible" width="56%" :close-on-click-modal="false">
    <el-steps :active="currentStep - 1" align-center>
      <el-step title="设置标签名称" />
      <el-step title="关联标签素材" />
    </el-steps>

    <div v-if="currentStep === 1" class="form-container">
      <el-form ref="formRef" :model="labelForm" :rules="labelRules" label-width="140px">
        <el-form-item label="标签名称" prop="Name">
          <el-input 
            v-model="labelForm.Name" 
            placeholder="请输入商品标签名称，限4个字以内"
            maxlength="4"
            show-word-limit
            style="width: 400px"
          />
        </el-form-item>
        <el-col :span="24">
          <el-text type="info">商品标签尽量言简意赅，如热卖、折扣等</el-text>
        </el-col>
      </el-form>
    </div>

    <div v-if="currentStep === 2" class="select-container" v-loading="selectLoading">
      <el-row :gutter="16">
        <el-col :span="8" v-for="item in selectSources" :key="item.ID">
          <div 
            :class="['source-item', { 'img-active': selectedPhotos.includes(item.ID) }]" 
            @click="toggleSelectPhoto(item.ID)"
          >
            <el-image :src="item.Url" fit="contain" style="width:120px;height:120px;" />
          </div>
        </el-col>
      </el-row>
      <div style="margin-top:20px;color:#999;">
        已选择 {{ selectedPhotos.length }}/5 个素材
      </div>
    </div>

    <template #footer>
      <el-button v-if="currentStep === 1" @click="handleNext">下一步</el-button>
      <el-button v-if="currentStep === 2" @click="currentStep = 1">上一步</el-button>
      <el-button v-if="currentStep === 2" type="primary" @click="handleSave">保存</el-button>
      <el-button @click="dialogVisible = false">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { LabelGetSourcesAPI, LabelAddOrUpdateAPI } from '../api'
import type { LabelItem, SourceItem, SaveLabelForm } from '../etypes'
import { formatImgUrl } from '@/utils/img'

interface Props {
  visible: boolean
  editData: LabelItem | null
  mallId: number
}

interface Emits {
  (e: 'update:visible', value: boolean): void
  (e: 'success'): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

const dialogVisible = ref(false)
const currentStep = ref(1)
const selectLoading = ref(false)
const selectSources = ref<SourceItem[]>([])
const selectedPhotos = ref<number[]>([])

const formRef = ref()
const labelForm = reactive<SaveLabelForm>({
  Id: 0,
  Name: '',
  Photos: [],
  MallId: 0
})

const labelRules = {
  Name: [
    { required: true, message: '请输入标签名称', trigger: 'blur' },
    { max: 4, message: '标签名称不能超过4个字', trigger: 'blur' }
  ]
}

watch(() => props.visible, (newVal) => {
  dialogVisible.value = newVal
  if (newVal) {
    initData()
  }
})

watch(dialogVisible, (newVal) => {
  emit('update:visible', newVal)
})

const initData = () => {
  labelForm.MallId = props.mallId
  labelForm.Type = 1 // 商品标签
  if (props.editData) {
    labelForm.Id = props.editData.ID
    labelForm.Name = props.editData.Name
    selectedPhotos.value = props.editData.Photos || []
    currentStep.value = 1
  } else {
    labelForm.Id = 0
    labelForm.Name = ''
    selectedPhotos.value = []
    currentStep.value = 1
  }
}

const handleNext = () => {
  if (!labelForm.Name) {
    ElMessage.warning('请输入标签名称')
    return
  }
  currentStep.value = 2
  fetchSelectSources()
}

const fetchSelectSources = async () => {
  try {
    selectLoading.value = true
    const res = await LabelGetSourcesAPI({ mallID: props.mallId })
    if (res.Code === 1) {
      selectSources.value = res.Data || []
      
      // 过滤掉不存在的图片ID
      const allImageIds = selectSources.value.map(item => item.ID)
      const validPhotos = selectedPhotos.value.filter(id => allImageIds.includes(id))
      selectedPhotos.value = validPhotos
    }
  } catch (error) {
    ElMessage.error('获取素材列表失败')
  } finally {
    selectLoading.value = false
  }
}

const toggleSelectPhoto = (id: number) => {
  const index = selectedPhotos.value.indexOf(id)
  if (index > -1) {
    selectedPhotos.value.splice(index, 1)
  } else {
    if (selectedPhotos.value.length >= 5) {
      ElMessage.warning('最多选择5个素材')
      return
    }
    selectedPhotos.value.push(id)
  }
}

const handleSave = async () => {
  if (selectedPhotos.value.length === 0) {
    ElMessage.warning('请选择标签素材')
    return
  }
  try {
    labelForm.Photos = selectedPhotos.value
    const res = await LabelAddOrUpdateAPI(labelForm)
    if (res.Code === 1) {
      ElMessage.success('操作成功')
      emit('success')
      dialogVisible.value = false
    } else {
      ElMessage.error(res.Message || '操作失败')
    }
  } catch (error) {
    ElMessage.error('操作失败')
  }
}
</script>

<style scoped>
.form-container {
  padding: 20px;
}

.select-container {
  max-height: 300px;
  overflow-y: auto;
  padding: 10px 0;
}

.source-item {
  position: relative;
  border: 2px solid #e9e9e9;
  padding: 4px;
  margin-bottom: 10px;
  cursor: pointer;
}

.img-active {
  border: 2px solid #00adfe;
}
</style>