<route lang="json">
{
  "name": "accountRuleAdd",
  "meta": {
    "auth": true,
    "title": "账户发放规则新增"
  }
}
</route>

<template>
  <div class="page-main account-manage">
    <div class="page-header">
      <h2>账户运营</h2>
      <accountTree @change-account="changeAccount" />
    </div>
    <ruleConfig v-if="checkAccount" :key="checkAccount.id" :accountInfo="checkAccount" />
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { getLocalesKey } from '@/i18n'
import ruleConfig from './ruleConfig/index.vue'
import accountTree from '../components/accountTree.vue'
import storGlobal from '@/stores'
const globalStore = storGlobal()

const router = useRouter()

const checkAccount = ref('')
const changeAccount = (item) => {
  checkAccount.value = item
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
