import Layout from "@/layout";
const renheng = [
  {
    path: "/a/custom/renheng",
    component: Layout,
    redirect: "/a/custom/renheng/ComponentConfig",
    children: [
      {
        path: "componentConfig",
        component: () => import("@/views/custom/renheng/ComponentConfig.vue"),
        name: "renHengComponentConfig",
        meta: { title: "定制组件配置", icon: "custom", affix: true, mall: true }
      },
      {
        path: "CommunityList",
        component: () => import("@/views/custom/renheng/CommunityList.vue"),
        name: "renHengCommunityList",
        meta: { title: "社区", icon: "custom", affix: true, mall: true }
      }
    ]
  }
];
export default renheng;
