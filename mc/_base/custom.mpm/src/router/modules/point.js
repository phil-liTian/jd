import Layout from "@/layout";
const point = [
  {
    path: "/a/custom/point",
    component: Layout,
    redirect: "/a/custom/point/RuleList",
    children: [
      // {
      //   path: "ScrollMessageConfig",
      //   component: () => import("@/views/custom/point/ScrollMessageConfig.vue"),
      //   name: "scrollMessageConfig",
      //   meta: { title: "滚动消息配置", icon: "custom", affix: true, mall: true }
      // },
      {
        path: "RuleList",
        component: () => import("@/views/custom/point/RuleList.vue"),
        name: "RuleList",
        meta: { title: "积分抵现活动", icon: "custom", affix: true, mall: true }
      },
      {
        path: "RuleEdit",
        component: () => import("@/views/custom/point/RuleEdit.vue"),
        name: "RuleEdit",
        meta: { title: "积分抵现规则配置", icon: "custom", affix: true, mall: true }
      },
      {
        path: "RuleDetail",
        component: () => import("@/views/custom/point/RuleDetail.vue"),
        name: "RuleDetail",
        meta: { title: "积分抵现规则查看", icon: "custom", affix: true, mall: true }
      },
      {
        path: "PointDeductionList",
        component: () => import("@/views/custom/point/PointDeductionList.vue"),
        name: "PointDeductionList",
        meta: { title: "抵扣明细", icon: "custom", affix: true, mall: true }
      },
      {
        path: "GlobalConfig",
        component: () => import("@/views/custom/point/GlobalConfig.vue"),
        name: "GlobalConfig",
        meta: { title: "全局配置", icon: "custom", affix: true, mall: true }
      }
    ]
  }
];
export default point;
