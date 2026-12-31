<!--
 * @Author: phil
 * @Date: 2025-05-29 11:29:05
-->
<template>
  <jt-dialog v-model:show="visible" width="400px" title="提示" @ok="handleMove">
    <jt-form v-model:value="formData" :form-items="formItems" :show-action-button-group="false" :form-config="{ labelPosition: 'top' }" />
  </jt-dialog>
</template>

<script setup>
import lostProperty from '@/api/lostProperty'
import { useMessage } from '@/hooks/web/useMessage'
const { ElMessage } = useMessage()
defineOptions({ name: 'CateMoveDialog' })
const props = defineProps({
  show: { type: Boolean, default: false },
  originId: { type: String, default: '' },
})

const emits = defineEmits(['remove'])
const visible = defineModel('show')
const formItems = computed(() => {
  return [
    {
      label: '当前分类下的订单迁移到',
      prop: 'targetId',
      type: 'select',
      options: cateList.value,
      componentProps: {
        emitKeys: ['targetName'],
      },
    },
  ]
})

watch(
  () => props.show,
  (val) => {
    val && getCateList()
  }
)

const formData = reactive({ targetId: '' })
const cateList = ref([])

const getCateList = async () => {
  const res = await lostProperty.requestGetLostPropertyList({ usePage: false, classifyStatus: '1' })

  cateList.value = res?.data?.reduce((prev, cur) => {
    if (cur.id !== props.originId) {
      prev.push({ label: cur.name, value: cur.id, targetName: cur.name, targetId: cur.id })
    }
    return prev
  }, [])
}

const handleMove = () => {
  if (!formData.targetId) {
    ElMessage.warning('请选择迁移分类')
    return
  }
  emits('remove', formData)
}
</script>

<style scoped lang="scss"></style>
