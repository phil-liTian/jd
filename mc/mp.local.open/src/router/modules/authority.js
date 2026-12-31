import Layout from "@/layout"

export const authority = [
  {
    path: "/a/open/authority",
    component: Layout,
    redirect: "/a/open/authority/list",
    name: "Authority",
    meta: { title: "接口权限管理", icon: "" },
    children: [
      {
        path: "list",
        component: () => import("@/views/authority/list.vue"),
        name: "authorityList",
        meta: { title: "接口权限管理", icon: "" }
      }
    ]
  }
];

export default authority;
