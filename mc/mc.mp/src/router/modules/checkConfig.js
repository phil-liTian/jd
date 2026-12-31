/** When your routing table is too long, you can split it into small modules**/

import Layout from "@/layout";
const checkConfig = [
  {
    path: "/a/home/check",
    redirect: "/a/home/check/list",
    component: Layout,
    children: [
      {
        path: "list",
        component: () => import("@/views/checkConfig/checkList"),
        name: "checkConfigList",
        meta: {
          title: "白名单配置",
          icon: "list",
          PermissionName: "CheckConfigList"
        }
      }
    ]
  }
];
export default checkConfig;
