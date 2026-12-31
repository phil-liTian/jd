import Layout from "@/layout";
export const developer = [
  {
    path: "/a/open2/developer",
    component: Layout,
    redirect: "/a/open2/developer/list",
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
