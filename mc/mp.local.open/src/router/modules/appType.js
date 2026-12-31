import Layout from "@/layout"

export const appType = [
  {
    path: "/a/open/appType",
    component: Layout,
    redirect: "/a/open/appType/list",
    name: "AppType",
    meta: { title: "开发者应用类型管理", icon: "", activeMenu: "developerList" },
    children: [
      {
        path: "list",
        component: () => import("@/views/appType/list.vue"),
        name: "appTypeList",
        meta: { title: "开发者应用类型管理", icon: "", activeMenu: "developerList" }
      },
      {
        path: "edit",
        component: () => import("@/views/appType/edit.vue"),
        name: "appTypeEdit",
        meta: { title: "开发者应用类型管理", icon: "", activeMenu: "developerList" }
      }
    ]
  }
];

export default appType;
