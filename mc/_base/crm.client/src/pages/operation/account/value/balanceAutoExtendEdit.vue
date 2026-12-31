<route lang="json">
{
  "name": "balanceAutoExtendEdit",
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
      <accountTree @change-account="changeAccount" />
    </div>
    <ruleConfig v-if="checkAccount && (!route.query.id || postponeConfigInfo)" :key="checkAccount.id" :accountInfo="checkAccount" :propInfo="postponeConfigInfo" />
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { getLocalesKey } from '@/i18n'
import ruleConfig from './balanceAutoExtendRuleConfig/index.vue'
import accountTree from '../components/accountTree.vue'
import { postValuePostponeConfigGetById, postValuePostponeConfigEdit } from '@/api/operation/account'
import storGlobal from '@/stores'
const globalStore = storGlobal()

const router = useRouter()
const route = useRoute()
const pageType = route.query.type

const checkAccount = ref('')
const changeAccount = (item) => {
  checkAccount.value = item
  init()
}
const postponeConfigInfo = ref('')
const init = async () => {
  if (pageType == 'edit') {
    await postValuePostponeConfigEdit({ id: Number(route.query.id), accountSettingId: checkAccount.value.id }).then((res) => {
      postponeConfigInfo.value = res?.data
    })
  } else {
    await postValuePostponeConfigGetById({ id: Number(route.query.id), accountSettingId: checkAccount.value.id }).then((res) => {
      postponeConfigInfo.value = res?.data
    })
  }
}
onMounted(() => {})
</script>

<style scoped lang="scss">
.page-header {
  display: flex;
  align-items: center;
}
.page-breadcrumb {
  height: auto;
  padding: 15px;
  margin-bottom: 15px;
  border: 1px solid #ebeef5;
}
</style>
