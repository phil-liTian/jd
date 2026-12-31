import Layout from "@/layout"

export const openRole = [
  {
    path: "/a/open/openRole",
    component: Layout,
    redirect: "/a/open/openRole/list",
    name: "OpenRole",
    meta: { title: "角色管理", icon: "" },
    children: [
      {
        path: "list",
        component: () => import("@/views/openRole/list.vue"),
        name: "openRoleList",
        meta: { title: "角色管理", icon: "" }
      },
      {
        path: "edit",
        component: () => import("@/views/openRole/edit.vue"),
        name: "openRoleEdit",
        meta: { title: "角色管理", icon: "", activeMenu: "openRoleList" }
      },
      {
        path: "detail",
        component: () => import("@/views/openRole/detail.vue"),
        name: "openRoleDetail",
        meta: { title: "角色管理", icon: "", activeMenu: "openRoleList" }
      }
    ]
  }
];

export default openRole;
