import Layout from "@/layout";
const operate = [
  {
    path: "/operate",
    component: Layout,
    redirect: "/operate/list",
    children: [
      {
        path: "/operate/list",
        name: "operateList",
        component: () => import("@/views/operate/list"),
        // C#入口是账号列表页按钮，不走菜单配置；PermissionPoint：无MallListAdd权限点不能进入页面（路由守卫校验）
        meta: { title: "批量添加商场", icon: "dashboard", affix: true, activeMenu: "accountList", PermissionName: "--", PermissionPoint: "MallListAdd" },
      },
    ],
  },
];
export default operate;
