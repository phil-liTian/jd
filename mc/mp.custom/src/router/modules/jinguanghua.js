import Layout from "@/layout";
const jinguanghua = [
  {
    path: "/a/custom/jinguanghua",
    component: Layout,
    redirect: "/a/custom/jinguanghua/config",
    children: [
      {
        path: "config",
        component: () => import("@/views/custom/jinguanghua/config.vue"),
        name: "JGHConfig",
        meta: { title: "储值卡配置", icon: "custom", affix: true, mall: true }
      },
      {
        path: "storedCardList",
        component: () => import("@/views/custom/jinguanghua/storedCardList.vue"),
        name: "JGHStoredCardList",
        meta: { title: "储值卡列表", icon: "custom", affix: true, mall: true }
      },
      {
        path: "storedCardEdit",
        component: () => import("@/views/custom/jinguanghua/storedCardEdit.vue"),
        name: "JGHStoredCardEdit",
        meta: { title: "储值卡编辑", icon: "custom", affix: true, mall: true }
      },
      {
        path: "storedCardDetail",
        component: () => import("@/views/custom/jinguanghua/storedCardDetail.vue"),
        name: "JGHStoredCardDetail",
        meta: { title: "储值卡详情", icon: "custom", affix: true, mall: true }
      },
      {
        path: "orderList",
        component: () => import("@/views/custom/jinguanghua/orderList.vue"),
        name: "JGHOrderList",
        meta: { title: "储值卡订单列表", icon: "custom", affix: true, mall: true }
      },
      {
        path: "refundOrderList",
        component: () => import("@/views/custom/jinguanghua/refundOrderList.vue"),
        name: "JGHRefundOrderList",
        meta: { title: "储值卡退款单列表", icon: "custom", affix: true, mall: true }
      }
    ]
  }
];
export default jinguanghua;