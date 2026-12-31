import Layout from "@/layout";
const jywy = [
  {
    path: "/a/custom/jywy",
    component: Layout,
    redirect: "/a/custom/jywy/homeConfig",
    children: [
      {
        path: "homeConfig",
        component: () => import("@/views/custom/jywy/homeConfig.vue"),
        name: "JYWYHomeConfig",
        meta: { title: "首页配置", icon: "custom", affix: true, mall: true }
      },
      {
        path: "serviceConfig",
        component: () => import("@/views/custom/jywy/serviceConfig.vue"),
        name: "JYWYServiceConfig",
        meta: { title: "吾悦商场服务", icon: "custom", affix: true, mall: true }
      },
      {
        path: "memberStrategyConfig",
        component: () => import("@/views/custom/jywy/memberStrategyConfig.vue"),
        name: "JYWYMemberStrategyConfig",
        meta: { title: "吾悦会员全攻略", icon: "custom", affix: true, mall: true }
      },
      {
        path: "showWindowConfig",
        component: () => import("@/views/custom/jywy/showWindowConfig.vue"),
        name: "WYShowwindowConfig",
        meta: { title: "橱窗组件配置", icon: "custom", affix: true, mall: true }
      }
    ]
  }
];
export default jywy;