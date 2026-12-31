import Layout from "@/layout";
const alarmconfig = [
  {
    path: "/a/medal/alarm",
    component: Layout,
    children: [
      {
        path: "config",
        component: () => import("@/views/medal/alarm/config.vue"),
        name: "Alarmconfig",
        meta: { title: "库存预警方式", icon: "alarmconfig", affix: true, mall: true }
      }
    ]
  }
];
export default alarmconfig;
