import Layout from "@/layout";
const yishidan = [
  {
    path: "/a/custom/yishidan",
    component: Layout,
    redirect: "/a/custom/yishidan/ParkingBenefitConfig",
    children: [
      {
        path: "ParkingBenefitConfig",
        component: () => import("@/views/custom/yishidan/ParkingBenefitConfig.vue"),
        name: "YiShiDanParkingBenefitConfig",
        meta: { title: "停车权益配置", icon: "custom", affix: true, mall: true }
      },{
        path:"BenefitUsageList",
        component: () => import("@/views/custom/yishidan/BenefitUsageList.vue"),
        name: "YiShiDanBenefitUsageList",
        meta: { title: "权益使用记录", icon: "custom", affix: true, mall: true }
      }
    ]
  }
];
export default yishidan;