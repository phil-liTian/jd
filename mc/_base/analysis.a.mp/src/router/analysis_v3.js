import BI_config from '@/utils/config'
export const analysis_v3 = {
  // path: BI_config.analysisProxy ? `/analysis/v3/` : `/v3/`,
  path: `${BI_config.analysisProxy}/v3/`,
  name: 'v3Layout',
  component: () => import('@/views/v3/v3Layout.vue'),
  children: [
    {
      path: 'behavior/:projectID/:bookmarkId?',
      name: 'v3Behavior',
      component: () => import('@/views/v3/Behavior/index.vue'),
      meta: { name: '事件分析', code: 'analysis', points: 'BI_M0001' },
    },
    {
      path: 'attribute/:projectID/:bookmarkId?',
      name: 'v3Attribute',
      component: () => import('@/views/v3/Attribute/index.vue'),
      meta: { name: '主体分析', code: 'analysis', points: 'BI_M0002' },
    },
  ],
}
