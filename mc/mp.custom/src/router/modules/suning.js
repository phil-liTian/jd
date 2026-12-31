import Layout from "@/layout";
const cydyc = [
  {
    path: "/a/custom/suning",
    component: Layout,
    redirect: "/a/custom/suning/stackingCouponConfigList",
    children: [
      {
        path: "stackingCouponConfigList",
        component: () => import("@/views/custom/suning/StackingCouponConfigList.vue"),
        name: "StackingCouponConfigList",
        meta: { title: "叠加券配置", icon: "custom", affix: true, mall: true }
      },
      {
        path: "tradeRecords",
        component: () => import("@/views/custom/suning/tradeRecords.vue"),
        name: "TradeRecords",
        meta: { title: "订单列表", icon: "custom", affix: true, mall: true }
      }
    ]
  }
];
export default cydyc;