<!--
 * @Author: phil
 * @Date: 2025-05-29 11:29:05
-->
<template>
  <jt-dialog v-model:show="visible" width="500px" class="cate-add-dialog" :title="`${cartData.id ? '编辑' : '新增'}分类`" @ok="handleSubmit">
    <jt-form v-model:value="cateData" :form-items="addFormItems" ref="formRef" :show-action-button-group="false" />
  </jt-dialog>
</template>

<script setup>
import {ref} from 'vue'
import { addFormItems } from './data.config'
import { useMessage } from '@/hooks/web/useMessage'
import lostRequest from '@/api/lostProperty'
const formRef = ref()

const props = defineProps({
  show: {
    type: Boolean,
    default: false,
  },
  cartData: {
    type: Object,
    default: () => ({}),
  },
})
const { ElMessage } = useMessage()
const emit = defineEmits(['update:show', 'getData'])
const visible = defineModel('show')
const cateData = reactive({
  name: '',
  weight: 0,
  id: 0,
})

watch(
  () => props.cartData,
  (val) => {
    if (val?.id) {
      Object.keys(val).forEach((key) => {
        cateData[key] = val[key]
      })
    } else {
      cateData.name = ''
      cateData.weight = 0
      cateData.id = 0
    }
  },
  {
    immediate: true,
  }
)

const handleSubmit = async () => {
  await formRef.value.submit()
  await lostRequest.requestPostSaveCateManagement(cateData)
  ElMessage.success(`${!cateData.id ? '新增' : '编辑'}成功`)
  visible.value = false
  emit('getData')
}
</script>

<style scoped lang="scss">
.cate-add-dialog {
  .jt-form {
    padding: 20px 60px;
  }
}
</style>
