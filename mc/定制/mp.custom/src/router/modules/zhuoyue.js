import Layout from "@/layout";
const zhuoyue = [
  {
    path: "/a/custom/zhuoyue",
    component: Layout,
    redirect: "/a/custom/zhuoyue/memberAggregatePage",
    children: [
      {
        path: "MemberAggregatePage",
        component: () => import("@/views/custom/zhuoyue/memberAggregatePage.vue"),
        name: "MemberAggregatePage",
        meta: { title: "会员聚合页", icon: "custom", affix: true, mall: true }
      }
    ]
  },
  {
    path: "/a/custom/zhuoyue/searchfound",
    component: Layout,
    redirect: "/a/custom/zhuoyue/searchfound",
    children: [
      {
        path: "list",
        component: () => import("@/views/custom/zhuoyue/searchfound/list.vue"),
        name: "SearchfoundList",
        meta: { title: "搜索发现", icon: "custom", affix: true, mall: true }
      }
    ]
  }
];
export default zhuoyue;
