<template>
  <div class="rule-timing" v-if="loadOK">
    <div class="rule-timing-item">
      <h3>触发时机配置</h3>
      <div class="timing-box">
        <div class="timing-top">
          <h4>选择触发事件</h4>
          <p>积分发放规则为单时机触发，请选择一个核心业务事件。</p>
        </div>
        <el-select v-model="ruleForm.vgcBusinessTriggerId" placeholder="请选择触发时机" @change="changeTrigger">
          <el-option v-for="item in triggerList" :label="item.triggerName[getLocalesKey()]" :value="item.id" />
        </el-select>
      </div>
    </div>
    <div class="rule-timing-item">
      <h3>适用项目</h3>
      <div>
        <el-radio-group v-model="ruleForm.vgcScopeType">
          <el-radio-button :label="1">项目选择</el-radio-button>
          <!-- <el-radio-button :label="2">单项目</el-radio-button> -->
          <el-radio-button :label="3">应用于全部</el-radio-button>
        </el-radio-group>
        <div class="add-project" v-if="ruleForm.vgcScopeType == 1">
          <label>当前范围预览：</label>
          <span v-if="ruleForm.vgcScopeList.length">选中项目数{{ ruleForm.vgcScopeList.length }}</span>
          <el-button type="text" @click="addProject" icon="Edit">选择项目</el-button>
        </div>
        <div v-if="ruleForm.vgcScopeType == 2"></div>
      </div>
    </div>
  </div>
  <!-- 项目选择器弹窗 -->
  <JDProjectSelector
    v-model:modelValueList="ruleForm.vgcScopeList"
    v-model:visible="projectSelectorVisible"
    selector-type="project"
    :queryProject="true"
    :poolId="organizationId"
    :organizationId="organizationId"
    select-mode="multiple"
    @confirm="handleProjectSelectorConfirm"
  />
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, defineAsyncComponent } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getLocalesKey } from '@/i18n'
import storGlobal from '@/stores'
const globalStore = storGlobal()

// 使用 defineAsyncComponent 动态导入 MF 组件
const JDProjectSelector = defineAsyncComponent(() => import('remoteApp/JDProjectSelector'))

let props = defineProps<{
  propInfo?: object
  accountInfo?: object
}>()
const emit = defineEmits('change-trigger')

const loadOK = ref(false)
// 表单数据
const ruleForm = ref({
  vgcBusinessTriggerId: '',
  vgcScopeType: 3,
  vgcScopeList: []
})
const triggerList = ref([])
const init = () => {
  if (props.propInfo) {
    ruleForm.value.vgcBusinessTriggerId = props.propInfo.vgcBusinessTriggerId
    ruleForm.value.vgcScopeType = props.propInfo.vgcScopeType
    ruleForm.value.vgcScopeList = props.propInfo.vgcScopeList.map((x) => Number(x))
    // 时机字典缺失该体系记录（适用场景未绑定发放场景）时返回空列表，
    // 已保存的时机 ID 匹配不到选项会被裸渲成数字，补占位项给出可读文案
    const selectedId = ruleForm.value.vgcBusinessTriggerId
    if (selectedId && !triggerList.value.some((x) => x.id == selectedId)) {
      triggerList.value.push({ id: selectedId, triggerName: { [getLocalesKey()]: `未知时机(ID:${selectedId})` } })
    }
    emit('change-trigger', { id: props.propInfo.vgcBusinessTriggerId })
  } else {
    if (triggerList.value[0]) {
      ruleForm.value.vgcBusinessTriggerId = triggerList.value[0]?.id
      emit('change-trigger', { id: ruleForm.value.vgcBusinessTriggerId })
    } else {
      ElMessage.error('当前忠诚度计划暂未配置可用的触发时机，请先在忠诚度计划的时机配置中添加后再试')
    }
  }
  loadOK.value = true
}

const changeTrigger = (item) => {
  ElMessageBox.confirm('时机切换后，下方配置内容需要清空重新配置，确认后继续。', '确认')
    .then(() => {
      emit('change-trigger', { id: item, clear: true })
    })
    .catch(() => {
      // 取消删除
    })
}

const projectSelectorVisible = ref(false)

const addProject = () => {
  projectSelectorVisible.value = true
}
// 处理项目选择确认
const handleProjectSelectorConfirm = (selectedData: any) => {
  ruleForm.value.vgcScopeList = selectedData.map((x) => x.businessId)
}

const exportParam = () => {
  if (!ruleForm.value.vgcBusinessTriggerId) {
    ElMessage.error('请选择触发时机')
    return
  }
  if (ruleForm.value.vgcScopeType == 1 && !ruleForm.value.vgcScopeList.length) {
    ElMessage.error('项目选择不能为空！')
    return
  }
  if (ruleForm.value.vgcScopeType == 3) {
    ruleForm.value.vgcScopeList = []
  }
  return {
    vgcBusinessTriggerId: ruleForm.value.vgcBusinessTriggerId,
    vgcScopeType: ruleForm.value.vgcScopeType,
    vgcScopeList: ruleForm.value.vgcScopeList
  }
}

const organizationId = ref(0)
onMounted(async () => {
  const param = {
    progId: props.accountInfo.parentId || props.accountInfo.id,
    accountId: props.accountInfo.id,
    accountType: 1,
    bizRuleCode: 'bizrule.offl_cly.loyalty.value_account_plus'
  }
  triggerList.value = await globalStore.getTriggerInfoByAccountList(param)
  organizationId.value = await globalStore.getProgramPool({ progId: param.progId })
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
  .add-project {
    margin-top: 10px;
    > label {
      color: #333;
    }
    > span {
      color: #666;
    }
    .el-button {
      margin-left: 5px;
    }
  }
}
</style>
