import { RouteRecordRaw } from 'vue-router';
import Layout from '@/layout/index.vue'

const demo: Array<RouteRecordRaw> = [
  {
    path: '/a/pms2/',
    component: Layout,
    children: [
      {
        path: 'demo',
        name: 'Demo',
        meta: {
          title: 'demo',
        },
        component: () => import('@/views/demo.vue')
      }
    ],
    
  }
]

export default demo