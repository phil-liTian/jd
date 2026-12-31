<template>
  <div class="rule-basic" v-if="loadOK">
    <h3>规则基础信息</h3>
    <div class="basic-form">
      <el-form ref="ruleFormRef" :model="ruleForm" :rules="rules" class="demo-ruleForm">
        <!-- 第一排：规则名称/生效时间/失效时间 -->
        <el-row :gutter="24">
          <el-col :span="12">
            <el-form-item label="规则名称" prop="vecTitleMap">
              <el-input-i18n v-model="ruleForm.vecTitleMap" placeholder="请输入规则名称" :maxlength="50" show-word-limit />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="优先级" prop="vecRank">
              <el-input v-model.number="ruleForm.vecRank" placeholder="请输入优先级" :max="999999" :maxlength="6" />
              <div class="priority-tip">数字越大，优先级越高</div>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="生效时间" prop="vecEffectiveTime">
              <el-input v-model="ruleForm.vecEffectiveTime" placeholder="请选择生效时间" style="display: none" />
              <dateTime :propItem="ruleForm.vecEffectiveTime" :config="{ timeType: 'absolute', placeholder: '请选择生效时间' }" @change-time="(emittime) => changeTime(emittime, 'vecEffectiveTime')" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="失效时间" prop="vecExpireTime">
              <dateTime
                :propItem="ruleForm.vecExpireTime"
                :config="{ timeType: 'absolute', placeholder: '请选择失效时间', isPassTimeSelect: false, effectiveType: 'end' }"
                @change-time="(emittime) => changeTime(emittime, 'vecExpireTime')"
              />
            </el-form-item>
          </el-col>
        </el-row>

        <!-- 第二排：规则描述 -->
        <el-row>
          <el-col :span="24">
            <el-form-item label="规则描述" prop="vecDescMap">
              <el-input-i18n v-model="ruleForm.vecDescMap" type="textarea" placeholder="请输入规则描述" :rows="3" :maxlength="500" show-word-limit />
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

let props = defineProps<{
  propInfo?: object
}>()

// 表单引用
const ruleFormRef = ref<FormInstance>()
const loadOK = ref(false)

// 表单数据
const ruleForm = ref({
  vecTitleMap: '',
  vecEffectiveTime: '',
  vecExpireTime: '',
  vecRank: 10,
  vecDescMap: { zh_CN: '', zh_HK: '', en_US: '' }
})

const init = () => {
  if (props.propInfo) {
    ruleForm.value.vecTitleMap = props.propInfo.vecTitleMap
    ruleForm.value.vecRank = props.propInfo.vecRank
    ruleForm.value.vecEffectiveTime = props.propInfo.vecEffectiveTime
    ruleForm.value.vecExpireTime = props.propInfo.vecExpireTime
    ruleForm.value.vecDescMap = props.propInfo.vecDescMap
  }
  loadOK.value = true
}

// 表单验证规则
const rules = reactive<FormRules>({
  vecTitleMap: [{ required: true, message: '请输入规则名称', trigger: 'blur' }],
  vecEffectiveTime: [{ required: true, message: '请选择生效时间', trigger: 'change' }],
  vecRank: [{ required: true, message: '请输入优先级', trigger: 'change' }]
})

const exportParam = () => {
  if (!ruleForm.value.vecTitleMap) {
    ElMessage.error('规则名称不能为空！')
    return
  }
  if (!ruleForm.value.vecEffectiveTime) {
    ElMessage.error('生效时间不能为空！')
    return
  }
  if (!ruleForm.value.vecRank && ruleForm.value.vecRank !== 0) {
    ElMessage.error('优先级不能为空！')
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
    vecTitle: ruleForm.value.vecTitleMap[getLocalesKey()],
    vecTitleMap: ruleForm.value.vecTitleMap,
    vecRank: ruleForm.value.vecRank,
    vecEffectiveTime: ruleForm.value.vecEffectiveTime,
    vecExpireTime: ruleForm.value.vecExpireTime ?? null,
    vecDesc: ruleForm.value.vecDescMap && ruleForm.value.vecDescMap[getLocalesKey()],
    vecDescMap: ruleForm.value.vecDescMap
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
