<route lang="json">
{
  "name": "accountRuleList",
  "meta": {
    "auth": true,
    "title": "账户规则"
  }
}
</route>

<template>
  <div class="page-main account-manage">
    <div class="page-header">
      <h2>账户规则</h2>
      <accountTree @change-account="changeAccount" />
    </div>
    <el-tabs v-model="activeName" @tab-click="handleClick">
      <el-tab-pane v-for="item in tabsList" :name="item.value">
        <template #label>
          <span><i class="el-icon-date"></i> {{ item.name }}</span>
        </template>
        <grantTable :key="checkAccount.id" v-if="activeName == 1 && checkAccount" :accountInfo="checkAccount" />
      </el-tab-pane>
    </el-tabs>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onBeforeMount } from 'vue'
import { useRouter } from 'vue-router'
import { getLocalesKey } from '@/i18n'
import grantTable from './grantTabs/grantTable.vue'
import accountTree from '../components/accountTree.vue'
import storGlobal from '@/stores'
const globalStore = storGlobal()

const router = useRouter()

const tabsList = [
  {
    name: '账户发放规则',
    value: 1,
    icon: ''
  }
]
const activeName = ref(1)
const handleClick = (tab, event) => {
  console.log(tab, event)
}

const checkAccount = ref('')
const changeAccount = (item) => {
  checkAccount.value = item
}

onBeforeMount(() => {
  // 进入页面时重置缓存，使 accountTree 组件重新请求数据
  globalStore.loyaltyProgramValueAccountTree = {}
})

onMounted(() => {})
</script>

<style scoped lang="scss">
.page-header {
  display: flex;
  align-items: center;
}
:deep(.el-tabs) {
  border: 1px solid #e5e7ed;
  .el-tabs__header {
    margin-bottom: 0;
    .el-tabs__nav-scroll {
      padding: 0 10px;
    }
  }
  .el-tabs__content {
    padding: 15px;
  }
  .el-tabs__nav-wrap:after {
    height: 1px;
  }
}
</style>
