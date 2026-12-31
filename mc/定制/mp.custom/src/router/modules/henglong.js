import Layout from "@/layout";
const henglong = [
  {
    path: "/a/custom/henglong",
    component: Layout,
    redirect: "/a/custom/henglong/bonusConfig",
    children: [
      {
        path: "bonusConfig",
        component: () => import("@/views/custom/henglong/bonusConfig.vue"),
        name: "HLBonusConfig",
        meta: { title: "定制自助积分配置", icon: "custom", affix: true, mall: true }
      },
      {
        path: "bonusBandConfig",
        component: () => import("@/views/custom/henglong/bonusBandConfig.vue"),
        name: "HLBonusBandConfig",
        meta: { title: "搜索积分区间配置", icon: "custom", affix: true, mall: true }
      },
      {
        path: "shopList",
        component: () => import("@/views/custom/henglong/shopList.vue"),
        name: "HLShopList",
        meta: { title: "商户列表", icon: "custom", affix: true, mall: true }
      },
      {
        path: "shopDetail",
        component: () => import("@/views/custom/henglong/shopDetail.vue"),
        name: "HLShopDetail",
        meta: { title: "商户详情", icon: "custom", affix: true, mall: true }
      },
      {
        path: "showDetail",
        component: () => import("@/views/custom/henglong/showDetail.vue"),
        name: "HLShowDetail",
        meta: { title: "商户详情", icon: "custom", affix: true, mall: true }
      },
      {
        path: "legendList",
        component: () => import("@/views/custom/henglong/legendList.vue"),
        name: "HLLegendList",
        meta: { title: "图例说明", icon: "custom", affix: true, mall: true }
      },
      {
        path: "themeList",
        component: () => import("@/views/custom/henglong/themeList.vue"),
        name: "HLThemeList",
        meta: { title: "管理分类/主题", icon: "custom", affix: true, mall: true }
      },
      {
        path: "rewardList",
        component: () => import("@/views/custom/henglong/rewardList.vue"),
        name: "HLRewardList",
        meta: { title: "奖赏列表", icon: "custom", affix: true, mall: true }
      },
      {
        path: "rewardDetail",
        component: () => import("@/views/custom/henglong/rewardDetail.vue"),
        name: "HLRewardDetail",
        meta: { title: "编辑奖赏", icon: "custom", affix: true, mall: true }
      }

    ]
  }
];
export default henglong;