import Layout from "@/layout";
const dlsdgc = [
  {
    path: "/a/custom/dlsdgc",
    component: Layout,
    redirect: "/a/custom/dlsdgc/giftActivityList",
    children: [
      {
        path: "giftActivityList",
        component: () => import("@/views/custom/dlsdgc/giftActivityList.vue"),
        name: "DLSDGCGiftActivityList",
        meta: { title: "积分兑换活动", icon: "custom", affix: true, mall: true }
      },
      {
        path: "giftActivityEdit",
        component: () => import("@/views/custom/dlsdgc/giftActivityEdit.vue"),
        name: "DLSDGCGiftActivityEdit",
        meta: { title: "积分兑换活动编辑", icon: "custom", affix: true, mall: true }
      },
      {
        path: "giftCouponList",
        component: () => import("@/views/custom/dlsdgc/giftCouponList.vue"),
        name: "DLSDGCGiftCouponList",
        meta: { title: "礼品券列表", icon: "custom", affix: true, mall: true }
      },
      {
        path: "giftExchangeOrderList",
        component: () => import("@/views/custom/dlsdgc/giftExchangeOrderList.vue"),
        name: "DLSDGCGiftExchangeOrderList",
        meta: { title: "积分兑换记录", icon: "custom", affix: true, mall: true }
      },
      {
        path: "giftCouponExchange",
        component: () => import("@/views/custom/dlsdgc/giftCouponExchange.vue"),
        name: "DLSDGCGiftCouponExchange",
        meta: { title: "客服台兑礼", icon: "custom", affix: true, mall: true }
      }
    ]
  }
];
export default dlsdgc;