import Layout from "@/layout";
const renheng = [
  {
    path: "/a/custom/metazx",
    component: Layout,
    redirect: "/a/custom/metazx/member",
    children: [
      {
        path: "member",
        component: () => import("@/views/custom/metazx/member.vue"),
        name: "memberIndex",
        meta: { title: "会员列表", icon: "custom", affix: true, mall: true }
      }
    ]
  }
];
export default renheng;
