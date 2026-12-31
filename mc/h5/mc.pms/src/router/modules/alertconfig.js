import Layout from "@/layout";
export const alert = [
  {
    path: "/a/pms/alert",
    component: Layout,
    redirect: "/a/pms/alert/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/alertconfig/list.vue"),
        name: "alertList",
        meta: { title: "预警配置管理", icon: "",PermissionName: "AlertConfigList" }
      }
    ]
  }
];
export default alert;