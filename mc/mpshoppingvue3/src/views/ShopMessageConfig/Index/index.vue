<template>
  <el-card  >
    <h3>短信提醒配置</h3>
    <el-divider />

    <el-form ref="formRef" :model="form" label-width="150px">
      <!-- 用户下单提醒 -->
      <h3 >用户下单提醒</h3>
      <el-divider />

      <el-form-item label="用户下单提醒:">
        <el-switch v-model="form.IsRemind" />
      </el-form-item>

      <el-form-item label="门店联系人短信提醒:" prop="phone">
        <el-input
          v-model="form.Phone"
          placeholder="请输入手机号码，最多5个，分号隔开"
          maxlength="60"
          style="width: 400px"
          :disabled="!form.IsRemind"
        />
        <el-col :span="24" style="margin-top: 8px">
          <el-text type="info">多个手机号用分号隔开，最多5个</el-text>
        </el-col>
      </el-form-item>

      <el-form-item label="通知联系人短信模板:" prop="smsTemplate">
        <el-input
          v-model="form.SmsTemplate"
          type="textarea"
          :rows="3"
          maxlength="50"
          placeholder="请输入短信模板内容"
          style="width: 400px"
          :disabled="!form.IsRemind"
        />
      </el-form-item>

      <!-- 用户退单提醒 -->
      <h3 content-position="left">用户退单提醒</h3>
      <el-divider />

      <el-form-item label="用户退单提醒:">
        <el-switch v-model="form.IsReturnRemind" />
      </el-form-item>

      <el-form-item label="用户退单短信提醒:" prop="returnRemindPhone">
        <el-input
          v-model="form.ReturnRemindPhone"
          placeholder="请输入手机号码，最多5个，分号隔开"
          maxlength="60"
          style="width: 400px"
          :disabled="!form.IsReturnRemind"
        />
        <el-col :span="24" style="margin-top: 8px">
          <el-text type="info">多个手机号用分号隔开，最多5个</el-text>
        </el-col>
      </el-form-item>

      <el-form-item label="通知联系人短信模板:" prop="returnSmsTemplate">
        <el-input
          v-model="form.ReturnSmsTemplate"
          type="textarea"
          :rows="3"
          maxlength="50"
          placeholder="请输入短信模板内容"
          style="width: 400px"
          :disabled="!form.IsReturnRemind"
        />
      </el-form-item>

      <!-- 待发货提醒 -->
      <h3 content-position="left">待发货提醒</h3>
      <el-divider />

      <el-form-item label="待发货提醒:">
        <el-switch v-model="form.IsWaitSendRemind" />
      </el-form-item>

      <el-form-item label="待发货短信提醒:" prop="waitSendRemindPhone">
        <el-input
          v-model="form.WaitSendRemindPhone"
          placeholder="请输入手机号码，最多5个，分号隔开"
          maxlength="60"
          style="width: 400px"
          :disabled="!form.IsWaitSendRemind"
        />
        <el-col :span="24" style="margin-top: 8px">
          <el-text type="info">多个手机号用分号隔开，最多5个</el-text>
        </el-col>
      </el-form-item>

      <el-form-item label="通知联系人短信模板:" prop="waitSendSmsTemplate">
        <el-input
          v-model="form.WaitSendSmsTemplate"
          type="textarea"
          :rows="3"
          maxlength="50"
          placeholder="请输入短信模板内容"
          style="width: 400px"
          :disabled="!form.IsWaitSendRemind"
        />
      </el-form-item>

      <!-- 操作按钮 -->
      <el-form-item>
        <el-button type="primary" @click="handleSave" :loading="submitting">保存</el-button>
      </el-form-item>
    </el-form>
  </el-card>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { Refresh } from '@element-plus/icons-vue'
import { getShopMessageConfigAPI, saveShopMessageConfigAPI } from './api'
import type { ShopMessageConfig } from './etypes'
import store from '@/store'
import { useRoute } from 'vue-router'

const route = useRoute()
const formRef = ref()
const submitting = ref(false)

const form = ref<ShopMessageConfig>({
  ID: 0,
  IsRemind: false,
  Phone: '',
  SmsTemplate: '',
  IsReturnRemind: false,
  ReturnRemindPhone: '',
  ReturnSmsTemplate: '',
  IsWaitSendRemind: false,
  WaitSendRemindPhone: '',
  WaitSendSmsTemplate: ''
})

// 验证手机号格式
const validatePhone = (phone: string): boolean => {
  if (!phone || phone.length < 11) {
    return false
  }
  // 替换中文分号为英文分号
  const normalizedPhone = phone.replace(/；/g, ';')
  const phones = normalizedPhone.split(';').filter(p => p)
  
  if (phones.length === 0) {
    return false
  }
  
  const phoneRegex = /^1[3456789]\d{9}$/
  return phones.every(p => phoneRegex.test(p))
}

// 验证表单
const validateForm = (): boolean => {
  if (form.value.isRemind) {
    if (!form.value.phone) {
      ElMessage.warning('请输入下单提醒手机号码')
      return false
    }
    if (!validatePhone(form.value.phone)) {
      ElMessage.warning('请输入正确的下单提醒手机号码')
      return false
    }
    if (!form.value.smsTemplate) {
      ElMessage.warning('请输入下单提醒短信内容')
      return false
    }
  }
  
  if (form.value.isReturnRemind) {
    if (!form.value.returnRemindPhone) {
      ElMessage.warning('请输入退单提醒手机号码')
      return false
    }
    if (!validatePhone(form.value.returnRemindPhone)) {
      ElMessage.warning('请输入正确的退单提醒手机号码')
      return false
    }
    if (!form.value.returnSmsTemplate) {
      ElMessage.warning('请输入退单提醒短信内容')
      return false
    }
  }
  
  if (form.value.isWaitSendRemind) {
    if (!form.value.waitSendRemindPhone) {
      ElMessage.warning('请输入待发货提醒手机号码')
      return false
    }
    if (!validatePhone(form.value.waitSendRemindPhone)) {
      ElMessage.warning('请输入正确的待发货提醒手机号码')
      return false
    }
    if (!form.value.waitSendSmsTemplate) {
      ElMessage.warning('请输入待发货提醒短信内容')
      return false
    }
  }
  
  return true
}

const fetchData = async () => {
  try {
    const result: any = await getShopMessageConfigAPI({
      mallId: store.getters.mallId,
      shopId: store.getters.shopId
    })

    if (result?.Code === 1 && result?.Data) {
      const data = result.Data
      form.value.ID = data.ID
      form.value.IsRemind = data.IsRemind
      form.value.Phone = data.Phone || ''
      form.value.SmsTemplate = data.SmsTemplate || ''
      form.value.IsReturnRemind = data.IsReturnRemind
      form.value.ReturnRemindPhone = data.ReturnRemindPhone || ''
      form.value.ReturnSmsTemplate = data.ReturnSmsTemplate || ''
      form.value.IsWaitSendRemind = data.IsWaitSendRemind
      form.value.WaitSendRemindPhone = data.WaitSendRemindPhone || ''
      form.value.WaitSendSmsTemplate = data.WaitSendSmsTemplate || ''
    }
  } catch (error: any) {
    console.error('获取短信提醒配置失败:', error)
    ElMessage.error('获取短信提醒配置失败')
  }
}

const handleSave = async () => {
  if (!validateForm()) {
    return
  }

  try {
    submitting.value = true

    const data = {
      ...form.value,
      mallId: store.getters.mallId,
      shopId: store.getters.shopId
    }

    const result: any = await saveShopMessageConfigAPI(data)

    if (result?.Code === 1) {
      form.value.ID = result.Data || 0
      ElMessage.success('保存成功')
    } else {
      ElMessage.error(result?.Message || '保存失败')
    }
  } catch (error: any) {
    console.error('提交异常:', error)
    ElMessage.error('提交异常')
  } finally {
    submitting.value = false
  }
}

const handleRefresh = () => {
  fetchData()
}

onMounted(() => {
  fetchData()
})
</script>

<style scoped lang="scss">
.action-bar {
  margin: 16px 0;
}
</style>
