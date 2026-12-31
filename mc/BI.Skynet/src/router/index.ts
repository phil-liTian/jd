import { createRouter, createWebHistory, RouteRecordRaw } from 'vue-router'
import Cookies from 'js-cookie'

const routes: Array<RouteRecordRaw> = [
  {
    path: '/',
    name: 'Layout',
    component: () => import('@/views/Layout.vue'),
    redirect: '/Event',
    children: [
      {
        path: ':source?/Event',
        name: 'Event',
        component: () => import('@/views/Event/index.vue'),
        meta: { code: 'event' },
      },
      {
        path: ':source?/Event/batchAddBI/:eventID?',
        name: 'batchAddBI',
        component: () => import('@/views/Event/components/batchAddBI.vue'),
        meta: { code: 'event' },
      },
      {
        path: ':source?/Event/batchAddAPI/:eventID?/:apiID?',
        name: 'batchAddAPI',
        component: () => import('@/views/Event/components/batchAddAPI.vue'),
        meta: { code: 'event' },
      },
      {
        path: ':source?/Event/Filed/:eventID?',
        name: 'Filed',
        component: () => import('@/views/Event/field.vue'),
        meta: { code: 'field' },
      },
      {
        path: ':source?/Entity',
        name: 'Entity',
        component: () => import('@/views/Entity/index.vue'),
        meta: { code: 'entity' },
      },
      {
        path: ':source/category',
        name: 'Eventclass',
        component: () => import('@/views/Category/index.vue'),
        meta: { code: 'eventclass' },
      },
      {
        path: ':source/autoCompleteField',
        name: 'autoCompleteField',
        component: () => import('@/views/AutoCompleteField/index.vue'),
        meta: { code: 'autoCompleteField' },
      },
      {
        path: ':source?/EventPartition',
        name: 'EventPartition',
        component: () => import('@/views/EventPartition/index.vue'),
        meta: { code: 'eventpartition' },
      },
      {
        path: ':source?/ActiveEvent',
        name: 'ActiveEvent',
        component: () => import('@/views/ActiveEvent/index.vue'),
        meta: { code: 'activeevent' },
      },
      {
        path: ':source?/Enumeration',
        name: 'Enumeration',
        component: () => import('@/views/Enumeration/index.vue'),
        meta: { code: 'enumeration' },
      },
      {
        path: ':source?/EntityField',
        name: 'EntityField',
        component: () => import('@/views/Entity/entityField.vue'),
        meta: { code: 'entity' },
      },
      {
        path: 'SynchroManage',
        name: 'SynchroManage',
        component: () => import('@/views/Synchro/synchroManage.vue'),
        meta: { code: 'synchro' },
      },
      {
        path: ':source?/Version',
        name: 'Version',
        component: () => import('@/views/VersionManage/index.vue'),
        meta: { code: 'version' },
      },
      {
        path: 'businessTable',
        name: 'businessTable',
        component: () => import('@/views/customData/tableManage/index.vue'),
        meta: { code: 'business' },
      },
      {
        path: 'dataset',
        name: 'dataset',
        component: () => import('@/views/customData/customData/index.vue'),
        meta: { code: 'dataset' },
      },
      {
        path: 'dataset/relationManage',
        name: 'relationManage',
        component: () => import('@/views/customData/relationManage/index.vue'),
        meta: { code: 'dataset' },
      },

      {
        path: ':source?/biz',
        name: 'bizManage',
        component: () => import('@/views/Biz/index.vue'),
        meta: { code: 'biz' },
      },
      {
        path: ':source/measure',
        name: 'measure',
        component: () => import('@/views/Measure/index.vue'),
        meta: { code: 'measure' },
      },
    ],
  },
  {
    path: '/DataQuality',
    name: 'DataQuality',
    component: () => import('@/views/Layout.vue'),
    redirect: '/DataQuality/IncrementCheck',
    children: [
      {
        path: 'IncrementCheck',
        name: 'IncrementCheck',
        component: () => import('@/views/DataQuality/IncrementCheck/index.vue'),
        meta: { code: 'increment_check', title: '增量数据比对' },
      },
      {
        path: 'TotalCheck',
        name: 'TotalCheck',
        component: () => import('@/views/DataQuality/IncrementCheck/index.vue'),
        meta: { code: 'total_check', title: '全量数据巡检' },
      },
      {
        path: 'Diagnosis',
        name: 'Diagnosis',
        component: () => import('@/views/DataQuality/Diagnosis/index.vue'),
        meta: { code: 'diagnosis', title: '异常数据诊断' },
      },
      {
        path: 'Abnormal',
        name: 'Abnormal',
        component: () => import('@/views/DataQuality/Abnormal/index.vue'),
        meta: { code: 'abnormalEnum', title: '异常枚举监控' },
      },
    ],
  },
  {
    path: '/',
    name: 'baseevent',
    component: () => import('@/views/Layout.vue'),
    children: [
      {
        path: ':source?/baseevent/etl',
        name: 'baseeventetl',
        component: () => import('@/views/customDBEvent/List/index.vue'),
        meta: { code: 'data_etl' },
      },
      {
        path: 'baseevent/etl/edit',
        name: 'baseeventetledit',
        component: () => import('@/views/customDBEvent/Edit/index.vue'),
        meta: { code: 'data_etl' },
      },
    ],
  },
  {
    path: '/404',
    component: () => import('@/views/error-page/404.vue'),
  },
]

const router = createRouter({
  history: createWebHistory('/a/console/skynet/'),
  routes,
})
const tenantModes = ['parccentral', 'sunhungkai', 'wushang', 'tkl', 'bi', 'ob']
router.beforeEach(async (to, from, next) => {
  let source = to.params.source
  if (!source) {
    for (var tenantMode of tenantModes) {
      if (to.fullPath.toLowerCase().includes(`/${tenantMode}`)) {
        source = tenantMode
        break
      }
    }
  }
  source = source || 'bi'
  Cookies.set('source', source)
  if (to.matched.length == 0) {
    if (from.query && from.query.projectID && !(to.query && to.query.projectID)) {
      next({ path: `/${source}/event`, query: { ...to.query, projectID: from.query.projectID } })
    } else {
      next()
    }
  } else {
    if (from.query && from.query.projectID && !(to.query && to.query.projectID)) {
      next({ path: to.fullPath, query: { ...to.query, projectID: from.query.projectID } })
    } else {
      next()
    }
  }
})
export default router
