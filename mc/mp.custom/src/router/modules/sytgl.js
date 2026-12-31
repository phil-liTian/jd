import Layout from "@/layout";

const sytgl = [
  {
    path: "/a/custom/sytgl",
    component: Layout,
    redirect: "/a/custom/sytgl/tabConfig",
    children: [
      {
        path: "tabConfig",
        component: () => import("@/views/custom/sytgl/tabConfig/index.vue"),
        name: "SYTGLTabConfig",
        meta: { title: "首页Tab配置", icon: "custom", affix: true, mall: true }
      },
      {
        path: "parkingAggConfig",
        component: () => import("@/views/custom/sytgl/parkingAggConfig/index.vue"),
        name: "SYTGLParkingAggConfig",
        meta: { title: "车场聚合页配置", icon: "custom", affix: true, mall: true }
      }
    ]
  }
];

export default sytgl;
