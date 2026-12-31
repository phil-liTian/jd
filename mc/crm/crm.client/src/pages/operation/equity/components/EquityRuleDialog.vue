<template>
  <el-dialog :title="title" :model-value="visible" width="620px" :close-on-click-modal="false" @close="handleClose">
    <el-form ref="formRef" :model="ruleForm" :rules="rules" label-width="120px">
      <el-form-item label="规则名称" prop="name">
        <el-input v-model="ruleForm.name" placeholder="请输入规则名称" />
      </el-form-item>

      <el-form-item label="触发条件" prop="trigger">
        <el-input v-model="ruleForm.trigger" placeholder="如：消费即送 / 定时 / 积分兑换等" />
      </el-form-item>

      <el-form-item label="发放资源" prop="resource">
        <el-input v-model="ruleForm.resource" placeholder="如：积分 / 券 / 等级体验卡" />
      </el-form-item>

      <el-form-item label="发放数量">
        <el-input-number v-model="ruleForm.count" :min="1" :max="9999" />
        <span class="unit-text">张/份</span>
      </el-form-item>

      <el-form-item label="生效时间" prop="startTime">
        <el-date-picker v-model="ruleForm.startTime" type="datetime" placeholder="选择生效时间" format="YYYY-MM-DD HH:mm:ss" value-format="YYYY-MM-DD HH:mm:ss" class="wd-240" />
      </el-form-item>

      <el-form-item label="失效时间" prop="endTime">
        <el-date-picker v-model="ruleForm.endTime" type="datetime" placeholder="选择失效时间，永久可留空或输入“永久”" format="YYYY-MM-DD HH:mm:ss" value-format="YYYY-MM-DD HH:mm:ss" class="wd-240" />
      </el-form-item>

      <el-form-item label="规则状态" prop="status">
        <el-select v-model="ruleForm.status" placeholder="请选择规则状态" class="wd-180">
          <el-option label="待发布" value="pending"></el-option>
          <el-option label="运行中" value="running"></el-option>
          <el-option label="已终止" value="stopped"></el-option>
        </el-select>
      </el-form-item>

      <el-form-item label="备注">
        <el-input v-model="ruleForm.desc" type="textarea" :rows="3" placeholder="可填写适用说明或补充描述" />
      </el-form-item>
    </el-form>

    <template #footer>
      <el-button @click="handleClose">取消</el-button>
      <el-button type="primary" @click="handleSave">确定</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import type { FormInstance, FormRules } from 'element-plus'

type RuleStatus = 'pending' | 'running' | 'stopped'

interface RuleItem {
  id: string
  name: string
  trigger: string
  resource: string
  startTime: string
  endTime: string
  status: RuleStatus
  count?: number
  desc?: string
}

const props = defineProps<{
  visible: boolean
  title: string
  ruleForm: RuleItem
  rules: FormRules<RuleItem>
}>()

const emit = defineEmits<{
  (e: 'update:visible', value: boolean): void
  (e: 'save'): void
}>()

const formRef = ref<FormInstance>()

const handleClose = () => {
  emit('update:visible', false)
}

const handleSave = async () => {
  if (!formRef.value) {
    emit('save')
    return
  }
  await formRef.value.validate()
  emit('save')
}

defineExpose({
  validate: () => formRef.value?.validate()
})
</script>

<style scoped>
.wd-240 {
  width: 240px;
}

.wd-180 {
  width: 180px;
}

.unit-text {
  margin-left: 8px;
  color: #606266;
}
</style>
