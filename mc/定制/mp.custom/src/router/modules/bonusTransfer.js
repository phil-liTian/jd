import Layout from "@/layout";
const bonusTransfer = [
  {
    path: "/a/custom/BonusTransfer",
    component: Layout,
    redirect: "/a/custom/bonusTransfer/orderList",
    children: [
      {
        path: "OrderList",
        component: () => import("@/views/custom/bonusTransfer/orderList.vue"),
        name: "BonusTransferOrderList",
        meta: { title: "订单列表", icon: "OrderList", affix: true, mall: true }
      }
    ]
  }
];
export default bonusTransfer;