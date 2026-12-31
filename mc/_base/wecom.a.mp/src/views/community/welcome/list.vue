<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar" style="border-bottom: 0">{{ $route.meta.title }}</div>
      <el-tabs v-model="type" @tab-click="handleClick">
        <el-tab-pane label="新客户欢迎语" :name="1">
          <template v-if="checkPermission(qyPermisstion.WelcomeConfig)">
            <customer-contact v-if="pageType == 1"></customer-contact>
          </template>
        </el-tab-pane>
        <el-tab-pane label="入群欢迎语" :name="2">
          <template v-if="checkPermission(qyPermisstion.WelcomeConfig)">
            <customer-base v-if="pageType == 2"></customer-base>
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
import type { TabsPaneContext } from 'element-plus'
import { ElMessage } from 'element-plus'
import { ref, onMounted, getCurrentInstance } from 'vue'

const route = useRoute()
const use_Router = useRouter()
const cbId = ref(route.query.cbId || 0) // 品牌Id
const mallID = ref(route.query.mallID || route.query.cbId || 0)
const type = ref(Number(route.query.type) || 1)
const pageType = ref(Number(route.query.type) || 1)
let { proxy } = getCurrentInstance()

const checkPagePermission = () => {
  const noPermission = [
    {
      isFalse: pageType.value == 1 && !proxy.checkPermission(proxy.qyPermisstion.WelcomeConfig),
    },
    {
      isFalse: pageType.value == 2 && !proxy.checkPermission(proxy.qyPermisstion.WelcomeConfig),
    },
  ]
  if (noPermission.some((item) => item.isFalse)) {
    ElMessage.error('无访问权限')
  }
}

const handleClick = (tab: TabsPaneContext, event: Event) => {
  use_Router.push({
    path: '/a/wecom/community/welcome/list',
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

onMounted(() => {
  checkPagePermission()
})
</script>

<style lang="scss" scoped></style>
