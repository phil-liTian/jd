import Layout from "@/layout";
export const order = [
  {
    path: "/a/pms/mallapp",
    component: Layout,
    redirect: "/a/pms/mallapp/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/mallapp/applist.vue"),
        name: "appList",
        meta: { title: "我的应用", icon: "", mall: true, PermissionName: "--" }
      }
    ]
  }
];
export default order;
