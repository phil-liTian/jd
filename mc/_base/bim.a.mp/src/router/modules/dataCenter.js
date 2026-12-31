export const dataCenterRouter = [
  {
    path: 'dataCenter/appid/index',
    name: 'appid',
    component: () => import('@/views/DataCenter/appid/appid.vue'),
    meta: { name: 'APPID列表', points: 'BIM_M0015' },
  },
  {
    path: 'dataCenter/appid/interface',
    name: 'apiinterface',
    component: () => import('@/views/DataCenter/appid/interface.vue'),
    meta: { name: 'API接口列表', points: 'BIM_M0016' },
  },

  {
    path: 'dataCenter/import/interface/statistics',
    name: 'apiImportStatistics',
    component: () => import('@/views/DataCenter/api/statistics.vue'),
    meta: { name: 'API导入数据统计', points: '后台_API数据权限_导入数据统计' },
  },
  {
    path: 'dataCenter/import/interface/filter',
    name: 'apiImportStatistics',
    component: () => import('@/views/DataCenter/api/filter.vue'),
    meta: { name: 'API数据过滤', points: 'BIM_M0022' },
  },
  {
    path: 'dataCenter/import/excel/:category/upload',
    name: 'excelImportTask',
    component: () => import('@/views/DataCenter/excel/upload.vue'),
    meta: { name: 'Excel文件_导入', points: 'BIM_F0027' },
  },
  {
    path: 'dataCenter/import/excel/statistics',
    name: 'excelImportStatistics',
    component: () => import('@/views/DataCenter/excel/statistics.vue'),
    meta: { name: 'Excel数据统计', points: 'BIM_M0007' },
  },
  {
    path: 'dataCenter/import/mp/statistics',
    name: 'mpImportStatistics',
    component: () => import('@/views/DataCenter/mp/statistics.vue'),
    meta: { name: 'MP数据统计', points: 'BIM_M0011' },
  },
  {
    path: 'dataCenter/import/interface/detail',
    name: 'apiImportDetail',
    component: () => import('@/views/DataCenter/api/detail.vue'),
    meta: { name: 'API导入明细', points: 'BIM_M0012' },
  },
  {
    path: 'dataCenter/import/excel/files',
    name: 'excelImportTaskList',
    component: () => import('@/views/DataCenter/excel/files.vue'),
    meta: { name: 'Excel文件列表', points: 'BIM_M0006' },
  },
  {
    path: 'dataCenter/targetMeasure',
    name: 'targetMeasure',
    component: () => import('@/views/DataCenter/targetMeasure/index.vue'),
    meta: { name: '经营目标值', points: 'BIM_M0013' },
  },
  {
    path: 'dataCenter/targetMeasure/:code',
    name: 'targetMeasureDataDetail',
    component: () => import('@/views/DataCenter/targetMeasure/detail.vue'),
    meta: { name: '数据明细', points: 'BIM_M0013' },
  },
]
