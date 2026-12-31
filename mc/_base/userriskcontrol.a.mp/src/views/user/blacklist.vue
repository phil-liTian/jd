<!--用户黑名单-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-container-box">
          <el-tabs v-model="type" @tab-click="handleClick">
            <el-tab-pane label="拦截记录" :name="1">
              <template v-if="checkPermission(qyPermisstion.RiskInterceptRecord)">
                <user-intercept></user-intercept>
              </template> 
            </el-tab-pane>
            <el-tab-pane label="黑名单管理" :name="2" v-if="hasblackps">
              <template v-if="checkPermission(qyPermisstion.RiskBlackListManage)">
                <user-black-list></user-black-list>
              </template>
            </el-tab-pane>
            <el-tab-pane label="白名单管理" :name="3" v-if="haswhiteps">
              <template v-if="checkPermission(qyPermisstion.RiskWhiteListManage)">
                <user-white-list></user-white-list>
              </template> 
            </el-tab-pane>
          </el-tabs>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { onMounted, ref, reactive, watchEffect } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import type { TabPaneName } from 'element-plus'
import userIntercept from './userIntercept/detail.vue'
import userWhiteList from './userWhiteList/detail.vue'
import userBlackList from './userBlackList/detail.vue'
const route = useRoute()
const use_Router = useRouter()
let { proxy } = getCurrentInstance() as any
const mallID = ref(route.query.mallID || '0')
import type { FormInstance } from 'element-plus'
const formDataRef = ref<FormInstance>()
const type = ref(Number(route.query.type) || 1)
const pageType = ref(Number(route.query.type) || 1)
const hasblackps = ref(false)
const haswhiteps = ref(false)

const checkPagePermission = () => {
  const noPermission = [
    {
      isFalse: pageType.value == 1 && !proxy.checkPermission(proxy.qyPermisstion.RiskInterceptRecord),
    },
    {
      isFalse: pageType.value == 2 && !proxy.checkPermission(proxy.qyPermisstion.RiskBlackListManage),
    },
    {
      isFalse: pageType.value == 3 && !proxy.checkPermission(proxy.qyPermisstion.RiskWhiteListManage),
    },
  ]
  if (noPermission.some((item) => item.isFalse)) {
    ElMessage.error('无访问权限')
  }
}
//切换一级tab
const handleClick = (tab: TabsPaneContext, event: Event) => {
  use_Router.push({
    path: '/a/userriskcontrol/blacklist',
    query: {
      mallID: mallID.value,
      type: tab.props.name,
    },
  })
}

onMounted(() => {
  checkPagePermission()
  hasblackps.value = proxy.checkPermission(proxy.qyPermisstion.RiskBlackListManage)
  haswhiteps.value = proxy.checkPermission(proxy.qyPermisstion.RiskWhiteListManage)
})

</script>
<style lang="scss" scoped>
.mg-tit-bar {
  display: flex;
  justify-content: space-between;
  height: 57px;
  line-height: 57px;
  padding: 0 20px;
  border-bottom: 1px solid #e4e7ed;
  background-color: #fff;
  h1 {
    margin: 0;
    font-size: 18px;
    color: #303133;
    line-height: 57px;
  }
}

.mg-container-box {
  margin: 20px 0 0 20px;
}

</style>
