import Vue from "vue";
import VueRouter from "vue-router";

const originalPush = VueRouter.prototype.push;
VueRouter.prototype.push = function push(location) {
  return originalPush.call(this, location).catch(err => err);
};

Vue.use(VueRouter);

import Layout from "@/layout";
import auth from "./modules/auth";
import medal from "./modules/medal";
import mission from "./modules/mission";
import medaluser from "./modules/medaluser";
import baseconfig from "./modules/baseconfig";
import alarmconfig from "./modules/alarm";
import medalClassify from "./modules/medalClassify";
import missionGroup from "./modules/missionGroup";
import medalLevel from "./modules/medalLevel";
export const constantRoutes = [
  ...auth,
  ...medal,
  ...mission,
  ...medaluser,
  ...baseconfig,
  ...alarmconfig,
  ...medalClassify,
  ...missionGroup,
  ...medalLevel,
  {
    path: "/a/dashboard",
    component: Layout,

    children: [
      {
        path: "dashboard",
        component: () => import("@/views/home/index.vue"),
        name: "Dashboard",
        meta: { title: "Dashboard", icon: "dashboard", affix: true, mall: true }
      },
      {
        path: "edit",
        component: () => import("@/views/home/edit.vue"),
        name: "Edit",
        meta: { title: "Edit", icon: "edit", affix: true, mall: true }
      }
    ]
  },
  {
    path: "/a/medal/404",
    component: () => import("@/views/404")
  },
  { path: "*", redirect: "/a/medal/404", hidden: true }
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
