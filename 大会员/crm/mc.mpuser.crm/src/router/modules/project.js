/** When your routing table is too long, you can split it into small modules**/
/**
 * Code: 320  Message: "您还未开通此服务"
 * Code: 321  Message: "该商场未购买该插件"
 * x 您的系统已被冻结,请立即联系您的客户经理
 */

import Layout from "@/layout";
const project = [
  {
    path: "/project",
    component: Layout,
    redirect: "/project/list",
    children: [
      {
        path: "list",
        name: "projectList",
        component: () => import("@/views/project/list"),
        meta: { title: "项目列表", icon: "list", appid: 4, PermissionName: 'ProjectList' },
      },
      {
        path: "add",
        name: "addProject",
        component: () => import("@/views/project/add"),
        meta: {
          title: "创建项目",
          icon: "add",
          appid: 4,
          activeMenu: "projectList",
          PermissionName: 'ProjectList'
        },
      },
      {
        path: "detail",
        name: "detailProject",
        component: () => import("@/views/project/detail"),
        meta: {
          title: "项目详情",
          icon: "detail",
          appid: 4,
          activeMenu: "projectList",
          PermissionName: 'ProjectList'
        },
      },
    ],
    // hidden: true,
  },
];
export default project;
