import { RouteRecordRaw } from 'vue-router';
import Layout from '@/layout/index.vue'

const applys: Array<RouteRecordRaw> = [
  {
    path: '/a/pms2/applys',
    component: Layout,
    children: [
      {
        path: 'add',
        name: 'Addapplys',
        meta: {
          title: '首签合同下单',
          activeMenu: 'OrderManage',
          desc: '首签-申请开通,首签-补录合同(additional),维保-申请续保(renewal),',
          titleOption: {
            additional: '补录合同',
            renewal: '续保合同下单'
          },
          titleProp: 'd',
          permisstions: {
            additional: ['PmsOrderReplenish'],
            renewal: ['AddTestOrderManage']
          },
          permisstion: ['AddFirstOrderManage']
        },
        component: () => import('@/views/applys/add.vue')
      },
      {
        path: 'order',
        name: 'Orderapplys',
        meta: {
          title: '延期下单',
          activeMenu: 'OrderManage',
          desc: '延期-提交订单,试用-提交订单(trial),赠送-提交订单(given),',
          titleOption: {
            trial: '试用下单',
            given: '赠送下单'
          },
          titleProp: 'd',
          permisstions: {
            trial: ['AddTestOrderManage'],
            given: ['AddGiveOrderManage']
          },
          permisstion: ['AddDelayOrderManage']
        },
        component: () => import('@/views/applys/order.vue')
      },
      {
        path: 'approve',
        name: 'Approveapplys',
        meta: {
          title: '首签开通审批',
          activeMenu: 'OrderManage',
          desc: '首签-销管审批,无合同补录审批,维保-销管审批(maint),试用-销管审批(trial),赠送-销管审批(given)',
          titleOption: {
            additional: '无合同补录审批',
            maint: '维保合同订单审批',
            trial: '试用开通审批',
            given: '赠送开通审批',
          },
          titleProp: 'd',
          permisstion: ['PmsOrderApprove']
        },
        component: () => import('@/views/applys/approve.vue')
      },
      {
        path: 'affirm',
        name: 'Affirmapplys',
        meta: {
          title: '整单批量维保确认',
          activeMenu: 'OrderManage',
          desc: '首签-批量维保确认,维保-批量维保确认(maint),首签子订单-维保确认(approvechild),维保子订单-维保确认(maintchild),',
          titleOption: {
            maint: '批量维保确认',
            approvechild: '维保确认',
            maintchild: '维保确认',
          },
          titleProp: 'd',
          permisstion: ['PmsOrderMaintConfirm']
        },
        component: () => import('@/views/applys/affirm.vue')
      },
      {
        path: 'detail',
        name: 'Detailapplys',
        meta: {
          title: '查看订单',
          activeMenu: 'OrderManage',
          desc: '首签-查看订单,维保-查看订单(maint),',
          titleOption: {
            maint: '查看订单',
          },
          titleProp: 'd',
          permisstion: ['CheckPmsOrderDetail']
        },
        component: () => import('@/views/applys/detail.vue')
      },
      {
        path: 'batchOpe',
        name: 'BatchOpe',
        meta: {
          title: '实施节点批量操作',
          activeMenu: 'OrderManage',
        },
        component: () => import('@/views/applys/batchOpe.vue')
      }
    ],
    
  }
]

export default applys