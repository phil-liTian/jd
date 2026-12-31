import Vue from "vue";
import VueRouter from "vue-router";

const originalPush = VueRouter.prototype.push;
VueRouter.prototype.push = function push(location) {
  return originalPush.call(this, location).catch(err => err);
};

Vue.use(VueRouter);

import Layout from "@/layout";
import auth from "./modules/auth";
import thirdtool from "./modules/thirdtool";
import npoi from "./modules/npoi";
import Interface from "./modules/interface";
import monitor from "./modules/monitor"
import park from "./modules/park";
export const constantRoutes = [
  ...auth,
  ...thirdtool,
  ...npoi,
  ...Interface,
  ...monitor,
  ...park,
  {
    path: "/404",
    component: () => import("@/views/404")
  },
  {
    path: "/",
    redirect: "/monitor/logList",
  },
  { path: "*", redirect: "404", hidden: true }
];

const createRouter = () =>
  new VueRouter({
    mode: "history", // require service support
    scrollBehavior: () => ({ y: 0 }),
    routes: constantRoutes,
    base:"/a/customtools/"
  });

const router = createRouter();

export function resetRouter() {
  const newRouter = createRouter();
  router.matcher = newRouter.matcher; // reset router
}

export default router;
