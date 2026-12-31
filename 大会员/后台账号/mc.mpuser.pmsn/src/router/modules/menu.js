import Layout from "@/layout";
const menu = [
  {
    path: "/menu",
    component: Layout,
    redirect: "/menu/sysapp",
    children: [
      {
        path: "/menu/sysapp",
        name: "sysapp",
        component: () => import("@/views/menu/sysapp"),
        meta: { title: "系统层管理", PermissionName: "SysAppManage" },
      },
      {
        path: "/menu/sysmenu",
        name: "sysmenu",
        component: () => import("@/views/menu/sysmenu"),
        meta: { title: "系统菜单管理", PermissionName: "SysMenuManage" },
      }
    ]
  }
];
export default menu;
