import Layout from "@/layout";

const memberpool = [
  {
    path: "/memberpool",
    component: Layout,
    redirect: "/memberpool/list",
    children: [
      {
        path: "list",
        name: "memberpoolList",
        component: () => import("@/views/memberpool/list"),
        meta: {
          title: "会员池列表",
          icon: "list",
          appid: 8,
          PermissionName: 'MemberPoolList'
        },
      },
      {
        path: "manage",
        name: "memberpoolManage",
        component: () => import("@/views/memberpool/manage"),
        meta: {
          title: "会员池管理",
          icon: "list",
          appid: 8,
          activeMenu: "memberpoolList",
          PermissionName: 'MemberPoolList'
        },
      }
    ],
    // hidden: true,
  },
];
export default memberpool;
