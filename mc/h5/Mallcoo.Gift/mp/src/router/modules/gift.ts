import type { RouteRecordRaw } from 'vue-router'
// import Layout from '@/layout/index.vue'
import { flattenRouter } from '@/utils/index'
const useLayout = false // 是否使用layout，使用基座为false

// 对话配置
const giftConfigRoute = [
  {
    path: 'GiftConfig',
    name: 'GiftConfig',
    component: () => import('@/views/gift/config/index.vue'),
    meta: {
      title: '全局配置',
      permission: ['GiftConfig'],
    },
  },
]

// 礼品设置
const giftRoute = [
  {
    path: 'Gift',
    children: [
      {
        path: 'List',
        name: 'GiftList',
        component: () => import('@/views/gift/info/list.vue'),
        meta: {
          title: '礼品列表',
          permission: ['GiftList'],
        },
      },
      {
        path: 'Gift/List',
        name: 'GiftList_Gift',
        component: () => import('@/views/gift/info/list.vue'),
        props: true,
        meta: {
          title: '礼品列表',
          activeMenu: 'GiftList',
          permission: ['GiftList'],
        },
      },
      {
        path: 'Edit',
        name: 'GiftEdit',
        component: () => import('@/views/gift/info/edit.vue'),
        meta: {
          title: '礼品详情',
          activeMenu: 'GiftList',
          permission: ['GiftList'],
        },
      },
      {
        path: 'Gift/Edit/:id',
        name: 'GiftEdit_id',
        component: () => import('@/views/gift/info/edit.vue'),
        props: true,
        meta: {
          title: '礼品详情',
          activeMenu: 'GiftList',
          permission: ['GiftList'],
        },
      },
      {
        path: 'GiftExchange/List',
        name: 'GiftExchangeList_Gift',
        component: () => import('@/views/gift/giftExchange/index.vue'),
        props: true,
        meta: {
          title: '客服台兑礼',
          activeMenu: 'GiftExchangeList',
          permission: ['MpExchangeGiftList'],
        },
      }
    ],
  },
]

// 订单管理
const giftOrderRoute = [
  {
    path: 'GiftOrder',
    children: [
      {
        path: 'List',
        name: 'GiftOrderList',
        component: () => import('@/views/gift/order/list.vue'),
        meta: {
          title: '礼品订单',
          permission: ['GiftExchangeRecordList'],
        },
      },
    ],
  },
]

// 订单管理
const refundOrderRoute = [
  {
    path: 'RefundOrder',
    children: [
      {
        path: 'List',
        name: 'RefundOrderList',
        component: () => import('@/views/gift/refundOrder/list.vue'),
        meta: {
          title: '礼品退单',
          permission: ['RefundOrderList'],
        },
      },
    ],
  },
]

// 订单管理
const giftExchangeRoute = [
  {
    path: 'GiftExchange',
    children: [
      {
        path: 'List',
        name: 'GiftExchangeList',
        component: () => import('@/views/gift/giftExchange/index.vue'),
        meta: {
          title: '客服台兑礼',
          permission: ['MpExchangeGiftList'],
        },
      },
    ],
  },
]

// 礼品分类
const giftCategoryRoute = [
  {
    path: 'GiftCategory',
    children: [
      {
        path: 'List',
        name: 'GiftCategoryList',
        component: () => import('@/views/gift/giftCategory/list.vue'),
        meta: {
          title: '礼品分类',
          permission: ['GiftCateogryList'],
        },
      },
      {
        path: 'Edit',
        name: 'GiftCategoryEdit',
        component: () => import('@/views/gift/giftCategory/edit.vue'),
        meta: {
          title: '礼品分类编辑',
          activeMenu: 'GiftCategoryList',
          permission: ['GiftCateogryEdit'],
        },
      },
    ],
  },
]

// 优惠核心
const giftPreferentialRoute = [
  {
    path: 'Preferential',
    children: [
      {
        path: 'Index',
        name: 'PreferentialIndex',
        component: () => import('@/views/gift/preferential/list.vue'),
        meta: {
          title: '积分换礼优惠配置',
          permission: ['PreferentialConfig'],
        },
      },
      {
        path: 'CouponDeduction',
        name: 'PreferentialCouponDeduction',
        component: () => import('@/views/gift/preferential/couponDeduction.vue'),
        meta: {
          title: '券抵扣',
          activeMenu: 'PreferentialIndex',
          permission: ['PreferentialConfig'],
        },
      },
    ],
  },
]

// 兑换码管理
const redeemCodeRoute = [
  {
    path: 'RedeemCode',
    children: [
      {
        path: 'List',
        name: 'RedeemCodeList',
        component: () => import('@/views/redeem/redeemCode/list.vue'),
        meta: {
          title: '兑换码管理',
          permission: ['RedeemCodeList'],
        },
      },
      {
        path: 'Edit',
        name: 'RedeemCodeEdit',
        component: () => import('@/views/redeem/redeemCode/edit.vue'),
        meta: {
          title: '新增兑换码',
          activeMenu: 'RedeemCodeList',
          permission: ['RedeemCodeEdit'],
        },
      },
      {
        path: 'View',
        name: 'RedeemCodeView',
        component: () => import('@/views/redeem/redeemCode/view.vue'),
        meta: {
          title: '查看兑换码',
          activeMenu: 'RedeemCodeList',
          permission: ['RedeemCodeView'],
        },
      },
      {
        path: 'Config',
        name: 'RedeemCodeConfig',
        component: () => import('@/views/redeem/redeemCode/config.vue'),
        meta: {
          title: '兑换码配置',
          activeMenu: 'RedeemCodeList',
          permission: ['RedeemCodeConfig'],
        },
      },
    ],
  },
]

// 兑换码记录
const redeemRecordRoute = [
  {
    path: 'RedeemRecord',
    children: [
      {
        path: 'List',
        name: 'RedeemRecordList',
        component: () => import('@/views/redeem/redeemRecord/list.vue'),
        meta: {
          title: '兑换记录',
          permission: ['RedeemRecordList'],
        },
      },
    ],
  },
]

// 礼品设置
const testRoute = [
  {
    path: 'test',
    children: [
      {
        path: 'index',
        name: 'testIndex',
        component: () => import('@/views/test/index/index.vue'),
        meta: {
          title: '测试',
        },
      },
    ],
  },
]

let routerData = [
  {
    path: '/a/console/gift',
    meta: {
      title: '积分兑换',
    },
    children: [...giftConfigRoute, ...giftRoute, ...giftOrderRoute, ...refundOrderRoute, ...giftExchangeRoute, ...giftCategoryRoute, ...giftPreferentialRoute, ...redeemCodeRoute, ...redeemRecordRoute, ...testRoute],
  },
]

if (!useLayout) {
  routerData = flattenRouter(routerData)
}

const data: Array<RouteRecordRaw> = routerData

export default data
