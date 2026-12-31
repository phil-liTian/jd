<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar" style="border-bottom: 0">{{ $route.meta.title }}</div>
      <el-tabs v-model="type" @tab-click="handleClick">
        <el-tab-pane label="群二维码" :name="2">
          <template v-if="checkPermission(qyPermisstion.CorpGroupQrCodeList)">
            <customer-base v-if="pageType == 2"></customer-base>
          </template>
        </el-tab-pane>
        <el-tab-pane label="联系人二维码" :name="1">
          <template v-if="checkPermission(qyPermisstion.ContactQrCodeList)">
            <customer-contact v-if="pageType == 1"></customer-contact>
          </template>
        </el-tab-pane>
        <el-tab-pane v-if="customerAcquisition == 1" label="获客助手" :name="3">
          <template v-if="checkPermission(qyPermisstion.CustomerAcquisitionList)">
            <customer-assistant v-if="pageType == 3"></customer-assistant>
          </template>
        </el-tab-pane>
      </el-tabs>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { useRouter, useRoute } from 'vue-router'
import customerContact from './customerContact/list.vue'
import customerBase from './customerBase/list.vue'
import customerAssistant from './customerAssistant/list.vue'
import type { TabsPaneContext } from 'element-plus'
import { ElMessage } from 'element-plus'
import { ref, onMounted, getCurrentInstance } from 'vue'
import { configGetByMallId } from '@/api/wecom/account'

const route = useRoute()
const use_Router = useRouter()
const cbId = ref(route.query.cbId || 0) // 品牌Id
const mallID = ref(route.query.mallID || route.query.cbId || 0)
const type = ref(Number(route.query.type) || 2)
const pageType = ref(Number(route.query.type) || 2)
const customerAcquisition = ref(0) //获客助手 0: 关闭 1：开启
let { proxy } = getCurrentInstance()

const checkPagePermission = () => {
  const noPermission = [
    {
      isFalse: pageType.value == 2 && !proxy.checkPermission(proxy.qyPermisstion.CorpGroupQrCodeList),
    },
    {
      isFalse: pageType.value == 1 && !proxy.checkPermission(proxy.qyPermisstion.ContactQrCodeList),
    },
    {
      isFalse: pageType.value == 3 && !proxy.checkPermission(proxy.qyPermisstion.CustomerAcquisitionList),
    },
  ]
  if (noPermission.some((item) => item.isFalse)) {
    ElMessage.error('无访问权限')
  }
}

const handleClick = (tab: TabsPaneContext, event: Event) => {
  use_Router.push({
    path: '/a/wecom/community/code/list',
    query: cbId.value
      ? {
          cbId: mallID.value,
          type: tab.props.name,
        }
      : {
          mallID: mallID.value,
          type: tab.props.name,
        },
  })
}

const getConfigGetByMallId = async () => {
  const res: any = await configGetByMallId({
    mallId: mallID.value,
  })
  if (res.bizCode === 1 && res.data) {
    customerAcquisition.value = res.data.customerAcquisition
  }
}

onMounted(() => {
  checkPagePermission()
  getConfigGetByMallId()
})
</script>

<style lang="scss" scoped></style>
