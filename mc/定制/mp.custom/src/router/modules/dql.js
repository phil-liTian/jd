import Layout from "@/layout";
const dql = [
  {
    path: "/a/custom/dql",
    component: Layout,
    redirect: "/a/custom/dql/ReserveBasicConfig",
    children: [
      {
        path:"ReserveBasicConfig",
        component: () => import("@/views/custom/dql/ReserveBasicConfig.vue"),
        name: "ReserveBasicConfig",
        meta: { title: "车位预约基础配置", icon: "dashboard", affix: true, mall: true }
      },
      {
        path:"OrderList",
        component: () => import("@/views/custom/dql/OrderList.vue"),
        name: "ReserveOrderList",
        meta: { title: "车位预约记录", icon: "dashboard", affix: true, mall: true }
      }
      ,
      {
        path:"WhiteOrderList",
        component: () => import("@/views/custom/dql/WhiteOrderList.vue"),
        name: "WhiteReserveOrderList",
        meta: { title: "白名单预约记录", icon: "dashboard", affix: true, mall: true }
      }
    ]
  }
];
export default dql;
