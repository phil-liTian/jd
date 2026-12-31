import Vue from "vue";
import VueRouter from "vue-router";

const originalPush = VueRouter.prototype.push;
VueRouter.prototype.push = function push(location) {
  return originalPush.call(this, location).catch((err) => err);
};

Vue.use(VueRouter);

/* Layout */
import Layout from "@/layout";
import auth from "./modules/auth.js";
import group from "./modules/group.js";
import project from "./modules/project.js";

export const constantRoutes = [
  ...auth,
  ...group,
  ...project,
  {
    path: "/",
    redirect: "/groupriskcontrol/list",
    PermissionName: '--'
  },
  { path: "*", redirect: "/404/index", hidden: true, PermissionName: '--' },
  {
    path: "/404",
    component: Layout,
    redirect: "/404/index",
    children: [
      {
        path: "index",
        component: () => import("@/views/404"),
        meta: { title: "用户管理", icon: "list", PermissionName: '--' },
      },
    ],
    hidden: true,
  },
];

export const asyncRoutes = [
  // 404 page must be placed at the end !!!
  // { path: '*', redirect: '/404', hidden: true },
];

export const routes = constantRoutes.map(traverseRoutes)

function traverseRoutes(item) {
  if (item.path) {
    // item.path = item.path.replace('/a/crmrisk3',  window.__POWERED_BY_QIANKUN__ ? '/a/basic/crmrisk3' : "/a/crmrisk3")
    item.path = (window.__POWERED_BY_QIANKUN__ ? '/a/basic/crmrisk3' : "/a/crmrisk3") + item.path
    if ( item.redirect ) {
      item.redirect = (window.__POWERED_BY_QIANKUN__ ? '/a/basic/crmrisk3' : "/a/crmrisk3") + item.redirect
    }
  }

  return item
}


const createRouter = () =>
  new VueRouter({
    mode: "history", // require service support
    scrollBehavior: () => ({ y: 0 }),
    routes,
    // base: window.__POWERED_BY_QIANKUN__ ? '/a/basic/crmrisk3' : "/a/crmrisk3",
  });

const router = createRouter();

// Detail see: https://github.com/vuejs/vue-router/issues/1234#issuecomment-357941465
export function resetRouter() {
  const newRouter = createRouter();
  router.matcher = newRouter.matcher; // reset router
}

export default router;
