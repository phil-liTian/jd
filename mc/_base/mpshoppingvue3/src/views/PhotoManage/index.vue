<template>

    <el-row :gutter="20">
      <el-col :span="12">
        <el-card class="photo-form-card">
          <template #header>
            <span class="card-header-text">图片信息</span>
          </template>
          <el-form ref="formRef" :model="form" :rules="formRules" label-width="100px">
            <el-form-item label="Type" prop="Type">
              <el-input v-model="form.Type" placeholder="5 商品标签图片" />
            </el-form-item>
            <el-form-item label="RID" prop="RID">
              <el-input v-model="form.RID" placeholder="关联ID" />
            </el-form-item>
            <el-form-item label="IsDefault">
              <el-checkbox v-model="form.IsDefault">是否默认图片</el-checkbox>
            </el-form-item>
            <el-form-item label="Url" prop="Url">
              <el-input v-model="form.Url" placeholder="图片路径" />
            </el-form-item>
            <el-form-item label="Width" prop="Width">
              <el-input v-model="form.Width" placeholder="图片宽度" />
            </el-form-item>
            <el-form-item label="Height" prop="Height">
              <el-input v-model="form.Height" placeholder="Height" />
            </el-form-item>
            <el-form-item>
              <el-button v-if="form.ID && form.ID > 0" type="danger" :icon="Delete" @click="handleDelete">删除</el-button>
              <el-button type="primary" :icon="Edit" @click="handleSave">{{ form.ID && form.ID > 0 ? '更新' : '保存' }}</el-button>
            </el-form-item>
          </el-form>
        </el-card>
      </el-col>

      <el-col :span="12">
        <el-card class="upload-config-card">
          <template #header>
            <span class="card-header-text">上传配置</span>
          </template>
          <el-form label-width="100px">
            <el-form-item label="whType">
              <el-input v-model="uploadConfig.whType" placeholder="模式" />
            </el-form-item>
            <el-form-item label="Width">
              <el-input v-model="uploadConfig.width" placeholder="宽度" />
            </el-form-item>
            <el-form-item label="Height">
              <el-input v-model="uploadConfig.height" placeholder="高度" />
            </el-form-item>
            <el-form-item label="MB">
              <el-input v-model="uploadConfig.mb" placeholder="大小限制" />
            </el-form-item>
            <el-form-item>
              <el-button type="primary" :icon="Setting" @click="handleUpdateConfig">更新配置</el-button>
            </el-form-item>
            <el-divider />
            <el-form-item label="上传">
              <mc-upload
                ref="uploadRef"
                :setting="uploadConfig"
                @change="handleUploadSuccess"
              />
              <div class="upload-tip">请上传500x400,2M以内的图片</div>
            </el-form-item>
          </el-form>
        </el-card>
      </el-col>
    </el-row>
</template>

<script setup lang="ts">
defineOptions({
  name: 'PhotoManage'
})

import { ref, reactive } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Delete, Edit, Setting } from '@element-plus/icons-vue'
import { PhotoManageSaveAPI, PhotoManageDeleteAPI } from './api'
import type { PhotoForm, UploadConfig } from './etypes'

const form = reactive<PhotoForm>({
  ID: undefined,
  Type: 5,
  RID: '',
  IsDefault: false,
  Url: '',
  Width: '',
  Height: ''
})

const uploadConfig = reactive<UploadConfig>({
  whType: 11,
  width: 120,
  height: 120,
  mb: 1
})

const formRef = ref()
const uploadRef = ref()

const formRules = {
  Type: [{ required: true, message: '请输入Type', trigger: 'blur' }],
  RID: [{ required: true, message: '请输入RID', trigger: 'blur' }],
  Url: [{ required: true, message: '请输入Url', trigger: 'blur' }]
}

const handleSave = async () => {
  if (!formRef.value) return
  
  await formRef.value.validate(async (valid: boolean) => {
    if (!valid) return
    
    try {
      const res: any = await PhotoManageSaveAPI(form)
      if (res.Code === 1) {
        ElMessage.success('操作成功')
        if (res.Data?.ID) {
          form.ID = res.Data.ID
        }
      } else {
        ElMessage.error(res.Message || '操作失败')
      }
    } catch (error) {
      ElMessage.error('保存失败')
    }
  })
}

const handleDelete = async () => {
  if (!form.ID) return
  
  try {
    await ElMessageBox.confirm('确定要删除这条记录吗？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })
    
    const res: any = await PhotoManageDeleteAPI(form.ID)
    if (res.Code === 1) {
      ElMessage.success('删除成功')
      form.ID = undefined
      form.Type = 5
      form.RID = ''
      form.IsDefault = false
      form.Url = ''
      form.Width = ''
      form.Height = ''
    } else {
      ElMessage.error(res.Message || '删除失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      ElMessage.error('删除失败')
    }
  }
}

const handleUpdateConfig = () => {
  if (uploadRef.value && uploadRef.value.setConfig) {
    uploadRef.value.setConfig({
      whType: uploadConfig.whType,
      width: uploadConfig.width,
      height: uploadConfig.height,
      mb: uploadConfig.mb
    })
    ElMessage.success('配置已更新')
  }
}

const handleUploadSuccess = (response: any) => {
  if (response && response.filePath) {
    form.Url = `sp_mall/${response.filePath}`
    ElMessage.success('上传成功')
  }
}
</script>

<style scoped>
.app-container {
  padding: 20px;
}

.photo-form-card,
.upload-config-card {
  margin-bottom: 20px;
}

.card-header-text {
  font-weight: bold;
  font-size: 16px;
}

.upload-tip {
  color: #909399;
  font-size: 12px;
  margin-top: 8px;
}
</style>
