import Layout from "@/layout";
export const maintPlan = [
  {
    path: "/a/pms/maint/plan",
    redirect: "/a/pms/maint/plan/list",
    component: Layout,
    children: [
      {
        path: "list",
        component: () => import("@/views/maintplan/list"),
        name: "maintPlanList",
        meta: { title: "产品维保计划", icon: "", activeMenu: "maintList", PermissionName: "MaintPlanList"}
      },
      {
        path: "add",
        component: () => import("@/views/maintplan/add"),
        name: "maintPlanAdd",
        meta: { title: "新建维保计划", icon: "", activeMenu: "maintList",PermissionName: "MaintPlanAdd" }
      },
      {
        path: "batchDelay",
        component: () => import("@/views/maintplan/batchDelay"),
        name: "maintPlanBatchDelay",
        meta: { title: "维保计划延期", icon: "", activeMenu: "maintList", PermissionName: "MaintPlanDelay"}
      },
    ]
  }
];
export default maintPlan;
