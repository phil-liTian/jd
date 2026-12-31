import Vue from "vue";
import VueRouter from "vue-router";

const originalPush = VueRouter.prototype.push;
VueRouter.prototype.push = function push(location) {
  return originalPush.call(this, location).catch(err => err);
};

Vue.use(VueRouter);

import auth from "./modules/auth";
import order from "./modules/order";
import prodcategory from "./modules/prodcategory";
import product from "./modules/product";
import mallapp from "./modules/mallapp";
import mallapply from "./modules/mallapply";
import maint from "./modules/maint";
import projectapply from "./modules/projectapply";
import operate from "./modules/operate";
import alert from "./modules/alertconfig";
import maintplan from "./modules/maintplan";
import mallmanage from "./modules/mallmanage";
export const constantRoutes = [
  ...auth,
  ...order,
  ...prodcategory,
  ...product,
  ...mallapply,
  ...mallapp,
  ...maint,
  ...projectapply,
  ...operate,
  ...alert,
  ...maintplan,
  ...mallmanage,
  {
    path: "/a/pms",
    redirect: "/a/pms/mall/apply/list"
  },
  {
    path: "/a/pms/404",
    component: () => import("@/views/404")
  },
  // { path: "*", redirect: "/a/pms/404", hidden: true }
];

export const routes = !window.__POWERED_BY_QIANKUN__ ? constantRoutes : constantRoutes.map(traverseRoutes)

function traverseRoutes(item) {
  if (item.path) {
    item.path = item.path.replace('/a/pms/', '/a/basic/pms/')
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
    routes
  });

const router = createRouter();

// Detail see: https://github.com/vuejs/vue-router/issues/1234#issuecomment-357941465
export function resetRouter() {
  const newRouter = createRouter();
  router.matcher = newRouter.matcher; // reset router
}

export default router;
