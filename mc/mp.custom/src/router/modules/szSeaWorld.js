import Layout from "@/layout";
const szSeaWorld = [
  {
    path: "/a/custom/SZSeaWorld",
    component: Layout,
    redirect: "/a/custom/szSeaWorld/orderList",
    children: [
      {
        path: "OrderList",
        component: () => import("@/views/custom/szSeaWorld/orderList.vue"),
        name: "SZSeaWorldOrderList",
        meta: { title: "订单列表", icon: "OrderList", affix: true, mall: true }
      },
      {
        path: "BonusExchangeConfig",
        component: () => import("@/views/custom/szSeaWorld/bonusExchangeConfig.vue"),
        name: "SZSeaWorldBonusExchangeConfig",
        meta: { title: "功能配置", icon: "Config", affix: true, mall: true }
      }
    ]
  }
];
export default szSeaWorld;