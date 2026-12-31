<template>
  <el-dialog
    v-model="dialogVisible"
    title="结算收款确认"
    width="600px"
    :close-on-click-modal="false"
    :before-close="handleClose"
  >
    <el-form
      ref="formRef"
      :model="formData"
      :rules="rules"
      label-width="140px"
      size="default"
    >
      <el-form-item label="结算单号" prop="settlementOrder">
        <el-input v-model="formData.settlementOrder" disabled />
      </el-form-item>
      
      <el-form-item label="结算周期" prop="settlementPeriod">
        <el-input v-model="formData.settlementPeriod" disabled />
      </el-form-item>
      
      <el-form-item label="结算主体公司名称" prop="companyName">
        <el-input v-model="formData.companyName" disabled />
      </el-form-item>
      
      <el-form-item label="结算收款方式" prop="paymentMethod">
        <el-select v-model="formData.paymentMethod" placeholder="请选择结算收款方式">
          <el-option label="正常付款" value="0" />
        </el-select>
      </el-form-item>
      
      <el-form-item label="结算收款金额" prop="paymentAmount">
        <el-input-number
          v-model="formData.paymentAmount"
          :precision="2"
          :min="0"
          :max="999999999"
          :controls="false"
          placeholder="请输入结算收款金额"
          style="width: 100%"
        />
      </el-form-item>
      
      <el-form-item label="收款凭证上传" prop="attachmentUrl">
        <el-upload
          class="upload-demo"
          action="#"
          :before-upload="beforeUpload"
          :http-request="handleUpload"
          :show-file-list="true"
          :limit="1"
          :file-list="fileList"
          :on-remove="handleRemove"
          :on-exceed="handleExceed"
        >
          <el-button :icon="Upload" size="default" :disabled="fileList.length">上传文件</el-button>
          <template #tip>
            <div class="el-upload__tip">支持 PDF、JPG、JPEG、PNG 格式，文件大小不超过 5MB</div>
          </template>
        </el-upload>
      </el-form-item>
   
    </el-form>
    
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="handleClose">取消</el-button>
        <el-button type="primary" @click="handleConfirm" :loading="loading">
          确认
        </el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, watch, computed } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import type { FormInstance, UploadInstance, UploadProps, UploadUserFile } from 'element-plus'
import { confirmPayment } from '@/api/settlement'
import { uploadFile } from '@/utils/img'

// 定义 props
const props = defineProps({
  modelValue: {
    type: Boolean,
    default: false
  },
  settlementData: {
    type: Object,
    default: () => ({})
  },
  paymentByType: {
    type: Number
  }
})

// 定义 emits
const emit = defineEmits(['update:modelValue', 'success'])

// 表单相关
const formRef = ref<FormInstance>()
const uploadRef = ref<UploadInstance>()

// 表单数据
const formData = reactive({
  settlementOrder: '',
  settlementPeriod: '',
  companyName: '',
  paymentMethod: '',
  paymentAmount: 0,
  attachmentUrl: '',
})

// 文件列表
const fileList = ref<UploadUserFile[]>([])

// 上传相关配置
const uploadAction = '/api/common/upload' // 上传接口地址，需要根据实际情况调整
const uploadHeaders = {
  // 根据实际情况添加认证头信息
  // Authorization: 'Bearer ' + getToken()
}

// 加载状态
const loading = ref(false)

// 弹窗可见性
const dialogVisible = computed({
  get: () => props.modelValue,
  set: (val) => emit('update:modelValue', val)
})

// 表单验证规则
const rules = reactive({
  paymentMethod: [
    { required: true, message: '请选择结算收款方式', trigger: 'change' }
  ],
  paymentAmount: [
    { required: true, message: '请输入结算收款金额', trigger: 'blur' },
    { type: 'number', min: 0.01, message: '结算收款金额必须大于0', trigger: 'blur' }
  ],
  attachmentUrl: [
    { required: true, message: '请上传收款凭证', trigger: 'change' }
  ]
})

// 监听 settlementData 变化，更新表单数据
watch(() => props.settlementData, (newVal) => {
  if (newVal) {
    formData.settlementOrder = newVal.settlementOrder || ''
    formData.settlementPeriod = `${newVal.startTime || ''} 至 ${newVal.endTime || ''}`
    formData.companyName = newVal.companyName || ''
    formData.paymentAmount = newVal.payableAmount || 0
  }
}, { immediate: true })

// 文件上传前验证
const beforeUpload: UploadProps['beforeUpload'] = (file) => {
  const isValidType = ['application/pdf', 'image/jpeg', 'image/jpg', 'image/png'].includes(file.type)
  const isLt5M = file.size / 1024 / 1024 < 5

  if (!isValidType) {
    ElMessage.error('只能上传 PDF、JPG、JPEG、PNG 格式的文件!')
    return false
  }
  if (!isLt5M) {
    ElMessage.error('文件大小不能超过 5MB!')
    return false
  }
  return true
}

// 文件上传处理
const handleUpload = async (options: any) => {
  try {
    const res = await uploadFile(options)
    if (res.code === 1) {
      const { fullPath } = res
      formData.attachmentUrl = fullPath
      
      // 更新文件列表，用于显示
      fileList.value = [{
        name: options.file.name,
        url: fullPath,
        status: 'success'
      }]
      
      ElMessage.success('文件上传成功')
    } else {
      ElMessage.error(res.message || '文件上传失败')
    }
  } catch (error) {
    ElMessage.error('文件上传失败')
  }
}

// 文件移除处理
const handleRemove = () => {
  formData.attachmentUrl = ''
  fileList.value = []
}

// 文件超出限制处理
const handleExceed = () => {
  ElMessage.warning('只能上传一个文件，请先删除已上传的文件')
}

// 关闭弹窗
const handleClose = () => {
  ElMessageBox.confirm('确定要关闭弹窗吗？未保存的数据将会丢失', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(() => {
    resetForm()
    dialogVisible.value = false
  }).catch(() => {
    // 取消关闭
  })
}

// 重置表单
const resetForm = () => {
  formRef.value?.resetFields()
  fileList.value = []
  formData.attachmentUrl = ''
}

// 确认提交
const handleConfirm = async () => {
  if (!formRef.value) return
  
  await formRef.value.validate(async (valid) => {
    if (valid) {
      try {
        loading.value = true
        
        // 构造提交数据
        const submitData = {
          id: props.settlementData?.id,
          paymentAmount: formData.paymentAmount,
          paymentMethod: parseInt(formData.paymentMethod),
          paymentByType: 1, // 结算主体付款
          attachmentUrl: formData.attachmentUrl,
        }
        
        // 调用确认收款接口
        const res = await confirmPayment(submitData)
        if (res.m === 1 && res.d.bizCode == 1) {
          ElMessage.success('结算收款确认成功')
          emit('success')
          dialogVisible.value = false
          resetForm()
        } else {
          ElMessage.error(res.d.msg || '结算收款确认失败')
        }
      } catch (error) {
        ElMessage.error('结算收款确认失败')
      } finally {
        loading.value = false
      }
    }
  })
}
</script>

<style scoped>
.dialog-footer {
  display: flex;
  justify-content: flex-end;
}

.el-upload__tip {
  color: #909399;
  font-size: 12px;
  margin-top: 5px;
}
</style>