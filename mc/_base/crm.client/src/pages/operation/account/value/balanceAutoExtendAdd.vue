<route lang="json">
{
  "name": "balanceAutoExtendAdd",
  "meta": {
    "auth": true,
    "title": "余额自动延期规则配置"
  }
}
</route>

<template>
  <div class="page-main account-manage">
    <div class="page-header">
      <h2>账户运营</h2>
      <div class="header-r">
        <el-cascader
          v-model="accountId"
          :options="accountList"
          :props="{ label: 'name', value: 'id' }"
          disabled
        />
        <span style="margin-left: 10px">计划ID：{{ currentPlan && currentPlan.no }}</span>
        <span style="margin-left: 10px">数值账户体系ID：{{ currentAccount && currentAccount.no }}</span>
      </div>
    </div>
    <ruleConfig v-if="checkAccount" :accountInfo="checkAccount" />
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import ruleConfig from './balanceAutoExtendRuleConfig/index.vue'
import storGlobal from '@/stores'
const globalStore = storGlobal()
const route = useRoute()

const accountId = ref<any>([])
const currentPlan = ref<any>({})
const currentAccount = ref<any>({})
const accountList = ref([])
const checkAccount = ref<any>(null)

onMounted(async () => {
  await globalStore.setLoyaltyProgramValueAccountTree()
  accountList.value = globalStore.loyaltyProgramValueAccountTree
  const queryAccountId = route.query.accountId
  if (queryAccountId) {
    accountList.value.forEach((x: any) => {
      if (x.children && x.children.length) {
        const findItem = x.children.find((c: any) => c.id == queryAccountId)
        if (findItem) {
          currentPlan.value = x
          currentAccount.value = findItem
          accountId.value = [x.id, findItem.id]
          checkAccount.value = { ...findItem, parentId: x.id }
        }
      } else {
        if (x.id == queryAccountId) {
          currentPlan.value = x
          currentAccount.value = x
          accountId.value = [x.id]
          checkAccount.value = { ...x }
        }
      }
    })
  }
})
</script>

<style scoped lang="scss">
.page-header {
  display: flex;
  align-items: center;
}
.header-r {
  margin-left: 20px;
  display: flex;
  align-items: center;
  :deep(.el-cascader) {
    width: 250px;
    margin-right: 10px;
  }
  span {
    color: #606266;
  }
}
.page-breadcrumb {
  height: auto;
  padding: 15px;
  margin-bottom: 15px;
  border: 1px solid #ebeef5;
}
</style>