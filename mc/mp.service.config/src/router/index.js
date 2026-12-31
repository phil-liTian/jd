import Vue from "vue";
import VueRouter from "vue-router";

const originalPush = VueRouter.prototype.push;
VueRouter.prototype.push = function push(location) {
  return originalPush.call(this, location).catch(err => err);
};

Vue.use(VueRouter);

import Layout from "@/layout";
import auth from "./modules/auth";
import tools from "./modules/tools";
import member from "./modules/member";
import authorization from "./modules/authorization";
export const constantRoutes = [
  ...auth,
  ...tools,
  ...member,
  ...authorization,
  {
    path: "/a/couponcodeexport",
    component: Layout,
    redirect: "/a/couponcodeexport/index",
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
        meta: { title: "Edit", icon: "edit",mall:true, affix: true }
      },
      {
        path: "codeexport",
        component: () => import("@/views/codeexport/edit.vue"),
        name: "codeexportedit",
        meta: { title: "券码导出" ,mall:true,titleId:'券模板管理' },
      }
    ]
  },
  {
    path: "/a/couponcodeexport/404",
    component: () => import("@/views/404")
  },
  { path: "*", redirect: "/a/couponcodeexport/404", hidden: true }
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
