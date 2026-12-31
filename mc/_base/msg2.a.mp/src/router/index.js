import Vue from "vue";
import VueRouter from "vue-router";

const originalPush = VueRouter.prototype.push;
VueRouter.prototype.push = function push(location) {
  return originalPush.call(this, location).catch(err => err);
};

Vue.use(VueRouter);

import Layout from "@/layout";
import auth from "./modules/auth";
import configure from "./modules/configure";
import aioutcall from "./modules/aioutcall";
import custom from "./modules/custom";
import cdp from "./modules/cdp";
export const constantRoutes = [
  ...auth,
  ...configure,
  ...aioutcall,
  ...custom,
  ...cdp,
  {
    path: "/a/msg2/cdp",
    component: Layout,
    redirect: "/a/msg2/cdp/index",
    children: [
      {
        path: "index",
        component: () => import("@/views/cdp/sample/index.vue"),
        name: "CdpIndex",
        meta: { title: "Index", icon: "index", affix: true, cdp: true }
      },
      {
        path: "edit",
        component: () => import("@/views/cdp/sample/edit.vue"),
        name: "CdpEdit",
        meta: { title: "Edit", icon: "edit", affix: true, cdp: true }
      }
    ]
  },
  {
    path: "/a/msg2",
    component: Layout,
    redirect: "/a/msg2/index",
    children: [
      {
        path: "index",
        component: () => import("@/views/sample/index.vue"),
        name: "Index",
        meta: { title: "Index", icon: "index", affix: true }
      },
      {
        path: "edit",
        component: () => import("@/views/sample/edit.vue"),
        name: "Edit",
        meta: { title: "Edit", icon: "edit", affix: true }
      }
    ]
  }
  // {
  //   path: "/a/msg2/404",
  //   component: () => import("@/views/404")
  // },
  // { path: "*", redirect: "/a/msg2/404", hidden: true }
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
