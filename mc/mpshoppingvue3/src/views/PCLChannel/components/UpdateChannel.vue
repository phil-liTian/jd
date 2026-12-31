<template>
  <el-form ref="formRef" :model="formData" label-width="120px" :rules="rules">
    <el-form-item label="渠道名称：" prop="Name">
      <el-input v-model="formData.Name" placeholder="请输入渠道名称" style="width: 400px" :disabled="formData.ID > 0" />
    </el-form-item>

    <el-form-item label="公司编码：" prop="CompanyCode">
      <el-input v-model="formData.CompanyCode" placeholder="请输入公司编码" style="width: 400px" :disabled="formData.ID > 0" />
    </el-form-item>

    <el-form-item label="运费模板：">
      <el-select v-model="formData.DeliverTemplateID" placeholder="请选择运费模板" style="width: 400px" filterable>
        <el-option label="请选择" value="" />
        <el-option v-for="item in deliverTemplates" :key="item.ID" :label="item.Name" :value="item.ID" />
      </el-select>
    </el-form-item>

    <el-form-item label="来源类型：">
      <el-radio-group v-model="formData.SourceType">
        <el-radio :label="1">自有</el-radio>
        <el-radio :label="2">美团</el-radio>
        <el-radio :label="3">京东</el-radio>
        <el-radio :label="4">程趣</el-radio>
        <el-radio :label="5">拼多多</el-radio>
        <el-radio :label="6">抖音</el-radio>
        <el-radio :label="7">自有（跨境）</el-radio>
        <el-radio :label="8">自有（普通）</el-radio>
      </el-radio-group>
    </el-form-item>

    <el-form-item label="跨境交易配置：" v-if="formData.SourceType === 7 || formData.SourceType === 8">
      <el-switch v-model="formData.IsCrossBorderTran" />
      <el-col><el-text type="info">跨境交易配置（仅当来源类型为跨境时显示）</el-text></el-col>
    </el-form-item>

    <el-form-item label="备注：" prop="Comment">
      <el-input v-model="formData.Comment" type="textarea" :rows="3" placeholder="请输入备注" style="width: 400px" maxlength="200" show-word-limit />
      <el-col><el-text type="info">最多200字</el-text></el-col>
    </el-form-item>

    <el-form-item>
      <el-button type="primary" @click="handleSubmit" :loading="submitting">提交</el-button>
      <el-button @click="handleCancel">取消</el-button>
    </el-form-item>
  </el-form>
</template>

<script lang="ts" setup>
import { ref, reactive } from 'vue'
import { ElMessage } from 'element-plus'
import { addUpdateChannelAPI, getDeliverTemplatesAPI } from '../api'
import type { ChannelEditRequest, DeliverTemplate } from '../etypes'

const emit = defineEmits<{
  saved: []
  cancel: []
}>()

const props = defineProps<{
  channelData: ChannelEditRequest
}>()

const formRef = ref()
const submitting = ref(false)

const formData = reactive<ChannelEditRequest>({
  Name: '',
  CompanyCode: '',
  DeliverTemplateID: '',
  SourceType: 1,
  IsCrossBorderTran: false,
  Comment: '',
})

const deliverTemplates = ref<DeliverTemplate[]>([])

const rules = {
  Name: [{ required: true, message: '请输入渠道名称', trigger: 'blur' }],
  CompanyCode: [{ required: true, message: '请输入公司编码', trigger: 'blur' }],
  DeliverTemplateID: [{ required: true, message: '请选择运费模板', trigger: 'change' }],
}

const loadDeliverTemplates = async () => {
  try {
    const result: any = await getDeliverTemplatesAPI({
      sourceType: formData.SourceType,
    })
    if (result.Code === 1) {
      deliverTemplates.value = result.Data || []
    } else {
      ElMessage.error(result.Message || '获取运费模板失败')
    }
  } catch (error: any) {
    console.error('加载运费模板失败:', error)
  }
}

const handleSubmit = async () => {
  if (!formRef.value) return

  try {
    const valid = await formRef.value.validate()
    if (!valid) return

    submitting.value = true

    const data = {
      ...formData,
      Comment: formData.Comment?.trim() || '',
    }

    const result: any = await addUpdateChannelAPI(data)

    if (result.Code === 1) {
      ElMessage.success('保存成功')
      emit('saved')
    } else {
      ElMessage.error(result.Message || '保存失败')
    }
  } catch (error: any) {
    console.error('提交异常:', error)
    ElMessage.error('提交异常')
  } finally {
    submitting.value = false
  }
}

const handleCancel = () => {
  emit('cancel')
}

if (props.channelData) {
  Object.assign(formData, props.channelData)
  if (formData.SourceType === 7 || formData.SourceType === 8) {
    loadDeliverTemplates()
  }
}
</script>
