import Layout from "@/layout";
const xingheczk = [
  {
    path: "/a/custom/xinghe/czk",
    component: Layout,
    redirect: "/a/custom/xinghe/czk",
    children: [
      {
        path: "config",
        component: () => import("@/views/custom/xinghe/czk/config.vue"),
        name: "XHConfig",
        meta: { title: "提货卡配置", icon: "custom", affix: true, mall: true }
      },
      {
        path: "storedCardList",
        component: () => import("@/views/custom/xinghe/czk/storedCardList.vue"),
        name: "XHStoredCardList",
        meta: { title: "提货卡列表", icon: "custom", affix: true, mall: true }
      },
      {
        path: "storedCardEdit",
        component: () => import("@/views/custom/xinghe/czk/storedCardEdit.vue"),
        name: "XHStoredCardEdit",
        meta: { title: "提货卡编辑", icon: "custom", affix: true, mall: true }
      },
      {
        path: "storedCardDetail",
        component: () => import("@/views/custom/xinghe/czk/storedCardDetail.vue"),
        name: "XHStoredCardDetail",
        meta: { title: "提货卡详情", icon: "custom", affix: true, mall: true }
      },
      {
        path: "orderList",
        component: () => import("@/views/custom/xinghe/czk/orderList.vue"),
        name: "XHOrderList",
        meta: { title: "提货卡订单列表", icon: "custom", affix: true, mall: true }
      },
      {
        path: "refundOrderList",
        component: () => import("@/views/custom/xinghe/czk/refundOrderList.vue"),
        name: "XHRefundOrderList",
        meta: { title: "提货卡退款单列表", icon: "custom", affix: true, mall: true }
      },
      {
        path: "orderRewardList",
        component: () => import("@/views/custom/xinghe/czk/orderRewardList.vue"),
        name: "XHOrderRewardList",
        meta: { title: "提货卡奖励明细列表", icon: "custom", affix: true, mall: true }
      }
    ]
  }
];
export default xingheczk;