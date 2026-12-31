<!-- eslint-disable -->
<template>
  <el-card style="margin: 0 12px">
    <h3>基本信息</h3>
    <el-divider />
    <el-form size="large" label-width="180" ref="ruleFormRef" :model="formData" :rules="rules">
      <el-form-item label="支付宝商圈ID：" prop="pId">
        <el-input :maxlength="50" style="width: 400px" placeholder="请输入支付宝商圈ID" v-model="formData.pId" clearable />
      </el-form-item>
      <el-form-item label="支付宝商家券应用ID：" prop="alipayAppId">
        <el-input :maxlength="50" style="width: 400px" placeholder="请输入支付宝商家券应用ID" v-model="formData.alipayAppId"
          clearable />
      </el-form-item>
      <el-form-item label="应用私钥：" prop="privateKey">
        <el-input type="textarea" :rows="15" style="width: 400px" placeholder="请输入应用私钥" v-model="formData.privateKey" />
      </el-form-item>
      <el-form-item label="支付宝公钥：" prop="alipayPublicKey">
        <el-input type="textarea" :rows="10" style="width: 400px" placeholder="请输入支付宝公钥"
          v-model="formData.alipayPublicKey" />
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="handleSave" :loading="loading">保存</el-button>
        <el-button type="default" @click="handleReset">重置</el-button>
      </el-form-item>
    </el-form>
  </el-card>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import type { ElForm } from 'element-plus'
import { ElMessage } from 'element-plus'
import { alishopCouponSaveAppConfig, alishopCouponGetAppConfig } from '@/api/alishopcoupon'
import { useRoute } from 'vue-router'

type FormInstance = InstanceType<typeof ElForm>

interface ConfigData {
  pId: string
  alipayAppId: string
  privateKey: string
  alipayPublicKey: string
  mallId: number
}

interface ApiResponse<T> {
  code: number
  data: T
  message: string
}

const route = useRoute()
const ruleFormRef = ref<FormInstance>()
const loading = ref(false)

const formData = ref<ConfigData>({
  pId: '',
  alipayAppId: '',
  privateKey: '',
  alipayPublicKey: '',
  mallId: Number(route.query.mallID) || 0
})

const rules = reactive({
  pId: [{ required: true, trigger: 'blur', message: '请输入支付宝PID' }],
  alipayAppId: [{ required: true, trigger: 'blur', message: '请输入支付宝商家券应用ID' }],
  privateKey: [{ required: true, trigger: 'blur', message: '请输入应用私钥' }],
  alipayPublicKey: [{ required: true, trigger: 'blur', message: '请输入支付宝公钥' }]
})

// 获取配置信息
const fetchConfig = async () => {
  try {
    const res = await alishopCouponGetAppConfig(formData.value.mallId) as ApiResponse<ConfigData>
    if (res.data) {
      const { pId, alipayAppId, privateKey, alipayPublicKey } = res.data
      formData.value = {
        ...formData.value,
        pId,
        alipayAppId,
        privateKey,
        alipayPublicKey
      }
    }
  } catch (error) {
    // ElMessage.error('获取配置信息失败')
  }
}

const handleSave = async () => {
  if (!ruleFormRef.value) return
  await ruleFormRef.value.validate(async (valid: boolean) => {
    if (valid) {
      try {
        loading.value = true
        await alishopCouponSaveAppConfig({
          ...formData.value,
          appId: formData.value.alipayAppId,
          alipayMallId: formData.value.pId
        })
        ElMessage.success('保存成功')
      } catch (error) {
        // ElMessage.error('保存失败')
      } finally {
        loading.value = false
      }
    }
  })
}

const handleReset = () => {
  if (!ruleFormRef.value) return
  ruleFormRef.value.resetFields()
}

onMounted(() => {
  if (formData.value.mallId) {
    fetchConfig()
  } else {
    ElMessage.warning('缺少项目ID参数')
  }
})
</script>

<style lang="scss" scoped></style>