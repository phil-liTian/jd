import Vue from "vue";
import VueRouter from "vue-router";

import Layout from "@/layout";
import auth from "./modules/auth";
import basic from "./modules/basic";
import apiconfig from "./modules/apiconfig";
import authority from "./modules/authority";
import openRole from "./modules/openRole";
import baseAppType from "./modules/baseAppType";
import developer from "./modules/developer";
import appType from "./modules/appType";
import app from "./modules/app";
import apiLog from "./modules/apiLog";
import apiNotify from "./modules/apiNotify";

const originalPush = VueRouter.prototype.push;
VueRouter.prototype.push = function push(location) {
  return originalPush.call(this, location).catch(err => err);
};

Vue.use(VueRouter);

export const constantRoutes = [
  ...auth,
  ...basic,
  ...app, // 将 app 路由移到更靠前的位置
  ...apiconfig,
  ...authority,
  ...openRole,
  ...baseAppType,
  ...developer,
  ...appType,
  ...apiLog,
  ...apiNotify,
  {
    path: "/a/open",
    redirect: "/a/open/basic"
  },
  {
    path: "/a/open/404",
    component: Layout,
    children: [
      {
        path: "",
        component: () => import("@/views/404")
      }
    ]
  },
];

const createRouter = () =>
  new VueRouter({
    mode: "history",
    scrollBehavior: () => ({ y: 0 }),
    routes: constantRoutes
  });

const router = createRouter();

export function resetRouter() {
  const newRouter = createRouter();
  router.matcher = newRouter.matcher;
}

export default router;
