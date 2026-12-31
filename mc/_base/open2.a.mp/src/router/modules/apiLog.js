import Layout from "@/layout";
export const apiLog = [
  {
  path: "/a/open2/apiLog",
  component: Layout,
  redirect: "/a/open2/apiLog/list",
  children: [
    {
      path: "list",
      component: () => import("@/views/apiLog/list.vue"),
      name: "logList",
      meta: { title: "通知回调日志", icon: "" }
    },
  ]
}
];
export default apiLog;
