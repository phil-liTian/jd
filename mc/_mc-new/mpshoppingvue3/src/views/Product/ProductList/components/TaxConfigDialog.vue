<template>
  <el-dialog v-model="proxyShow" title="税率配置" width="40%" @close="handleClose">
    <el-form :model="formData" label-width="140px">
      <el-form-item label="商品分类编码" required>
        <el-input v-model="formData.taxCategoryCode" placeholder="请输入商品分类编码" />
      </el-form-item>
      <el-form-item label="商品编码">
        <el-input v-model="formData.taxProductCode" placeholder="请输入商品编码，不填则以商品SKU编码为准" />
        <el-col>
          <el-text type="info">请填写商品编码，不填则以商品SKU编码为准</el-text>
        </el-col>
      </el-form-item>
      <el-form-item label="税率" required>
        <el-input-number v-model="formData.tax" :min="0" :max="100" :precision="2" />
        <span style="margin-left: 10px">%</span>
      </el-form-item>
      <el-form-item label="增值税税率">
        <el-input-number v-model="formData.vatTax" :min="0" :max="100" :precision="2" />
        <span style="margin-left: 10px">%</span>
        <el-col>
          <el-text type="info">线上增值税开票目前仅支持诺诺平台，其他平台仅支持线下开票</el-text>
        </el-col>
      </el-form-item>
      <el-form-item label-width="140px">
        <el-checkbox v-model="formData.banTax">本产品暂不支持开票</el-checkbox>
        <el-col>
          <el-text type="info">遇特殊原因无法开票时请勾选</el-text>
        </el-col>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button type="primary" @click="handleSave">保存</el-button>
      <el-button @click="handleClose">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, watch, computed } from 'vue'
import type { TaxConfig } from '../etypes'

interface Props {
  show: boolean
  taxConfig: TaxConfig
}

interface Emits {
  (e: 'update:show', value: boolean): void
  (e: 'save', data: any): void
}

const props = withDefaults(defineProps<Props>(), {
  show: false,
  taxConfig: () => ({
    tax: 0,
    taxCode: '',
    pCode: '',
    vatTax: 0,
    banTax: false
  })
})

const emit = defineEmits<Emits>()

const proxyShow = computed({
  get: () => props.show,
  set: (val) => emit('update:show', val)
})

const formData = ref({
  taxCategoryCode: '',
  taxProductCode: '',
  tax: 0,
  vatTax: 0,
  banTax: false
})

watch(
  () => props.show,
  (val) => {
    if (val) {
      formData.value = {
        taxCategoryCode: props.taxConfig.taxCode || '',
        taxProductCode: props.taxConfig.pCode || '',
        tax: props.taxConfig.tax || 0,
        vatTax: props.taxConfig.vatTax || 0,
        banTax: props.taxConfig.banTax || false
      }
    }
  }
)

const handleSave = () => {
  if (!formData.value.tax || !formData.value.taxCategoryCode) {
    ElMessage.warning('税率与商品分类编码必填')
    return
  }
  emit('save', {
    tax: formData.value.tax,
    taxCategoryCode: formData.value.taxCategoryCode,
    taxProductCode: formData.value.taxProductCode,
    banTax: formData.value.banTax,
    vatTax: formData.value.vatTax
  })
}

const handleClose = () => {
  emit('update:show', false)
}
</script>

<style scoped lang="scss"></style>