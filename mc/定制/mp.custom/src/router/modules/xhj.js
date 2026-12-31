import Layout from "@/layout";
const xhj = [
  {
    path: "/a/custom/xhj",
    component: Layout,
    redirect: "/a/custom/xhj/ScrollMessageConfig",
    children: [
      {
        path: "ScrollMessageConfig",
        component: () => import("@/views/custom/xhj/ScrollMessageConfig.vue"),
        name: "scrollMessageConfig",
        meta: { title: "滚动消息配置", icon: "custom", affix: true, mall: true }
      },
      {
        path: "RuleList",
        component: () => import("@/views/custom/xhj/RuleList.vue"),
        name: "RuleList",
        meta: { title: "积分抵现活动", icon: "custom", affix: true, mall: true }
      },
      {
        path: "RuleEdit",
        component: () => import("@/views/custom/xhj/RuleEdit.vue"),
        name: "RuleEdit",
        meta: { title: "积分抵现规则配置", icon: "custom", affix: true, mall: true }
      },
      {
        path: "PointDeductionList",
        component: () => import("@/views/custom/xhj/PointDeductionList.vue"),
        name: "PointDeductionList",
        meta: { title: "抵扣明细", icon: "custom", affix: true, mall: true }
      }
    ]
  },
   {
    path: "/a/custom/xhj/thePoint",
    component: Layout,
    redirect: "/a/custom/xhj/thePoint/config",
    children: [
      {
        path: "config",
        component: () => import("@/views/custom/xhj/thePoint/config.vue"),
        name: "ThePointExchangeconfig",
        meta: { title: "兑换规则配置", icon: "custom", affix: true, mall: true }
      },
      {
        path: "record",
        component: () => import("@/views/custom/xhj/thePoint/record.vue"),
        name: "ThePointExchangeRecord",
        meta: { title: "兑换订单列表", icon: "custom", affix: true, mall: true }
      }
    ]
  }
];
export default xhj;