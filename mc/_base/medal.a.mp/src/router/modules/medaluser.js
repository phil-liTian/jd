import Layout from "@/layout";
const medaluser = [
  {
    path: "/a/medal/medaluser",
    component: Layout,
    redirect: "/a/medal/medaluser/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/medal/medaluser/list.vue"),
        name: "MedalUserList",
        meta: { title: "用户列表", icon: "medalUserList", affix: true, mall: true }
      }
    ]
  }
];
export default medaluser;
