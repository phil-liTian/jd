import Layout from "@/layout";
const syspermission = [
  {
    path: "/syspermission",
    component: Layout,
    redirect: "/syspermission/list",
    children: [
      {
        path: "/syspermission/list",
        name: "syspermissionList",
        component: () => import("@/views/syspermission/list"),
        meta: { title: "权限列表", icon: "dashboard", affix: true, PermissionName: "SysPermissionManage" },
      },
      {
        path: "/syspermission/add",
        name: "syspermissionListAdd",
        component: () => import("@/views/syspermission/add"),
        meta: { title: "权限配置", icon: "dashboard", affix: true, activeMenu: "syspermissionList", PermissionName: "SysPermissionManage" },
      }
    ]
  }
];
export default syspermission;
