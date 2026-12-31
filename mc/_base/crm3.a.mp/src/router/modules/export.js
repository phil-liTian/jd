/** When your routing table is too long, you can split it into small modules**/
/**
 * Code: 320  Message: "您还未开通此服务"
 * Code: 321  Message: "该商场未购买该插件"
 * x 您的系统已被冻结,请立即联系您的客户经理
 */

import Layout from "@/layout";
const exportTask = [
  {
    path: "/export",
    component: Layout,
    redirect: "/export/list",
    children: [
      {
        path: "list",
        name: "exportList",
        component: () => import("@/views/export/list"),
        meta: {
          title: "下载中心",
          icon: "list",
          appid: 9,
          PermissionName: "DownloadList"
        },
      },
      {
        path: "detail",
        name: "exportDetail",
        component: () => import("@/views/export/detail"),
        meta: {
          title: "任务详情",
          icon: "detail",
          appid: 9,
          activeMenu: "exportList",
          PermissionName: "DownloadList"
        },
      },
      {
        path: "project/list",
        name: "exportProjectList",
        component: () => import("@/views/export/list"),
        meta: {
          title: "下载中心",
          icon: "list",
          appid: 9,
          PermissionName: "DownloadList"
        },
      },
      {
        path: "project/detail",
        name: "exportProjectDetail",
        component: () => import("@/views/export/detail"),
        meta: {
          title: "任务详情",
          icon: "detail",
          appid: 9,
          activeMenu: "exportProjectList",
          PermissionName: "DownloadList"
        },
      }
    ],
    // hidden: true,
  },
];
export default exportTask;
