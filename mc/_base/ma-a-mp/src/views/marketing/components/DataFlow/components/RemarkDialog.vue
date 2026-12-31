<template>
  <el-dialog
    v-model="showDrawer"
    title="配置说明"
    width="600"
    :show-close="false"
    :before-close="handleCancel"
    :append-to-body="true"
    style="max-width: 90%"
  >
    <el-form :model="formData" label-width="auto">
      <el-form-item label="" prop="guremark">
        <el-input v-model="formData.guremark" type="textarea" :rows="10" :autosize="false" placeholder="200字以内" maxlength="200" show-word-limit />
      </el-form-item>
    </el-form>
    <template #footer>
      <span class="dialog-footer">
        <el-button round type="default" @click="handleCancel">取消</el-button>
        <el-button round type="primary" @click="handleConfirm">确定</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { useRoute } from 'vue-router'

interface Props {
  modelValue: boolean
  data: any
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: false,
  data: {},
})

const emit = defineEmits<{
  (e: 'confirm'): void
  (e: 'update:modelValue', data: boolean): void
}>()

const route = useRoute()

const formData = reactive({
  id: route.query.tempID || 0,
  guid: props.data.id,
  guremark: props.data.remark,
})

const showDrawer = ref(false)

watch(
  () => props.modelValue,
  (value) => {
    showDrawer.value = value
  },
  {
    immediate: true,
    deep: true,
  }
)

const handleCancel = () => {
  emit('update:modelValue', false)
}

const handleConfirm = async () => {
  const res: any = await savePlanTemplate({
    ...formData,
  })
  if (res.bizCode === 1) {
    ElMessage.success('保存成功')
    handleCancel()
    emit('confirm')
  } else {
    ElMessage.error(res?.msg || '保存失败')
  }
}
</script>

<style lang="scss" scoped></style>
