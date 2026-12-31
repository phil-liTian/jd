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
export const constantRoutes = [
  ...auth,
  ...basic,
  ...apiconfig,
  {
    path: "/a/open2",
    redirect: "/a/open2/basic"
  },
  {
    path: "/a/open2/404",
    component: () => import("@/views/404")
  },
  { path: "*", redirect: "/a/open2/404", hidden: true }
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
