import Layout from "@/layout"

export const apiLog = [
  {
    path: "/a/open/apiLog",
    component: Layout,
    redirect: "/a/open/apiLog/list",
    name: "ApiLog",
    meta: { title: "接口日志", icon: "" },
    children: [
      {
        path: "list",
        component: () => import("@/views/apiLog/list.vue"),
        name: "logList",
        meta: { title: "接口日志", icon: "" }
      }
    ]
  }
];

export default apiLog;
