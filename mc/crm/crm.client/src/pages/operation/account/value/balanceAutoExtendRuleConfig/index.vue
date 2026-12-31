<template>
  <div class="expirle-rule">
    <div class="rule-head">
      <h2>余额自动延期规则配置</h2>
      <div class="btns">
        <el-button @click="handleClick('back')">取消</el-button>
        <el-button v-if="pageType == 'edit'" :disabled="props.propInfo.versionStatus != 0" @click="handleClick('reset')">重置</el-button>
        <el-button v-if="pageType == 'edit' && checkPermission('ValuePostponerulePublish')" @click="handleClick('saveAndPublish')" style="color: red">保存并发布</el-button>
        <el-button v-if="pageType != 'view' && (pageType == 'edit' ? checkPermission('ValuePostponeruleEdit') : checkPermission('ValuePostponeruleCreate'))" type="primary" @click="handleClick('saveDraft')">{{ pageType == 'edit' ? '保存草稿' : '保存' }}</el-button>
      </div>
    </div>
    <div class="rule-item">
      <ruleBasic ref="ruleBasicRef" :propInfo="props.propInfo" />
    </div>
    <div class="rule-item" v-if="loadProperty">
      <ruleFilter ref="ruleFilterRef" :propInfo="props.propInfo" />
    </div>
    <div class="rule-item">
      <ruleTime ref="ruleTimeRef" :propInfo="props.propInfo" />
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
import ruleFilter from './ruleFilter.vue'
import ruleTime from './ruleTime.vue'
import { postValuePostponeConfigCreate, postValuePostponeConfigsavePublish, postValuePostponeConfigSave, postValuePostponeConfigResetConfig } from '@/api/operation/account'
import checkPermission from '@/utils/permission'

import storGlobal from '@/stores'
const globalStore = storGlobal()

const route = useRoute()
const router = useRouter()
const pageType = route.query.type

let props = defineProps<{
  accountInfo: object
  propInfo?: object
}>()

const ruleBasicRef = ref(null)
const ruleFilterRef = ref(null)
const ruleTimeRef = ref(null)
const loadProperty = ref(false)
const init = async () => {
  await globalStore.getSubjectProperty({ progId: props.accountInfo.parentId, accountId: props.accountInfo.id, accountType: 1 })
  loadProperty.value = true
}

const getRuleParams = () => {
  const basicParam = ruleBasicRef.value.exportParam()
  const filters = ruleFilterRef.value.exportParam()
  const timeParam = ruleTimeRef.value.exportParam()
  const accountParam = {
    progId: props.accountInfo.parentId || props.accountInfo.id,
    progNo: props.accountInfo.no,
    accountSettingId: props.accountInfo.id
  }
  if (!basicParam || !filters || !timeParam) return
  return {
    ...accountParam,
    ...basicParam,
    vpcCondition: {
      filters
    },
    vpcPostponeTimeDsl: timeParam
  }
}

const back = () => {
  router.push({
    path: '/operation/account/value/list',
    query: {
      accountId: props.accountInfo.id,
      tab: '3'
    }
  })
}
const reset = () => {
  postValuePostponeConfigResetConfig({ id: props.propInfo.id, accountSettingId: props.accountInfo.id }).then((v) => {
    ElMessage.success('重置成功')
    router.push({
      path: '/operation/account/value/list',
      query: {
        accountId: props.accountInfo.id,
        tab: '3'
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
    postValuePostponeConfigsavePublish(param).then((v) => {
      ElMessage.success('保存并发布成功')
      router.push({
        path: '/operation/account/value/list',
        query: {
          accountId: props.accountInfo.id,
          tab: '3'
        }
      })
    })
  }
}
const saveDraft = () => {
  const param = getRuleParams()
  if (route.query.id && param) {
    param.id = props.propInfo.id
    postValuePostponeConfigSave(param).then((v) => {
      ElMessage.success('保存草稿成功')
      router.push({
        path: '/operation/account/value/list',
        query: {
          accountId: props.accountInfo.id,
          tab: '3'
        }
      })
    })
  } else if (param) {
    postValuePostponeConfigCreate(param).then((v) => {
      ElMessage.success('保存草稿成功')
      router.push({
        path: '/operation/account/value/list',
        query: {
          accountId: props.accountInfo.id,
          tab: '3'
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
