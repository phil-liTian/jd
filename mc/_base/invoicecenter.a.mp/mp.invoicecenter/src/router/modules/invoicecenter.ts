import { RouteRecordRaw } from 'vue-router';
import Layout from '@/layout/index.vue'


const invoicecenter : Array<RouteRecordRaw> = [
  {
    path: '/a/invoicecenter/invoiceconfig',
    component: Layout,
    children: [
      {
        path: 'invoiceconfiglist',
        name: 'InvoiceConfigList',
        meta: {
          title: '开票配置列表',
          // activeMenu: 'InvoiceConfigList',
          desc: '开票配置列表',
          mall: true 
        },
        component: () => import('@/views/invoiceconfig/invoiceconfiglist.vue')
      },
      {
        path: 'invoiceconfig',
        name: 'invoiceConfig',
        meta: {
          title: '开票信息配置',
          activeMenu: 'InvoiceConfigList',
          desc: '开票配置',
          mall: true 
        },
        component: () => import('@/views/invoiceconfig/invoiceconfig.vue')
      }
    ]
  },
  {
    path: '/a/invoicecenter/invoiceorder',
    component: Layout,
    children: [
      {
        path: 'invoiceorderlist',
        name: 'InvoiceOrderList',
        meta: {
          title: '开票单列表',
          // activeMenu: 'OrderManage',
          desc: '开票单列表',
          mall: true 
        },
        component: () => import('@/views/invoiceorder/invoiceorderlist.vue')
      }
    ]
  },
  {
    path: '/a/invoicecenter/invoicefield',
    component: Layout,
    children: [
      {
        path: 'invoicefieldsetlist',
        name: 'InvoiceFieldSetList',
        meta: {
          title: '开票字段配置列表',
          // activeMenu: 'OrderManage',
          desc: '开票字段配置列表',
          mall: true 
        },
        component: () => import('@/views/invoicefield/invoicefieldsetlist.vue')
      }
    ]
  }]

export default invoicecenter