/** When your routing table is too long, you can split it into small modules**/
/**
 * Code: 320  Message: "您还未开通此服务"
 * Code: 321  Message: "该项目未购买该插件"
 * x 您的系统已被冻结,请立即联系您的运营经理
 */

import Layout from "@/layout";
const auth = [
  {
    path: "/a/pms/nopurchased",
    component: Layout,
    children: [
      {
        path: "index",
        component: () => import("@/views/auth/nopurchased"),
        meta: { title: "用户管理", icon: "list", mall: true }
      }
    ]
  },
  {
    path: "/a/pms/noauth",
    component: Layout,
    children: [
      {
        path: "index",
        component: () => import("@/views/auth/noauth"),
        meta: { title: "用户管理", icon: "list" }
      }
    ]
  },
  {
    path: "/a/pms/nonet",
    component: Layout,
    children: [
      {
        path: "index",
        component: () => import("@/views/auth/nonet"),
        meta: { title: "用户管理", icon: "list" }
      }
    ]
  },
  {
    path: "/a/pms/offline",
    component: Layout,
    children: [
      {
        path: "index",
        component: () => import("@/views/auth/offline"),
        meta: { title: "用户管理", icon: "list" }
      }
    ]
  },
  {
    path: "/a/pms/emergency",
    component: () => import("@/views/maint/emergency"),
    name: "emergency",
    meta: { title: "紧急延期", icon: "" }
  },
  {
    path: "/a/pms/systempro/index",
    component: () => import("@/views/auth/systempro"),
    meta: { title: "用户管理", icon: "list" }
  },
  {
    path: "/a/pms/gologin/index",
    component: () => import("@/views/auth/gologin"),
    meta: { title: "用户管理", icon: "list" }
  }
];
export default auth;
