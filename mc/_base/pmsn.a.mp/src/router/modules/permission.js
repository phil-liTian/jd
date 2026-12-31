import Layout from "@/layout";
const permission = [
    {
        path: "/permission",
        component: Layout,
        redirect: "/permission/list",
        children: [
          {
            path: "/permission/list",
            name: "permissionList",
            component: () => import("@/views/permission/list"),
            meta: { title: "权限管理", icon: "dashboard", affix: true, PermissionName: "PermissionList" },
          }
        ]
    }
];
export default permission;
