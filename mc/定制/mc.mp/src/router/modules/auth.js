import Layout from "@/layout";
const demo = [
  {
    path: "/a/home/nopurchased",
    component: Layout,
    children: [
      {
        path: "index",
        component: () => import("@/views/auth/nopurchased"),
        meta: { title: "用户管理", icon: "list", mall: true, PermissionName: "--" }
      }
    ]
  },
  {
    path: "/a/home/noauth",
    component: Layout,
    children: [
      {
        path: "index",
        component: () => import("@/views/auth/noauth"),
        meta: { title: "暂无权限", icon: "list", PermissionName: "--" }
      }
    ]
  },

  {
    path: "/404",
    component: Layout,
    redirect: "/404/index",
    children: [
      {
        path: "index",
        component: () => import("@/views/404"),
        meta: { title: "404", PermissionName: "--" }
      }
    ],
    hidden: true
  },
  // { path: "*", redirect: "/404", hidden: true }
];
export default demo;
