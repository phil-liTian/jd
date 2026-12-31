<template>
  <div class="expirle-rule">
    <div class="rule-head">
      <div class="rule-head-l">
        <h2>配置升级规则</h2>
      </div>
      <div class="btns">
        <el-button @click="handleClick('back')">取消</el-button>
        <el-button v-if="pageType == 'edit'" :disabled="props.propInfo.versionStatus != 0" @click="handleClick('reset')">重置</el-button>
        <el-button v-if="pageType == 'edit'" @click="handleClick('saveAndPublish')" style="color: red">保存并发布</el-button>
        <el-button v-if="pageType != 'view'" type="primary" @click="handleClick('saveDraft')">{{ pageType == 'edit' ? '保存草稿' : '保存' }}</el-button>
      </div>
    </div>
    <div class="rule-item">
      <ruleBasic ref="ruleBasicRef" :propInfo="props.propInfo" :isDisabled="pageType == 'view'" />
    </div>
    <div class="rule-item">
      <ruleTiming ref="ruleTimingRef" :propInfo="props.propInfo" :accountInfo="accountInfo" :isDisabled="pageType == 'view'" @change-trigger="changeTrigger" />
    </div>
    <div class="rule-item" v-if="loadProperty">
      <ruleFilter ref="ruleFilterRef" :key="triggerId" :triggerId="triggerId" :propInfo="props.propInfo" :isDisabled="pageType == 'view'" />
    </div>
    <div class="rule-item" v-if="loadProperty">
      <levelRule ref="levelRuleRef" :key="triggerId" ruleType="rule" :triggerId="triggerId" :propInfo="props.propInfo" :accountInfo="accountInfo" :isDisabled="pageType == 'view'" />
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { getLocalesKey } from '@/i18n'
import { ElMessage } from 'element-plus'
import { debounce } from 'lodash'
import ruleBasic from './ruleBasic.vue'
import ruleTiming from './ruleTiming.vue'
import ruleFilter from './ruleFilter.vue'
import levelRule from './levelRule.vue'
import { postTierUpgradeConfigCreate, postTierUpgradeConfigSave, postTierUpgradeConfigSavePublish, postTierUpgradeConfigResetConfig } from '@/api/operation/level'
import storGlobal from '@/stores'
const globalStore = storGlobal()

const router = useRouter()
const route = useRoute()

const pageType = route.query.type

let props = defineProps<{
  accountInfo: object
  propInfo?: object
}>()

const ruleBasicRef = ref(null)
const ruleTimingRef = ref(null)
const ruleFilterRef = ref(null)
const levelRuleRef = ref(null)
const init = () => {}
const triggerId = ref(0)
const changeTrigger = ({ id, clear }) => {
  if (props.propInfo && props.propInfo.tucCondition && clear) {
    props.propInfo.tucCondition = null
  }
  if (props.propInfo && props.propInfo.tucAction && clear) {
    props.propInfo.tucAction = null
    props.tucExpireTimeDsl = null
  }
  triggerId.value = id
  initClyMateSubjectProperty()
}
const loadProperty = ref(false)
const initClyMateSubjectProperty = async () => {
  await globalStore.getSubjectProperty({ progId: props.accountInfo.parentId, triggerId: triggerId.value, triggerTypeList: [1, 2, 3], accountId: props.accountInfo.id, accountType: 2 })
  loadProperty.value = true
}

const getRuleParams = () => {
  const accountParam = {
    progId: props.accountInfo.parentId || props.accountInfo.id,
    progNo: props.accountInfo.no,
    tierSettingId: props.accountInfo.id
  }
  const basicParam = ruleBasicRef.value.exportParam()
  const timingParam = ruleTimingRef.value.exportParam()
  const filters = ruleFilterRef.value.exportParam()
  const levelRule = levelRuleRef.value.exportParam()

  // 任一子组件校验失败（返回 undefined）即中止提交，校验提示由各子组件内部弹出
  if (!basicParam || !timingParam || !filters || !levelRule) return
  return {
    ...accountParam,
    ...basicParam,
    ...timingParam,
    tucCondition: {
      filters
    },
    tucAction: levelRule.tucAction,
    tucExpireTimeDsl: levelRule.tucExpireTimeDsl
  }
}

const back = () => {
  router.push({
    path: '/operation/level/rule/list',
    query: {
      accountId: props.accountInfo.id
    }
  })
}

const reset = () => {
  postTierUpgradeConfigResetConfig({ id: props.propInfo.id, tierSettingId: props.accountInfo.id }).then((v) => {
    ElMessage.success('重置成功')
    router.push({
      path: '/operation/level/rule/list',
      query: {
        accountId: props.accountInfo.id
      }
    })
  })
}
const saveAndPublish = () => {
  const param = getRuleParams()
  if (!param) return
  if (route.query.id) {
    param.id = props.propInfo.id
  }
  postTierUpgradeConfigSavePublish(param).then((v) => {
    ElMessage.success('保存并发布成功')
    router.push({
      path: '/operation/level/rule/list',
      query: {
        accountId: props.accountInfo.id
      }
    })
  })
}
const saveDraft = () => {
  const param = getRuleParams()
  if (!param) return
  if (route.query.id) {
    param.id = props.propInfo.id
    postTierUpgradeConfigSave(param).then((v) => {
      ElMessage.success('保存草稿成功')
      router.push({
        path: '/operation/level/rule/list',
        query: {
          accountId: props.accountInfo.id
        }
      })
    })
  } else {
    postTierUpgradeConfigCreate(param).then((v) => {
      ElMessage.success('保存草稿成功')
      router.push({
        path: '/operation/level/rule/list',
        query: {
          accountId: props.accountInfo.id
        }
      })
    })
  }
}

onMounted(() => {
  init()
})

const actionMap: Record<string, () => void> = {
  back,
  reset,
  saveAndPublish,
  saveDraft
}
const handleClick = debounce(
  (action: keyof typeof actionMap) => {
    actionMap[action] && actionMap[action]()
  },
  500,
  { leading: true, trailing: false }
)
</script>

<style scoped lang="scss">
.expirle-rule {
  h2 {
    line-height: 32px;
  }
  .rule-head {
    display: flex;
    justify-content: space-between;
    margin-bottom: 15px;
    p {
      color: #606266;
      line-height: 24px;
    }
  }
}
</style>

<style lang="scss">
.expirle-rule {
  .rule-item {
    padding: 20px;
    margin-bottom: 15px;
    border-radius: 8px;
    border: 1px solid #ebeef5;
    box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.1);
    h3 {
      padding-left: 8px;
      margin-bottom: 15px;
      position: relative;
      &::before {
        content: '';
        width: 4px;
        height: 16px;
        background: blue;
        position: absolute;
        left: 0;
        top: 2px;
      }
    }
  }
}
</style>
