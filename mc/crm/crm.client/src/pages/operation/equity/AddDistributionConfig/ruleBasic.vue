<template>
  <div class="rule-basic">
    <h3>规则基础信息</h3>
    <div class="basic-form">
      <el-form ref="ruleFormRef" :model="ruleForm" :rules="rules" class="demo-ruleForm">
        <!-- 第一排：规则名称/生效时间/失效时间 -->
        <el-row :gutter="20">
          <el-col :span="8">
            <el-form-item label="规则名称" prop="grantTitleMap">
              <el-input-i18n v-model="ruleForm.grantTitleMap" placeholder="请输入规则名称" :maxlength="100" show-word-limit />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="生效时间" prop="grantEffectiveTime">
              <el-input v-model="ruleForm.grantEffectiveTime" placeholder="请选择生效时间" style="display: none" />
              <dateTime :propItem="effectiveTime" :config="{ timeType: 'absolute', placeholder: '请选择生效时间' }" @change-time="(emittime: string) => changeTime(emittime, 'grantEffectiveTime')" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="失效时间" prop="grantExpireTime">
              <dateTime :propItem="expireTime" :config="{ timeType: 'absolute', placeholder: '请选择失效时间', isPassTimeSelect: false, effectiveType: 'end' }" @change-time="(emittime: string) => changeTime(emittime, 'grantExpireTime')" />
            </el-form-item>
          </el-col>
        </el-row>

        <!-- 第二排：规则描述 -->
        <el-row>
          <el-col :span="24">
            <el-form-item label="规则描述" prop="grantDescMap">
              <el-input-i18n v-model="ruleForm.grantDescMap" type="textarea" placeholder="请输入规则描述" :rows="3" :maxlength="200" show-word-limit />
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
  grantTitleMap: { zh_CN: string; zh_HK: string; en_US: string }
  grantEffectiveTime: string
  grantExpireTime: string
  grantDescMap: { zh_CN: string; zh_HK: string; en_US: string }
}

interface PropInfo {
  grantTitleMap: { zh_CN: string; zh_HK: string; en_US: string }
  grantEffectiveTime: string
  grantExpireTime: string
  grantDescMap: { zh_CN: string; zh_HK: string; en_US: string }
}

let props = defineProps<{
  propInfo?: PropInfo
}>()

// 表单引用
const ruleFormRef = ref<FormInstance>()

// 表单数据
const ruleForm = ref({
  grantTitleMap: { zh_CN: '', zh_HK: '', en_US: '' },
  grantEffectiveTime: '',
  grantExpireTime: '',
  grantDescMap: { zh_CN: '', zh_HK: '', en_US: '' }
})

// 使用computed确保dateTime组件能正确响应数据变化
const effectiveTime = computed(() => {
  return ruleForm.value.grantEffectiveTime
})

const expireTime = computed(() => {
  return ruleForm.value.grantExpireTime
})

// 监听propInfo变化，及时更新表单数据
watch(
  () => props.propInfo,
  (newPropInfo) => {
    if (newPropInfo) {
      ruleForm.value.grantTitleMap = newPropInfo.grantTitleMap || { zh_CN: '', zh_HK: '', en_US: '' }
      ruleForm.value.grantEffectiveTime = newPropInfo.grantEffectiveTime || ''
      ruleForm.value.grantExpireTime = newPropInfo.grantExpireTime || ''
      ruleForm.value.grantDescMap = newPropInfo.grantDescMap || { zh_CN: '', zh_HK: '', en_US: '' }
    }
  },
  { deep: true, immediate: true }
)

// 表单验证规则
const rules = reactive<FormRules>({
  grantTitleMap: [{ required: true, message: '请输入规则名称', trigger: 'blur' }],
  grantEffectiveTime: [{ required: true, message: '请选择生效时间', trigger: 'change' }]
})

const exportParam = () => {
  // 检查 grantTitleMap 是否存在以及对应语言的值是否为空
  const currentLocale = getLocalesKey() as keyof typeof ruleForm.value.grantTitleMap
  const titleMap = ruleForm.value.grantTitleMap || {}
  const descMap = ruleForm.value.grantDescMap || {}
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
  if (!ruleForm.value.grantEffectiveTime) {
    ElMessage.error('规则生效时间不能为空')
    return
  }
  // 失效时间可空，但填写后必须严格大于生效时间
  if (ruleForm.value.grantExpireTime) {
    const effectiveTime = dayjs(ruleForm.value.grantEffectiveTime)
    const expireTime = dayjs(ruleForm.value.grantExpireTime)
    if (!expireTime.isAfter(effectiveTime)) {
      ElMessage.error('失效时间必须大于生效时间')
      return
    }
  }
  return {
    grantTitle: ruleForm.value.grantTitleMap[currentLocale],
    grantTitleMap: ruleForm.value.grantTitleMap,
    grantEffectiveTime: ruleForm.value.grantEffectiveTime,
    grantExpireTime: ruleForm.value.grantExpireTime || null,
    grantDesc: ruleForm.value.grantDescMap && ruleForm.value.grantDescMap[currentLocale],
    grantDescMap: ruleForm.value.grantDescMap
  }
}

const changeTime = (item: string, code: keyof RuleForm) => {
  ruleForm.value[code] = item as any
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
</style>
