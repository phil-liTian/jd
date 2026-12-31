import Layout from "@/layout";
const xinghepoint = [
  {
    path: "/a/custom/xinghe/point",
    component: Layout,
    redirect: "/a/custom/xinghe/point",
    children: [
      {
        path: "GroupRuleEdit",
        component: () => import("@/views/custom/xinghe/point/GroupRuleEdit.vue"),
        name: "GroupRuleEdit",
        meta: { title: "集团规则配置", icon: "custom", affix: true } //集团页面 去掉该配置 【 mall: true 】
      },
      {
        path: "MallRuleList",
        component: () => import("@/views/custom/xinghe/point/MallRuleList.vue"),
        name: "MallRuleList",
        meta: { title: "积分抵现活动列表", icon: "custom", affix: true, mall: true }
      },
      {
        path: "MallRuleEdit",
        component: () => import("@/views/custom/xinghe/point/MallRuleEdit.vue"),
        name: "MallRuleEdit",
        meta: { title: "积分抵现活动编辑", icon: "custom", affix: true, mall: true }
      },
      {
        path: "PointDeductionList",
        component: () => import("@/views/custom/xinghe/point/PointDeductionList.vue"),
        name: "PointDeductionList",
        meta: { title: "抵扣明细", icon: "custom", affix: true, mall: true }
      },
      {
        path: "GroupPointDeductionList",
        component: () => import("@/views/custom/xinghe/point/PointDeductionList.vue"),
        name: "GroupPointDeductionList",
        meta: { title: "集团抵扣明细", icon: "custom", affix: true }
      },
      {
        path: "MonthPointDeductionList",
        component: () => import("@/views/custom/xinghe/point/MonthPointDeductionList.vue"),
        name: "MonthPointDeductionList",
        meta: { title: "月度抵扣明细", icon: "custom", affix: true, mall: true }
      },
      {
        path: "GroupMonthPointDeductionList",
        component: () => import("@/views/custom/xinghe/point/MonthPointDeductionList.vue"),
        name: "GroupMonthPointDeductionList",
        meta: { title: "集团月度抵扣明细", icon: "custom", affix: true }
      }
    ]
  }
];
export default xinghepoint;