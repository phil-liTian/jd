import Layout from "@/layout"

export const baseAppType = [
  {
    path: "/a/open/baseAppType",
    component: Layout,
    redirect: "/a/open/baseAppType/list",
    name: "BaseAppType",
    meta: { title: "基础应用类型管理", icon: "" },
    children: [
      {
        path: "list",
        component: () => import("@/views/baseAppType/list.vue"),
        name: "baseAppTypeList",
        meta: { title: "基础应用类型管理", icon: "" }
      },
      {
        path: "edit",
        component: () => import("@/views/baseAppType/edit.vue"),
        name: "baseAppTypeEdit",
        meta: { title: "基础应用类型管理", icon: "", activeMenu: "baseAppTypeList" }
      }
    ]
  }
];

export default baseAppType;
