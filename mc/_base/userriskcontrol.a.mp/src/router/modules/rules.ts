import type { RouteRecordRaw } from 'vue-router'
// import Layout from '@/layout/index.vue'
import { flattenRouter } from '@/utils/index'
import qyPermisstion from '@/utils/permission_config'
const useLayout = false // 是否使用layout，使用基座为false

// 用户中心黑名单
const userRoute = [
  {
    path: 'blacklist',
    name: 'BlackListIndex',
    component: () => import('@/views/user/blacklist.vue'),
    meta: {
      title: '用户黑名单',
      permission: [qyPermisstion.RiskInterceptRecord,qyPermisstion.RiskBlackListManage,qyPermisstion.RiskWhiteListManage,qyPermisstion.RiskInterceptRecordExport],
    },
  },
]

let routerData = [
  {
    path: '/a/userriskcontrol',
    meta: {
      title: '用户黑名单',
    },
    children: [...userRoute],
  },
]

if (!useLayout) {
  routerData = flattenRouter(routerData)
}

const data: Array<RouteRecordRaw> = routerData

export default data
