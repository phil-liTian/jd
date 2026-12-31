<template>
  <div class="expirle-rule">
    <div class="rule-head">
      <div class="rule-head-l">
        <h2>{{ pageType == 'edit' ? '账户发放规则编辑' : pageType == 'view' ? '账户发放规则查看' : '账户发放规则新增' }}</h2>
        <p>配置用户行为触发的积分奖励规则，支持多层级复杂计算</p>
      </div>
      <div class="btns">
        <el-button @click="handleClick('back')">取消</el-button>
        <el-button v-if="pageType == 'edit'" :disabled="props.propInfo.versionStatus != 0" @click="handleClick('reset')">重置</el-button>
        <el-button v-if="pageType == 'edit' && checkPermission('ValueGrantrulePublish')" @click="handleClick('saveAndPublish')" style="color: red">保存并发布</el-button>
        <el-button v-if="pageType != 'view' && (pageType == 'edit' ? checkPermission('ValueGrantruleEdit') : checkPermission('ValueGrantruleCreate'))" type="primary" @click="handleClick('saveDraft')">{{ pageType == 'edit' ? '保存草稿' : '保存' }}</el-button>
      </div>
    </div>
    <div class="rule-item">
      <ruleBasic ref="ruleBasicRef" :propInfo="props.propInfo" />
    </div>
    <div class="rule-item">
      <ruleTiming ref="ruleTimingRef" :propInfo="props.propInfo" :accountInfo="accountInfo" @change-trigger="changeTrigger" />
    </div>
    <div class="rule-item" v-if="loadProperty">
      <ruleFilter ref="ruleFilterRef" :key="triggerId" :propInfo="props.propInfo" :triggerId="triggerId" />
    </div>
    <ruleMoreRule v-if="loadProperty" ref="ruleMoreRuleRef" :key="triggerId" :propInfo="props.propInfo" :triggerId="triggerId" :accountInfo="accountInfo" />
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { getLocalesKey } from '@/i18n'
import { ElMessage } from 'element-plus'
import { debounce } from 'lodash'
import dayjs from 'dayjs'
import ruleBasic from './ruleBasic.vue'
import ruleTiming from './ruleTiming.vue'
import ruleMoreRule from './ruleMoreRule/index.vue'
import ruleFilter from './ruleFilter.vue'
import { postValueGrantConfigCreate, postValueGrantConfigSavePublish, postValueGrantConfigSave, postValueGrantConfigResetConfig } from '@/api/operation/account'
import checkPermission from '@/utils/permission'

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
const ruleMoreRuleRef = ref(null)
const ruleFilterRef = ref(null)
const init = () => {}
const triggerId = ref(0)
const changeTrigger = ({ id, clear }) => {
  if (props.propInfo && props.propInfo.vgcCondition && clear) {
    props.propInfo.vgcCondition = null
  }
  if (props.propInfo && props.propInfo.ruleList && clear) {
    props.propInfo.ruleList = null
  }
  initClyMateSubjectProperty(id)
}
const loadProperty = ref(false)
const triggerList = ref([])
const initClyMateSubjectProperty = async (id) => {
  const param = {
    progId: props.accountInfo.parentId || props.accountInfo.id,
    accountId: props.accountInfo.id,
    accountType: 1,
    bizRuleCode: 'bizrule.offl_cly.loyalty.value_account_plus'
  }
  triggerList.value = await globalStore.getTriggerInfoByAccountList(param)
  await globalStore.getSubjectProperty({ progId: props.accountInfo.parentId, triggerId: id, triggerTypeList: [1, 2, 3], accountId: props.accountInfo.id, accountType: 1 })
  loadProperty.value = true
  triggerId.value = id
}

const getRuleParams = () => {
  const accountParam = {
    progId: props.accountInfo.parentId || props.accountInfo.id,
    progNo: props.accountInfo.no,
    accountSettingId: props.accountInfo.id
  }
  const basicParam = ruleBasicRef.value.exportParam()
  const timingParam = ruleTimingRef.value.exportParam()
  const filters = ruleFilterRef.value.exportParam()
  const ruleMoreRule = ruleMoreRuleRef.value.exportParam()

  // 任一子组件校验失败（返回 undefined/null）即中止提交，校验提示由各子组件内部弹出
  if (!basicParam || !timingParam || !filters || !ruleMoreRule) return

  // 固定时间校验：规则生效时间为固定时间，且子规则积分有效期为固定时间时，子规则生效/失效时间不应早于规则生效时间
  if (basicParam.vgcEffectiveTime && ruleMoreRule.ruleList?.length) {
    const ruleEffectiveTime = dayjs(basicParam.vgcEffectiveTime)
    const ruleExpireTime = dayjs(basicParam.vgcExpireTime)

    if (ruleEffectiveTime.isValid()) {
      for (const rule of ruleMoreRule.ruleList) {
        const subEff = rule.vgrEffectiveTime
        const subExp = rule.vgrExpireTime
        // 子规则生效时间为固定时间时，校验不早于规则生效时间
        if (subEff?.mode === 'ABSOLUTE' && subEff.values?.length && dayjs(subEff.values[0]).isBefore(ruleEffectiveTime)) {
          ElMessage.error('固定时间下，子规则生效时间不能早于规则生效时间！')
          return
        }
        // 子规则失效时间为固定时间时，校验不早于规则生效时间
        if (subExp?.mode === 'ABSOLUTE' && subExp.values?.length && dayjs(subExp.values[0]).isBefore(ruleEffectiveTime)) {
          ElMessage.error('固定时间下，子规则失效时间不能早于规则生效时间！')
          return
        }
        // 子规则失效时间为固定时间，应该不早于规则过期时间
        if (subExp?.mode === 'ABSOLUTE' && subExp.values?.length && dayjs(subExp.values[0]).isBefore(ruleExpireTime)) {
          ElMessage.error('固定时间下，子规则失效时间不能早于规则过期时间！')
          return
        }
      }
    }
  }

  return {
    ...accountParam,
    ...basicParam,
    ...timingParam,
    vgcCondition: {
      filters
    },
    ruleList: ruleMoreRule.ruleList,
    vgcRuleCalculate: ruleMoreRule.vgcRuleCalculate
  }
}

const back = () => {
  router.push({
    path: '/operation/account/rule/list',
    query: {
      accountId: props.accountInfo.id
    }
  })
}
const reset = () => {
  postValueGrantConfigResetConfig({ id: props.propInfo.id, accountSettingId: props.accountInfo.id }).then((v) => {
    ElMessage.success('重置成功')
    router.push({
      path: '/operation/account/rule/list',
      query: {
        accountId: props.accountInfo.id
      }
    })
  })
}
const saveAndPublish = () => {
  const param = getRuleParams()
  if (route.query.id) {
    param.id = props.propInfo.id
  }
  if (param) {
    postValueGrantConfigSavePublish(param).then((v) => {
      ElMessage.success('保存并发布成功')
      router.push({
        path: '/operation/account/rule/list',
        query: {
          accountId: props.accountInfo.id
        }
      })
    })
  }
}
const saveDraft = () => {
  const param = getRuleParams()
  if (route.query.id && param) {
    param.id = props.propInfo.id
    postValueGrantConfigSave(param).then((v) => {
      ElMessage.success('保存草稿成功')
      router.push({
        path: '/operation/account/rule/list',
        query: {
          accountId: props.accountInfo.id
        }
      })
    })
  } else if (param) {
    postValueGrantConfigCreate(param).then((v) => {
      ElMessage.success('保存草稿成功')
      router.push({
        path: '/operation/account/rule/list',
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
