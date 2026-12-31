import Layout from "@/layout";

const bonus = [
  {
    path: "/point",
    component: Layout,
    redirect: "/point/servicelist",
    children: [
      {
        path: "servicelist",
        name: "CustomerServiceList",
        component: () => import("@/views/bonus/customerservice/list"),
        meta: {
          title: "客服台积分列表",
          icon: "list",
          PermissionName: "CsTicketBonusList"
        }
      },
      {
        path: "servicedetail",
        name: "customer-service-detail",
        component: () => import("@/views/bonus/customerservice/detail"),
        meta: {
          title: "客服台积分详情",
          icon: "list",
          activeMenu: "customer-service-list",
          PermissionName: "CsTicketBonusList"
        }
      },
      {
        path: "serviceinput",
        name: "customer-service-input",
        component: () => import("@/views/bonus/customerservice/input"),
        meta: {
          title: "客服台积分录入",
          icon: "list",
          activeMenu: "customer-service-list",
          PermissionName: "--"
        }
      },
      {
        path: "servicehandle",
        name: "customer-service-handle",
        component: () => import("@/views/bonus/customerservice/handle"),
        meta: {
          title: "客服台积分处理",
          icon: "list",
          activeMenu: "customer-service-list",
          PermissionName: "CsTicketBonusList"
        }
      },
      {
        path: "changeloglist",
        name: "changeloglist",
        component: () => import("@/views/bonus/changelog/list"),
        meta: {
          title: "积分变更记录",
          icon: "list",
          PermissionName: "BonusHistoryUserList"
        }
      },
      {
        path: "changepoint",
        name: "changebonus",
        component: () => import("@/views/bonus/changelog/change"),
        meta: {
          title: "手动调整积分",
          icon: "list",
          activeMenu: "changeloglist",
          PermissionName: "--"
        }
      },
      {
        path: "refundprocess",
        name: "returnsprocess",
        component: () => import("@/views/bonus/returns/process"),
        meta: {
          title: "退货退积分流程",
          icon: "list",
          activeMenu: "loglist",
          PermissionName: "ReturnBonusHistoryList"
        }
      },
      {
        path: "consumeloglist",
        name: "loglist",
        component: () => import("@/views/bonus/log"),
        meta: {
          title: "消费积分记录",
          icon: "list",
          PermissionName: "ConsBonusHistoryList"
        }
      },
      {
        path: "refundloglist",
        name: "returnloglist",
        component: () => import("@/views/bonus/returns/log"),
        meta: {
          title: "退货退积分记录",
          icon: "list",
          PermissionName: "ReturnBonusHistoryList"
        }
      },
      {
        path: "abnormallist",
        name: "abnormallist",
        component: () => import("@/views/bonus/abnormal"),
        meta: {
          title: "异常积分审核",
          icon: "list",
          PermissionName: "BonusHistoryUserLimitList"
        }
      },
      {
        path: "abnormalproject",
        name: "abnormalproject",
        component: () => import("@/views/bonus/abnormalproject"),
        meta: {
          title: "异常积分审核",
          icon: "list",
          appid: 9,
          PermissionName: "--"
        }
      }
    ]
  }
];
export default bonus;
