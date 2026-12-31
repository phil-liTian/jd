<template>
  <div class="rule-basic" v-if="loadOK">
    <h3>规则基础信息</h3>
    <div class="basic-form">
      <el-form ref="ruleFormRef" :model="ruleForm" :rules="rules" class="demo-ruleForm">
        <!-- 第一排：规则名称/生效时间/失效时间 -->
        <el-row :gutter="20">
          <el-col :span="8">
            <el-form-item label="规则名称" prop="vgcTitleMap">
              <el-input-i18n v-model="ruleForm.vgcTitleMap" placeholder="请输入规则名称" :maxlength="255" show-word-limit />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="生效时间" prop="vgcEffectiveTime">
              <el-input v-model="ruleForm.vgcEffectiveTime" placeholder="请选择生效时间" style="display: none" />
              <dateTime :propItem="ruleForm.vgcEffectiveTime" :config="{ timeType: 'absolute', placeholder: '请选择生效时间' }" @change-time="(emittime) => changeTime(emittime, 'vgcEffectiveTime')" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="失效时间" prop="vgcExpireTime">
              <dateTime
                :propItem="ruleForm.vgcExpireTime"
                :config="{ timeType: 'absolute', placeholder: '请选择失效时间', isPassTimeSelect: false, effectiveType: 'end' }"
                @change-time="(emittime) => changeTime(emittime, 'vgcExpireTime')"
              />
            </el-form-item>
          </el-col>
        </el-row>

        <!-- 第二排：规则描述 -->
        <el-row>
          <el-col :span="24">
            <el-form-item label="规则描述" prop="vgcDescMap">
              <el-input-i18n v-model="ruleForm.vgcDescMap" type="textarea" placeholder="请输入规则描述" :rows="3" :maxlength="512" show-word-limit />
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
}>()

// 表单引用
const ruleFormRef = ref<FormInstance>()
const loadOK = ref(false)

// 表单数据
const ruleForm = ref({
  vgcTitleMap: '',
  vgcEffectiveTime: '',
  vgcExpireTime: '',
  vgcDescMap: { zh_CN: '', zh_HK: '', en_US: '' }
})

// 后端编辑详情可能只回单值字段（vgcTitle/vgcDesc）不回多语言 Map，
// Map 为空或缺当前语言键时回落到单值，避免有数据却显示为空
const ensureLangMap = (map, singleValue) => {
  const result = { zh_CN: '', zh_HK: '', en_US: '', ...(map || {}) }
  if (!result[getLocalesKey()] && singleValue) {
    result[getLocalesKey()] = singleValue
  }
  return result
}

const init = () => {
  if (props.propInfo) {
    ruleForm.value.vgcTitleMap = ensureLangMap(props.propInfo.vgcTitleMap, props.propInfo.vgcTitle)
    ruleForm.value.vgcEffectiveTime = props.propInfo.vgcEffectiveTime
    ruleForm.value.vgcExpireTime = props.propInfo.vgcExpireTime
    ruleForm.value.vgcDescMap = ensureLangMap(props.propInfo.vgcDescMap, props.propInfo.vgcDesc)
  }
  loadOK.value = true
}
// 表单验证规则
const rules = reactive<FormRules>({
  vgcTitleMap: [{ required: true, message: '请输入规则名称', trigger: 'blur' }],
  vgcEffectiveTime: [{ required: true, message: '请选择生效时间', trigger: 'change' }]
})

const exportParam = () => {
  const titleMap = ruleForm.value.vgcTitleMap || {}
  const descMap = ruleForm.value.vgcDescMap || {}
  if (!titleMap[getLocalesKey()]) {
    ElMessage.error('规则名称不能为空')
    return
  }
  // 规则名称各语种不超过 255 字符（与后端一致）
  if (Object.values(titleMap).some((v) => (v || '').length > 255)) {
    ElMessage.error('规则名称不能超过255个字符')
    return
  }
  // 规则描述各语种不超过 512 字符（与后端一致）
  if (Object.values(descMap).some((v) => (v || '').length > 512)) {
    ElMessage.error('规则描述不能超过512个字符')
    return
  }
  if (!ruleForm.value.vgcEffectiveTime) {
    ElMessage.error('生效时间不能为空')
    return
  }

  // 校验生效时间不能小于失效时间
  if (ruleForm.value.vgcEffectiveTime && ruleForm.value.vgcExpireTime) {
    const effectiveTime = dayjs(ruleForm.value.vgcEffectiveTime)
    const expireTime = dayjs(ruleForm.value.vgcExpireTime)
    if (expireTime.isBefore(effectiveTime)) {
      ElMessage.error('失效时间不能小于生效时间！')
      return
    }
  }

  return {
    vgcTitle: titleMap[getLocalesKey()],
    vgcTitleMap: ruleForm.value.vgcTitleMap,
    vgcEffectiveTime: ruleForm.value.vgcEffectiveTime,
    vgcExpireTime: ruleForm.value.vgcExpireTime ?? null,
    vgcDesc: ruleForm.value.vgcDescMap && descMap[getLocalesKey()],
    vgcDescMap: ruleForm.value.vgcDescMap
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
</style>
