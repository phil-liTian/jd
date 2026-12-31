import Layout from "@/layout";
const parkingreserve = [
  {
    path: "/a/custom/parkingreserve",
    component: Layout,
    redirect: "/a/custom/parkingreserve/ReserveBasicConfig",
    children: [
      {
        path:"ReserveBasicConfig",
        component: () => import("@/views/custom/parkingreserve/ReserveBasicConfig.vue"),
        name: "ReserveBasicConfig",
        meta: { title: "车位预约基础配置", icon: "dashboard", affix: true, mall: true }
      },
      {
        path:"OrderList",
        component: () => import("@/views/custom/parkingreserve/OrderList.vue"),
        name: "ReserveOrderList",
        meta: { title: "车位预约记录", icon: "dashboard", affix: true, mall: true }
      },
      {
        path:"BlackList",
        component: () => import("@/views/custom/parkingreserve/BlackList.vue"),
        name: "ReserveBlackList",
        meta: { title: "黑名单管理", icon: "dashboard", affix: true, mall: true }
      }
      
    ]
  }
];
export default parkingreserve;
