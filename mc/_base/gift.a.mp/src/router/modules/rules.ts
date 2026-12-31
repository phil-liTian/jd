import type { RouteRecordRaw } from 'vue-router'
import Layout from '@/layout/index.vue'
// const pages = import.meta.glob('../../views/**/page.ts', { eager: true, import: 'default' })
// const pageComps = import.meta.glob('../../views/**/index.vue')
// const routes = Object.entries(pages).map(([path, meta]) => {
//   const pageTSPath = path
//   path = path.replace('../../views', '').replace('/page.ts', '')
//   path = path || '/'
//   path = path.substring(1, path.length)
//   const name = path.split('/').filter(Boolean).join('-') || 'index'
//   const compPath = pageTSPath.replace('page.ts', 'index.vue')
//   return {
//     path,
//     name,
//     component: pageComps[compPath],
//     meta,
//   }
// })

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
    path: 'Gift/List',
    name: 'GiftList',
    component: () => import('@/views/gift/info/list.vue'),
    meta: {
      title: '礼品列表',
      permission: ['GiftList'],
    },
  },
  {
    path: 'Gift/Gift/List',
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
    path: 'Gift/Edit',
    name: 'GiftEdit',
    component: () => import('@/views/gift/info/edit.vue'),
    meta: {
      title: '礼品详情',
      activeMenu: 'GiftList',
      permission: ['GiftList'],
    },
  },
  {
    path: 'Gift/Gift/Edit/:id',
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
    path: 'Gift/GiftExchange/List',
    name: 'GiftExchangeList_Gift',
    component: () => import('@/views/gift/giftExchange/index.vue'),
    props: true,
    meta: {
      title: '客服台兑礼',
      activeMenu: 'GiftExchangeList',
      permission: ['MpExchangeGiftList'],
    },
  },
]

// 订单管理
const giftOrderRoute = [
  {
    path: 'GiftOrder/List',
    name: 'GiftOrderList',
    component: () => import('@/views/gift/order/list.vue'),
    meta: {
      title: '礼品订单',
      permission: ['GiftExchangeRecordList'],
    },
  },
]

// 订单管理
const refundOrderRoute = [
  {
    path: 'RefundOrder/List',
    name: 'RefundOrderList',
    component: () => import('@/views/gift/refundOrder/list.vue'),
    meta: {
      title: '礼品退单',
      permission: ['RefundOrderList'],
    },
  },
]

// 订单管理
const giftExchangeRoute = [
  {
    path: 'GiftExchange/List',
    name: 'GiftExchangeList',
    component: () => import('@/views/gift/giftExchange/index.vue'),
    meta: {
      title: '客服台兑礼',
      permission: ['MpExchangeGiftList'],
    },
  },
]

// 礼品分类
const giftCategoryRoute = [
  {
    path: 'GiftCategory/List',
    name: 'GiftCategoryList',
    component: () => import('@/views/gift/giftCategory/list.vue'),
    meta: {
      title: '礼品分类',
      permission: ['GiftCateogryList'],
    },
  },
  {
    path: 'GiftCategory/Edit',
    name: 'GiftCategoryEdit',
    component: () => import('@/views/gift/giftCategory/edit.vue'),
    meta: {
      title: '礼品分类编辑',
      activeMenu: 'GiftCategoryList',
      permission: ['GiftCateogryEdit'],
    },
  },
]

// 优惠核心
const giftPreferentialRoute = [
  {
    path: 'Preferential/Index',
    name: 'PreferentialIndex',
    component: () => import('@/views/gift/preferential/list.vue'),
    meta: {
      title: '积分换礼优惠配置',
      permission: ['PreferentialConfig'],
    },
  },
  {
    path: 'Preferential/CouponDeduction',
    name: 'PreferentialCouponDeduction',
    component: () => import('@/views/gift/preferential/couponDeduction.vue'),
    meta: {
      title: '券抵扣',
      activeMenu: 'PreferentialIndex',
      permission: ['PreferentialConfig'],
    },
  },
]

// 兑换码管理
const redeemCodeRoute = [
  {
    path: 'RedeemCode/List',
    name: 'RedeemCodeList',
    component: () => import('@/views/redeem/redeemCode/list.vue'),
    meta: {
      title: '兑换码管理',
      permission: ['RedeemCodeList'],
    },
  },
  {
    path: 'RedeemCode/Edit',
    name: 'RedeemCodeEdit',
    component: () => import('@/views/redeem/redeemCode/edit.vue'),
    meta: {
      title: '新增兑换码',
      activeMenu: 'RedeemCodeList',
      permission: ['RedeemCodeEdit'],
    },
  },
  {
    path: 'RedeemCode/View',
    name: 'RedeemCodeView',
    component: () => import('@/views/redeem/redeemCode/view.vue'),
    meta: {
      title: '查看兑换码',
      activeMenu: 'RedeemCodeList',
      permission: ['RedeemCodeView'],
    },
  },
  {
    path: 'RedeemCode/Config',
    name: 'RedeemCodeConfig',
    component: () => import('@/views/redeem/redeemCode/config.vue'),
    meta: {
      title: '兑换码配置',
      activeMenu: 'RedeemCodeList',
      permission: ['RedeemCodeConfig'],
    },
  },
]

// 兑换码记录
const redeemRecordRoute = [
  {
    path: 'RedeemRecord/List',
    name: 'RedeemRecordList',
    component: () => import('@/views/redeem/redeemRecord/list.vue'),
    meta: {
      title: '兑换记录',
      permission: ['RedeemRecordList'],
    },
  },
]

// 礼品设置
const testRoute = [
  {
    path: 'test/index',
    name: 'testIndex',
    component: () => import('@/views/test/index/index.vue'),
    meta: {
      title: '测试',
    },
  },
]

const routData: Array<RouteRecordRaw> = [
  {
    path: '/a/gift',
    component: Layout,
    meta: {
      title: '',
    },
    children: [
      ...giftConfigRoute,
      ...giftRoute,
      ...giftOrderRoute,
      ...refundOrderRoute,
      ...giftExchangeRoute,
      ...giftCategoryRoute,
      ...giftPreferentialRoute,
      ...redeemCodeRoute,
      ...redeemRecordRoute,
      ...testRoute,
    ],
  },
]

export default routData
