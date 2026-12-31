import Layout from "@/layout";
const report = [
  {
    path: "/report",
    component: Layout,
    redirect: "/report/overview",
    children: [
      {
        path: "overview",
        name: "reportOverview",
        component: () => import("@/views/report/overview"),
        meta: { title: "报表中心", icon: "list", appid: 9, PermissionName: "--" },
      },
      {
        path: "project/overview",
        name: "reportOverviewProject",
        component: () => import("@/views/report/overviewproject"),
        meta: { title: "报表中心", icon: "list", appid: 11, PermissionName: "--" },
      },
      {
        path: "add",
        name: "addPointStatementReport",
        component: () => import("@/views/report/add"),
        meta: { title: "积分对账单生成", icon: "list", appid: 9, activeMenu: "reportOverview", PermissionName: "--" },
      },
      {
        path: "pointstatement/list",
        name: "pointStatementList",
        component: () => import("@/views/report/pointstatementlist"),
        meta: {
          title: "积分对账单生成记录",
          icon: "list",
          appid: 9,
          activeMenu: "reportOverview",
          PermissionName: "--"
        },
      },
      {
        path: "pointpreclearing/list",
        name: "pointPreClearingList",
        component: () => import("@/views/report/pointpreclearinglist"),
        meta: {
          title: "积分清零预计算表",
          icon: "list",
          appid: 9,
          activeMenu: "reportOverview",
          PermissionName: "--"
        },
      },
      {
        path: "project/userpreclearbonus/list",
        name: "userpreclearbonusList",
        component: () => import("@/views/report/userpreclearbonuslist"),
        meta: {
          title: "用户积分清零预计算表",
          icon: "list",
          appid: 11,
          activeMenu: "reportOverviewProject",
          PermissionName: "--"
        },
      },
      {
        path: "bonusstatement",
        name: "bonusstatement",
        component: () => import("@/views/bonusStatement/bonusStatement"),
        meta: {
          title: "积分结算单",
          icon: "list",
          appid: 9,
          activeMenu: "reportOverview",
          PermissionName: "--"
        },
      },
      {
        path: "project/bonusstatement",
        name: "projectbonusstatement",
        component: () => import("@/views/bonusStatement/bonusStatement"),
        meta: {
          title: "积分结算单",
          icon: "list",
          appid: 11,
          activeMenu: "reportOverviewProject",
          PermissionName: "--"
        },
      }
    ],
    // hidden: true,
  },
];
export default report;
