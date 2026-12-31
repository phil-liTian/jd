<template>
  <el-dialog
    v-model="dialogVisible"
    :title="isEdit ? '编辑' : '添加'"
    width="40%"
    :close-on-click-modal="false"
    @close="handleClose"
  >
    <el-form ref="formRef" :model="form" :rules="rules" label-width="120px">
      <el-form-item label="寄存方式名称" prop="Name">
        <el-input
          v-model="form.Name"
          placeholder="请输入名称，限8个字"
          maxlength="8"
          show-word-limit
        />
      </el-form-item>

      <el-form-item label="酒窖简介" prop="Intro">
        <mc-editor
          v-model="form.Intro"
          :height="200"
          placeholder="请输入酒窖简介"
        />
      </el-form-item>

      <el-form-item label="酒窖说明" prop="Desc">
        <el-input
          v-model="form.Desc"
          type="textarea"
          :rows="3"
          placeholder="请输入酒窖说明"
        />
      </el-form-item>

      <el-form-item label="示意图" prop="Photo">
        <mc-cropper
          v-model="form.Photo"
          :width="400"
          :height="400"
          :max-size="2"
          accept="png,jpeg,jpg"
          tips="请上传400x400,2M以内的图片"
        />
      </el-form-item>

      <el-form-item>
        <el-col :span="24">
          <el-text type="info" style="font-size: 12px">
            建议尺寸：400*400 像素，最多可上传1张
          </el-text>
        </el-col>
      </el-form-item>

      <el-form-item label="每瓶酒寄存服务费" prop="UnitFee">
        <el-input
          v-model="form.UnitFee"
          placeholder="请输入服务费"
          style="width: 200px"
        >
          <template #append>元/年</template>
        </el-input>
      </el-form-item>

      <el-form-item label="免费储存时长">
        <el-input
          v-model="form.FreeDuration"
          placeholder="请输入免费时长"
          style="width: 200px"
        >
          <template #append>个月</template>
        </el-input>
      </el-form-item>
    </el-form>

    <template #footer>
      <el-button @click="handleClose">取消</el-button>
      <el-button type="primary" @click="handleConfirm" :loading="loading">
        确定
      </el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, watch } from 'vue'
import { ElMessage } from 'element-plus'
import type { DepositItem } from '../etypes'

interface Props {
  modelValue: boolean
  item?: DepositItem
}

interface Emits {
  (e: 'update:modelValue', value: boolean): void
  (e: 'confirm', value: DepositItem): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

const formRef = ref()
const loading = ref(false)
const isEdit = ref(false)

const form = reactive<DepositItem>({
  UniqueID: '',
  Name: '',
  Intro: '',
  Desc: '',
  Photo: '',
  PhotoWidth: 75,
  PhotoHeight: 19,
  UnitFee: '',
  FreeDuration: '',
  Sort: 0,
  Type: 1
})

const rules = {
  Name: [
    { required: true, message: '名称不能为空', trigger: 'blur' }
  ],
  Intro: [
    { required: true, message: '酒窖简介不能为空', trigger: 'blur' }
  ],
  Desc: [
    { required: true, message: '酒窖说明不能为空', trigger: 'blur' }
  ],
  Photo: [
    { required: true, message: '请上传图片', trigger: 'change' }
  ],
  UnitFee: [
    { required: true, message: '请输入酒寄存服务费', trigger: 'blur' }
  ]
}

const dialogVisible = ref(false)

watch(() => props.modelValue, (val) => {
  dialogVisible.value = val
})

watch(dialogVisible, (val) => {
  emit('update:modelValue', val)
})

watch(() => props.item, (val) => {
  if (val) {
    isEdit.value = true
    Object.assign(form, {
      UniqueID: val.UniqueID || '',
      Name: val.Name || '',
      Intro: val.Intro || '',
      Desc: val.Desc || '',
      Photo: val.Photo || '',
      PhotoWidth: val.PhotoWidth || 75,
      PhotoHeight: val.PhotoHeight || 19,
      UnitFee: val.UnitFee || '',
      FreeDuration: val.FreeDuration || '',
      Sort: val.Sort || 0,
      Type: val.Type || 1
    })
  } else {
    isEdit.value = false
    resetForm()
  }
}, { immediate: true })

const resetForm = () => {
  Object.assign(form, {
    UniqueID: '',
    Name: '',
    Intro: '',
    Desc: '',
    Photo: '',
    PhotoWidth: 75,
    PhotoHeight: 19,
    UnitFee: '',
    FreeDuration: '',
    Sort: 0,
    Type: 1
  })
  formRef.value?.clearValidate()
}

const handleClose = () => {
  dialogVisible.value = false
  resetForm()
}

const handleConfirm = async () => {
  try {
    await formRef.value.validate()
    emit('confirm', { ...form })
    handleClose()
  } catch (error) {
    console.error('表单验证失败:', error)
  }
}
</script>