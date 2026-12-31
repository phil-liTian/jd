import Vue from 'vue'
import VueRouter from 'vue-router'
import BI_config from '@/utils/config'
import commonJs from '@/script/common.js'

import { projectRouter, permissionsRouter, downCenterRouter } from './modules/system'
import { trackRouter } from './modules/track'
import { dataCenterRouter } from './modules/dataCenter'

Vue.use(VueRouter)

const routes = [
  {
    path: `${BI_config.manageProxy}/manage/`,
    name: 'Layout',
    component: () => import('@/views/Layout.vue'),
    children: [
      // 项目管理
      ...projectRouter,
      // 权限管理
      ...permissionsRouter,
      // 下载管理
      ...downCenterRouter,
      // 埋点管理
      ...trackRouter,
      // 数据源管理
      ...dataCenterRouter,
      // 操作日志
      {
        path: 'bzlog',
        name: 'bzlog',
        component: () => import('@/views/Bzlog/index.vue'),
        meta: { name: '操作日志', points: 'BIM_M0002' },
      },
      {
        path: 'template',
        name: 'Template',
        component: () => import('@/views/Template/index.vue'),
        meta: { name: '模板管理', points: 'BIM_M0004' },
      },
      {
        path: 'template/addTemplate',
        name: 'addTemplate',
        component: () => import('@/views/Template/addTemplate.vue'),
        meta: { name: '新增模板', points: 'BIM_F0023' },
      },
      {
        path: 'template/addTemplate/:templateID',
        name: 'editTemplate',
        component: () => import('@/views/Template/addTemplate.vue'),
        meta: { name: '编辑模板', points: 'BIM_F0024' },
      },
      {
        path: 'metadata/event/:source/:eventID',
        name: 'eventmetadata',
        component: () => import('@/views/Metadata/eventProperty.vue'),
        meta: { name: '元数据管理', points: 'BIM_M0003' },
      },
      {
        path: 'metadata/enum/:source/:type',
        name: 'enumvaluedata',
        component: () => import('@/views/Metadata/enumValue.vue'),
        meta: { name: '枚举值管理', points: 'BIM_F0045' },
      },
    ],
  },
  {
    path: `${BI_config.manageProxy}/404`,
    component: () => import('@/views/error-page/404'),
    hidden: true,
  },
]

const router = new VueRouter({
  mode: 'history',
  // base: '/',
  routes,
})

export default router
