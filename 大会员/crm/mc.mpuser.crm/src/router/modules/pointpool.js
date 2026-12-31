/** When your routing table is too long, you can split it into small modules**/
/**
 *
 */

import Layout from "@/layout";

const pointPool = [
  {
    path: "/pointpool",
    component: Layout,
    redirect: "/pointpool/list",
    children: [
      {
        path: "list",
        name: "pointPoolList",
        component: () => import("@/views/pointpool/list"),
        meta: { title: "积分池列表", icon: "list", appid: 8, PermissionName: 'BonusPoolList' },
      },
      //集团层的积分池设置
      {
        path: "manage",
        name: "pointPoolMange",
        component: () => import("@/views/pointpool/manage"),
        meta: {
          title: "积分池设置",
          icon: "manage",
          appid: 8,
          activeMenu: "pointPoolList",
          PermissionName: 'BonusPoolList'
        },
      },
      //项目层的积分池设置（积分规则）
      {
        path: "projectmanage",
        name: "pointPoolProjectManage",
        component: () => import("@/views/pointpool/projectManage"),
        meta: { title: "积分池设置", icon: "manage", PermissionName: 'BonusRuleView' },
      },
    ],
    // hidden: true,
  },
];
export default pointPool;
