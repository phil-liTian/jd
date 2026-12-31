import Layout from "@/layout";
export const product = [
  {
    path: "/a/pms/operate",
    component: Layout,
    redirect: "/a/pms/operate/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/operate/list.vue"),
        name: "operateList",
        meta: { title: "项目信息管理", icon: "", PermissionName: "QueryMallOperateList" }
      },
      {
        path: "edit",
        component: () => import("@/views/operate/edit.vue"),
        name: "operateEdit",
        meta: {
          title: "项目信息管理",
          icon: "",
          activeMenu: "operateList",
          PermissionName: "UpdateMallOperate"
        }
      }
    ]
  }
];
export default product;
