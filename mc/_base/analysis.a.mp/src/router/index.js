import Vue from 'vue'
import VueRouter from 'vue-router'
import BI_config from '@/utils/config'
Vue.use(VueRouter)
import { analysis_v3 } from './analysis_v3.js'
const routes = [
  {
    path: `${BI_config.analysisProxy}/`,
    name: 'Layoutv3',
    component: () => import('@/views/v3/v3Layout.vue'),
    children: [
      {
        path: 'behavior/:projectID/:bookmarkId?',
        name: 'Behavior',
        component: () => import('@/views/Behavior/index.vue'),
        meta: { name: '事件分析', code: 'analysis', points: 'BI_M0001' },
      },
      {
        path: 'attribute/:projectID/:bookmarkId?',
        name: 'Attribute',
        component: () => import('@/views/Attribute/index.vue'),
        meta: { name: '主体分析', code: 'analysis', points: 'BI_M0002' },
      },
      {
        path: 'segment/:projectID/:bookmarkId?',
        name: 'Segment',
        component: () => import('@/views/Segment/index.vue'),
        meta: { name: '分群分析', code: 'analysis', points: 'BI_M0003' },
      },
      {
        path: 'template/:projectID/:bookmarkId?',
        name: 'Template',
        component: () => import('@/views/Template/index.vue'),
        meta: { name: '模板分析', code: 'analysis', points: 'BI_M0004' },
      },
      {
        path: 'advance/:projectID/:bookmarkId?',
        name: 'Advance',
        component: () => import('@/views/Advance/index.vue'),
        meta: { name: '聚合分析', code: 'analysis', points: 'BI_M0105' },
      },
      {
        path: 'combinedList/:projectID',
        name: 'combinedList',
        component: () => import('@/views/Combination/List.vue'),
        meta: { name: '卡片组合', code: 'analysis', points: 'BI_M0106' },
      },
      {
        path: 'combination/:projectID/:bookmarkId?',
        name: 'combined',
        component: () => import('@/views/Combination/index.vue'),
        meta: { name: '卡片组合', code: 'analysis', points: 'BI_M0106' },
      },
      {
        path: 'bookmark/:projectID/:category',
        name: 'bookmark',
        component: () => import('@/views/Bookmark/index.vue'),
        meta: { name: '卡片管理', code: 'analysis', points: 'BI_M0005' },
      },
      {
        path: 'rfm/:projectID/:bookmarkId?',
        name: 'rfm',
        component: () => import('@/views/RFM/index.vue'),
        meta: { name: 'RFM分析', code: 'analysis', points: 'BI_M0011' },
      },
      {
        path: 'detaildata/:projectID',
        name: 'detaildata',
        component: () => import('@/views/Detaildata/index.vue'),
        meta: { name: '明细查询', code: 'analysis', points: 'BI_M0109' },
      },
      {
        path: 'editDetail/:projectID/:bookmarkId?',
        name: 'editDetail',
        component: () => import('@/views/Detaildata/detailSearch/edit.vue'),
        meta: { name: '明细查询', code: 'analysis', points: 'BI_M0005' },
      },
      {
        path: 'backupList/:projectID/:taskId?',
        name: 'backupList',
        component: () => import('@/views/Detaildata/detailBackups/backupList.vue'),
        meta: { name: '备份报表列表', code: 'analysis', points: 'BI_M0005' },
      },
      {
        path: 'offlinedata/:projectID',
        name: 'offlinedata',
        component: () => import('@/views/Offlinedata/index.vue'),
        meta: { name: '异步数据', code: 'analysis', points: 'BI_M0110' },
      },
      {
        path: 'asyncreport/:projectID/:bookmarkId?',
        name: 'asyncreport',
        component: () => import('@/views/Offlinedata/edit.vue'),
        meta: { name: '异步数据', code: 'analysis', points: 'BI_F0044' },
      },

      // 分群管理
      {
        path: 'segmentManage/list/:projectID',
        name: 'segmentManage',
        component: () => import('@/views/SegmentManage/list.vue'),
        meta: { name: '分群管理', code: 'analysis', points: 'BI_M1001' },
      },
      {
        path: 'segmentManage/build/:projectID/:bookmarkId?',
        name: 'segmentManagebuild',
        component: () => import('@/views/SegmentManage/index.vue'),
        meta: { name: '分群搭建', code: 'analysis' },
      },
      {
        path: 'segmentManage/detail/:projectID/:bookmarkId?',
        name: 'segmentManagedetail',
        component: () => import('@/views/SegmentManage/Detail/index.vue'),
        meta: { name: '分群详情', code: 'analysis' },
      },
      {
        path: 'insight/list/:projectID',
        name: 'insightlist',
        component: () => import('@/views/Insight/list.vue'),
        meta: { name: '用户画像洞察', points: 'BI_M1003' },
      },
      {
        path: 'insight/detail/:projectID',
        name: 'insightdistribution',
        component: () => import('@/views/Insight/distribution.vue'),
        meta: { name: '用户画像分析' },
      },
    ],
  },
  {
    path: `${BI_config.analysisProxy}/`,
    name: 'Layout',
    component: () => import('@/views/Layout.vue'),
    children: [
      {
        path: 'tag/default/:projectID',
        name: 'tagDefault',
        component: () => (BI_config.localMode == 'panasonic' ? import('@/views/Tag/tagTree/default.vue') : import('@/views/Tag/default.vue')),
        meta: { name: '预设标签', code: 'system', points: 'BI_M0006' },
      },
      {
        path: 'tag/category/:projectID',
        name: 'tagCategory',
        component: () => import('@/views/Tag/category.vue'),
        meta: { name: '标签分类', code: 'system', points: 'BI_M0007' },
      },
      {
        path: ':analysisType/builddefault/:labelType/:projectID/:tagID?',
        name: 'tagBuild',
        component: () => (BI_config.localMode == 'panasonic' ? import('@/views/Tag/tagTree/build.vue') : import('@/views/Tag/build.vue')),
        meta: { name: '预设标签', code: 'system', points: 'BI_M0006', website: 'bi' },
      },
      {
        path: ':analysisType/buildcustom/:labelType/:projectID/:tagID?',
        name: 'tagBuild',
        component: () => (BI_config.localMode == 'panasonic' ? import('@/views/Tag/tagTree/build.vue') : import('@/views/Tag/build.vue')),
        meta: { name: '标签列表', code: 'system', points: 'BI_M0008', website: 'bi' },
      },
      {
        path: ':analysisType/builddefault/:labelType/:projectID/category/:labelCategoryID',
        name: 'tagBuild',
        component: () => (BI_config.localMode == 'panasonic' ? import('@/views/Tag/tagTree/build.vue') : import('@/views/Tag/build.vue')),
        meta: { name: '预设标签', code: 'system', points: 'BI_M0006' },
      },
      {
        path: 'tag/list/:projectID/:tagType?',
        name: 'taglist',
        component: () => (BI_config.localMode == 'panasonic' ? import('@/views/Tag/tagTree/list.vue') : import('@/views/Tag/index.vue')),
        meta: { name: '标签列表', code: 'system', points: 'BI_M0008' },
      },
      {
        path: 'tag/history/:projectID/:tagID',
        name: 'tagHistory',
        component: () => import('@/views/Tag/history.vue'),
        meta: { name: '标签列表', code: 'system', points: 'BI_M0008' },
      },
      {
        path: 'tag/detail/:projectID/:tagID',
        name: 'tagDetail',
        component: () => import('@/views/Tag/detail/index.vue'),
        meta: { name: '标签列表', code: 'system', points: 'BI_M0008' },
      },
      {
        path: 'tag/import/:projectID',
        name: 'tagImport',
        component: () => import('@/views/Tag/import.vue'),
        meta: { name: 'Excel导入打标签', code: 'system', points: 'BI_M0009' },
      },
      {
        path: 'feature/list/:projectID',
        name: 'featurelist',
        component: () => import('@/views/CostomAttribute/index.vue'),
        meta: { name: '自定义属性列表', code: 'system', points: 'BI_M0009' },
      },
      {
        path: 'feature/edit/:projectID/:attributeID?',
        name: 'featureedit',
        component: () => import('@/views/CostomAttribute/edit.vue'),
        meta: { name: '自定义属性列表', code: 'system', points: 'BI_M0009' },
      },
      {
        path: 'bzlog/:projectID',
        name: 'bzlog',
        component: () => import('@/views/Bzlog/index.vue'),
        meta: { name: '操作日志' },
      },
      {
        path: 'visitlog/:projectID',
        name: 'visitLog',
        component: () => import('@/views/Visit/index.vue'),
        meta: { name: '访问日志' },
      },

      // 本地标签树
      {
        path: 'tagtree/default/:projectID',
        name: 'tagtreeDefault',
        component: () => import('@/views/Tag/tagTree/default.vue'),
        meta: { name: '预设标签', code: 'system', points: 'BI_M0006' },
      },
      {
        path: 'tagtree/list/:projectID/:tagType?',
        name: 'tagtreelist',
        component: () => import('@/views/Tag/tagTree/list.vue'),
        meta: { name: '标签列表', code: 'system', points: 'BI_M0008' },
      },
    ],
  },
  {
    path: `${BI_config.analysisProxy}/`,
    name: 'mLayout',
    component: () => import('@/views/mLayout.vue'),
    children: [
      {
        path: 'subscribe/:projectID',
        name: 'subscribe',
        component: () => import('@/views/Subscribe/index.vue'),
        meta: { name: '订阅管理', points: 'BI_M0108' },
      },
    ],
  },
  {
    path: `${BI_config.analysisProxy}/`,
    name: 'mLayout',
    component: () => import('@/views/mLayout.vue'),
    children: [
      {
        path: 'earlywarn/:projectID',
        name: 'earlywarn',
        component: () => import('@/views/Manages/Earlywarn/index.vue'),
        meta: { name: '预警管理', points: 'BI_M0111' },
      },
    ],
  },
  {
    path: `${BI_config.analysisProxy}/`,
    name: 'userList',
    component: () => import('@/views/userList.vue'),
    children: [
      {
        path: ':analysisType/entityList/:projectID/:actor',
        name: 'EntityList',
        component: () => import('@/views/EntityList/index.vue'),
        meta: { name: '实体列表', points: 'BI_F0003' },
      },
      {
        path: 'user/:projectID',
        name: 'user',
        component: () => import('@/views/User/index.vue'),
        meta: { name: '用户详情', points: 'BI_F0104' },
      },
      {
        path: 'user/sourceScater/:projectID',
        name: 'sourceScater',
        component: () => import('@/views/EntityList/allusersourceScatter.vue'),
        meta: { name: '全量用户来源分布' },
      },
      {
        path: `test/:projectID`,
        component: () => import('@/components/ai/index'),
        name: 'test',
        meta: { name: '测试AI组件', points: 'BI_F0104' },
      },
      {
        path: `midUserList/:projectID`,
        component: () => import('@/components/middlePage/midUserList.vue'),
        name: 'test22',
        meta: { name: '过渡页' },
      },
    ],
  },
  analysis_v3,
  {
    path: `${BI_config.analysisProxy}/404`,
    component: () => import('@/views/error-page/404'),
    hidden: true,
  },
  // 404 page must be placed at the end !!!
  // { path: '*', redirect: '/404', hidden: true },
]

const router = new VueRouter({
  mode: 'history',
  // base: '/',
  routes,
})

// 解决编程式路由往同一地址跳转时会报错的情况
const originalPush = VueRouter.prototype.push
const originalReplace = VueRouter.prototype.replace

// push
VueRouter.prototype.push = function push(location, onResolve, onReject) {
  if (onResolve || onReject) return originalPush.call(this, location, onResolve, onReject)
  return originalPush.call(this, location).catch(err => err)
}

//replace
VueRouter.prototype.replace = function push(location, onResolve, onReject) {
  if (onResolve || onReject) return originalReplace.call(this, location, onResolve, onReject)
  return originalReplace.call(this, location).catch(err => err)
}

export default router
