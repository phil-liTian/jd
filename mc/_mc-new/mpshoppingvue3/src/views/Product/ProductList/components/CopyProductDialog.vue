<template>
  <el-dialog v-model="proxyShow" title="商品复制" width="40%" @close="handleClose">
    <el-form label-width="140px">
      <div style="text-align: center; margin-top: 20px; margin-bottom: 40px">
        <el-radio-group v-model="copyType">
          <el-radio :label="2">复制到抖音商品列表</el-radio>
          <el-radio :label="1">复制到本商品列表</el-radio>
        </el-radio-group>
      </div>
    </el-form>
    <template #footer>
      <el-button type="primary" @click="handleSave">保存</el-button>
      <el-button @click="handleClose">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, computed } from 'vue'

interface Props {
  show: boolean
  productId: number
  shopId: number
}

interface Emits {
  (e: 'update:show', value: boolean): void
  (e: 'confirm', copyType: number): void
}

const props = withDefaults(defineProps<Props>(), {
  show: false,
  productId: 0,
  shopId: 0
})

const emit = defineEmits<Emits>()

const proxyShow = computed({
  get: () => props.show,
  set: (val) => emit('update:show', val)
})

const copyType = ref(1)

const handleSave = () => {
  emit('confirm', copyType.value)
  handleClose()
}

const handleClose = () => {
  emit('update:show', false)
}
</script>

<style scoped lang="scss"></style>