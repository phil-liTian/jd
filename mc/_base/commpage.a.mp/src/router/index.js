import Vue from "vue";
import VueRouter from "vue-router";

const originalPush = VueRouter.prototype.push;
VueRouter.prototype.push = function push(location) {
  return originalPush.call(this, location).catch(err => err);
};

Vue.use(VueRouter);

import Layout from "@/layout";
import shop from "./modules/shop";
import game from "./modules/game";
import pay from "./modules/pay";
import auth from "./modules/auth";
import message from "./modules/message";
import bdmap from "./modules/bdmap"
import wecom from "./modules/wecom"
export const constantRoutes = [
  ...auth,
  ...shop,
  ...game,
  ...message,
  ...pay,
  ...bdmap,
  ...wecom,
  {
    path: "/a/commpage/404",
    component: () => import("@/views/404"),
    meta: { title: "温馨提示", remark: "你访问的页面不存在", isSetTitle: true }
  },
  { path: "*", redirect: "/a/commpage/404", hidden: true }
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
