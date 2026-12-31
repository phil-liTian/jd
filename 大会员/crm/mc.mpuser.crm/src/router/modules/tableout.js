/** When your routing table is too long, you can split it into small modules**/
/**
 *
 */

import Layout from "@/layout";

const tableout = [
  {
    path: "/tableout",
    component: Layout,
    redirect: "/tableout/list",
    children: [
      {
        path: "list",
        name: "tableout",
        component: () => import("@/views/tableout/index"),
        meta: { title: "积分报表", icon: "list", appid: 8 },
      }, {
        path: "orderlog",
        name: "orderlog",
        component: () => import("@/views/tableout/grouplist"),
        meta: { title: "积分对账单生成记录", icon: "list", appid: 8, activeMenu: 'tableout' },
      }, {
        path: "pointlog",
        name: "pointlog",
        component: () => import("@/views/tableout/pointlist"),
        meta: { title: "积分清零预计算报表生成记录", icon: "list", appid: 8, activeMenu: 'tableout' },
      }
    ]
  },
];
export default tableout;
