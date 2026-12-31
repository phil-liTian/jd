<template>
  <el-dialog
    v-model="dialogVisible"
    :title="formData.id ? '编辑高速公路' : '新增高速公路'"
    width="50%"
    @close="handleClose"
  >
    <el-form
      ref="formRef"
      :model="formData"
      label-width="120px"
    >
      <formItemComponent
        v-for="item in formItems"
        :key="item.key"
        v-model="formData[item.key]"
        :label="item.label"
        :type="item.type"
        :placeholder="item.placeholder"
        :rules="item.rules"
        :prop="item.key"
        v-bind="getAdditionalProps(item)"
      />
    </el-form>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="handleClose">取消</el-button>
        <el-button
          type="primary"
          @click="handleSubmit"
        >确定</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive } from 'vue'
import { ElMessage, type FormInstance } from 'element-plus'
import { createSaveHighway } from '@/api/highway'
import type { HighwayInfoDTO, CreateSaveHighwayRequest } from '@/api/types/highway'
import { FormItemType, type FormItem } from '@/components/formItem/types'
import { createFormItemWithDefaultRules, getAdditionalProps } from '@/components/formItem/utils'
import formItemComponent from '@/components/formItem/index.vue'
const emit = defineEmits<{
  (e: 'refresh'): void
}>()
const dialogVisible = ref(false)
const formRef = ref<FormInstance>()

const formData = reactive<Partial<CreateSaveHighwayRequest>>({
  highWayCode: '',
  highWaySimpleName: '',
  highwayClassification: 1,
  id: undefined,
})

const formItems = ref<FormItem[]>([
  createFormItemWithDefaultRules({
    label: '高速编号',
    key: 'highWayCode',
    type: FormItemType.Input,
    placeholder: '请输入高速编号，如: G42',
  }),
  createFormItemWithDefaultRules({
    label: '高速公路名称',
    key: 'highWaySimpleName',
    type: FormItemType.Input,
    placeholder: '请输入高速公路名称，如：沪蓉高速',
  }),
  createFormItemWithDefaultRules({
    label: '公路等级',
    key: 'highwayClassification',
    type: FormItemType.Radio,
    placeholder: '请选择公路等级',
    options: [
      { label: '国家级（G）', value: 1 },
      { label: '省道（S）', value: 2 },
    ],
  }),
])

const openDialog = (data?: HighwayInfoDTO) => {
  dialogVisible.value = true
  if (data) {
    const { highWayCode, highWaySimpleName, highwayClassification: areaType, id } = data
    Object.assign(formData, {
      highWayCode,
      highWaySimpleName,
      areaType,
      id,
    })
  } else {
    initForm()
  }
}
const initForm = () => {
  formRef.value?.resetFields()
  Object.keys(formData).forEach((key) => {
    if (Array.isArray(formData[key])) {
      formData[key] = []
    } else {
      formData[key] = ''
    }
  })
  formRef.value?.resetFields()
}

const handleClose = () => {
  dialogVisible.value = false
}

const handleSubmit = () => {
  if (!formRef.value) {
    return
  }
  formRef.value.validate((valid, fields) => {
    if (valid) {
      const { highWayCode, highWaySimpleName, highwayClassification, id } = formData
      createSaveHighway({ highWayCode, highWaySimpleName, highwayClassification, id })
        .then(() => {
          ElMessage.success(formData.id ? '编辑成功' : '新增成功')
          emit('refresh')
          handleClose()
        })
        .catch((error) => {
          ElMessage.error(error.d.msg || '操作失败')
        })
    } else {
      console.log('验证失败', fields)
    }
  })
}

defineExpose({
  openDialog,
})
</script>

<style scoped>
.dialog-footer {
  display: flex;
  justify-content: flex-end;
}
</style>
