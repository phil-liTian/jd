<template>
  <div class="rule-timing" v-if="loadOK">
    <div class="rule-timing-item">
      <h3>触发时机配置</h3>
      <div class="timing-box">
        <div class="timing-top">
          <h4>选择触发事件</h4>
          <p>当用户完成指定行为时触发规则判断。</p>
        </div>
        <el-select v-model="ruleForm.tucBusinessTriggerId" placeholder="请选择触发时机" @change="changeTrigger" :disabled="isDisabled">
          <el-option v-for="item in triggerList" :label="item.triggerName[getLocalesKey()]" :value="item.id" />
        </el-select>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getLocalesKey } from '@/i18n'
import storGlobal from '@/stores'
const globalStore = storGlobal()

let props = defineProps<{
  propInfo?: object
  accountInfo?: object
  isDisabled?: any
}>()
const emit = defineEmits('change-trigger')

const loadOK = ref(false)
// 表单数据
const ruleForm = ref({
  tucBusinessTriggerId: '',
  vgcScopeList: ''
})
const init = () => {
  if (props.propInfo) {
    ruleForm.value.tucBusinessTriggerId = props.propInfo.tucBusinessTriggerId
    emit('change-trigger', { id: props.propInfo.tucBusinessTriggerId })
  } else {
    if (triggerList.value[0]) {
      ruleForm.value.tucBusinessTriggerId = triggerList.value[0].id
      emit('change-trigger', { id: ruleForm.value.tucBusinessTriggerId })
    } else {
      ElMessage.error('当前忠诚度计划暂未配置可用的触发时机，请先在忠诚度计划的时机配置中添加后再试')
    }
  }
  loadOK.value = true
}

const triggerList = ref([])

const changeTrigger = (item) => {
  ElMessageBox.confirm('时机切换后，下方配置内容需要清空重新配置，确认后继续。', '确认')
    .then(() => {
      emit('change-trigger', { id: item, clear: true })
    })
    .catch(() => {
      // 取消删除
    })
}

const exportParam = () => {
  if (!ruleForm.value.tucBusinessTriggerId) {
    ElMessage.error('请选择触发时机')
    return
  }
  return {
    tucBusinessTriggerId: Number(ruleForm.value.tucBusinessTriggerId)
  }
}

onMounted(async () => {
  const param = {
    progId: props.accountInfo.parentId || props.accountInfo.id,
    accountId: props.accountInfo.id,
    accountType: 2,
    bizRuleCode: 'bizrule.offl_cly.loyalty.tier_account_upgrade'
  }

  triggerList.value = await globalStore.getTriggerInfoByAccountList(param)
  init()
})

defineExpose({
  exportParam
})
</script>

<style scoped lang="scss">
.rule-timing {
  display: flex;
  .rule-timing-item {
    flex: 1;

    .timing-box {
      .el-select {
        margin-top: 15px;
        width: 300px;
      }
      p {
        color: #606266;
      }
    }
  }
}
</style>
