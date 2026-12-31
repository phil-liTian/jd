import Layout from "@/layout";
// 接口监控
const monitor = [
  {
    path: "/monitor",
    component: Layout,
    redirect: "/monitor/logList",
    children: [
      {
        path: "logList",
        component: () => import("@/views/monitor/logList.vue"),
        name: "logList",
        meta: { title: "接口日志", icon: "logList", affix: true, activeMenu: "logList" }
      },
      {
        path: "liveReport",
        component: () => import("@/views/monitor/liveReport.vue"),
        name: "liveReport",
        meta: { title: "实时统计", icon: "liveReport", affix: true, activeMenu: "liveReport" }
      },
      {
        path: "apiHealth",
        component: () => import("@/views/monitor/apiHealth.vue"),
        name: "apiHealth",
        meta: { title: "接口健康度", icon: "apiHealth", affix: true, activeMenu: "apiHealth" }
      }
    ]
  }
];
export default monitor;
