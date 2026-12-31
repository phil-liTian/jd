import Layout from "@/layout";
// 接口监控
const park = [
  {
    path: "/park",
    component: Layout,
    redirect: "/park/logList",
    children: [
      {
        path: "logList",
        component: () => import("@/views/park/logList.vue"),
        name: "parklogList",
        meta: { title: "接口日志", icon: "logList", affix: true, activeMenu: "parklogList" }
      },
      {
        path: "liveReport",
        component: () => import("@/views/park/liveReport.vue"),
        name: "parkliveReport",
        meta: { title: "实时统计", icon: "liveReport", affix: true, activeMenu: "parkliveReport" }
      }
    ]
  }
];
export default park;
