<template>
  <el-dialog v-model="proxyShow" title="更新排序" width="40%" @close="handleClose">
    <el-form :model="formData" label-width="140px">
      <el-form-item label="排序" required>
        <el-input-number v-model="formData.value.rank" :min="0" :max="999999" />
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button type="primary" @click="handleSave">保存</el-button>
      <el-button @click="handleClose">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, computed, watch } from 'vue'
import { ElMessage } from 'element-plus'
import type { UpdateRankRequest } from '../etypes'

interface Props {
  productId: number
  shopId: number
  mallId: number
  rank: number
}

interface Props {
  show: boolean
  productId: number
  rank: number
  shopId: number
  mallId: number
}

interface Emits {
  (e: 'update:show', value: boolean): void
  (e: 'save', data: UpdateRankRequest): void
}

const props = withDefaults(defineProps<Props>(), {
  show: false,
  productId: 0,
  rank: 0,
  shopId: 0,
  mallId: 0
})

const emit = defineEmits<Emits>()

const proxyShow = computed({
  get: () => props.show,
  set: (val) => emit('update:show', val)
})

const formData = ref({
  rank: 0
})

watch(
  () => props.show,
  (val) => {
    if (val) {
      formData.value.rank = props.rank
    }
  }
)

const handleSave = () => {
  if (formData.value.rank === null || formData.value.rank === undefined) {
    ElMessage.warning('请输入排序')
    return
  }
  
  emit('save', {
    productId: props.productId,
    shopId: props.shopId,
    mallId: props.mallId,
    rank: formData.value.rank
  })
}

const handleClose = () => {
  emit('update:show', false)
}
</script>

<style scoped lang="scss"></style>