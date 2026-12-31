import Layout from "@/layout";
const project = [
  {
    path: "/mdmproject",
    component: Layout,
    redirect: "/mdmproject/index",
    children: [
      {
        path: "/mdmproject/index",
        name: "projecthome",
        component: () => import("@/views/mdmproject/index"),
        meta: {
          title: "MDM项目管理",
          icon: "dashboard",
          affix: true,
          activeMenu: "projecthome",
          PermissionName: "--"
        },
      },
      {
        path: "/mdmproject/userList",
        name: "accountUserList",
        component: () => import("@/views/mdmproject/userList"),
        meta: {
          title: "成员管理",
          icon: "dashboard",
          affix: true,
          activeMenu: "accountUserList",
          PermissionName: "--"
        },
      },
    ]
  }
];
export default project;