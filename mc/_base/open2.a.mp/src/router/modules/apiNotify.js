import Layout from "@/layout";
export const apiNotify = [
  {
    path: "/a/open2/apiNotify",
    component: Layout,
    redirect: "/a/open2/apiNotify/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/apiNotify/list.vue"),
        name: "apiNotifyList",
        meta: { title: "通知业务管理", icon: "" }
      },
      {
        path: "historyList",
        component: () => import("@/views/apiNotify/historyList.vue"),
        name: "apiNotifyHisList",
        meta: { title: "通知业务管理", icon: "", activeMenu: "apiNotifyList" }
      },
      {
        path: "edit",
        component: () => import("@/views/apiNotify/edit.vue"),
        name: "apiNotifyEdit",
        meta: { title: "通知业务管理", icon: "", activeMenu: "apiNotifyList" }
      },
      {
        path: "detail",
        component: () => import("@/views/apiNotify/detail.vue"),
        name: "apiNotifyDetail",
        meta: { title: "通知业务管理", icon: "", activeMenu: "apiNotifyList" }
      }
    ]
  }
];
export default apiNotify;
