<template>
  <el-card >
    <div class="mb-4">
      <strong style="font-size: 20px">集团抖音小程序配置</strong>
    </div>
    <el-divider></el-divider>
    <el-form ref="formRef" :model="form" label-width="140px" size="large">
      <el-row :gutter="20">
        <el-col :span="20">
          <el-form-item label="GroupID" required>
            <el-input v-model.trim="form.groupID" placeholder="请输入集团ID" clearable style="width: 400px" />
          </el-form-item>
        </el-col>
      </el-row>
      <el-row :gutter="20">
        <el-col :span="20">
          <el-form-item label="AppID" required>
            <el-input v-model.trim="form.appID" placeholder="小程序AppID" clearable style="width: 400px" />
          </el-form-item>
        </el-col>
      </el-row>
      <el-row :gutter="20">
        <el-col :span="20">
          <el-form-item label="AppSecret" required>
            <el-input
              v-model.trim="form.appSecret"
              placeholder="请输入抖音小程序AppSecret"
              clearable
              style="width: 400px"
            />
          </el-form-item>
        </el-col>
      </el-row>
      <el-row :gutter="20">
        <el-col :span="20">
          <el-form-item label="抖音来客账户ID" required>
            <el-input
              v-model.trim="form.accountID"
              placeholder="请输入抖音来客账户ID"
              clearable
              style="width: 400px"
            />
          </el-form-item>
        </el-col>
      </el-row>
      <el-row :gutter="20">
        <el-col :span="20">
          <el-form-item label="是否开启分账">
            <el-switch v-model="form.openSubAccount" />
          </el-form-item>
        </el-col>
      </el-row>

      <el-form-item>
        <el-row :gutter="20">
          <el-col :span="8" :offset="6">
            <el-button  round type="primary" :loading="loading" @click="handleSave">
              保存
            </el-button>
          </el-col>
        </el-row>
      </el-form-item>
    </el-form>

    <div class="mb-4">
      <el-col>
        <el-text type="info">
          注：当前配置集团抖音小程序配置,集团下项目仅需开启关联集团配置以及直播相关（默认项目配置优先）
        </el-text>
      </el-col>
    </div>
  </el-card>
</template>

<script lang="ts" setup>
import { ref, reactive } from 'vue'
import { ElMessage } from 'element-plus'
import  checkPermission  from '@/utils/permission'
import { saveConfigForGroup } from './api'
import type { TiktokAppletConfig } from './etypes'

const loading = ref(false)
const formRef = ref()
const form = reactive<TiktokAppletConfig>({
  groupID: '',
  appID: '',
  appSecret: '',
  accountID: '',
  accountType: 1,
  openSubAccount: false
})

const handleSave = async () => {
  if (!form.groupID || !form.appID || !form.appSecret || !form.accountID) {
    ElMessage.warning('请填写完整信息')
    return
  }

  if (loading.value) {
    ElMessage.warning('正在执行中....')
    return
  }

  loading.value = true
  try {
    const result = await saveConfigForGroup(form)
    if (result?.Code === 1) {
      ElMessage.success('操作成功')
    } else {
      ElMessage.error(result?.Message || '操作失败')
    }
  } catch (error) {
    ElMessage.error('操作失败')
  } finally {
    loading.value = false
  }
}

// 权限检查
if (!checkPermission('DevelopOperate')) {
  ElMessage.error('您没有权限访问此页面')
}
</script>

<style scoped lang="scss"></style>