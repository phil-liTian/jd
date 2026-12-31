<template>
  <div class="rule-basic" v-if="loadOK">
    <h3>规则基础信息</h3>
    <div class="basic-form">
      <el-form ref="ruleFormRef" :model="ruleForm" :rules="rules" class="demo-ruleForm">
        <el-row :gutter="24">
          <el-col :span="12">
            <el-form-item label="规则名称" prop="tucTitleMap">
              <el-input-i18n v-model="ruleForm.tucTitleMap" placeholder="请输入规则名称" :maxlength="32" show-word-limit :disabled="isDisabled" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="优先级" prop="tucRank">
              <el-input v-model="ruleForm.tucRank" placeholder="请输入优先级" :disabled="isDisabled" />
              <div class="priority-tip">数字越大，优先级越高</div>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="12">
            <el-form-item label="生效时间" prop="tucEffectiveTime">
              <el-input v-model="ruleForm.tucEffectiveTime" placeholder="请选择生效时间" style="display: none" :disabled="isDisabled" />
              <dateTime :propItem="ruleForm.tucEffectiveTime" :config="{ timeType: 'absolute', placeholder: '请选择生效时间', isDisabled }" @change-time="(emittime) => changeTime(emittime, 'tucEffectiveTime')" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="失效时间" prop="tucExpireTime">
              <dateTime
                :propItem="ruleForm.tucExpireTime"
                :config="{ timeType: 'absolute', placeholder: '请选择失效时间', isPassTimeSelect: false, effectiveType: 'end', isDisabled }"
                @change-time="(emittime) => changeTime(emittime, 'tucExpireTime')"
              />
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="24">
            <el-form-item label="规则描述" prop="tucDescMap">
              <el-input-i18n v-model="ruleForm.tucDescMap" type="textarea" placeholder="请输入规则描述" :rows="3" :maxlength="512" show-word-limit :disabled="isDisabled" />
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import dayjs from 'dayjs'
import { ElMessage } from 'element-plus'
import { getLocalesKey } from '@/i18n'
import type { FormInstance, FormRules } from 'element-plus'
import dateTime from '@/components/dateTime/index.vue'

const router = useRouter()

let props = defineProps<{
  propInfo?: object
  isDisabled?: any
}>()

// 表单引用
const ruleFormRef = ref<FormInstance>()
const loadOK = ref(false)

// 表单数据
const ruleForm = ref({
  tucTitleMap: '',
  tucRank: 10,
  tucEffectiveTime: '',
  tucExpireTime: '',
  tucDescMap: { zh_CN: '', zh_HK: '', en_US: '' }
})

const init = () => {
  if (props.propInfo) {
    ruleForm.value.tucTitleMap = props.propInfo.tucTitleMap
    ruleForm.value.tucRank = props.propInfo.tucRank
    ruleForm.value.tucEffectiveTime = props.propInfo.tucEffectiveTime
    ruleForm.value.tucExpireTime = props.propInfo.tucExpireTime
    ruleForm.value.tucDescMap = props.propInfo.tucDescMap
  }
  loadOK.value = true
}
// 表单验证规则
const rules = reactive<FormRules>({
  tucTitleMap: [{ required: true, message: '请输入规则名称', trigger: 'blur' }],
  tucEffectiveTime: [{ required: true, message: '请选择生效时间', trigger: 'change' }],
  tucRank: [
    { required: true, message: '优先级不能为空', trigger: 'change' },
    {
      validator: (rule, value, callback) => {
        if (value === '' || value === null || value === undefined) return callback()
        if (!Number.isInteger(Number(value))) return callback(new Error('优先级必须是整数'))
        callback()
      },
      trigger: 'change'
    }
  ]
})

const exportParam = () => {
  const titleMap = ruleForm.value.tucTitleMap || {}
  const descMap = ruleForm.value.tucDescMap || {}
  if (!titleMap[getLocalesKey()]) {
    ElMessage.error('规则名称不能为空')
    return
  }
  // 规则名称各语种不超过 32 字符（与后端一致）
  if (Object.values(titleMap).some((v) => (v || '').length > 32)) {
    ElMessage.error('规则名称不能超过32个字符')
    return
  }
  // 规则描述各语种不超过 512 字符（与后端一致）
  if (Object.values(descMap).some((v) => (v || '').length > 512)) {
    ElMessage.error('规则描述不能超过512个字符')
    return
  }
  const rank = ruleForm.value.tucRank
  if (rank === '' || rank === null || rank === undefined) {
    // 优先级留空时仅由表单规则红字提示，不再重复弹 toast
    ruleFormRef.value?.validateField('tucRank').catch(() => {})
    return
  }
  if (!Number.isInteger(Number(rank))) {
    ElMessage.error('优先级必须是整数')
    return
  }
  if (!ruleForm.value.tucEffectiveTime) {
    ElMessage.error('请选择生效时间')
    return
  }
  // 失效时间可空，但填写后必须严格大于生效时间（与后端一致）
  if (ruleForm.value.tucExpireTime) {
    const effectiveTime = dayjs(ruleForm.value.tucEffectiveTime)
    const expireTime = dayjs(ruleForm.value.tucExpireTime)
    if (!expireTime.isAfter(effectiveTime)) {
      ElMessage.error('失效时间必须大于生效时间')
      return
    }
  }
  return {
    tucTitle: titleMap[getLocalesKey()],
    tucTitleMap: ruleForm.value.tucTitleMap,
    tucRank: Number(rank),
    tucEffectiveTime: ruleForm.value.tucEffectiveTime,
    tucExpireTime: ruleForm.value.tucExpireTime ?? null,
    tucDesc: ruleForm.value.tucDescMap && descMap[getLocalesKey()],
    tucDescMap: ruleForm.value.tucDescMap
  }
}

const changeTime = (item, code) => {
  ruleForm.value[code] = item
}

onMounted(() => {
  init()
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
