import Vue from "vue";
import VueRouter from "vue-router";

const originalPush = VueRouter.prototype.push;
VueRouter.prototype.push = function push(location) {
  return originalPush.call(this, location).catch(err => err);
};

Vue.use(VueRouter);

import auth from "./modules/auth";
import basic from "./modules/basic";
import apiconfig from "./modules/apiconfig";
import authority from "./modules/authority";
import openRole from "./modules/openRole";
import baseAppType from "./modules/baseAppType";
import developer from "./modules/developer";
import appType from "./modules/appType";
import apiNotify from "./modules/apiNotify";
import app from "./modules/app";
import apiLog from "./modules/apiLog";
export const constantRoutes = [
  ...auth,
  ...basic,
  ...apiconfig,
  ...authority,
  ...openRole,
  ...baseAppType,
  ...developer,
  ...appType,
  ...apiNotify,
  ...app,
  ...apiLog,
  {
    path: "/a/open2",
    redirect: "/a/open2/basic"
  },
  {
    path: "/a/open2/404",
    component: () => import("@/views/404")
  },
  // { path: "*", redirect: "/a/open2/404", hidden: true }
];

export const routes = !window.__POWERED_BY_QIANKUN__ ? constantRoutes : constantRoutes.map(traverseRoutes)

function traverseRoutes(item) {
  if (item.path) {
    item.path = item.path.replace('/a/open2/', '/a/basic/open2/')
    if( item.redirect ) {
      item.redirect = item.redirect.replace('/a/open2/', '/a/basic/open2/')
    }
  }
  if (item.children) {
    item.children.map(traverseRoutes)
  }
  return item
}

const createRouter = () =>
  new VueRouter({
    mode: "history", // require service support
    scrollBehavior: () => ({ y: 0 }),
    routes: routes
  });

const router = createRouter();

// Detail see: https://github.com/vuejs/vue-router/issues/1234#issuecomment-357941465
export function resetRouter() {
  const newRouter = createRouter();
  router.matcher = newRouter.matcher; // reset router
}

export default router;
