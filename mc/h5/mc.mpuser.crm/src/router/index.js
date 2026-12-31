import Vue from "vue";
import VueRouter from "vue-router";

const originalPush = VueRouter.prototype.push;
VueRouter.prototype.push = function push(location) {
  return originalPush.call(this, location).catch((err) => err);
};

Vue.use(VueRouter);

/* Layout */
import Layout from "@/layout";
import auth from "./modules/auth";
import group from "./modules/group";
import project from "./modules/project";
import user from "./modules/user";
import pointPool from "./modules/pointpool";
import pointRule from "./modules/pointrule";
import memberpool from "./modules/memberpool";
import member from "./modules/member";
import bonus from "./modules/bonus";
import projectbase from "./modules/projectbase";
import organization from "./modules/organization";
import tableout from "./modules/tableout";
import exportTask from "./modules/export";
import report from "./modules/report";
import userinfo from "./modules/userinfo";
import oplog from "./modules/oplog";
import message from "./modules/message";
import msd from "./modules/msd";
import growthvalue from "./modules/growthvalue";
import gradewhite from "./modules/gradewhite";
import invitation from "./modules/memberinvitation";

export const constantRoutes = [
  ...auth,
  ...group,
  ...project,
  ...user,
  ...pointPool,
  ...pointRule,
  ...memberpool,
  ...member,
  ...bonus,
  ...projectbase,
  ...organization,
  ...tableout,
  ...exportTask,
  ...report,
  ...userinfo,
  ...oplog,
  ...message,
  ...msd,
  ...growthvalue,
  ...gradewhite,
  ...invitation,
  {
    path: "/",
    redirect: "/middle",
    PermissionName: "--"
  },
  // 404 page must be placed at the end !!!
  // { path: "*", redirect: "/404/index", hidden: true, PermissionName: "--" },
  {
    path: "/404",
    component: Layout,
    redirect: "/404/index",
    children: [
      {
        path: "index",
        component: () => import("@/views/404"),
        meta: { title: "用户管理", icon: "list", PermissionName: "--" },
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
    // item.path = item.path.replace('/a/crm3/', '/a/basic/crm3/')
    item.path = transBaseUrl(item.path, 'crm3')
    if ( item.redirect ) {
      item.redirect = transBaseUrl(item.redirect, 'crm3')
    }
  }
  return item
}


function transBaseUrl(url, appName) {
  return window.__POWERED_BY_QIANKUN__ ? (`/a/basic/${appName}` + url) : `/a/${appName}` + url
}

const createRouter = () =>
  new VueRouter({
    mode: "history", // require service support
    scrollBehavior: () => ({ y: 0 }),
    routes: routes,
    // base: window.MallcooApi.urlAgent,
  });

const router = createRouter();

// Detail see: https://github.com/vuejs/vue-router/issues/1234#issuecomment-357941465
export function resetRouter() {
  const newRouter = createRouter();
  router.matcher = newRouter.matcher; // reset router
}

export default router;
