<template>
  <div class="biz-action-rule">
    <!-- 撤销扣减 -->
    <div class="page-title">业务动作规则配置</div>
    <div class="biz-action-block">
      <div class="block-title">撤销扣减</div>
      <div class="setting-item">
        <div class="setting-name">撤销扣减积分延期规则</div>
        <div class="setting-desc">当撤销扣减的积分已过期，积分处理方式</div>
        <el-radio-group v-model="formData.expiredHandleType">
          <el-radio label="DIRECT_EXPIRE">直接过期</el-radio>
          <el-radio label="EXTEND_VALIDITY">延长积分有效期</el-radio>
        </el-radio-group>
        <div v-if="formData.expiredHandleType === 'EXTEND_VALIDITY'" class="extend-config">
          <div class="extend-form">
            <span class="extend-label">建议延期时间</span>
            <el-input-number v-model="formData.extendDays" :min="1" :max="9999" :precision="0" controls-position="right" placeholder="请输入延长天数" />
            <span class="extend-unit">天</span>
          </div>
        </div>
      </div>
    </div>

    <div class="action-bar">
      <el-button v-if="checkPermission('ValueActionruleEdit')" type="primary" @click="handleSave" :loading="saving">保存</el-button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { postValueActionRuleConfigList, postValueActionRuleConfigSaveOrUpdate } from '@/api/operation/account'
import checkPermission from '@/utils/permission'

let props = defineProps<{
  accountInfo: any
}>()

const saving = ref(false)
const ruleList = ref<any[]>([])

const formData = ref({
  expiredHandleType: 'DIRECT_EXPIRE',
  extendDays: undefined as number | undefined
})

const fetchRuleList = async () => {
  try {
    const res = await postValueActionRuleConfigList({
      accountSettingId: props.accountInfo?.id,
      actionCode: 'revoke_deduct'
    })
    ruleList.value = res?.data || []
    // 如果有数据，用第一条初始化表单
    if (ruleList.value.length > 0) {
      const firstRule = ruleList.value[0]
      try {
        const config = JSON.parse(firstRule.ruleConfig || '{}')
        if (config.expiredHandleType) {
          formData.value.expiredHandleType = config.expiredHandleType
        }
        if (config.extendDays != null) {
          formData.value.extendDays = config.extendDays
        }
      } catch (e) {
        console.warn('解析ruleConfig失败', e)
      }
    }
  } catch (e) {
    console.error('获取业务动作规则配置失败', e)
  }
}

const handleSave = async () => {
  // 校验：延长有效期时必须填写天数
  if (formData.value.expiredHandleType === 'EXTEND_VALIDITY') {
    if (!formData.value.extendDays || formData.value.extendDays <= 0) {
      ElMessage.warning('请输入延长天数')
      return
    }
  }

  saving.value = true
  try {
    const currentRule = ruleList.value[0]
    const ruleConfigObj: Record<string, any> = {
      expiredHandleType: formData.value.expiredHandleType
    }
    // 仅当选择"延长积分有效期"时才传 extendDays
    if (formData.value.expiredHandleType === 'EXTEND_VALIDITY') {
      ruleConfigObj.extendDays = formData.value.extendDays
    }
    const ruleConfig = JSON.stringify(ruleConfigObj)
    await postValueActionRuleConfigSaveOrUpdate({
      id: currentRule?.id,
      progId: props.accountInfo?.parentId,
      accountSettingId: props.accountInfo?.id,
      actionCode: 'revoke_deduct',
      actionKind: currentRule?.actionKind ?? 1,
      ruleConfig,
      enableStatus: currentRule?.enableStatus
    })
    ElMessage.success('保存成功')
    fetchRuleList()
  } catch (e) {
    ElMessage.error('保存失败')
  } finally {
    saving.value = false
  }
}

onMounted(() => {
  fetchRuleList()
})
</script>

<style scoped lang="scss">
.biz-action-rule {
  padding: 16px 20px;

  .page-title {
    font-size: 15px;
    font-weight: 600;
    color: #303133;
    margin-bottom: 20px;
    padding-bottom: 12px;
    border-bottom: 1px solid #e5e7ed;
  }

  .biz-action-block {
    .block-title {
      font-size: 14px;
      font-weight: 600;
      color: #303133;
      margin-bottom: 14px;
      padding-left: 8px;
      border-left: 3px solid #409eff;
    }

    .setting-item {
      padding-left: 16px;

      .setting-name {
        font-size: 13px;
        font-weight: 500;
        color: #303133;
        margin-bottom: 4px;
      }

      .setting-desc {
        font-size: 12px;
        color: #909399;
        margin-bottom: 10px;
      }
    }
  }

  .extend-config {
    margin-top: 12px;
    padding: 12px 16px;
    background: #f7f8fa;
    border-radius: 4px;
    border: 1px solid #e5e7ed;

    .extend-form {
      display: flex;
      align-items: center;

      .extend-label {
        font-size: 13px;
        color: #606266;
        margin-right: 8px;
        white-space: nowrap;
      }

      .extend-unit {
        font-size: 13px;
        color: #606266;
        margin-left: 8px;
      }
    }
  }

  .action-bar {
    margin-top: 24px;
    padding-top: 16px;
    border-top: 1px solid #e5e7ed;
  }
}
</style>
