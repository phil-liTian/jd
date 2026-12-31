import Vue from "vue";
import Router from "vue-router";
import Layout from "./layout/index.vue";

Vue.use(Router);

export const constantRoutes = [
  {
    path: '/baseset',
    component: Layout,
    redirect: "/baseset/parklist",
    children: [
      {
        path: 'downloadcenter',
        component: () => import('@/views/baseset/DownloadCenter'),
        name: 'downloadcenter',
        meta: { title: '下载中心', icon: 'documentation', affix: true }
      }
    ]
  },
  {
    path: '/achievement',
    component: Layout,
    redirect: "/achievement/revenuestatistics",
    children: [
      {
        path: 'pdanalysis',
        component: () => import('@/views/achievement/pdanalysis'),
        name: 'achievementpdanalysis',
        meta: { title: 'PD租户业绩分析', icon: 'documentation', affix: true }
      },
      {
        path: 'analysis',
        component: () => import('@/views/achievement/analysis'),
        name: 'achievementanalysis',
        meta: { title: '单租户业绩分析', icon: 'documentation', affix: true }
      }
    ]
  },
  {
    path: '/lease',
    component: Layout,
    redirect: "/lease/distribute",
    children: [
      {
        path: 'distribute',
        component: () => import('@/views/lease/distribute'),
        name: 'leasedistribute',
        meta: { title: '租约店铺分布', icon: 'documentation', affix: true }
      },
      {
        path: 'defend',
        component: () => import('@/views/lease/defend'),
        name: 'leasedefend',
        meta: { title: '租约店铺维护', icon: 'documentation', affix: true }
      }
    ]
  },
  {
    path: '/shop',
    component: Layout,
    redirect: "/shop",
    children: [
      {
        path: 'analysis',
        component: () => import('@/views/shop/analysis'),
        name: 'analysis',
        meta: { title: '店铺销售分析', icon: 'documentation', affix: true }
      },
      {
        path: 'contract',
        component: () => import('@/views/shop/contract'),
        name: 'contract',
        meta: { title: '店铺合同分析', icon: 'documentation', affix: true }
      }
    ]
  },
  {
    path: "/",
    component: Layout,
    redirect: "/shop/analysis",
    hidden: true
  },
  {
    path: "/404",
    component: () => import("@/views/error-page/404"),
    hidden: true
  },
  {
    path: "/map",
    component: () => import("@/views/Map.vue"),
    hidden: true
  },
  // 404 page must be placed at the end !!!
  { path: "*", redirect: "/404", hidden: true }
];

const createRouter = () =>
  new Router({
    // mode: 'history', // require service support
    scrollBehavior: () => ({ y: 0 }),
    routes: constantRoutes
  });

const router = createRouter();

// Detail see: https://github.com/vuejs/vue-router/issues/1234#issuecomment-357941465
export function resetRouter() {
  const newRouter = createRouter();
  router.matcher = newRouter.matcher; // reset router
}

export default router;
