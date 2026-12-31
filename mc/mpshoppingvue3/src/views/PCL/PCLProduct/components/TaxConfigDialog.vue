<template>
  <el-dialog v-model="showProxy" title="税率配置" width="40%">
    <el-form :model="form" label-width="120px">
      <el-form-item label="商品分类编码：">
        <el-input v-model="form.TaxCategoryCode" placeholder="" />
      </el-form-item>
      <el-form-item label="税率：">
        <el-input-number v-model="form.Tax" :min="0" :max="100" :precision="2" />
        <span style="margin-left: 8px">%</span>
      </el-form-item>
      <el-form-item label="增值税税率：">
        <el-input-number v-model="form.VATTax" :min="0" :max="100" :precision="2" />
        <span style="margin-left: 8px">%</span>
        <div style="margin-top: 8px">
          <el-text type="info">线上增值税开票目前仅支持诺诺平台，其他平台仅支持线下开票</el-text>
        </div>
      </el-form-item>
      <el-form-item label="">
        <el-checkbox v-model="form.BanTax">本产品暂不支持开票</el-checkbox>
        <div style="margin-top: 8px">
          <el-text type="info">（遇特殊原因无法开票时请勾选）</el-text>
        </div>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="showProxy = false">取消</el-button>
      <el-button type="primary" :loading="saving" @click="handleSave">保存</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive, watch } from 'vue'
import { ElMessage } from 'element-plus'
import store from '@/store'
import { saveTaxAPI } from '../api'

const props = defineProps<{
  show: boolean
  productId: number
  taxData?: {
    Tax: number
    VATTax: number
    TaxCategoryCode: string
    BanTax: boolean
  } | null
}>()

const emit = defineEmits<{
  (e: 'update:show', val: boolean): void
  (e: 'success'): void
}>()

const showProxy = useVModel(props, 'show', emit)
const saving = ref(false)

const form = reactive({
  TaxCategoryCode: '',
  Tax: 0,
  VATTax: 0,
  BanTax: false
})

watch(showProxy, (val) => {
  if (val) {
    form.Tax = props.taxData?.Tax ?? 0
    form.TaxCategoryCode = props.taxData?.TaxCategoryCode ?? ''
    form.VATTax = props.taxData?.VATTax ?? 0
    form.BanTax = props.taxData?.BanTax ?? false
  }
})

const handleSave = async () => {
  if (!form.BanTax && !form.TaxCategoryCode) {
    ElMessage.warning('商品分类编码必填')
    return
  }
  saving.value = true
  try {
    const result = await saveTaxAPI({
      productId: props.productId,
      tax: form.Tax,
      taxCategoryCode: form.TaxCategoryCode,
      banTax: form.BanTax,
      vatTax: form.VATTax,
      shopID: 0,
      mallId: store.getters.mallId
    }) as any
    if (result?.Code === 1) {
      ElMessage.success('保存成功')
      showProxy.value = false
      emit('success')
    } else {
      ElMessage.error(result?.Message || '保存失败')
    }
  } catch (error) {
    console.error('保存税率失败:', error)
    ElMessage.error('保存税率失败')
  } finally {
    saving.value = false
  }
}
</script>