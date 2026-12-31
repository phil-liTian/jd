<template>
  <el-dialog
    v-model="dialogVisible"
    :title="formData.id === 0 ? '商品服务标签创建' : '商品服务标签编辑'"
    width="40%"
    :before-close="handleClose"
  >
    <el-form ref="formRef" :model="formData" :rules="rules" label-width="150px">
      <el-form-item label="商品服务标签名称" prop="name">
        <el-input
          v-model="formData.name"
          maxlength="15"
          placeholder="请输入商品服务标签名称"
          style="width: 400px"
          clearable
        />
      </el-form-item>
      <el-form-item label="排序" prop="sort">
        <el-input-number
          v-model="formData.sort"
          :min="0"
          :max="999999"
          style="width: 400px"
          placeholder="请输入排序"
        />
      </el-form-item>
      <el-form-item label="商品服务标签说明" prop="desc">
        <el-input
          v-model="formData.desc"
          type="textarea"
          :rows="5"
          maxlength="100"
          placeholder="请输入商品服务标签说明"
          style="width: 400px"
          clearable
        />
        <el-col>
          <el-text type="info">限制100个字</el-text>
        </el-col>
      </el-form-item>
      <el-form-item label="适用范围" prop="labelScope">
        <el-radio-group v-model="formData.labelScope">
          <el-radio :value="1">全场通用</el-radio>
          <el-radio :value="2">商场自营商户通用</el-radio>
          <el-radio :value="3">不通用</el-radio>
        </el-radio-group>
        <div style="margin-top: 10px; line-height: 1.8">
          <el-text type="info" style="font-size: 12px">
            全场通用：商场所有店铺均默认选中此标签
          </el-text>
          <br />
          <el-text type="info" style="font-size: 12px">
            商场自营商户通用：仅限商场自营商户默认选中此标签
          </el-text>
          <br />
          <el-text type="info" style="font-size: 12px">
            不通用：由商户自行决定是否选择此标签
          </el-text>
        </div>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button type="primary" @click="handleSave">保存</el-button>
      <el-button @click="handleClose">取消</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { saveServiceLabelAPI } from '../api'
import type { LabelFormData } from '../etypes'

interface Props {
  visible: boolean
  formData: LabelFormData
}

interface Emits {
  (e: 'update:visible', value: boolean): void
  (e: 'success'): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

const dialogVisible = ref(false)
const formRef = ref()
const rules = {
  name: [{ required: true, message: '请输入商品服务标签名称', trigger: 'blur' }],
  desc: [{ required: true, message: '请输入商品服务标签说明', trigger: 'blur' }]
}

// 监听 visible 变化
watch(
  () => props.visible,
  (val) => {
    dialogVisible.value = val
  }
)

// 监听 dialogVisible 变化
watch(dialogVisible, (val) => {
  emit('update:visible', val)
})

// 关闭弹窗
const handleClose = () => {
  dialogVisible.value = false
  formRef.value?.resetFields()
}

// 保存
const handleSave = async () => {
  await formRef.value?.validate(async (valid) => {
    if (valid) {
      try {
        const result = await saveServiceLabelAPI({
          Id: props.formData.id,
          Name: props.formData.name,
          Desc: props.formData.desc,
          LabelScope: props.formData.labelScope,
          Sort: props.formData.sort,
          MallID: props.formData.mallId,
          Type: 2 // Service_Product = 2
        }) as any
        if (result?.Code === 1) {
          ElMessage.success('操作成功')
          handleClose()
          emit('success')
        } else {
          ElMessage.error(result?.Message || '操作失败')
        }
      } catch (error) {
        ElMessage.error('操作失败')
        console.error(error)
      }
    }
  })
}
</script>

<style scoped lang="scss">
</style>