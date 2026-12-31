<template>
  <el-dialog v-model="dialogVisible" title="新建客户方案" width="800px" @close="handleClose">
    <el-form ref="formRef" :model="formData" :rules="rules" label-width="140px">
      <el-form-item label="方案名称" prop="progName">
        <el-input-i18n v-model="formData.progName" placeholder="请输入方案名称" :maxlength="50" show-word-limit />
      </el-form-item>

      <el-form-item label="方案描述" prop="progDesc">
        <el-input-i18n v-model="formData.progDesc" type="textarea" placeholder="请输入方案描述" :rows="4" :maxlength="500" show-word-limit />
      </el-form-item>

      <el-form-item label="业务适用范围" prop="poolId">
        <ScopeSelector v-model:scope-type="formData.scopeType" v-model:scope-id="formData.poolId" v-model:scope-name="scopeName" />
      </el-form-item>
    </el-form>

    <template #footer>
      <span class="dialog-footer">
        <el-button @click="handleClose">取消</el-button>
        <el-button type="primary" @click="handleSubmit" :loading="loading">创建方案</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, computed } from 'vue'
import ElInputI18n from '@/components/ElInputI18n.vue'
import ScopeSelector from '@/components/ScopeSelector.vue'
import { createCusProgram } from '@/api/customer'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useRouter } from 'vue-router'
import { DEFAULT_SCOPE_TYPE } from '@/utils/scope'

const router = useRouter()

interface I18nValue {
  zh_CN: string
  zh_HK: string
  en_US: string
}

interface FormData {
  progName: I18nValue
  progDesc: I18nValue
  poolId?: string
  scopeType: string
}

interface BusinessGroup {
  id: string
  name: string
  projectCount?: number
}

interface BusinessScopeOption {
  label: string
  value: string
}

interface Props {
  modelValue?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: false
})

const emit = defineEmits<{
  (e: 'success'): void
  (e: 'update:modelValue', value: boolean): void
}>()

const dialogVisible = computed({
  get: () => props.modelValue,
  set: (value) => emit('update:modelValue', value)
})
const loading = ref(false)
const formRef = ref<any>(null)
const showAddGroupDialog = ref(false)

// 业务项目组相关数据
const selectedGroupsInfo = ref<BusinessGroup[]>([])

// 范围名称回显（由 ScopeSelector 同步刷新，仅作展示）
const scopeName = ref('')

const formData = reactive<FormData>({
  progName: {
    zh_CN: '',
    zh_HK: '',
    en_US: ''
  },
  progDesc: {
    zh_CN: '',
    zh_HK: '',
    en_US: ''
  },
  poolId: undefined,
  scopeType: DEFAULT_SCOPE_TYPE
})

const rules = {
  progName: [{ required: true, message: '请输入方案名称', trigger: 'blur' }],
  poolId: [{ required: true, message: '请选择业务适用范围', trigger: 'change' }]
}

// 打开弹窗
const open = () => {
  // 重置表单数据
  Object.assign(formData, {
    progName: {
      zh_CN: '',
      zh_HK: '',
      en_US: ''
    },
    progDesc: {
      zh_CN: '',
      zh_HK: '',
      en_US: ''
    },
    poolId: undefined,
    scopeType: DEFAULT_SCOPE_TYPE
  })

  selectedGroupsInfo.value = []
  scopeName.value = ''

  emit('update:modelValue', true)
}

// 提交表单 - 首次点击显示二次确认
const handleSubmit = async () => {
  try {
    // 验证表单，使用回调方式处理验证结果
    const isValid = await new Promise((resolve, reject) => {
      formRef.value?.validate((valid: boolean) => {
        if (valid) {
          resolve(true)
        } else {
          resolve(false)
        }
      })
    })

    if (!isValid) {
      return // 验证失败，直接返回
    }

    // 获取方案名称
    const planName = formData.progName?.zh_CN || formData.progName?.zh_HK || formData.progName?.en_US || '未命名'

    // 二次确认弹框
    await ElMessageBox.confirm(`确认创建客户类型方案"${planName}"吗？创建后将自动生成方案ID和对应的主数据模型，方案状态为草稿。`, '确认创建方案', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })

    // 用户确认后执行创建
    await doCreateProgram()
  } catch (error) {
    // 用户取消操作
    if (error !== 'cancel') {
      ElMessage.error(typeof error === 'string' ? error : error?.message || '')
    }
  }
}

// 执行创建方案
const doCreateProgram = async () => {
  try {
    loading.value = true

    const res = await createCusProgram(formData)

    if (res.bizCode === 1) {
      ElMessage.success('方案创建成功')

      // 短暂延迟后跳转到方案编辑页
      setTimeout(() => {
        const progId = res.data
        if (progId) {
          router.push({
            path: '/plan/customer/edit',
            query: {
              progId: progId,
              mode: 'edit'
            }
          })
        }
        handleClose()
        emit('success')
      }, 500)
    } else {
      ElMessage.error(res.msg)
    }
  } catch (error) {
    if (typeof error === 'string' && error !== 'cancel') {
      ElMessage.error(error)
    } else if (error?.message && error !== 'cancel') {
      ElMessage.error(error.message)
    }
  } finally {
    loading.value = false
  }
}

// 关闭弹窗
const handleClose = () => {
  emit('update:modelValue', false)
  formRef.value?.resetFields()

  // 重置表单数据
  Object.assign(formData, {
    progName: {
      zh_CN: '',
      zh_HK: '',
      en_US: ''
    },
    progDesc: {
      zh_CN: '',
      zh_HK: '',
      en_US: ''
    },
    poolId: undefined,
    scopeType: DEFAULT_SCOPE_TYPE,
    businessGroupIds: []
  })

  selectedGroupsInfo.value = []
  scopeName.value = ''
  showAddGroupDialog.value = false
}

// 暴露方法
defineExpose({
  open
})
</script>

<style scoped>
.dialog-footer {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
}

.business-group-container {
  width: 100%;
}

.add-group-section {
  margin-bottom: 16px;
  display: flex;
  align-items: center;
}

.selected-groups-info {
  background-color: #f5f7fa;
  padding: 12px;
  border-radius: 4px;
  border: 1px solid #e4e7ed;
}

.info-title {
  font-weight: 500;
  margin-bottom: 8px;
  color: #606266;
}

.group-info-item {
  display: flex;
  align-items: center;
  padding: 4px 0;
}

.group-name {
  font-weight: 500;
  color: #303133;
}

.project-count {
  color: #909399;
  margin-left: 8px;
}

</style>
