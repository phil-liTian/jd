import Layout from "@/layout";

const qdAd = [
  {
    path: "/a/home/qdAd",
    component: Layout,
    redirect: "/a/home/qdAd/index",
    children: [
      {
        path: "index",
        component: () => import("@/views/qdAd/index.vue"),
        name: "QdAdIndex",
        meta: { title: "趣实现广告管理", icon: "qdAd", affix: true, mall: false }
      },
      {
        path: "dashboard/project",
        component: () => import("@/views/qdAd/dashboard.vue"),
        name: "QdAdDashboard",
        meta: {
          title: "插件广告数据看板",
          icon: "chart",
          PermissionName: 'AdvertiseProjectDataBoardView2',
          mall: true 
        },
      },     
    ]
  }
];

export default qdAd;