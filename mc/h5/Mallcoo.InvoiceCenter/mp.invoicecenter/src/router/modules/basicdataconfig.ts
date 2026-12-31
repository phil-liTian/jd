import { RouteRecordRaw } from 'vue-router';
import Layout from '@/layout/index.vue'


const basicdataconfig : Array<RouteRecordRaw> = [
  {
    path: '/a/invoicecenter/basicdata',
    component: Layout,
    children: [
      {
        path: 'basicdataconfiglist',
        name: 'BasicDataConfigList',
        meta: {
          title: '基础数据配置列表',
          // activeMenu: 'OrderManage',
          desc: '基础数据配置列表'
        },
        component: () => import('@/views/basicdata/basicdataconfiglist.vue')
      },
      {
        path: 'basicfieldconfiglist',
        name: 'BasicFieldConfigList',
        meta: {
          title: '开票字段配置列表',
          // activeMenu: 'OrderManage',
          desc: '开票字段配置列表'
        },
        component: () => import('@/views/basicdata/basicfieldconfiglist.vue')
      }
    ]
  }]

export default basicdataconfig