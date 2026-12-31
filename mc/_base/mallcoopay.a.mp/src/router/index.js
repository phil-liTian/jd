import Vue from 'vue'
import VueRouter from 'vue-router'

const originalPush = VueRouter.prototype.push
VueRouter.prototype.push = function push (location) {
  return originalPush.call(this, location).catch(err => err)
}

Vue.use(VueRouter)

/* Layout */
import Layout from '@/layout'
import auth from './modules/auth'

export const constantRoutes = [
  {
    path: '/a/mallcoopay/404',
    component: () => import('@/views/404'),
    // hidden: true,
  },
  ...auth,
  {
    path: '/a/mallcoopay',
    component: Layout,
    redirect: '/a/mallcoopay/dashboard',
    children: [
      {
        path: 'dashboard',
        component: () => import('@/views/home/index.vue'),
        name: 'Dashboard',
        meta: { title: 'Dashboard', icon: 'dashboard', affix: true, mall: true },
      },
      {
        path: 'businessManage',
        component: () => import('@/views/mallcoopay/businessManage/index.vue'),
        name: 'businessManage',
        meta: { title: '买单商户管理', icon: 'dashboard', affix: true, mall: true },
      },
      {
        path: 'payOrderList',
        component: () => import('@/views/mallcoopay/payOrderList/index.vue'),
        name: 'payOrderList',
        meta: { title: '买单订单', icon: 'dashboard', affix: true, mall: true },
      },
      {
        path: 'preferentialConfig/index',
        component: () => import('@/views/mallcoopay/preferentialConfig/index.vue'),
        name: 'configIndex',
        meta: { title: '买单优惠配置', icon: 'dashboard', affix: true, mall: true },
      },
      {
        path: 'preferentialConfig/memberRights',
        component: () => import('@/views/mallcoopay/preferentialConfig/memberRights.vue'),
        name: 'memberRights',
        meta: { title: '会员权益', icon: 'dashboard', affix: true, mall: true, activeMenu: 'configIndex' },
      },
      {
        path: 'preferentialConfig/pointsDeduction',
        component: () => import('@/views/mallcoopay/preferentialConfig/pointsDeduction.vue'),
        name: 'pointsDeduction',
        meta: { title: '项目积分抵扣配置', icon: 'dashboard', affix: true, mall: true, activeMenu: 'configIndex' },
      },
      {
        path: 'preferentialConfig/voucherDeduction',
        component: () => import('@/views/mallcoopay/preferentialConfig/voucherDeduction.vue'),
        name: 'voucherDeduction',
        meta: { title: '券抵扣', icon: 'dashboard', affix: true, mall: true, activeMenu: 'configIndex' },
      },
      {
        path: 'preferentialConfig/randomReduction',
        component: () => import('@/views/mallcoopay/preferentialConfig/randomReduction.vue'),
        name: 'randomReduction',
        meta: { title: '买单随机立减', icon: 'dashboard', affix: true, mall: true, activeMenu: 'configIndex' },
      },
      {
        path: 'preferentialConfig/discountReduction',
        component: () => import('@/views/mallcoopay/preferentialConfig/discountReduction.vue'),
        name: 'discountReduction',
        meta: { title: '买单优惠满减', icon: 'dashboard', affix: true, mall: true, activeMenu: 'configIndex' },
      },
      {
        path: 'preferentialConfig/rightsSet',
        component: () => import('@/views/mallcoopay/preferentialConfig/rightsSet.vue'),
        name: 'rightsSet',
        meta: { title: '买单优惠地址配置', icon: 'dashboard', affix: true, mall: true },
      },
      {
        path: 'refundPeriodSetting',
        component: () => import('@/views/mallcoopay/refundPeriodSetting/index.vue'),
        name: 'refundPeriodSetting',
        meta: { title: '退款期限配置', icon: 'dashboard', affix: true, mall: true, activeMenu: 'payOrderList' },
      },
      {
        path: 'paymentIncentOrder',
        component: () => import('@/views/mallcoopay/paymentIncentOrder/index.vue'),
        name: 'paymentIncentOrder',
        meta: { title: '店员收款激励', icon: 'dashboard', affix: true, mall: true },
      },
      {
        path: 'incentSetting',
        component: () => import('@/views/mallcoopay/incentSetting/index.vue'),
        name: 'incentSetting',
        meta: { title: '激励政策设置', icon: 'dashboard', affix: true, mall: true, activeMenu: 'paymentIncentOrder' },
      },
      {
        path: 'discount/dzcoupon',
        component: () => import('@/views/discount/dzcoupon.vue'),
        name: 'dzcoupon',
        meta: { title: '定制券', icon: 'dashboard', affix: true, mall: true },
      },
      {
        path: 'discount/goldGardenCoupon',
        component: () => import('@/views/discount/GoldGardenCoupon.vue'),
        name: 'goldgardencoupon',
        meta: { title: '金币乐园优惠券', icon: 'dashboard', affix: true, mall: true },
      },
      {
        path: 'discount/goldGardenCouponV2',
        component: () => import('@/views/discount/GoldGardenCouponV2.vue'),
        name: 'goldGardenCouponV2',
        meta: { title: '金币乐园优惠券', icon: 'dashboard', affix: true, mall: true, activeMenu: 'configIndex' },
      },
      {
        path: 'preferentialConfig/couponReduction',
        component: () => import('@/views/mallcoopay/preferentialConfig/couponReduction.vue'),
        name: 'couponReduction',
        meta: { title: '每满立减优惠券', icon: 'dashboard', affix: true, mall: true, activeMenu: 'configIndex' },
      },
    ],
  },
  // 404 page must be placed at the end !!!
  { path: '*', redirect: '/a/mallcoopay/404', hidden: true },
]

export const asyncRoutes = [
  // 404 page must be placed at the end !!!
  // { path: '*', redirect: '/404', hidden: true },
]

const createRouter = () =>
  new VueRouter({
    mode: 'history', // require service support
    scrollBehavior: () => ({ y: 0 }),
    routes: constantRoutes,
  })

const router = createRouter()

// Detail see: https://github.com/vuejs/vue-router/issues/1234#issuecomment-357941465
export function resetRouter () {
  const newRouter = createRouter()
  router.matcher = newRouter.matcher // reset router
}

export default router
