<template>
  <div class="header-r">
    <el-cascader v-model="accountId" :options="accountList" :props="{ label: 'name', value: 'id' }" :disabled="!!route.query.id" @change="changeAccount"></el-cascader>
    <span style="margin-left: 10px">计划ID：{{ currentPlan && currentPlan.no }}</span>
    <span style="margin-left: 10px">数值账户体系ID：{{ currentAccount && currentAccount.no }}</span>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { getLocalesKey } from '@/i18n'
import storGlobal from '@/stores'
import { saveLastSelection, findLastSelectedInTree, SelectionKey } from '@/utils/lastSelection'
import { getQueryValue, resolveTreeSelection, syncSelectionToQuery } from '@/utils/routeParams'
import { ElMessage } from 'element-plus'
const globalStore = storGlobal()
const route = useRoute()
const router = useRouter()

const emit = defineEmits('change-account')

const progId = ref()
// 入站支持标准参数 accountSettingId（外部系统直连），兼容旧参数 accountId（站内既有跳转）
const accountId = ref<any>(getQueryValue(route.query, 'accountSettingId', 'accountId') ? [null, Number(getQueryValue(route.query, 'accountSettingId', 'accountId'))] : [])
const currentPlan = ref({})
const currentAccount = ref({})
const accountList = ref([])
const initialized = ref(false)

const initLoyaltyProgramList = async () => {
  await globalStore.setLoyaltyProgramValueAccountTree()
  accountList.value = await globalStore.loyaltyProgramValueAccountTree
  // 选择优先级：URL 参数 > 上次选择 > 默认首个（URL 参数供用户中心等外部系统直连）
  const queryEntityId = getQueryValue(route.query, 'accountSettingId', 'accountId')
  const queryProgId = getQueryValue(route.query, 'progId')
  const fromQuery = queryEntityId ? resolveTreeSelection(accountList.value, queryEntityId, queryProgId || undefined) : null
  if (fromQuery) {
    currentPlan.value = fromQuery.parent
    progId.value = fromQuery.parent.id
    currentAccount.value = fromQuery.child
    // 父子同体（父节点无子级时 parent 与 child 是同一对象）才折叠为单段路径；
    // 不能用 id 等值比较——计划与体系是两张表，同一个数字会撞号（如 progId=3 / accountSettingId=3），
    // 撞号时折叠成 [父] 会导致级联选择器匹配不到完整路径，回显为「请选择」
    accountId.value = fromQuery.parent === fromQuery.child ? [fromQuery.parent.id] : [fromQuery.parent.id, fromQuery.child.id]
  } else {
    if (queryEntityId) {
      ElMessage.warning(`未找到数值账户体系 [${queryEntityId}]，已展示默认体系`)
    }
    // 优先尝试恢复上次选择
    const lastSelected = findLastSelectedInTree(SelectionKey.VALUE_ACCOUNT, accountList.value)
    if (lastSelected) {
      currentPlan.value = lastSelected.parent
      progId.value = lastSelected.parent.id
      currentAccount.value = lastSelected.child
      accountId.value = [lastSelected.parent.id, lastSelected.child.id]
    } else {
      const firstItem = accountList.value[0]
      if (firstItem) {
        currentPlan.value = firstItem
        progId.value = firstItem.id
        currentAccount.value = firstItem?.children[0] || firstItem
        const child = firstItem?.children[0]
        accountId.value = child ? [firstItem.id, child.id] : [firstItem.id]
      } else {
        // 集团无权限或无可用体系时树为空，保持未选择态并提示，不触发任何后续查询
        ElMessage.warning('当前集团下暂无可用数值账户体系，请切换集团或联系管理员开通权限')
      }
    }
  }
  // 保存当前选择到 localStorage
  if (currentAccount.value && currentAccount.value.id) {
    saveLastSelection(SelectionKey.VALUE_ACCOUNT, currentAccount.value.id)
  }
  emit('change-account', { ...currentAccount.value, progId: progId.value })
  initialized.value = true
}

const changeAccount = (item) => {
  // 初始化阶段忽略 cascader 因 options/v-model 变化触发的 @change
  if (!initialized.value) return
  const firstItem = accountList.value.find((x) => x.id == item[0])
  progId.value = firstItem?.id
  currentPlan.value = firstItem || {}
  currentAccount.value = firstItem && firstItem.children && firstItem.children.length ? firstItem.children.find((x) => x.id == item[1]) : firstItem
  accountId.value = item
  // 保存选中的值账户ID到 localStorage
  if (currentAccount.value && currentAccount.value.id) {
    saveLastSelection(SelectionKey.VALUE_ACCOUNT, currentAccount.value.id)
  }
  emit('change-account', { ...currentAccount.value, progId: progId.value })

  // 同步当前选择到 URL（标准参数 + 兼容旧参数），用户复制地址即可直达
  syncSelectionToQuery(router, route, {
    accountSettingId: currentAccount.value?.id,
    accountId: currentAccount.value?.id,
    progId: progId.value
  })
}

onMounted(() => {
  initLoyaltyProgramList()
})
</script>

<style scoped lang="scss">
.header-r {
  margin-left: 20px;
  :deep(.el-cascader) {
    width: 250px;
    margin-right: 10px;
  }
  span {
    color: #606266;
  }
}
</style>
