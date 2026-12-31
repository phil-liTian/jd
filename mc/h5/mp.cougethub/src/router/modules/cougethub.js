import Layout from '@/layout'

const cougethub = [
  {
    path: '/a/cougethub',
    component: Layout,
    redirect: '/a/cougethub/list',
    name: 'cougethub',
    meta: { title: '领券中心', icon: 'contract' },
    children: [
      {
        path: 'list',
        component: () => import('@/views/cougethub/index.vue'),
        name: 'list',
        meta: { title: '投放管理列表', icon: 'cougethub', mall: true, permission: 'RuleList' },
      },
      {
        path: 'rule',
        component: () => import('@/views/cougethub/rule.vue'),
        name: 'rule',
        meta: { title: '券新增配置', icon: 'rule', mall: true, activeMenu: 'list', permission: 'RuleList' },
      },
      {
        path: 'detail',
        component: () => import('@/views/cougethub/detail.vue'),
        name: 'detail',
        meta: { title: '查看券配置', icon: 'detail', mall: true, activeMenu: 'list', permission: 'RuleList' },
      },
      {
        path: 'seniorrule',
        component: () => import('@/views/cougethub/seniorrule.vue'),
        name: 'seniorrule',
        meta: { title: '高级配置', icon: 'seniorrule', mall: true, activeMenu: 'list', permission: 'RuleList' },
      },
      {
        path: 'orderlist',
        component: () => import('@/views/cougethub/loglist.vue'),
        name: 'orderlist',
        meta: { title: '领取记录列表', icon: 'orderlist', mall: true, permission: 'OrderList' },
      },
      {
        path: 'noauth',
        component: () => import('@/views/auth/noauth'),
        name: 'noauth',
        meta: { title: '暂无权限', icon: 'list', mall: true },
      },
      {
        path: 'nopurchased',
        component: () => import('@/views/auth/nopurchased'),
        name: 'nopurchased',
        meta: { title: '您还未开通此服务', icon: 'list', mall: true },
      },
      {
        path: 'alicouponList',
        component: () => import('@/views/cougethub/alicouponList'),
        name: 'alicouponList',
        meta: { title: '第三方券列表', icon: 'alicouponList', mall: true, permission: 'OrderList' },
      },
      {
        path: 'aliRecordList',
        component: () => import('@/views/cougethub/aliRecordList'),
        name: 'aliRecordList',
        meta: { title: '领取记录列表', icon: 'aliRecordList', mall: true, permission: 'OrderList' },
      },
      {
        path: 'alicouponRules',
        component: () => import('@/views/cougethub/alicouponRules'),
        name: 'alicouponRules',
        meta: { title: '券投放配置', icon: 'alicouponRules', activeMenu: 'alicouponList', mall: true, permission: 'OrderList' },
      },
    ],
  },
]

export default cougethub
