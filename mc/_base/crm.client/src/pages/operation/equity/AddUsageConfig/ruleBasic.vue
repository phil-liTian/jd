<template>
  <div class="rule-basic">
    <h3>规则基础信息</h3>
    <div class="basic-form">
      <el-form ref="ruleFormRef" :model="ruleForm" :rules="rules" class="demo-ruleForm">
        <!-- 第一排：规则名称/优先级/生效时间/失效时间 -->
        <el-row :gutter="20">
          <el-col :span="6">
            <el-form-item label="规则名称" prop="discountTitleMap">
              <el-input-i18n v-model="ruleForm.discountTitleMap" placeholder="请输入规则名称" :maxlength="100" show-word-limit />
            </el-form-item>
          </el-col>
          <el-col :span="6">
            <el-form-item label="优先级" prop="discountRank">
              <el-input-number v-model="ruleForm.discountRank" :min="0" :max="999" placeholder="请输入优先级" />
              <div class="priority-tip">数字越大，优先级越高</div>
            </el-form-item>
          </el-col>
          <el-col :span="6">
            <el-form-item label="生效时间" prop="discountEffectiveTime">
              <el-input v-model="ruleForm.discountEffectiveTime" placeholder="请选择生效时间" style="display: none" />
              <dateTime :propItem="effectiveTime" :config="{ timeType: 'absolute', placeholder: '请选择生效时间' }" @change-time="(emittime: string) => changeTime(emittime, 'discountEffectiveTime')" />
            </el-form-item>
          </el-col>
          <el-col :span="6">
            <el-form-item label="失效时间" prop="discountExpireTime">
              <dateTime
                :propItem="expireTime"
                :config="{ timeType: 'absolute', placeholder: '请选择失效时间', isPassTimeSelect: false, effectiveType: 'end' }"
                @change-time="(emittime: string) => changeTime(emittime, 'discountExpireTime')"
              />
            </el-form-item>
          </el-col>
        </el-row>

        <!-- 第二排：规则描述 -->
        <el-row>
          <el-col :span="24">
            <el-form-item label="规则描述" prop="discountDescMap">
              <el-input-i18n v-model="ruleForm.discountDescMap" type="textarea" placeholder="请输入规则描述" :rows="3" :maxlength="200" show-word-limit />
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, watch, computed } from 'vue'
import { useRouter } from 'vue-router'
import dayjs from 'dayjs'
import { ElMessage } from 'element-plus'
import { getLocalesKey } from '@/i18n'
import type { FormInstance, FormRules } from 'element-plus'
import dateTime from '@/components/dateTime/index.vue'

const router = useRouter()

interface RuleForm {
  discountTitleMap: { zh_CN: string; zh_HK: string; en_US: string }
  discountRank: number
  discountEffectiveTime: string
  discountExpireTime: string
  discountDescMap: { zh_CN: string; zh_HK: string; en_US: string }
}

interface PropInfo {
  discountTitleMap: { zh_CN: string; zh_HK: string; en_US: string }
  discountRank: number
  discountEffectiveTime: string
  discountExpireTime: string
  discountDescMap: { zh_CN: string; zh_HK: string; en_US: string }
}

let props = defineProps<{
  propInfo?: PropInfo
}>()

// 表单引用
const ruleFormRef = ref<FormInstance>()

// 表单数据
const ruleForm = ref({
  discountTitleMap: { zh_CN: '', zh_HK: '', en_US: '' },
  discountRank: 10,
  discountEffectiveTime: '',
  discountExpireTime: '',
  discountDescMap: { zh_CN: '', zh_HK: '', en_US: '' }
})

// 使用computed确保dateTime组件能正确响应数据变化
const effectiveTime = computed(() => {
  return ruleForm.value.discountEffectiveTime
})

const expireTime = computed(() => {
  return ruleForm.value.discountExpireTime
})

// 监听propInfo变化，及时更新表单数据
watch(
  () => props.propInfo,
  (newPropInfo) => {
    if (newPropInfo) {
      ruleForm.value.discountTitleMap = newPropInfo.discountTitleMap || { zh_CN: '', zh_HK: '', en_US: '' }
      ruleForm.value.discountRank = newPropInfo.discountRank || 0
      ruleForm.value.discountEffectiveTime = newPropInfo.discountEffectiveTime || ''
      ruleForm.value.discountExpireTime = newPropInfo.discountExpireTime || ''
      ruleForm.value.discountDescMap = newPropInfo.discountDescMap || { zh_CN: '', zh_HK: '', en_US: '' }
    }
  },
  { deep: true, immediate: true }
)

// 表单验证规则
const rules = reactive<FormRules>({
  discountTitleMap: [{ required: true, message: '请输入规则名称', trigger: 'blur' }],
  discountEffectiveTime: [{ required: true, message: '请选择生效时间', trigger: 'change' }],
  discountRank: [{ required: true, message: '优先级不能为空', trigger: 'change' }]
})

const exportParam = () => {
  // 检查 discountTitleMap 是否存在以及对应语言的值是否为空
  const currentLocale = getLocalesKey() as keyof typeof ruleForm.value.discountTitleMap
  const titleMap = ruleForm.value.discountTitleMap || {}
  const descMap = ruleForm.value.discountDescMap || {}
  if (!titleMap[currentLocale]) {
    ElMessage.error('规则名称不能为空')
    return
  }
  // 规则名称各语种不超过 100 字符（与后端一致）
  if (Object.values(titleMap).some((v) => (v || '').length > 100)) {
    ElMessage.error('规则名称不能超过100个字符')
    return
  }
  // 规则描述各语种不超过 200 字符（与后端一致）
  if (Object.values(descMap).some((v) => (v || '').length > 200)) {
    ElMessage.error('规则描述不能超过200个字符')
    return
  }
  if (!ruleForm.value.discountEffectiveTime) {
    ElMessage.error('规则生效时间不能为空')
    return
  }
  // 失效时间可空，但填写后必须严格大于生效时间
  if (ruleForm.value.discountExpireTime) {
    const effectiveTime = dayjs(ruleForm.value.discountEffectiveTime)
    const expireTime = dayjs(ruleForm.value.discountExpireTime)
    if (!expireTime.isAfter(effectiveTime)) {
      ElMessage.error('失效时间必须大于生效时间')
      return
    }
  }
  return {
    discountTitle: ruleForm.value.discountTitleMap[currentLocale],
    discountTitleMap: ruleForm.value.discountTitleMap,
    discountRank: ruleForm.value.discountRank,
    discountEffectiveTime: ruleForm.value.discountEffectiveTime,
    discountExpireTime: ruleForm.value.discountExpireTime || null,
    discountDesc: ruleForm.value.discountDescMap && ruleForm.value.discountDescMap[currentLocale],
    discountDescMap: ruleForm.value.discountDescMap
  }
}

const changeTime = (item: string, code: keyof RuleForm) => {
  ;(ruleForm.value as any)[code] = item
}

onMounted(() => {
  // 初始数据已通过watch处理
})

defineExpose({
  exportParam
})
</script>

<style scoped lang="scss">
.rule-basic {
  .basic-form {
    padding-top: 10px;
    :deep(.el-form-item) {
      flex-direction: column;
      align-items: start;
      margin-right: 10px;
      .el-form-item__content {
        width: 100%;
        .input-with-icon,
        .input-translate,
        .el-input,
        .el-textarea {
          width: 100%;
        }
      }
    }
  }
}


.priority-tip {
  margin-top: 2px;
  font-size: 12px;
  font-weight: normal;
  color: #a8abb2;
  line-height: 1.2;
}
</style>
