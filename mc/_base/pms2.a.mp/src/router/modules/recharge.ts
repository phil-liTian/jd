import { RouteRecordRaw } from 'vue-router'
import Layout from '@/layout/index.vue'

const recharge: Array<RouteRecordRaw> = [
    {
        path: '/a/pms2/recharge/order',
        component: Layout,
        children: [
            {
                path: 'manage',
                name: 'RechargeOrderManage',
                meta: {
                    title: '充值订单管理',
                    permisstion: ['CheckPmsChargeOrderGet'],
                    keepAlive: true,
                },
                component: () => import('@/views/recharge/order/manage.vue'),
            },
        ],
    },
    {
        path: '/a/pms2/recharge/order/mall',
        component: Layout,
        children: [
            {
                path: 'manage',
                name: 'RechargeOrderMallManage',
                meta: {
                    title: '充值订单管理',
                    appId: '5',
                    permisstion: ['CheckPmsChargeOrderGet_Mall'],
                    keepAlive: true,
                },
                component: () => import('@/views/recharge/order/mall/manage.vue'),
            },
        ],
    },
    {
        path: '/a/pms2/recharge/applys',
        component: Layout,
        children: [
            {
                path: 'add',
                name: 'RechargeAddApplys',
                meta: {
                    title: '付费充值下单',
                    activeMenu: 'RechargeOrderManage',
                    desc: '付费充值下单(pay),付费充值下单-无合同补录(additional),试用订单下单(trial),赠送订单下单(give),补缴订单下单(repair)',
                    titleOption: {
                        pay: '付费充值下单',
                        additional: '付费充值下单-无合同补录',
                        trial: '试用订单下单',
                        give: '赠送订单下单',
                        repair: '补缴订单下单',
                    },
                    titleProp: 'd',
                    permisstion: ['CheckPmsChargeOrderSave']
                },
                component: () => import('@/views/recharge/applys/add.vue')
            },
            {
                path: 'affirm',
                name: 'RechargeAffirmApplys',
                meta: {
                    title: '付费充值审批-双签',
                    activeMenu: 'RechargeOrderManage',
                    desc: '付费充值审批-双签(sign),付费充值审批-无合同(nocontract),无合同补录审批(additional),试用充值订单审批(trial),赠送充值订单审批(give),补缴充值订单审批(repair)',
                    titleOption: {
                        sign: '付费充值审批-双签',
                        nocontract: '付费充值审批-无合同',
                        additional: '无合同补录审批',
                        trial: '试用充值订单审批',
                        give: '赠送充值订单审批',
                        repair: '补缴充值订单审批',
                    },
                    titleProp: 'd',
                    permisstion: ['CheckPmsChargeOrderGet']
                },
                component: () => import('@/views/recharge/applys/affirm.vue')
            },
        ],
    },
    {
        path: '/a/pms2/recharge/subOrder',
        component: Layout,
        children: [
            {
                path: 'manage',
                name: 'RechargeSubOrderManage',
                meta: {
                    title: '充值子订单管理',
                    permisstion: ['CheckPmsChargeOrderItemGet'],
                    keepAlive: true,
                },
                component: () => import('@/views/recharge/subOrder/manage.vue'),
            },
        ],
    },
    {
        path: '/a/pms2/recharge/subOrder/mall',
        component: Layout,
        children: [
            {
                path: 'manage',
                name: 'RechargeSubOrderMallManage',
                meta: {
                    title: '充值子订单管理',
                    appId: '5',
                    permisstion: ['CheckPmsChargeOrderItemGet_Mall'],
                    keepAlive: true,
                },
                component: () => import('@/views/recharge/subOrder/mall/manage.vue'),
            },
        ],
    },
    {
        path: '/a/pms2/recharge/productUsage',
        component: Layout,
        children: [
            {
                path: 'manage',
                name: 'RechargeProductUsageManage',
                meta: {
                    title: '产品使用管理',
                    permisstion: ['CheckPmsChargeMaintGet'],
                    keepAlive: true,
                },
                component: () => import('@/views/recharge/productUsage/manage.vue'),
            },
        ],
    },
    {
        path: '/a/pms2/recharge/productUsage/mall',
        component: Layout,
        children: [
            {
                path: 'manage',
                name: 'RechargeProductUsageMallManage',
                meta: {
                    title: '产品使用管理',
                    appId: '5',
                    permisstion: ['CheckPmsChargeMaintGet_Mall'],
                    keepAlive: true,
                },
                component: () => import('@/views/recharge/productUsage/mall/manage.vue'),
            },
        ],
    },
    {
        path: '/a/pms2/recharge/fundChange',
        component: Layout,
        children: [
            {
                path: 'list',
                name: 'RechargeFundChangeList',
                meta: {
                    title: '资金变更流水单列表',
                    permisstion: ['CheckPmsChargeFeeListGet'],
                    keepAlive: true,
                },
                component: () => import('@/views/recharge/fundChange/list.vue'),
            },
        ],
    },
    {
        path: '/a/pms2/recharge/fundChange/mall',
        component: Layout,
        children: [
            {
                path: 'list',
                name: 'RechargeFundChangeMallList',
                meta: {
                    title: '资金变更流水单列表',
                    appId: '5',
                    permisstion: ['CheckPmsChargeFeeListGet_Mall'],
                    keepAlive: true,
                },
                component: () => import('@/views/recharge/fundChange/mall/list.vue'),
            },
        ],
    },
    {
        path: '/a/pms2/recharge/charging',
        component: Layout,
        children: [
            {
                path: 'list',
                name: 'RechargeChargingList',
                meta: {
                    title: '计费流水单列表',
                    permisstion: ['CheckPmsChargeInvokeListGet'],
                    keepAlive: true,
                },
                component: () => import('@/views/recharge/charging/list.vue'),
            },
        ],
    },
    {
        path: '/a/pms2/recharge/charging/mall',
        component: Layout,
        children: [
            {
                path: 'list',
                name: 'RechargeChargingMallList',
                meta: {
                    title: '计费流水单列表',
                    appId: '5',
                    permisstion: ['CheckPmsChargeInvokeListGet_Mall'],
                    keepAlive: true,
                },
                component: () => import('@/views/recharge/charging/mall/list.vue'),
            },
        ],
    },
]

export default recharge
