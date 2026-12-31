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
import qdAd from "./modules/qdAd";
import activityUpload from "./modules/activityUpload";
// 数据维护已下线，保留页面代码供后续恢复，不注册访问入口。
// import dataMaintenance from "./modules/dataMaintenance";

export const constantRoutes = [
  ...mall,
  ...pool,
  ...group,
  ...auth,
  ...basic,
  ...checkConfig,
  ...region,
  ...exportFile,
  ...qdAd,
  ...activityUpload,
  // ...dataMaintenance,
  {
    path: "/a/home",
    redirect: "/a/home/group/list",
    component: Layout
  }
];

const createRouter = () =>
  new VueRouter({
    mode: "history", // require service support
    scrollBehavior: () => ({
      y: 0
    }),
    routes: constantRoutes
  });

const router = createRouter();

// Detail see: https://github.com/vuejs/vue-router/issues/1234#issuecomment-357941465
export function resetRouter() {
  const newRouter = createRouter();
  router.matcher = newRouter.matcher; // reset router
}

export default router;
