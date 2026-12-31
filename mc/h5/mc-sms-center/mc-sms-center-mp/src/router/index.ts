import { createRouter, createWebHistory, RouteRecordRaw } from 'vue-router'
import smsSetting from './modules/smsSetting'
import smsRecord from './modules/smsRecord'
import smsTools from './modules/smsTools'
import balanceNotice from './modules/balanceNotice'

export const routes: Array<RouteRecordRaw> = [...smsSetting, ...smsRecord,...smsTools,...balanceNotice, { path: '/404', redirect: '/a/smscenter/404' }]

const router = createRouter({
  history: createWebHistory(),
  routes,
})

export default router
