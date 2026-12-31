import Layout from "@/layout";
const xidigang = [
  {
    path: "/a/custom/xidigang",
    component: Layout,
    redirect: "/a/custom/xidigang",
    children: [
      {
        path: "lostArticleConfig",
        component: () => import("@/views/custom/xidigang/lostArticle/lostArticleConfig.vue"),
        name: "LostArticleConfig",
        meta: { title: "失物/拾捡全局配置", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "lostArticleCategory",
        component: () => import("@/views/custom/xidigang/lostArticle/lostArticleCategory.vue"),
        name: "LostArticleCategory",
        meta: { title: "失物/拾捡分类", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "LostAndFoundRecord",
        component: () => import("@/views/custom/xidigang/lostArticle/lostAndFoundRecord.vue"),
        name: "LostAndFoundRecord",
        meta: { title: "客服台招领登记列表", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "LostArticleRecord",
        component: () => import("@/views/custom/xidigang/lostArticle/lostArticleRecord.vue"),
        name: "LostArticleRecord",
        meta: { title: "失物订单列表", icon: "medaltype", affix: true, mall: true }
      // },
      // {
      //   path: "exportRecordList",
      //   component: () => import("@/views/custom/xidigang/exportRecord.vue"),
      //   name: "ExportRecordList",
      //   meta: { title: "导出日志", icon: "medaltype", affix: true, mall: true }
      }
    ]
  }
];
export default xidigang;
