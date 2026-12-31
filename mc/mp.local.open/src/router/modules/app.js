import Layout from "@/layout";

export const app = [
  {
    path: "/a/open/app",
    component: Layout,
    // redirect: "/a/open/app/list",
    name: "App",
    meta: { title: "开发者应用管理", icon: "" },
    children: [
      {
        path: "list",
        component: () => import("@/views/app/list.vue"),
        name: "appList",
        meta: { title: "开发者应用管理", icon: "" }
      },
      {
        path: "edit",
        component: () => import("@/views/app/edit.vue"),
        name: "appEdit",
        meta: { title: "开发者应用管理", icon: "", activeMenu: "appList" }
      },
      {
        path: "appNotify",
        component: () => import("@/views/app/appNotify.vue"),
        name: "appNotify",
        meta: { title: "开发者应用管理", icon: "", activeMenu: "appList" }
      }
    ]
  }
];

export default app;
