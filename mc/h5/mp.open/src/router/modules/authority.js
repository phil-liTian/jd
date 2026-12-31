import Layout from "@/layout";
export const authority = [
  {
    path: "/a/open2/authority",
    component: Layout,
    redirect: "/a/open2/authority/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/authority/list.vue"),
        name: "authorityList",
        meta: { title: "接口权限管理", icon: "" }
      },
    ]
  }
];
export default authority;
