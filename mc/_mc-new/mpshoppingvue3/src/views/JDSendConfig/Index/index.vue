<template>

    <el-card class="box-card">
      <template #header>
        <div class="card-header">
          <span>京东速配基础信息配置</span>
        </div>
      </template>

      <el-form
        ref="formRef"
        :model="form"
        :rules="rules"
        label-width="140px"
        class="demo-ruleForm"
      >
        <el-form-item label="商户发货地址" prop="ShopAddress">
          <el-input
            v-model="form.ShopAddress"
            type="textarea"
            :rows="4"
            placeholder="请输入商户发货地址"
            maxlength="200"
            show-word-limit
          />
        </el-form-item>

        <el-form-item label="商户联系人姓名" prop="ContactName">
          <el-input
            v-model="form.ContactName"
            placeholder="请输入商户联系人姓名"
            maxlength="50"
            clearable
          />
        </el-form-item>

        <el-form-item label="商户联系人电话" prop="ContactPhone">
          <el-input
            v-model="form.ContactPhone"
            placeholder="请输入商户联系人电话"
            maxlength="20"
            clearable
          />
        </el-form-item>

        <el-form-item>
          <el-button type="primary" :icon="Select" @click="handleSubmit">
            保存
          </el-button>
          <!-- <el-button :icon="Close" @click="handleCancel">
            取消
          </el-button> -->
        </el-form-item>
      </el-form>
    </el-card>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { Select, Close } from '@element-plus/icons-vue'
import { JDSendConfigAddUpdateAPI,JDSendConfigGetAPI } from './api'
import type { JDSendConfigForm } from './etypes'
import store from '@/store'

defineOptions({
  name: 'JDSendConfigIndex'
})

const formRef = ref()
const loading = ref(false)

const form = reactive<JDSendConfigForm>({
  MallID: store.getters.mallId,
  ShopID: store.getters.shopId,
  ShopAddress: '',
  ContactName: '',
  ContactPhone: ''
})

const rules = {
  ShopAddress: [
    { required: true, message: '请输入商户发货地址', trigger: 'blur' }
  ],
  ContactName: [
    { required: true, message: '请输入商户联系人姓名', trigger: 'blur' }
  ],
  ContactPhone: [
    { required: true, message: '请输入商户联系人电话', trigger: 'blur' },
    // { pattern: /^1[3-9]\d{9}$/, message: '请输入正确的手机号码', trigger: 'blur' }
  ]
}

onMounted(async () => {
  await fetchData()
})

const fetchData = async () => {
  try {
    loading.value = true
    const res: any = await JDSendConfigGetAPI({
      MallID: form.MallID,
      ShopID: form.ShopID,
    })
    if (res.Code === 1 && res.Data) {
      Object.assign(form, res.Data)
    }
  } catch (error) {
    ElMessage.error('获取配置信息失败')
  } finally {
    loading.value = false
  }
}

const handleSubmit = async () => {
  if (!formRef.value) return

  try {
    const valid = await formRef.value.validate()
    if (!valid) return

    loading.value = true
    const res: any = await JDSendConfigAddUpdateAPI(form)
    if (res.Code === 1) {
      ElMessage.success('保存成功')
      await fetchData()
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error) {
    ElMessage.error('保存失败')
  } finally {
    loading.value = false
  }
}

const handleCancel = () => {
  formRef.value?.resetFields()
}
</script>

<style scoped>
.app-container {
  padding: 20px;
}

.card-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.box-card {
  max-width: 800px;
  margin: 0 auto;
}

.demo-ruleForm {
  padding: 20px 40px;
}
</style>
