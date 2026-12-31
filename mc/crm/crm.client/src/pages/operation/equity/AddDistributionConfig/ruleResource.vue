<template>
  <div class="rule-resource">
    <div class="header">
      <h3>资源发放设置</h3>
      <div class="type-select">
        <span class="label">选择发放资源类型</span>
        <el-select v-model="ruleForm.resourceType" class="type-dropdown" placeholder="请选择">
          <el-option v-for="item in resourceTypeOptions" :key="item.value" :label="item.label" :value="item.value" />
        </el-select>
      </div>
    </div>

    <el-card shadow="never" class="resource-card">
      <div class="card-title">积分发放设置</div>
      <el-form ref="formRef" :model="ruleForm" :rules="rules" label-width="120px" class="resource-form">
        <el-form-item label="发放积分值" prop="pointValue">
          <el-input v-model="ruleForm.pointValue" type="number" placeholder="请输入发放积分值" />
        </el-form-item>

        <el-form-item label="积分失效时间" prop="expireType">
          <el-radio-group v-model="ruleForm.expireType">
            <el-radio label="default">按默认规则</el-radio>
            <el-radio label="relative">相对时间过期</el-radio>
            <el-radio label="fixed">固定时间过期</el-radio>
            <el-radio label="forever">永久有效</el-radio>
          </el-radio-group>
        </el-form-item>

        <el-form-item v-if="ruleForm.expireType === 'relative'" label="相对时间过期" prop="relativeDays">
          <dateTime :propItem="ruleForm.relativeTimeData" :config="{ timeType: 'relative', placeholder: '请选择相对时间', isPassTimeSelect: false }" @change-time="onRelativeExpireChange" />
        </el-form-item>

        <el-form-item v-if="ruleForm.expireType === 'fixed'" label="固定失效时间" prop="fixedExpireTime">
          <dateTime :propItem="ruleForm.fixedExpireTime" :config="{ timeType: 'absolute', placeholder: '请选择失效时间', isPassTimeSelect: false }" @change-time="onFixedExpireChange" />
        </el-form-item>
      </el-form>
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { reactive, ref, watch, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
// @ts-ignore
import dateTime from '@/components/dateTime/index.vue'

const props = defineProps<{
  propInfo?: {
    resourceType?: string
    grantResourceType?: number | string
    grantPointResourceDsl?: {
      pointValue?: number
      vecExpireTimeDsl?: {
        mode?: string
        type?: number
        defines?: Array<Array<{ unit?: string; unitValue?: number; value?: string; specifyTime?: string }>>
        values?: string[]
      }
    }
    expireType?: 'default' | 'relative' | 'fixed' | 'forever'
    relativeDays?: number | string
    fixedExpireTime?: string
  }
}>()

const formRef = ref<FormInstance>()

const resourceTypeOptions = [{ label: '积分', value: 'point' }]

const ruleForm = reactive({
  resourceType: 'point',
  pointValue: '',
  expireType: 'default' as 'default' | 'relative' | 'fixed' | 'forever',
  relativeDays: '',
  fixedExpireTime: '',
  relativeTimeData: null as any
})

const rules: FormRules = {}

const resetSubFields = (type: string) => {
  if (type !== 'relative') {
    ruleForm.relativeDays = ''
    ruleForm.relativeTimeData = null
  }
  if (type !== 'fixed') {
    ruleForm.fixedExpireTime = ''
  }
}

const onFixedExpireChange = (value: string) => {
  ruleForm.fixedExpireTime = value
}

const onRelativeExpireChange = (value: any) => {
  // value是完整的defines结构
  if (value && Array.isArray(value) && value.length > 0) {
    const define = value[0][0]
    if (define && define.unitValue !== undefined && define.unitValue !== null) {
      ruleForm.relativeDays = String(define.unitValue)
    } else {
      ruleForm.relativeDays = ''
    }
    ruleForm.relativeTimeData = {
      mode: 2,
      type: 1,
      defines: value
    }
  }
}

watch(
  () => ruleForm.expireType,
  (val) => {
    resetSubFields(val)
  }
)

// 监听propInfo变化，及时更新表单数据
watch(
  () => props.propInfo,
  (newPropInfo) => {
    if (newPropInfo) {
      const { grantResourceType, grantPointResourceDsl } = newPropInfo
      if (grantResourceType !== undefined && grantResourceType !== null) {
        ruleForm.resourceType = String(grantResourceType)
      }
      if (grantPointResourceDsl) {
        if (grantPointResourceDsl.pointValue !== undefined) {
          ruleForm.pointValue = String(grantPointResourceDsl.pointValue)
        }
        if (grantPointResourceDsl.vecExpireTimeDsl) {
          const { mode, defines, values } = grantPointResourceDsl.vecExpireTimeDsl
          if (Number(mode) === 2 && defines && defines.length && defines[0]?.length) {
            const def = defines[0][0]
            if (def && def.unitValue !== undefined && def.unitValue !== null) {
              ruleForm.relativeDays = String(def.unitValue)
            } else {
              ruleForm.relativeDays = ''
            }
            // 保存完整的相对时间数据结构给dateTime组件使用
            ruleForm.relativeTimeData = {
              mode: 2,
              type: 1,
              defines: defines
            }
            ruleForm.expireType = 'relative'
          } else if (Number(mode) === 3 && values && values.length) {
            ruleForm.fixedExpireTime = String(values[0] || '')
            ruleForm.expireType = 'fixed'
          } else {
            ruleForm.expireType = 'default'
          }
        }
      }
    }
  },
  { deep: true, immediate: true }
)

const exportParam = async () => {
  const form = formRef.value
  if (!form) return
  const valid = await form.validate().catch(() => false)

  // 发放积分值必须为大于 0 的数值，0 发放无意义、负值等于倒扣用户积分（2026-09-15 横查）
  const pointValue = Number(ruleForm.pointValue)
  if (!pointValue || pointValue <= 0) {
    ElMessage.error('发放积分值必须为大于 0 的数值！')
    return
  }

  let vecExpireTimeDsl
  if (ruleForm.expireType === 'relative') {
    // 如果relativeTimeData存在且有数据，使用它；否则创建默认结构
    if (ruleForm.relativeTimeData && ruleForm.relativeTimeData.defines) {
      vecExpireTimeDsl = ruleForm.relativeTimeData
    } else if (ruleForm.relativeDays) {
      vecExpireTimeDsl = {
        mode: 2,
        type: 1,
        defines: [[{ unit: 'Day', unitValue: Number(ruleForm.relativeDays) }]]
      }
    }
  } else if (ruleForm.expireType === 'fixed') {
    vecExpireTimeDsl = {
      mode: 3,
      type: 1,
      values: [ruleForm.fixedExpireTime]
    }
  }

  return {
    grantResourceType: ruleForm.resourceType,
    grantPointResourceDsl: {
      pointValue,
      ...(vecExpireTimeDsl ? { vecExpireTimeDsl } : {})
    }
  }
}

onMounted(() => {
  // 初始数据已通过watch处理
})

defineExpose({
  exportParam
})
</script>

<style scoped lang="scss">
.rule-resource {
  .header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 16px;

    .title {
      display: flex;
      align-items: center;
      font-size: 18px;
      font-weight: 600;
      color: #1f2b46;

      .title-dot {
        width: 4px;
        height: 18px;
        background: #4f8cf7;
        border-radius: 2px;
        margin-right: 8px;
      }
    }

    .type-select {
      display: flex;
      align-items: center;
      gap: 12px;
      font-size: 14px;
      color: #6a7587;

      .label {
        white-space: nowrap;
      }

      .type-dropdown {
        width: 180px;
      }
    }
  }

  .resource-card {
    border: 1px solid #dbe7ff;
    border-radius: 14px;

    .card-title {
      font-size: 16px;
      font-weight: 600;
      color: #1f2b46;
      margin-bottom: 16px;
    }

    .resource-form {
      padding-right: 60px;

      :deep(.el-form-item) {
        margin-bottom: 18px;

        .el-form-item__label {
          color: #6a7587;
        }

        .el-form-item__content {
          max-width: 460px;
          width: 100%;
        }

        .el-input {
          width: 100%;
        }
      }

      :deep(.el-radio-group) {
        display: grid;
        grid-template-columns: repeat(2, minmax(160px, 1fr));
        row-gap: 10px;
      }
    }
  }
}
</style>
