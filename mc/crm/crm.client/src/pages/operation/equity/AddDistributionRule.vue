<template>
  <div class="expirle-rule">
    <div class="rule-head">
      <div class="rule-head-l">
        <h2>{{ pageTitle }}</h2>
      </div>
      <div class="btns">
        <el-button @click="handleClick('back')">取消</el-button>
        <el-button v-if="isAddPage && checkPermission('BenefitGrantruleCreate')" @click="handleClick('submitRule')" style="color: red">提交</el-button>
        <el-button v-if="isEditPage" @click="handleClick('handleReset')">重置</el-button>
        <el-button v-if="isEditPage && checkPermission('BenefitGrantrulePublish')" @click="handleClick('saveAndPublish')" style="color: red">保存并发布</el-button>
        <el-button v-if="isEditPage && checkPermission('BenefitGrantruleEdit')" type="primary" @click="handleClick('saveDraft')">保存草稿</el-button>
      </div>
    </div>
    <el-skeleton v-if="isLoading" :rows="8" animated />
    <template v-else>
      <div class="rule-item">
        <ruleBasic ref="ruleBasicRef" :propInfo="propInfo" />
      </div>
      <div class="rule-item">
        <ruleTrigger ref="ruleTriggerRef" :propInfo="propInfo" :progId="progId" :benefitId="benefitId" :bocId="bocId" @change-trigger="changeTrigger" />
      </div>
      <div class="rule-item" v-if="loadProperty">
        <ruleFilter ref="ruleFilterRef" :key="triggerId" :propInfo="propInfo" :accountInfo="accountInfo" />
      </div>
      <div class="rule-item" v-if="loadProperty">
        <ruleResource ref="ruleResourceRef" :propInfo="propInfo" :accountInfo="accountInfo" />
      </div>
    </template>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, computed, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { debounce } from 'lodash'
import ruleBasic from '../equity/AddDistributionConfig/ruleBasic.vue'
import ruleTrigger from '../equity/AddDistributionConfig/ruleTrigger.vue'
import ruleFilter from '../equity/AddDistributionConfig/ruleFilter.vue'
import ruleResource from '../equity/AddDistributionConfig/ruleResource.vue'
import { createBenefitGrantConfig, saveBenefitGrantConfig, savePublishBenefitGrantConfig, resetBenefitGrantConfig, editBenefitGrantConfig, getBenefitGrantConfigById } from '@/api/operation/equity'
import checkPermission from '@/utils/permission'
import storGlobal from '@/stores'

const router = useRouter()
const route = useRoute()
const globalStore = storGlobal()
const pageType = (route.query.type as string) || 'add'
const isAddPage = computed(() => pageType === 'add')
const isEditPage = computed(() => pageType === 'edit')
const isViewPage = computed(() => pageType === 'view')
const pageTitle = computed(() => (isEditPage.value ? '权益发放规则编辑' : '权益发放规则新增'))

// 从路由参数获取数据
const progId = route.query.progId as string
const benefitId = route.query.benefitId as string
const bocId = route.query.bocId as string
const progNo = (route.query.progNo as string) || (route.query.no as string) || ''
const tnm = route.query.tnm as string

// 构建accountInfo对象
const accountInfo = reactive({
  id: benefitId,
  parentId: progId,
  no: progNo
})

const propInfo = ref<any>({})

const ruleBasicRef = ref<any>(null)
const ruleTriggerRef = ref<any>(null)
const ruleResourceRef = ref<any>(null)
const ruleFilterRef = ref<any>(null)
const triggerId = ref(0)
const isLoading = ref(false)

const changeTrigger = ({ id, clear }: { id: number; clear: boolean }) => {
  if (propInfo.value && propInfo.value.vgcCondition && clear) {
    propInfo.value.vgcCondition = null
  }
  if (propInfo.value && propInfo.value.ruleList && clear) {
    propInfo.value.ruleList = null
  }
  triggerId.value = id
  initClyMateSubjectProperty()
}
const loadProperty = ref(false)
const initClyMateSubjectProperty = async () => {
  await globalStore.getSubjectProperty({ progId: progId, triggerId: triggerId.value, triggerTypeList: [1, 2, 3], accountId: accountInfo.id, accountType: 3 })
  loadProperty.value = true
}

const getRuleParams = async () => {
  const accountParam = {
    progId: accountInfo.parentId,
    progNo: accountInfo.no,
    benefitId: Number(accountInfo.id),
    bocId: Number(bocId)
  }
  const basicParam = ruleBasicRef.value?.exportParam?.()
  const triggerParam = ruleTriggerRef.value?.exportParam?.()
  const filters = ruleFilterRef.value?.exportParam?.()
  const resourceParam = await ruleResourceRef.value?.exportParam?.()

  // 基础、触发方式与资源发放块校验失败均阻断：资源块为空时静默落库会导致发放规则未配置数量（2026-09-15 横查修复）
  if (!basicParam || !triggerParam || !resourceParam) return
  const grantCondition = filters && filters.length ? { filters } : undefined
  return {
    ...accountParam,
    ...basicParam,
    ...(triggerParam || {}),
    ...(resourceParam || {}),
    ...(grantCondition ? { grantCondition } : {})
  }
}

const back = () => {
  router.push({
    path: '/operation/equity/rulemanage',
    query: {
      tid: benefitId,
      pid: progId,
      pno: progNo,
      id: bocId,
      tnm: tnm,
      tab: route.query.tab
    }
  })
}

const submitRule = async () => {
  const param = await getRuleParams()
  if (!param) {
    return
  }
  if (route.query.id) {
    param.id = propInfo.value?.id
  }
  try {
    await createBenefitGrantConfig(param)
    ElMessage.success('提交成功')
    back()
  } catch (error) {
    console.log('提交失败，请稍后重试')
  }
}

// 处理重置按钮点击
const handleReset = async () => {
  try {
    await ElMessageBox.confirm('确定要重置所有配置吗？', '确认重置')

    // 调用重置接口
    const response = await resetBenefitGrantConfig({
      id: propInfo.value.id
    })

    if (response && response.bizCode === 1) {
      back()
    }
  } catch (error) {
    console.error('配置重置失败:', error)
    if (error !== 'cancel') {
      ElMessage.error('配置重置失败')
    }
  }
}

const saveAndPublish = async () => {
  const param = await getRuleParams()
  if (!param) {
    return
  }
  param.id = propInfo.value?.id || (route.query.id as string)
  try {
    await savePublishBenefitGrantConfig(param)
    ElMessage.success('保存并发布成功')
    back()
  } catch (error) {
    ElMessage.error('保存并发布失败，请稍后重试')
  }
}

const saveDraft = async () => {
  const param = await getRuleParams()
  if (!param) {
    return
  }
  if (route.query.id) {
    param.id = propInfo.value?.id || (route.query.id as string)
  }
  try {
    await saveBenefitGrantConfig(param)
    ElMessage.success('保存草稿成功')
    back()
  } catch (error) {
    // ElMessage.error('保存草稿失败，请稍后重试')
  }
}

const actionMap: Record<string, (...args: any[]) => any> = {
  back,
  submitRule,
  handleReset,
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

onMounted(async () => {
  isLoading.value = true
  try {
    // 根据模式调用不同的接口获取数据
    if (route.query.id) {
      try {
        let response
        if (isViewPage.value) {
          // 查看模式调用查看接口
          response = await getBenefitGrantConfigById({ id: route.query.id as string, benefitId })
        } else if (isEditPage.value) {
          // 编辑模式调用编辑接口
          response = await editBenefitGrantConfig({ id: route.query.id as string, benefitId })
        }

        if (response && response.data) {
          propInfo.value = response.data
        }
      } catch (error) {
        console.error('获取规则详情失败:', error)
        ElMessage.error('获取规则详情失败')
      }
    }
  } finally {
    isLoading.value = false
  }
})
</script>

<style scoped lang="scss">
.expirle-rule {
  background: #fff;
  padding: 20px;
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
