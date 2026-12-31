import Vue from "vue";
import VueRouter from "vue-router";

// 重写路由push方法，避免使用已弃用的DOMNodeInserted事件
const originalPush = VueRouter.prototype.push;
VueRouter.prototype.push = function push(location) {
  return originalPush.call(this, location).catch(err => {
    // 只捕获NavigationDuplicated错误，其他错误仍然抛出
    if (err.name !== 'NavigationDuplicated') {
      return Promise.reject(err);
    }
    return Promise.resolve(err);
  });
};

Vue.use(VueRouter);

import Layout from "@/layout";
import auth from "./modules/auth";
import common from "./modules/common";
import cydyc from "./modules/cydyc";
import xadyc from "./modules/xadyc"
import point from "./modules/point"
export const constantRoutes = [
  ...auth,
  ...common,
  ...cydyc,
  ...xadyc,
  ...point,
  {
    path: "/a/dashboard",
    redirect: "/a/dashboard/index",
    component: Layout,
    children: [
      {
        path: "index",
        component: () => import("@/views/home/index.vue"),
        name: "dashboard",
        meta: { title: "Dashboard", icon: "dashboard", affix: true, mall: true }
      },
      {
        path: "edit",
        component: () => import("@/views/home/edit.vue"),
        name: "edit",
        meta: { title: "Edit", icon: "edit", affix: true, mall: true }
      }
    ]
  },
  {
    path: "/a/custom/404",
    component: () => import("@/views/404")
  },
  { path: "*", redirect: "/a/custom/404", hidden: true }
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
