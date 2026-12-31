import Layout from "@/layout";
export const appType = [
  {
    path: "/a/open2/appType",
    component: Layout,
    redirect: "/a/open2/appType/list",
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
