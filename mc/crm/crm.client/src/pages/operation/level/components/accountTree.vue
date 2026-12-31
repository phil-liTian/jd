<template>
  <div class="header-r">
    <el-cascader v-model="accountId" :options="accountList" :props="{ label: 'name', value: 'id' }" :disabled="route.query.id" @change="changeAccount"></el-cascader>
    <span style="margin-left: 10px">层级体系ID：{{ currentAccount && currentAccount.no }}</span>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import { getLocalesKey } from '@/i18n'
import storGlobal from '@/stores'
import { saveLastSelection, findLastSelectedInTree, SelectionKey } from '@/utils/lastSelection'
import { getQueryValue, resolveTreeSelection, syncSelectionToQuery } from '@/utils/routeParams'
const globalStore = storGlobal()
const route = useRoute()
const router = useRouter()

const emit = defineEmits('change-account')

const progId = ref()
// 入站支持标准参数 tierSettingId（外部系统直连），兼容旧参数 accountId（站内既有跳转）
const accountId = ref(getQueryValue(route.query, 'tierSettingId', 'accountId') || '')
const currentAccount = ref({})
const accountList = ref([])

const initLoyaltyProgramList = async () => {
  await globalStore.setLoyaltyProgramTierSettingTree()
  accountList.value = await globalStore.loyaltyProgramTierSettingTree
  // 选择优先级：URL 参数 > 上次选择 > 默认首个（URL 参数供用户中心等外部系统直连）
  const queryEntityId = getQueryValue(route.query, 'tierSettingId', 'accountId')
  const queryProgId = getQueryValue(route.query, 'progId')
  const fromQuery = queryEntityId ? resolveTreeSelection(accountList.value, queryEntityId, queryProgId || undefined) : null
  if (fromQuery) {
    progId.value = fromQuery.parent.id
    currentAccount.value = fromQuery.child
  } else if (queryEntityId) {
    ElMessage.warning(`未找到层级体系 [${queryEntityId}]，已展示默认体系`)
  } else {
    // 优先尝试恢复上次选择
    const lastSelected = findLastSelectedInTree(SelectionKey.TIER_SETTING, accountList.value)
    if (lastSelected) {
      progId.value = lastSelected.parent.id
      currentAccount.value = lastSelected.child
    } else {
      const firstItem = accountList.value[0]
      if (firstItem) {
        progId.value = firstItem.id
        currentAccount.value = firstItem?.children[0] || firstItem
      } else {
        // 集团无权限或无可用体系时树为空，保持未选择态并提示，不触发任何后续查询
        ElMessage.warning('当前集团下暂无可用层级体系，请切换集团或联系管理员开通权限')
      }
    }
  }
  accountId.value = currentAccount.value?.id || ''
  // 保存当前选择到 localStorage
  if (accountId.value) {
    saveLastSelection(SelectionKey.TIER_SETTING, accountId.value)
  }
  initSubjectProperty()
}

const initSubjectProperty = async () => {
  emit('change-account', { ...currentAccount.value, progId: progId.value })
}

const changeAccount = (item) => {
  const firstItem = accountList.value.find((x) => x.id == item[0])
  progId.value = firstItem?.id
  currentAccount.value = firstItem && firstItem.children.length ? firstItem.children.find((x) => x.id == item[1]) : firstItem
  accountId.value = currentAccount.value?.id || ''

  // 保存选中的层级体系ID到 localStorage
  if (accountId.value) {
    saveLastSelection(SelectionKey.TIER_SETTING, accountId.value)
  }

  emit('change-account', { ...currentAccount.value, progId: progId.value })

  // 同步当前选择到 URL（标准参数 + 兼容旧参数），用户复制地址即可直达
  syncSelectionToQuery(router, route, {
    tierSettingId: accountId.value,
    accountId: accountId.value,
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
    width: 280px;
    margin-right: 10px;
  }
  span {
    color: #606266;
  }
}
</style>
