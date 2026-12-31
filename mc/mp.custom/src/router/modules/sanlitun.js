import Layout from "@/layout";
const sanlitun = [
  {
    path: "/a/custom/sanlitun",
    component: Layout,
    redirect: "/a/custom/sanlitun/mdealConfig",
    children: [
      {
        path: "mdealConfig",
        component: () => import("@/views/custom/sanlitun/mdealConfig.vue"),
        name: "mdealConfig",
        meta: { title: "勋章配置", icon: "mdealConfig", affix: true, mall: true }
      }
    ]
  }
];
export default sanlitun;
