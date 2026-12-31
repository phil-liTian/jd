<template>
  <el-card  >
    <h3>商品导入工具</h3>
    <el-divider />
    <el-alert type="error" :closable="false" style="margin-bottom: 20px;">
      注：仅能导入一些基本信息，需2次编辑，务必确认excel中的shopId准确
    </el-alert>
    <el-divider />

    <el-row :gutter="24">
      <el-col :span="16" :offset="4">
        <h3>商场商品批量导入工具</h3>
        <el-divider />
        <el-form ref="ruleFormRef" :model="formData" :rules="rules" label-width="150px">
          <el-form-item label="导入类型" prop="importType">
            <el-radio-group v-model="formData.importType">
              <el-radio :value="1">导入商品</el-radio>
              <el-radio :value="2">更新规格以及价格</el-radio>
            </el-radio-group>
          </el-form-item>

          <el-form-item label="商场ID" prop="mallId">
            <el-input v-model.trim="formData.mallId" placeholder="请输入商场ID" style="width: 400px" clearable />
            <el-col><el-text type="info">请输入准确的商场ID</el-text></el-col>
          </el-form-item>
          <el-form-item label="下载模板">
            <a href="/a/shopping/Template/temp_批量商品导入.xls" download="temp_批量商品导入.xls">
              <el-button size="default" type="success" icon="Download"> 模板下载 </el-button>
            </a>
          </el-form-item>
          <el-form-item label="上传Excel" prop="file">
            <el-upload ref="uploadRef" :auto-upload="false" :show-file-list="true" :limit="1" accept=".xls,.xlsx"
              :on-change="handleFileChange" :on-remove="handleFileRemove">
              <el-button type="primary" icon="Upload">选择文件</el-button>
              <template #tip>
                <div class="el-upload__tip">只能上传 xls、xlsx 文件</div>
              </template>
            </el-upload>
          </el-form-item>
          <el-form-item label-width="150px">
            <el-button type="primary" :icon="Upload" @click="handleImport">导入商品</el-button>
          </el-form-item>
        </el-form>
      </el-col>
    </el-row>
  </el-card>
</template>

<script lang="ts" setup>
import { ref, reactive } from 'vue'
import { ElMessage } from 'element-plus'
import { Upload } from '@element-plus/icons-vue'
import { ImportExcelProductImportExcelAPI, ImportExcelProductImportExcelUpdateAPI } from '../api'
import type { ProductImportForm } from '../etypes'
import store from '@/store'

defineOptions({
  name: 'ProductImport'
})

const ruleFormRef = ref()
const uploadRef = ref()
const fileList = ref<File[]>([])
const loading = ref(false)

const formData = reactive<ProductImportForm>({
  mallId: '',
  importType: 1
})

const rules = {
  mallId: [{ required: true, message: '请输入商场ID', trigger: 'blur' }],
  importType: [{ required: true, message: '请选择导入类型', trigger: 'change' }]
}

const handleFileChange = (file: any) => {
  fileList.value = [file.raw]
}

const handleFileRemove = () => {
  fileList.value = []
}

const handleImport = async () => {
  if (fileList.value.length === 0) {
    ElMessage.error('请选择文件')
    return
  }

  if (!formData.mallId) {
    ElMessage.error('请输入商场ID')
    return
  }

  const uploadFormData = new FormData()
  uploadFormData.append('file', fileList.value[0])

  loading.value = true
  try {
    const API = formData.importType === 1 ? ImportExcelProductImportExcelAPI : ImportExcelProductImportExcelUpdateAPI
    const res: any = await API(uploadFormData, { mallId: formData.mallId })
    if (res.Code === 1) {
      ElMessage.success('导入成功')
      fileList.value = []
      uploadRef.value?.clearFiles()
      ruleFormRef.value?.resetFields()
    } else {
      ElMessage.error(res.Message || '导入失败')
    }
  } catch (error) {
    ElMessage.error('导入失败')
  } finally {
    loading.value = false
  }
}
</script>

<style scoped lang="scss"></style>