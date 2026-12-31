/** When your routing table is too long, you can split it into small modules**/

import Layout from "@/layout";
const pool = [
  {
    path: "/a/home/pool",
    component: Layout,
    redirect: "/a/home/pool/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/pool/poollist"),
        name: "PoolList",
        meta: {
          title: "业务池管理",
          icon: "poollist",
          PermissionName: "BusinessPoolList"
        }
      },
      {
        path: "add",
        name: "PoolAdd",
        component: () => import("@/views/pool/pooladd"),
        meta: {
          title: "添加业务池",
          icon: "pooladd",
          activeMenu: "PoolList",
          PermissionName: "BusinessPoolAdd"
        }
      },
      {
        path: "edit",
        name: "PoolEdit",
        component: () => import("@/views/pool/pooledit"),
        meta: {
          title: "业务池管理",
          icon: "pooledit",
          activeMenu: "PoolList",
          PermissionName: "BusinessPoolEdit"
        }
      }
    ]
  }
];
export default pool;
