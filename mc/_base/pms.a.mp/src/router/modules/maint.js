import Layout from "@/layout";
export const maint = [
  {
    path: "/a/pms/maint",
    component: Layout,
    redirect: "/a/pms/maint/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/maint/list"),
        name: "maintList",
        meta: { title: "维保列表", icon: "", PermissionName: "GetMaintList" }
      },
      {
        path: "orderlist",
        component: () => import("@/views/maint/orderlist"),
        name: "maintOrderList",
        meta: {
          title: "维保明细",
          activeMenu: "maintList",
          icon: "",
          PermissionName: "GetMaintOrderList"
        }
      },
      {
        path: "batchlist",
        component: () => import("@/views/maint/batchlist"),
        name: "maintBatchList",
        meta: { title: "申请列表", activeMenu: "maintList", icon: "", PermissionName: "--" }
      },
      {
        path: "approve",
        component: () => import("@/views/maint/approve"),
        name: "approve",
        meta: { title: "审核", activeMenu: "maintList", icon: "", PermissionName: "--" }
      },
      {
        path: "batchapply",
        component: () => import("@/views/maint/batchapply"),
        name: "batchApply",
        meta: {
          title: "批量续保",
          activeMenu: "maintList",
          icon: "",
          PermissionName: "BatchApplyMaint"
        }
      },
      {
        path: "batchConfirm",
        component: () => import("@/views/maint/batchConfirm"),
        name: "batchConfirm",
        meta: {
          title: "批量维保确认",
          activeMenu: "maintList",
          icon: "",
          PermissionName: "ConfirmMaint"
        }
      },
      {
        path: "batchDelay",
        component: () => import("@/views/maint/batchDelay"),
        name: "batchDelay",
        meta: {
          title: "批量延期",
          activeMenu: "maintList",
          icon: "",
          PermissionName: "DelayMaint"
        }
      }
    ]
  }
];
export default maint;
