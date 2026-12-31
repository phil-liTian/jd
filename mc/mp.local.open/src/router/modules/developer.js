import Layout from "@/layout"

export const developer = [
  {
    path: "/a/open/developer",
    component: Layout,
    redirect: "/a/open/developer/list",
    name: "Developer",
    meta: { title: "开发者管理", icon: "" },
    children: [
      {
        path: "list",
        component: () => import("@/views/developer/list.vue"),
        name: "developerList",
        meta: { title: "开发者管理", icon: "" }
      },
      {
        path: "edit",
        component: () => import("@/views/developer/edit.vue"),
        name: "developerEdit",
        meta: { title: "开发者管理", icon: "", activeMenu: "developerList" }
      }
    ]
  }
];

export default developer;
