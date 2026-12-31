<template>
  <div class="page-container">
    <el-page-header @back="$router.back()" title="返回" content="新增用户" />
    <el-form ref="formRef" :model="form" :rules="rules" label-width="100px" class="create-form">
      <el-form-item label="用户名" prop="username">
        <el-input v-model="form.username" />
      </el-form-item>
      <el-form-item label="密码" prop="password">
        <el-input v-model="form.password" type="password" show-password />
      </el-form-item>
      <el-form-item label="昵称" prop="nickname">
        <el-input v-model="form.nickname" />
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="handleSubmit">提交</el-button>
        <el-button @click="$router.back()">取消</el-button>
      </el-form-item>
    </el-form>
  </div>
</template>

<script setup lang="ts">
definePage({
  meta: {
    title: '新增用户',
    permission: 'user:add',
    requiresAuth: true,
    hidden: true,
  },
})

import { ref, reactive } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'

const router = useRouter()
const formRef = ref<FormInstance>()
const form = reactive({ username: '', password: '', nickname: '' })

const rules: FormRules = {
  username: [{ required: true, message: '请输入用户名', trigger: 'blur' }],
  password: [{ required: true, min: 6, message: '密码至少6位', trigger: 'blur' }],
}

async function handleSubmit() {
  await formRef.value?.validate((valid) => {
    if (!valid) return
    ElMessage.success('创建用户成功（模拟）')
    router.push('/users')
  })
}
</script>



<style scoped>
.page-container {
  padding: 20px;
}
.create-form {
  max-width: 500px;
  margin-top: 20px;
}
</style>
