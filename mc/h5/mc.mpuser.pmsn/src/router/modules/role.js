import Layout from "@/layout";
const role = [
  {
    path: "/role",
    component: Layout,
    redirect: "/role/list",
    children: [
      {
        path: "/role/list",
        name: "roleList",
        component: () => import("@/views/role/list"),
        meta: { title: "角色管理", icon: "dashboard", affix: true, PermissionName: "RoleList" },
      },
      {
        path: "/role/editv2",
        name: "roleEdit2",
        hidden: true,
        component: () => import("@/views/role/edit"),
        meta: {
          title: "角色编辑",
          icon: "dashboard",
          affix: true,
          activeMenu: "roleList",
          PermissionName: "RoleList",
        },
      },
      {
        path: "/role/editv2/versions",
        name: "roleVersionHistory",
        hidden: true,
        component: () => import("@/views/role/edit"),
        meta: {
          title: "角色变更记录",
          icon: "dashboard",
          affix: true,
          activeMenu: "roleList",
          PermissionName: "RoleList",
        },
      },
      {
        path: "/role/edit",
        name: "roleEdit",
        hidden: true,
        component: () => import("@/views/role/editv2"),
        meta: {
          title: "角色编辑",
          icon: "dashboard",
          affix: true,
          activeMenu: "roleList",
          PermissionName: "RoleList",
        },
      },
    ],
  },
];
export default role;
