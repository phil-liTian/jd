/** When your routing table is too long, you can split it into small modules**/
/**
 * Code: 320  Message: "您还未开通此服务"
 * Code: 321  Message: "该商场未购买该插件"
 * x 您的系统已被冻结,请立即联系您的客户经理
 */

import Layout from "@/layout";
const oplog = [
  {
    path: "/oplog",
    component: Layout,
    redirect: "/oplog/list",
    children: [
      {
        path: "list",
        name: "oploglist",
        component: () => import("@/views/oplog/list"),
        meta: {
          title: "操作日志",
          icon: "list",
          appid: 9,
          PermissionName: "OpLogList"
        },
      },
      {
        path: "difflist",
        name: "oplogdetail",
        component: () => import("@/views/oplog/difflist"),
        meta: {
          title: "自定义对比",
          icon: "list",
          appid: 9,
          activeMenu: "oploglist",
          PermissionName: "OpLogList"
        },
      },
      {
        path: "project/list",
        name: "oplogprojectlist",
        component: () => import("@/views/oplog/list"),
        meta: {
          title: "操作日志",
          icon: "list",
          appid: 9,
          PermissionName: "OpLogList"
        },
      },
      {
        path: "project/difflist",
        name: "oplogprojectdetail",
        component: () => import("@/views/oplog/difflist"),
        meta: {
          title: "自定义对比",
          icon: "list",
          appid: 9,
          activeMenu: "oplogprojectlist",
          PermissionName: "OpLogList"
        },
      }
    ],
    // hidden: true,
  },
];
export default oplog;

