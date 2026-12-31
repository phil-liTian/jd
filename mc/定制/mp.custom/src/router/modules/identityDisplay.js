import Layout from "@/layout";
const identityDisplay = [
  {
    path: "/a/custom/zhgjt/identityDisplay",
    component: Layout,
    redirect: "/a/custom/zhgjt/identityDisplay/config",
    children: [
      {
        path: "config",
        component: () => import("@/views/custom/zhgjt/identity/config.vue"),
        name: "IdentityDisplayConfig",
        meta: { title: "身份展示配置", icon: "page", affix: true, mall: true }
      }
    ]
  }
];
export default identityDisplay;
