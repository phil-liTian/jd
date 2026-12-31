import Layout from "@/layout";
const sltTaikoo = [
  {
    path: "/a/custom/sltTaikoo",
    component: Layout,
    redirect: "/a/custom/sltTaikoo/ReservationConfig",
    children: [
      {
        path: "ReservationConfig",
        component: () => import("@/views/custom/sltTaikoo/ReservationConfig.vue"),
        name: "ReservationConfig",
        meta: { title: "预约配置", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "reservationList",
        component: () => import("@/views/custom/sltTaikoo/ReservationList.vue"),
        name: "reservationList",
        meta: { title: "预约列表", icon: "list", affix: true, mall: true }
      }
    ]
  }
];
export default sltTaikoo;