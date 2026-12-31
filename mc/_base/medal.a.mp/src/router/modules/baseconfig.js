import Layout from "@/layout";
const baseconfig = [
  {
    path: "/a/medal/base",
    component: Layout,
    children: [
      {
        path: "config",
        component: () => import("@/views/medal/base/config.vue"),
        name: "BaseConfig",
        meta: { title: "全局配置", icon: "baseconfig", affix: true, mall: true }
      }
    ]
  }
];
export default baseconfig;
