<route lang="json">
{
  "name": "accountManageList",
  "meta": {
    "auth": true,
    "title": "值账户设置"
  }
}
</route>

<template>
  <div class="page-main account-manage">
    <div class="page-header">
      <h2>值账户设置</h2>
      <accountTree @change-account="changeAccount" />
    </div>
    <el-tabs v-model="activeName" @tab-click="handleClick">
      <template v-for="item in tabsList" :key="item.value">
        <el-tab-pane v-if="!item.permission || checkPermission(item.permission)" :name="item.value">
          <template #label>
            <span><i class="el-icon-date"></i> {{ item.name }}</span>
          </template>
          <bizActionRule v-if="item.value === '1' && activeName === '1' && checkAccount" :key="checkAccount && checkAccount.id" :accountInfo="checkAccount" />
          <expireTable v-if="item.value === '2' && activeName === '2' && checkAccount" :key="checkAccount && checkAccount.id" :accountInfo="checkAccount" />
          <balanceAutoExtendTable v-if="item.value === '3' && activeName === '3' && checkAccount" :key="checkAccount && checkAccount.id" :accountInfo="checkAccount" />
          <basicinfo v-if="item.value === '4' && activeName === '4' && checkAccount" :key="checkAccount && checkAccount.id" :accountInfo="checkAccount" />
        </el-tab-pane>
      </template>
    </el-tabs>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onBeforeMount } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { getLocalesKey } from '@/i18n'
import expireTable from './expireTabs/expireTable.vue'
import basicinfo from './expireTabs/basicinfo.vue'
import bizActionRule from './expireTabs/bizActionRule.vue'
import balanceAutoExtendTable from './expireTabs/balanceAutoExtendTable.vue'
import accountTree from '../components/accountTree.vue'
import storGlobal from '@/stores'
import checkPermission from '@/utils/permission'

const globalStore = storGlobal()

const router = useRouter()
const route = useRoute()

const tabsList = [
  {
    name: '账户基础设置',
    value: '1',
    icon: '',
    permission: 'ValueActionruleQuery'
  },
  {
    name: '过期时间默认规则',
    value: '2',
    icon: '',
    permission: 'ValueExpireruleQuery'
  },
  {
    name: '余额自动延期规则',
    value: '3',
    icon: '',
    permission: 'ValuePostponeruleQuery'
  },
  // {
  //   name: '积分清零提醒',
  //   value: '3',
  //   icon: ''
  // },
  {
    name: '账户基本信息',
    value: '4',
    icon: '',
    permission: '' // 暂无对应权限点，空则始终展示；有码后填入即可
  }
]
const queryTab = route.query.tab as string | undefined
const visibleTabs = tabsList.filter((t) => !t.permission || checkPermission(t.permission))
const activeName = ref(
  visibleTabs.some((t) => t.value === queryTab)
    ? (queryTab as string)
    : (visibleTabs[0]?.value ?? '1')
)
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