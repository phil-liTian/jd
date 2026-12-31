<template>
  <div class="loyalty-tier-system-form">
    <el-form :model="form" ref="formRef" label-width="160px" class="form-container">
      <!-- 层级编号 -->
      <el-form-item label="所属忠诚度计划" prop="progName">
        <div>{{ form.progName }}（ID：{{ props.progId }}）</div>
      </el-form-item>

      <!-- 层级体系ID -->
      <el-form-item label="层级体系ID" prop="id">
        <div>{{ props.progNo }}</div>
      </el-form-item>

      <!-- 层级体系名称（多语言） -->
      <el-form-item label="体系名称" prop="tierName">
        <el-input-i18n v-model="form.tierName" :placeholder="$t('请输入层级体系名称')" :required="true" disabled />
      </el-form-item>

      <!-- 层级体系显示名称（多语言） -->
      <el-form-item label="层级显示名称" prop="displayName">
        <el-input-i18n v-model="form.displayName" :placeholder="$t('请输入层级体系显示名称')" :required="true" disabled />
      </el-form-item>

      <!-- 层级体系描述（多语言） -->
      <el-form-item label="体系描述" prop="tierDesc">
        <el-input-i18n v-model="form.tierDesc" :placeholder="$t('请输入层级体系描述')" type="textarea" :required="true" disabled />
      </el-form-item>

      <!-- 业务范围来源（计划为「统一设置」时由计划决定，此处整块隐藏；字段未回传时按未开启显示） -->
      <el-form-item v-if="!isScopeUnified(form.scopeUnified)" label="业务适用范围" prop="poolSource">
        <div class="business-scope-container">
          <el-button :type="form.poolSource === 1 ? 'primary' : 'default'" size="small" disabled>
            {{ form.poolSource === 1 ? '同忠诚度计划' : '自定义' }}
          </el-button>

          <div v-if="form.poolSource === 2" style="margin-top: 8px">
            <ScopeSelector v-model:scope-type="form.scopeType" v-model:scope-id="form.poolId" v-model:scope-name="selectedBusinessScopeName" />
          </div>
        </div>
      </el-form-item>
    </el-form>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, watch, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import ElInputI18n from '@/components/ElInputI18n.vue'
import ScopeSelector from '@/components/ScopeSelector.vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getLocalesKey } from '@/i18n'
import { tierSettingDetail } from '@/api/operation/level'
import { DEFAULT_SCOPE_TYPE, isScopeUnified } from '@/utils/scope'

interface I18nValue {
  zh_CN: string
  zh_HK: string
  en_US: string
}

// Props定义
const props = defineProps({
  selectedTier: {
    type: String,
    default: ''
  },
  progId: {
    type: String,
    default: ''
  },
  progNo: {
    type: String,
    default: ''
  }
})

const router = useRouter()

// 表单引用
const formRef = ref()

// 业务适用范围名称回显
const selectedBusinessScopeName = ref('')

// 表单数据
const form = reactive({
  id: '', // 层级体系ID
  progName: '',
  tierNo: '', // 层级编号
  tierName: {} as I18nValue, // 层级体系名称
  displayName: {} as I18nValue, // 层级体系显示名称
  tierDesc: {} as I18nValue, // 层级体系描述
  poolSource: 1 as number | null, // 业务范围来源 1-同忠诚度计划 2-自定义
  poolId: '' as string | null, // 业务适用范围ID
  scopeType: DEFAULT_SCOPE_TYPE as string, // 业务适用范围类型（GROUP/PROJECT_GROUP/BUSINESS_POOL/PROJECT），空值按项目组兜底
  poolName: '' as string | null, // 业务适用范围名称
  scopeUnified: '' as string, // 业务适用范围统一设置：UNIFIED=统一设置 / INDEPENDENT=子体系各自设置（未回传按未开启）
  updator: '', // 最后修改人
  updateTime: '', // 最后修改时间
  bizStatus: 0 as number // 启用状态 0-禁用 1-启用
})

// 监听props变化，重新加载数据
watch(
  () => props.selectedTier,
  (newValue) => {
    if (newValue) {
      loadData()
    }
  }
)

// 初始化数据
onMounted(() => {
  if (props.selectedTier) {
    loadData()
  }
})

// 加载数据
const loadData = async () => {
  if (!props.selectedTier || !props.progId) {
    console.warn('缺少必要的参数：selectedTier 或 progId')
    return
  }

  try {
    const response: any = await tierSettingDetail({
      progId: props.progId,
      id: props.selectedTier
    })

    if (response && response.bizCode === 1 && response.data) {
      const data = response.data
      // 填充表单数据
      form.id = data.id
      form.progName = data.progName[getLocalesKey()]
      form.tierNo = data.tierNo
      form.tierName = data.tierName
      form.displayName = data.displayName
      form.tierDesc = data.tierDesc
      form.poolSource = data.poolSource || 1
      form.poolId = data.poolId != null ? String(data.poolId) : null
      form.scopeType = data.scopeType || DEFAULT_SCOPE_TYPE
      form.poolName = data.poolName ?? null
      form.scopeUnified = data.scopeUnified || ''
      form.updator = data.updator || ''
      form.updateTime = data.updateTime || ''
      form.bizStatus = data.bizStatus || 0

      // 业务适用范围名称回显（集团/业务池的选择器会从选项中自行匹配名称，此处仍兜底带出）
      if (data.poolId) {
        selectedBusinessScopeName.value = data.poolName?.[getLocalesKey()] || ''
      }
    }
  } catch (error) {
    console.error('获取层级体系详情失败:', error)
  }
}
</script>

<style scoped>
.loyalty-tier-system-form {
  padding: 20px;
  background-color: #fff;
  border-radius: 4px;
  box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.1);
}

.form-container {
  max-width: 800px;
}

.form-actions {
  margin-top: 30px;
  text-align: center;
}

:deep(.el-input__wrapper) {
  background-color: #f8f9fa;
}

:deep(.el-textarea__inner) {
  min-height: 100px !important;
}
</style>
