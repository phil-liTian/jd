/** When your routing table is too long, you can split it into small modules**/
/**
 * Code: 320  Message: "您还未开通此服务"
 * Code: 321  Message: "该商场未购买该插件"
 * x 您的系统已被冻结,请立即联系您的客户经理
 */

import Layout from "@/layout";
const demo = [
  {
    path: "/nopurchased",
    component: Layout,
    children: [
      {
        path: "index",
        component: () => import("@/views/auth/nopurchased"),
        meta: {
          title: "用户管理",
          icon: "list",
          mall: true,
          PermissionName: "--",
        },
      },
    ],
    // hidden: true,
  },
  {
    path: "/noauth",
    component: Layout,
    children: [
      {
        path: "index",
        name: 'noAuthPage',
        component: () => import("@/views/auth/noauth"),
        meta: { title: "用户管理", icon: "list", PermissionName: "--" },
      },
    ],
    // hidden: true,
  },
  {
    path: "/nonet",
    component: Layout,
    children: [
      {
        path: "index",
        component: () => import("@/views/auth/nonet"),
        meta: { title: "用户管理", icon: "list", PermissionName: "--" },
      },
    ],
    // hidden: true,
  },
  {
    path: "/systempro/index",
    component: () => import("@/views/auth/systempro"),
    meta: { title: "用户管理", icon: "list", PermissionName: "--" },
    // hidden: true,
  },
  {
    path: "/gologin/index",
    component: () => import("@/views/auth/gologin"),
    meta: { title: "用户管理", icon: "list", PermissionName: '--' },

    // hidden: true,
  },
];
export default demo;
