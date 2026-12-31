<template>
  <el-dialog v-model="dialogVisible" :title="dialogTitle" width="800px" @close="handleClose">
    <el-form ref="formRef" :model="formData" :rules="isView ? {} : rules" label-width="140px" style="max-height: 60vh; overflow-y: auto; padding-right: 10px" :disabled="isView">
      <div class="section-title">基础信息</div>
      <!-- 权益名称 -->
      <el-form-item label="权益名称" prop="bocTitleMap">
        <ElInputI18n v-model="formData.bocTitleMap" placeholder="请输入权益名称" :maxlength="50" show-word-limit :disabled="isView" />
      </el-form-item>

      <!-- 副标题 -->
      <el-form-item label="副标题" prop="bocSubTitleMap">
        <ElInputI18n v-model="formData.bocSubTitleMap" placeholder="请输入副标题" :maxlength="100" show-word-limit :disabled="isView" />
      </el-form-item>

      <div class="section-title">权益适用范围</div>
      <!-- 展示期限 -->
      <el-form-item label="展示期限" prop="bocTimeType">
        <el-radio-group v-model="formData.bocTimeType" @change="onDisplayPeriodChange" :disabled="isView">
          <el-radio :label="1">永久</el-radio>
          <el-radio :label="2">自定义时间段</el-radio>
        </el-radio-group>
      </el-form-item>

      <!-- 自定义时间段 -->
      <el-form-item v-if="formData.bocTimeType === 2" label="自定义时间段" prop="customPeriod" class="custom-period-item">
        <el-date-picker v-model="formData.customPeriod" type="datetimerange" range-separator="至" start-placeholder="开始时间" end-placeholder="结束时间" format="YYYY-MM-DD HH:mm:ss" value-format="YYYY-MM-DD HH:mm:ss" :default-time="defaultTime" :disabled="isView" />
      </el-form-item>

      <el-form-item label="优先级" prop="bocRank">
        <el-input-number v-model="formData.bocRank" :min="0" :max="9999" placeholder="请输入优先级" class="wd-320" :disabled="isView" />
        <div class="priority-tip">数字越大，优先级越高</div>
      </el-form-item>

      <div class="section-title" v-if="showMemberLevel">权益适用范围</div>
      <!-- 会员等级 -->
      <el-form-item v-if="showMemberLevel" :label="getFieldDescLabel(benefitLayerList.find((item) => item.modelFieldId === selectedLayerFieldId)?.fieldDesc) || '会员等级'" prop="memberLevel">
        <el-radio-group v-model="formData.memberLevel" @change="onMemberLevelChange" :disabled="isView">
          <el-radio label="1">全部</el-radio>
          <el-radio label="2">部分</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item v-if="showMemberLevel && formData.memberLevel === '2'" :label="getFieldDescLabel(benefitLayerList.find((item) => item.modelFieldId === selectedLayerFieldId)?.fieldDesc) || '选择会员等级'" prop="memberLevelList">
        <el-checkbox-group v-model="formData.memberLevelList" :disabled="isView">
          <el-checkbox v-for="item in memberLevelOptions" :key="item.value" :label="item.value" :disabled="memberLevelLoading || isView">
            <span>{{ item.label }}</span>
          </el-checkbox>
        </el-checkbox-group>
      </el-form-item>

      <div class="section-title">权益内容管理</div>
      <!-- 权益图片 -->
      <el-form-item label="权益图标" prop="bocIco">
        <div v-if="!isView" class="avatar-uploader-wrapper">
          <el-upload class="avatar-uploader" :show-file-list="false" :before-upload="beforeAvatarUpload" :http-request="handleAvatarUpload" accept="image/*">
            <img v-if="formData.bocIco" :src="formData.bocIco" class="avatar" referrerpolicy="no-referrer" crossorigin="anonymous" @error="handleImageError" @load="handleImageLoad" />
            <el-icon v-else class="avatar-uploader-icon"><Plus /></el-icon>
          </el-upload>
        </div>
        <div v-else class="avatar-viewer">
          <img v-if="formData.bocIco" :src="formData.bocIco" class="avatar" referrerpolicy="no-referrer" crossorigin="anonymous" @error="handleImageError" @load="handleImageLoad" />
          <div v-else class="no-image">暂无图片</div>
        </div>
        <div class="upload-tip" v-if="!isView">请上传宽、高1:1，最小宽度200px，大小在4M以内的图片。建议尺寸200px*200px，支持png/jpg/jpeg/gif格式，RGB模式</div>
      </el-form-item>

      <!-- 权益详情（普通富文本/单语言） -->
      <el-form-item label="权益详情" prop="bocContent">
        <el-input v-model="formData.bocContent" type="textarea" :rows="6" placeholder="请输入权益详情" :maxlength="500" show-word-limit :disabled="isView" />
      </el-form-item>
    </el-form>

    <template #footer>
      <span class="dialog-footer">
        <!-- 新增模式下的按钮 -->
        <template v-if="!isEdit && !isView">
          <el-button @click="handleClose">取消</el-button>
          <el-button type="primary" @click="handleSubmit" :loading="loading">提交</el-button>
        </template>
        <!-- 编辑模式下的按钮 -->
        <template v-else-if="isEdit && !isView">
          <el-button type="primary" @click="handleSave" :loading="loading">保存</el-button>
          <el-button type="success" @click="handleSavePublish" :loading="loading">保存并发布</el-button>
          <el-button @click="handleReset">重置</el-button>
        </template>
        <!-- 查看模式下的按钮 -->
        <template v-else-if="isView">
          <el-button type="primary" @click="handleClose">关闭</el-button>
        </template>
      </span>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, computed, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'
import ElInputI18n from '@/components/ElInputI18n.vue'
import { getBenefitLayerList, createBenefitConfig, getFieldEnum, saveBenefitConfig, savePublishBenefitConfig, resetBenefitConfig } from '@/api/operation/equity'
import { getLocalesKey } from '@/i18n'
import { UpLoad } from '@/api/upload'

const memberLevelOptions = ref<{ label: string; value: string | number }[]>([])

interface I18nValue {
  zh_CN: string
  zh_HK: string
  en_US: string
}

interface FormData {
  id: number
  bocTitleMap: I18nValue
  bocSubTitleMap: I18nValue
  bocTimeType: number
  customPeriod: [string, string] | null
  bocRank: number
  memberLevel: '1' | '2'
  memberLevelList: string[]
  bocIco: string | null
  bocContent: string
}

interface EquityContext {
  benefitId?: string | number
  progId?: string | number
  progNo?: string | number
}

interface Props {
  modelValue?: boolean
  isEdit?: boolean
  isView?: boolean
  editData?: Partial<FormData>
  equityContext?: EquityContext
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: false,
  isEdit: false,
  isView: false,
  editData: undefined,
  equityContext: () => ({ benefitId: '', progId: '', progNo: '' })
})

const emit = defineEmits<{
  (e: 'success'): void
  (e: 'update:modelValue', value: boolean): void
}>()

const dialogVisible = computed({
  get: () => props.modelValue,
  set: (value) => emit('update:modelValue', value)
})

const defaultTime: [Date, Date] = [new Date(2000, 0, 1, 0, 0, 0), new Date(2000, 0, 1, 23, 59, 59)]
const loading = ref(false)
const formRef = ref<any>(null)
const token = ref('') // 实际项目中应该从store或cookie获取
const benefitLayerList = ref<any[]>([])
const benefitLayerLoading = ref(false)
const memberLevelLoading = ref(false)
const selectedLayerFieldId = ref<string | number>('')
const showMemberLevel = computed(() => !!selectedLayerFieldId.value)

// 计算属性：对话框标题
const dialogTitle = computed(() => {
  if (props.isView) return '查看权益'
  return props.isEdit ? '编辑权益' : '新增权益'
})

const currentBenefitId = computed(() => props.equityContext?.benefitId ?? '')
const currentProgId = computed(() => props.equityContext?.progId ?? '')
const currentProgNo = computed(() => props.equityContext?.progNo ?? '')

const formData = reactive<FormData>({
  id: '',
  bocTitleMap: {
    zh_CN: '',
    zh_HK: '',
    en_US: ''
  },
  bocSubTitleMap: {
    zh_CN: '',
    zh_HK: '',
    en_US: ''
  },
  bocTimeType: 1,
  customPeriod: null,
  bocRank: 0,
  memberLevel: '1',
  memberLevelList: [],
  bocIco: null,
  bocContent: ''
})

// 初始化编辑数据
const localeKey = computed(() => getLocalesKey())

const normalizeMemberLevel = (val: any): '1' | '2' => (val === 'partial' || val === '2' || val === 2 ? '2' : '1')

// 将结束时间的时分秒强制设为 23:59:59
const normalizeExpireTime = (time: string | null | undefined): string | null => {
  if (!time) return null
  return time.replace(/\s\d{2}:\d{2}:\d{2}$/, ' 23:59:59')
}

const getFieldDescLabel = (desc: any) => {
  if (!desc) return ''
  const map = desc as Record<string, string>
  return map[localeKey.value] || map.zh_CN || map.zh_HK || map.en_US || ''
}

watch(
  () => props.editData,
  (newData) => {
    if (newData && (props.isEdit || props.isView)) {
      // 将接口返回的 bocEffectiveTime 和 bocExpireTime 转换为 customPeriod 数组
      const bocTimeType = Number(newData.bocTimeType) || 1
      let customPeriod = newData.customPeriod || null
      if (bocTimeType === 2 && !customPeriod && (newData as any).bocEffectiveTime && (newData as any).bocExpireTime) {
        customPeriod = [(newData as any).bocEffectiveTime, (newData as any).bocExpireTime]
      }
      Object.assign(formData, {
        ...newData,
        bocTimeType,
        memberLevel: normalizeMemberLevel(newData.memberLevel),
        customPeriod,
        memberLevelList: newData.memberLevelList || []
      })
    }
  },
  { deep: true, immediate: true }
)

watch(
  () => [dialogVisible.value, currentBenefitId.value],
  async ([visible, benefitId]) => {
    if (visible) {
      const safeBenefitId = typeof benefitId === 'boolean' ? undefined : benefitId
      if (safeBenefitId !== undefined && safeBenefitId !== null && safeBenefitId !== '') {
        await loadBenefitLayers(safeBenefitId)
      }
    }
    if (!visible) {
      benefitLayerList.value = []
      selectedLayerFieldId.value = ''
      memberLevelOptions.value = []
    }
  }
)

// 表单验证规则
const validateI18nRequired = (value: I18nValue | null, message: string, callback: Function) => {
  if (!value || Object.values(value).every((v) => !v || !v.trim())) {
    callback(new Error(message))
    return
  }
  callback()
}
const validateI18nMax = (value: I18nValue | null, max: number, message: string, callback: Function) => {
  if (!value) {
    callback()
    return
  }
  const overLimit = Object.values(value).some((v) => v && v.length > max)
  if (overLimit) {
    callback(new Error(message))
    return
  }
  callback()
}

const rules = {
  bocTitleMap: [
    {
      required: true,
      validator: (_rule: any, value: I18nValue, callback: Function) => validateI18nRequired(value, '请输入权益名称', callback),
      trigger: 'blur'
    },
    {
      validator: (_rule: any, value: I18nValue, callback: Function) => validateI18nMax(value, 50, '长度在 1 到 50 个字符', callback),
      trigger: 'blur'
    }
  ],
  bocSubTitleMap: [
    {
      validator: (_rule: any, value: I18nValue, callback: Function) => validateI18nMax(value, 100, '长度不超过 100 个字符', callback),
      trigger: 'blur'
    }
  ],
  bocTimeType: [{ required: true, message: '请选择展示期限', trigger: 'change' }],
  customPeriod: [
    {
      validator: (_rule: any, value: [string, string] | null, callback: Function) => {
        if (formData.bocTimeType === 2 && (!value || value.length !== 2)) {
          callback(new Error('请选择开始和结束时间'))
        } else {
          callback()
        }
      },
      trigger: 'change'
    }
  ],
  memberLevel: [
    {
      validator: (_rule: any, value: any, callback: Function) => {
        if (!showMemberLevel.value) {
          callback()
          return
        }
        if (!value) {
          callback(new Error('请选择会员等级'))
          return
        }
        callback()
      },
      trigger: 'change'
    }
  ],
  memberLevelList: [
    {
      validator: (_rule: any, _value: any, callback: Function) => {
        if (!showMemberLevel.value) {
          callback()
          return
        }
        if (normalizeMemberLevel(formData.memberLevel) === '2' && (!formData.memberLevelList || formData.memberLevelList.length === 0)) {
          callback(new Error('请选择适用会员等级'))
        } else {
          callback()
        }
      },
      trigger: 'change'
    }
  ],
  // bocIco: [{ required: true, message: '请上传权益图片', trigger: 'change' }],
  bocContent: [
    { required: true, message: '请输入权益详情', trigger: 'blur' },
    { min: 1, max: 500, message: '长度在 1 到 500 个字符', trigger: 'blur' }
  ]
}

// 方法定义
const loadBenefitLayers = async (benefitId: string | number) => {
  try {
    benefitLayerLoading.value = true
    const res: any = await getBenefitLayerList({ benefitId })
    if (res?.bizCode === 1) {
      const list = res.data || []
      benefitLayerList.value = list
      if (list.length > 0) {
        selectedLayerFieldId.value = list[0].modelFieldId
        await loadMemberLevels(list[0].modelFieldId)
      } else {
        selectedLayerFieldId.value = ''
        memberLevelOptions.value = []
      }
    } else {
      benefitLayerList.value = []
      selectedLayerFieldId.value = ''
      memberLevelOptions.value = []
    }
  } catch (error) {
    benefitLayerList.value = []
    selectedLayerFieldId.value = ''
    memberLevelOptions.value = []
  } finally {
    benefitLayerLoading.value = false
  }
}

const loadMemberLevels = async (modelFieldId: string | number) => {
  if (!modelFieldId) {
    memberLevelOptions.value = []
    return
  }
  try {
    memberLevelLoading.value = true
    const res: any = await getFieldEnum({ fieldId: modelFieldId })
    if (res?.bizCode === 1) {
      memberLevelOptions.value = (res.data || []).map((item: any) => ({
        label: item?.label || item?.name || item?.value,
        value: item?.value ?? item?.id ?? ''
      }))
    }
  } catch (error) {
    memberLevelOptions.value = []
  } finally {
    memberLevelLoading.value = false
  }
}

const handleAvatarUpload = async (options: any) => {
  try {
    const uploadFormData = new FormData()
    uploadFormData.append('file', options.file)
    uploadFormData.append('folder', 'passcrm')
    uploadFormData.append('UpLoadFileType', '1')
    uploadFormData.append('AuthType', '3')

    const response = await UpLoad(uploadFormData)
    if (response && response.code === 1 && response.fullPath) {
      formData.bocIco = response.fullPath
      options.onSuccess(response)
    } else {
      console.error('上传失败，响应数据:', response)
      options.onError(new Error(response?.message || '上传失败'))
    }
  } catch (error) {
    console.error('上传失败:', error)
    options.onError(error)
  }
}

const beforeAvatarUpload = (rawFile: File) => {
  const allowedTypes = ['image/jpeg', 'image/png', 'image/gif']
  const isLt4M = rawFile.size / 1024 / 1024 < 4

  if (!allowedTypes.includes(rawFile.type)) {
    ElMessage.error('只能上传 JPG/PNG/GIF 格式的图片!')
    return false
  }

  if (!isLt4M) {
    ElMessage.error('图片大小不能超过 4MB!')
    return false
  }

  return true
}

const onDisplayPeriodChange = (val: string | number | boolean | undefined) => {
  if (val === 1) {
    formData.customPeriod = null
  }
}

const onMemberLevelChange = (val: string | number | boolean | undefined) => {
  if (val === '1') {
    formData.memberLevelList = []
  }
}

const onLayerChange = async (val: string | number) => {
  selectedLayerFieldId.value = val
  formData.memberLevelList = []
  await loadMemberLevels(val)
}

const resetForm = () => {
  formRef.value?.resetFields()
  formData.bocTimeType = 1
  formData.customPeriod = null
  formData.memberLevelList = []
  formData.bocIco = null
}

const handleClose = () => {
  resetForm()
  benefitLayerList.value = []
  memberLevelOptions.value = []
  selectedLayerFieldId.value = ''
  emit('update:modelValue', false)
}

const handleSubmit = async () => {
  try {
    await formRef.value.validate()
    if (!currentProgId.value || !currentProgNo.value || !currentBenefitId.value) {
      ElMessage.error('缺少必要的忠诚度或权益方案信息')
      return
    }

    loading.value = true

    const effectiveTime = formData.bocTimeType === 2 ? formData.customPeriod?.[0] : null
    const expireTime = formData.bocTimeType === 2 ? normalizeExpireTime(formData.customPeriod?.[1]) : null
    const selectedLayer = benefitLayerList.value.find((item) => item.modelFieldId === selectedLayerFieldId.value)
    const memberLevelNormalized = normalizeMemberLevel(formData.memberLevel)

    const payload = {
      id: formData.id,
      progId: currentProgId.value,
      progNo: currentProgNo.value,
      benefitId: currentBenefitId.value,
      bocTitle: formData.bocTitleMap[getLocalesKey() as keyof typeof formData.bocTitleMap],
      bocTitleMap: formData.bocTitleMap,
      bocSubTitle: formData.bocSubTitleMap?.zh_CN || formData.bocSubTitleMap?.en_US || '',
      bocSubTitleMap: formData.bocSubTitleMap,
      bocEffectiveTime: effectiveTime,
      bocExpireTime: expireTime,
      bocRank: formData.bocRank,
      bocCondition:
        showMemberLevel.value && memberLevelNormalized === '2'
          ? {
              fieldCode: selectedLayer?.fieldCode,
              fieldId: selectedLayer?.modelFieldId,
              values: formData.memberLevelList
            }
          : null,
      bocIco: formData.bocIco,
      bocContent: formData.bocContent,
      bocTimeType: formData.bocTimeType
    }

    const res: any = await createBenefitConfig(payload)
    if (res?.bizCode === 1) {
      ElMessage.success(props.isEdit ? '权益更新成功' : '权益创建成功')
      emit('success')
      handleClose()
    } else {
      ElMessage.error(res?.bizMsg || '保存失败')
    }
  } catch (error) {
    console.error('表单验证失败或提交错误:', error)
  } finally {
    loading.value = false
  }
}

// 处理保存
const handleSave = async () => {
  try {
    await formRef.value.validate()
    if (!currentProgId.value || !currentProgNo.value || !currentBenefitId.value) {
      ElMessage.error('缺少必要的忠诚度或权益方案信息')
      return
    }

    loading.value = true

    const effectiveTime = formData.bocTimeType === 2 ? formData.customPeriod?.[0] || null : null
    const expireTime = formData.bocTimeType === 2 ? normalizeExpireTime(formData.customPeriod?.[1]) || null : null
    const selectedLayer = benefitLayerList.value.find((item) => item.modelFieldId === selectedLayerFieldId.value)
    const memberLevelNormalized = normalizeMemberLevel(formData.memberLevel)

    const payload = {
      id: formData.id,
      progId: currentProgId.value,
      progNo: currentProgNo.value,
      benefitId: currentBenefitId.value,
      bocTitle: formData.bocTitleMap[getLocalesKey() as keyof typeof formData.bocTitleMap],
      bocTitleMap: formData.bocTitleMap,
      bocSubTitle: formData.bocSubTitleMap?.zh_CN || formData.bocSubTitleMap?.en_US || '',
      bocSubTitleMap: formData.bocSubTitleMap,
      bocEffectiveTime: effectiveTime,
      bocExpireTime: expireTime,
      bocRank: formData.bocRank,
      bocCondition:
        showMemberLevel.value && memberLevelNormalized === '2'
          ? {
              fieldCode: selectedLayer?.fieldCode,
              fieldId: selectedLayer?.modelFieldId,
              values: formData.memberLevelList
            }
          : null,
      bocIco: formData.bocIco,
      bocContent: formData.bocContent,
      bocTimeType: formData.bocTimeType
    }

    const res: any = await saveBenefitConfig(payload)
    if (res?.bizCode === 1) {
      ElMessage.success('权益保存成功')
      emit('success')
      handleClose()
    } else {
      ElMessage.error(res?.bizMsg || '保存失败')
    }
  } catch (error) {
    console.error('表单验证失败或保存错误:', error)
  } finally {
    loading.value = false
  }
}

// 处理保存并发布
const handleSavePublish = async () => {
  try {
    await formRef.value.validate()
    if (!currentProgId.value || !currentProgNo.value || !currentBenefitId.value) {
      ElMessage.error('缺少必要的忠诚度或权益方案信息')
      return
    }

    loading.value = true

    const effectiveTime = formData.bocTimeType === 2 ? formData.customPeriod?.[0] || null : null
    const expireTime = formData.bocTimeType === 2 ? normalizeExpireTime(formData.customPeriod?.[1]) || null : null
    const selectedLayer = benefitLayerList.value.find((item) => item.modelFieldId === selectedLayerFieldId.value)
    const memberLevelNormalized = normalizeMemberLevel(formData.memberLevel)

    const payload = {
      id: formData.id,
      progId: currentProgId.value,
      progNo: currentProgNo.value,
      benefitId: currentBenefitId.value,
      bocTitle: formData.bocTitleMap[getLocalesKey() as keyof typeof formData.bocTitleMap],
      bocTitleMap: formData.bocTitleMap,
      bocSubTitle: formData.bocSubTitleMap?.zh_CN || formData.bocSubTitleMap?.en_US || '',
      bocSubTitleMap: formData.bocSubTitleMap,
      bocEffectiveTime: effectiveTime,
      bocExpireTime: expireTime,
      bocRank: formData.bocRank,
      bocCondition:
        showMemberLevel.value && memberLevelNormalized === '2'
          ? {
              fieldCode: selectedLayer?.fieldCode,
              fieldId: selectedLayer?.modelFieldId,
              values: formData.memberLevelList
            }
          : null,
      bocIco: formData.bocIco,
      bocContent: formData.bocContent,
      bocTimeType: formData.bocTimeType
    }

    const res: any = await savePublishBenefitConfig(payload)
    if (res?.bizCode === 1) {
      ElMessage.success('权益保存并发布成功')
      emit('success')
      handleClose()
    } else {
      ElMessage.error(res?.bizMsg || '保存并发布失败')
    }
  } catch (error) {
    console.error('表单验证失败或保存并发布错误:', error)
  } finally {
    loading.value = false
  }
}

// 处理重置
const handleReset = async () => {
  try {
    if (!currentProgId.value || !currentProgNo.value || !currentBenefitId.value) {
      ElMessage.error('缺少必要的忠诚度或权益方案信息')
      return
    }

    loading.value = true

    const payload = {
      id: formData.id,
      progId: currentProgId.value,
      progNo: currentProgNo.value,
      benefitId: currentBenefitId.value
    }

    const res: any = await resetBenefitConfig(payload)
    if (res?.bizCode === 1) {
      ElMessage.success('权益重置成功')
      emit('success')
      handleClose()
    } else {
      ElMessage.error(res?.bizMsg || '重置失败')
    }
  } catch (error) {
    console.error('重置错误:', error)
  } finally {
    loading.value = false
  }
}

// 暴露方法
defineExpose({
  open() {
    dialogVisible.value = true
  },
  resetForm
})
</script>

<style scoped>
.section-title {
  display: flex;
  align-items: center;
  gap: 6px;
  font-weight: 600;
  color: #303133;
  margin: 16px 0 8px;
  font-size: 14px;
  line-height: 1.4;
}

.section-title::before {
  content: '';
  display: inline-block;
  width: 4px;
  height: 14px;
  border-radius: 4px;
  background: var(--el-color-primary);
}

.custom-period-item :deep(.el-form-item__content) {
  flex: 0 0 auto;
  display: inline-flex;
  align-items: center;
}

.dialog-footer {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
}

.customer-filter-container {
  display: flex;
  gap: 10px;
}

.avatar-uploader {
  border: 1px dashed var(--el-border-color);
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
  transition: var(--el-transition-duration-fast);
  width: 178px;
  height: 178px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.avatar-uploader:hover {
  border-color: var(--el-color-primary);
}

.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 178px;
  height: 178px;
  text-align: center;
}

.avatar {
  width: 178px;
  height: 178px;
  display: block;
}

.upload-tip {
  margin-top: 8px;
  font-size: 12px;
  color: #909399;
  line-height: 1.4;
}

.avatar-uploader-wrapper {
  display: inline-block;
}

.avatar-viewer {
  border: 1px solid #e4e7ed;
  border-radius: 6px;
  width: 178px;
  height: 178px;
  display: flex;
  align-items: center;
  justify-content: center;
  background: #f5f7fa;
}

.no-image {
  color: #909399;
  font-size: 14px;
}


.priority-tip {
  margin-top: 2px;
  font-size: 12px;
  font-weight: normal;
  color: #a8abb2;
  line-height: 1.2;
}
</style>
