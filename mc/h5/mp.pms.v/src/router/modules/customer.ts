import { RouteRecordRaw } from 'vue-router'
import Layout from '@/layout/index.vue'

const recharge: Array<RouteRecordRaw> = [
  {
    path: '/a/pms2/customerManage',
    component: Layout,
    children: [
      {
        path: 'manage',
        name: 'CustomerManageManage',
        meta: {
          title: '客户管理',
          permisstion: ['GetCustomerList'],
          keepAlive: true,
        },
        component: () => import('@/views/customerManage/manage.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/customerManage/customer',
    component: Layout,
    children: [
      {
        path: 'manage',
        name: 'CustomerManageCustomerManage',
        meta: {
          title: '客户管理',
          permisstion: ['GetCustomerManageList'],
          keepAlive: true,
        },
        component: () => import('@/views/customerManage/customer/manage.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/customerManage',
    component: Layout,
    children: [
      {
        path: 'apply',
        name: 'CustomerManageApply',
        meta: {
          title: '新增客户',
          activeMenu: 'CustomerManageManage',
          permisstion: ['CustomerEdit'],
        },
        component: () => import('@/views/customerManage/apply.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/customer/order',
    component: Layout,
    children: [
      {
        path: 'manage',
        name: 'CustomerOrderManage',
        meta: {
          title: '客户主订单管理',
          permisstion: ['CustomerOrderApplyGet'],
          keepAlive: true,
        },
        component: () => import('@/views/customerRecharge/order/manage.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/customer/applys',
    component: Layout,
    children: [
      {
        path: 'add',
        name: 'CustomerAddApplys',
        meta: {
          title: '付费充值下单',
          activeMenu: 'CustomerOrderManage',
          desc: '付费充值下单(pay),付费充值下单-无合同补录(additional),免费订单下单(free)',
          titleOption: {
            pay: '付费充值下单',
            additional: '付费充值下单-无合同补录',
            free: '免费订单下单',
          },
          titleProp: 'd',
          permisstion: ['CustomerOrderApplyEdit'],
        },
        component: () => import('@/views/customerRecharge/applys/add.vue'),
      },
      {
        path: 'affirm',
        name: 'CustomerAffirmApplys',
        meta: {
          title: '付费充值审批-双签',
          activeMenu: 'CustomerOrderManage',
          desc: '付费订单审批-双签(pay),付费充值审批-无合同(nocontract),无合同补录审批(additional),免费订单订单审批(free)',
          titleOption: {
            pay: '付费充值审批-双签',
            nocontract: '付费充值审批-无合同',
            additional: '无合同补录审批',
            free: '免费订单订单审批',
          },
          titleProp: 'd',
          type: 'a',
          otherPermisstion: ['CustomerOrderApplyEdit'],
          permisstion: ['CustomerOrderApplyGetApprove'],
        },
        component: () => import('@/views/customerRecharge/applys/affirm.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/customer/custOrder',
    component: Layout,
    children: [
      {
        path: 'manage',
        name: 'CustomerCustOrderManage',
        meta: {
          title: '客户产品订单管理',
          permisstion: ['CustomerOrderItemApplyGet'],
          keepAlive: true,
        },
        component: () => import('@/views/customerRecharge/custOrder/manage.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/customer/custOrder/customer',
    component: Layout,
    children: [
      {
        path: 'manage',
        name: 'CustomerCustOrderCustomerManage',
        meta: {
          title: '产品订单管理',
          appId: '18',
          permisstion: ['Customer_OrderItemApplyGet'],
          keepAlive: true,
        },
        component: () => import('@/views/customerRecharge/custOrder/customer/manage.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/customer/productUsage',
    component: Layout,
    children: [
      {
        path: 'manage',
        name: 'CustomerProductUsageManage',
        meta: {
          title: '客户产品使用管理',
          permisstion: ['GetCustomerProductUseList'],
          keepAlive: true,
        },
        component: () => import('@/views/customerRecharge/productUsage/manage.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/customer/productUsage',
    component: Layout,
    children: [
      {
        path: 'relation',
        name: 'CustomerProductUsageRelation',
        meta: {
          title: '关联项目产品使用管理',
          activeMenu: 'CustomerProductUsageManage',
          permisstion: ['GetCustomerProductUseListRelation'],
        },
        component: () => import('@/views/customerRecharge/productUsage/relation.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/customer/productUsage/customer',
    component: Layout,
    children: [
      {
        path: 'manage',
        name: 'CustomerProductUsageCustomerManage',
        meta: {
          title: '产品使用管理',
          appId: '18',
          permisstion: ['GetCustomer_ProductUseList'],
          keepAlive: true,
        },
        component: () => import('@/views/customerRecharge/productUsage/customer/manage.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/customer/productUsage/customer',
    component: Layout,
    children: [
      {
        path: 'relation',
        name: 'CustomerProductUsageCustomerRelation',
        meta: {
          title: '关联项目产品使用管理',
          appId: '18',
          activeMenu: 'CustomerProductUsageCustomerManage',
          permisstion: ['GetCustomer_ProductUseListRelation'],
        },
        component: () => import('@/views/customerRecharge/productUsage/customer/relation.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/customer/productUsage/mall',
    component: Layout,
    children: [
      {
        path: 'manage',
        name: 'CustomerProductUsageMallManage',
        meta: {
          title: '产品使用管理',
          appId: '5',
          permisstion: ['GetMallCustomerProductUseListRelation'],
          keepAlive: true,
        },
        component: () => import('@/views/customerRecharge/productUsage/mall/manage.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/customer/recharge',
    component: Layout,
    children: [
      {
        path: 'manage',
        name: 'CustomerChargeManage',
        meta: {
          title: '客户产品充值单',
          permisstion: ['GetChargeProductOrderList'],
          keepAlive: true,
        },
        component: () => import('@/views/customerRecharge/recharge/manage.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/customer/recharge/customer',
    component: Layout,
    children: [
      {
        path: 'manage',
        name: 'CustomerChargeCustomerManage',
        meta: {
          title: '产品充值单',
          appId: '18',
          permisstion: ['Customer_ChargeProductOrderList'],
          keepAlive: true,
        },
        component: () => import('@/views/customerRecharge/recharge/customer/manage.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/customer/bill',
    component: Layout,
    children: [
      {
        path: 'list',
        name: 'CustomerBillList',
        meta: {
          title: '客户账单列表',
          permisstion: ['GetCustomerBillList'],
          keepAlive: true,
        },
        component: () => import('@/views/customerRecharge/bill/list.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/customer/bill/customer',
    component: Layout,
    children: [
      {
        path: 'list',
        name: 'CustomerBillCustomerList',
        meta: {
          title: '账单列表',
          appId: '18',
          permisstion: ['GetCustomer_BillList'],
          keepAlive: true,
        },
        component: () => import('@/views/customerRecharge/bill/customer/list.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/customer/charging',
    component: Layout,
    children: [
      {
        path: 'list',
        name: 'GetChargeInvokeList',
        meta: {
          title: '客户计费流水单列表',
          permisstion: ['CheckPmsChargeInvokeListGet'],
          keepAlive: true,
        },
        component: () => import('@/views/customerRecharge/charging/list.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/customer/charging',
    component: Layout,
    children: [
      {
        path: 'details',
        name: 'CustomerChargingDetails',
        meta: {
          title: '客户计费流水归属明细',
          permisstion: ['GetChargeInvokeDetailList'],
          keepAlive: true,
        },
        component: () => import('@/views/customerRecharge/charging/details.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/customer/charging/customer',
    component: Layout,
    children: [
      {
        path: 'list',
        name: 'CustomerChargingCustomerList',
        meta: {
          title: '计费流水单列表',
          appId: '18',
          permisstion: ['Customer_ChargeInvokeList'],
          keepAlive: true,
        },
        component: () => import('@/views/customerRecharge/charging/customer/list.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/customer/charging/customer',
    component: Layout,
    children: [
      {
        path: 'details',
        name: 'CustomerChargingCustomerDetails',
        meta: {
          title: '计费流水归属明细',
          appId: '18',
          permisstion: ['Customer_ChargeInvokeDetailList'],
          keepAlive: true,
        },
        component: () => import('@/views/customerRecharge/charging/customer/details.vue'),
      },
    ],
  },
]

export default recharge
