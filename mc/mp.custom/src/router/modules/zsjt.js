import Layout from "@/layout";
const zsjt = [
  {
    path: "/a/custom/zsjt",
    component: Layout,
    redirect: "/a/custom/zsjt/MatchingMembers",
    children: [
      {
        path: "MatchingMembers",
        component: () => import("@/views/custom/zsjt/matchingMembers.vue"),
        name: "ZSJTMatchingMembers",
        meta: { title: "问券匹配会员", icon: "custom", affix: true, mall: true }
      }
    ]
  }
];
export default zsjt;
