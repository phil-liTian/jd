import Vue from "vue";
import VueRouter from "vue-router";

const originalPush = VueRouter.prototype.push;
VueRouter.prototype.push = function push(location) {
  return originalPush.call(this, location).catch(err => err);
};

Vue.use(VueRouter);

import Layout from "@/layout";
import auth from "./modules/auth";
export const constantRoutes = [
  ...auth,
  {
    path: "/a/couponyunshanfu2",
    component: Layout,
    redirect: "/a/couponyunshanfu2/ysfapilog",
    children: [
      {
        path: "ysfapilog",
        component: () => import("@/views/log/ysfapilog.vue"),
        name: "ysfapilog",
        meta: { title: "云闪付券接口调用日志", icon: "index", affix: true }
      },

      {
        path: "breakerlog",
        component: () => import("@/views/log/breakerlog.vue"),
        name: "breakerlog",
        meta: { title: "云闪付接口熔断日志", icon: "index", affix: true }
      },
    ]
  },
  {
    path: "/a/couponyunshanfu2/404",
    component: () => import("@/views/404")
  },
  { path: "*", redirect: "/a/couponyunshanfu2/404", hidden: true }
];

const createRouter = () =>
  new VueRouter({
    mode: "history", // require service support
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
