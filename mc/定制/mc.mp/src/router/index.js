import Vue from "vue";
import VueRouter from "vue-router";

const originalPush = VueRouter.prototype.push;
VueRouter.prototype.push = function push(location) {
  return originalPush.call(this, location).catch(err => err);
};

Vue.use(VueRouter);

import Layout from "@/layout";
import auth from "./modules/auth";
import pool from "./modules/pool";
import group from "./modules/group";
import checkConfig from "./modules/checkConfig";
import mall from "./modules/mall";
import basic from "./modules/basic";
import region from "./modules/region";
import exportFile from "./modules/exportFile";
import mallmanage from "./modules/mallmanage";
import survey from "./modules/survey";
import projectbusinesspool from "./modules/projectbusinesspool";
import organization from "./modules/organization";

export const constantRoutes = [
  ...mall,
  ...pool,
  ...group,
  ...auth,
  ...basic,
  ...checkConfig,
  ...region,
  ...exportFile,
  ...mallmanage,
  ...survey,
  ...projectbusinesspool,
  ...organization,
  {
    path: "/a/home",
    redirect: "/a/home/group/list",
    component: Layout
  }
];

export const routes = !window.__POWERED_BY_QIANKUN__ ? constantRoutes : constantRoutes.map(traverseRoutes)

function traverseRoutes(item) {
  if (item.path) {
    item.path = item.path.replace('/a/home/', '/a/basic/home/')
  }
  if (item.children) {
    item.children.map(traverseRoutes)
  }
  return item
}

const createRouter = () =>
  new VueRouter({
    mode: "history", // require service support
    scrollBehavior: () => ({
      y: 0
    }),
    routes
  });

const router = createRouter();

// Detail see: https://github.com/vuejs/vue-router/issues/1234#issuecomment-357941465
export function resetRouter() {
  const newRouter = createRouter();
  router.matcher = newRouter.matcher; // reset router
}

export default router;
