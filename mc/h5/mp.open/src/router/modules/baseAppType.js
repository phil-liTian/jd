import Layout from "@/layout";
export const baseAppType = [
  {
    path: "/a/open2/baseAppType",
    component: Layout,
    redirect: "/a/open2/baseAppType/list",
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
