<template>
  <div class="basicinfo">
    <!-- <div class="basicinfo-header">
      <h3>账户基本信息</h3>
    </div> -->
    <div class="basicinfo-main">
      <el-form :model="formData" :rules="rules" ref="ruleFormRef" label-width="125px">
        <el-form-item label="所属忠诚度计划ID">
          <span>{{ formData.progNo }}</span>
        </el-form-item>
        <el-form-item label="账户ID">
          <span>{{ formData.accountNo }}</span>
        </el-form-item>
        <el-form-item label="账户名称" prop="accountName">
          <el-input-i18n v-model="formData.accountName" placeholder="" disabled :maxlength="50" show-word-limit />
        </el-form-item>
        <el-form-item label="账户类型" prop="accountUnit">
          <el-input-i18n v-model="formData.accountUnit" placeholder="" disabled :maxlength="50" show-word-limit />
        </el-form-item>
        <el-form-item label="账户描述">
          <el-input-i18n v-model="formData.accountDesc" type="textarea" placeholder="" disabled :rows="4" :maxlength="500" show-word-limit />
        </el-form-item>
        <!-- 计划为「统一设置」时由计划决定，此处整块隐藏（字段未回传时按未开启显示） -->
        <el-form-item v-if="!isScopeUnified(formData.scopeUnified)" label="业务适用范围" prop="applyProjects">
          <div class="business-scope-container">
            <el-button :type="formData.poolSource === 1 ? 'primary' : 'default'" size="small" disabled>
              {{ formData.poolSource === 1 ? '同忠诚度计划' : '自定义' }}
            </el-button>
            <el-input
              v-if="formData.poolSource === 2"
              :model-value="formatScopeText(formData.scopeType, formData.poolName)"
              placeholder="请选择业务适用范围"
              readonly
              style="width: 100%; margin-top: 8px"
              disabled
            >
              <template #suffix>
                <el-icon><ArrowDown /></el-icon>
              </template>
            </el-input>
          </div>
        </el-form-item>
        <!-- <el-form-item>
          <el-button type="primary" @click="submitForm('formData')">保存</el-button>
        </el-form-item> -->
      </el-form>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ArrowDown } from '@element-plus/icons-vue'
import { postLoyaltyProgramValueAccountSettingDetail } from '@/api/operation/account'
import { getLocalesKey } from '@/i18n'
import { formatScopeText, DEFAULT_SCOPE_TYPE, isScopeUnified } from '@/utils/scope'

let props = defineProps<{
  accountInfo: object
}>()

const ruleFormRef = ref(null)
const formData: any = ref({
  progNo: '',
  accountNo: '',
  accountName: '',
  accountUnit: '',
  accountDesc: '',
  applyProjects: '',
  poolSource: 1,
  poolName: '',
  scopeType: DEFAULT_SCOPE_TYPE,
  scopeUnified: '' // 业务适用范围统一设置：UNIFIED=统一设置 / INDEPENDENT=子体系各自设置（未回传按未开启）
})
const rules = {
  accountName: { required: true, message: '请输入账户名称', trigger: 'blur' },
  accountUnit: { required: true, message: '请输入账户类型', trigger: 'blur' },
  applyProjects: { required: true, message: '请输入活动名称', trigger: 'blur' }
}

const init = async () => {
  const settingDetail = await postLoyaltyProgramValueAccountSettingDetail({ id: props.accountInfo.id })
  initDetail(settingDetail.data)
}
const initDetail = (d) => {
  formData.value.progNo = d.progNo
  formData.value.accountNo = d.accountNo
  formData.value.accountName = d.accountName
  formData.value.accountUnit = d.accountUnit
  formData.value.accountDesc = d.accountDesc
  formData.value.poolSource = d.poolSource ?? 1
  formData.value.scopeType = d.scopeType || DEFAULT_SCOPE_TYPE
  formData.value.poolName = d.poolName ? (d.poolName[getLocalesKey()] || d.poolName['zh_CN'] || '') : ''
  formData.value.scopeUnified = d.scopeUnified || ''
}

const submitForm = (formName) => {
  ruleFormRef.value[formName].validate((valid) => {
    if (valid) {
      alert('submit!')
    } else {
      console.log('error submit!!')
      return false
    }
  })
}

onMounted(() => {
  init()
})
</script>

<style scoped lang="scss">
.basicinfo {
  padding: 15px 20px;
  .basicinfo-header {
    margin-bottom: 20px;
  }
  .basicinfo-main {
    :deep(.el-form) {
      .el-form-item__content {
        .el-input {
          width: 500px;
        }
        .el-textarea {
          width: 500px;
        }
        .business-scope-container {
          width: 500px;
        }
      }
    }
  }
}
</style>
