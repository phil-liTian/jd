import Layout from "@/layout";
const medal = [
  {
    path: "/a/custom",
    component: Layout,
    redirect: "/a/custom/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/custom/list.vue"),
        name: "customlist",
        meta: { title: "列表管理", icon: "custom", affix: true, mall: true }
      }
    ]
  }
];
export default medal;
