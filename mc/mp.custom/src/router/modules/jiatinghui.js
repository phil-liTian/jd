import Layout from "@/layout";
const jiatinghui = [
  {
    path: "/a/custom/jiatinghui",
    component: Layout,
    redirect: "/a/custom/jiatinghui/parkCouponList",
    children: [
      {
        path: "parkCouponList",
        component: () => import("@/views/custom/jiatinghui/parkCouponList.vue"),
        name: "JTH_ParkCouponList",
        meta: { title: "停车券映射配置", icon: "custom", affix: true, mall: true }
      },
      {
        path: "parkCouponRecordList",
        component: () => import("@/views/custom/jiatinghui/parkCouponRecordList.vue"),
        name: "JTH_ParkCouponRecordList",
        meta: { title: "停车券记录列表", icon: "custom", affix: true, mall: true }
      }
    ]
  }
];
export default jiatinghui;