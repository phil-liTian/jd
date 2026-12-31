import Layout from "@/layout";

const message = [
  {
    path: "/a/commpage",
    component: Layout,
    children: [
      {
        path: "messagepage",
        component: () => import("@/views/message/index"),
        meta: { title: "新增业务事件消息模板", icon: "" }
      },
      {
        path: "messagesenddetails",
        component: () => import("@/views/message/senddetails"),
        meta: { title: "消息发送详情", icon: "" }
      },
      {
        path: "msgiframe",
        component: () => import("@/views/message/iframe"),
        meta: { title: "新增业务事件消息模板", icon: "" }
      },
      {
        path: "addcustommsg",
        component: () => import("@/views/message/addcustommsg"),
        meta: { title: "企微客户消息模板", icon: "" }
      }
    ]
  },
  {
    path: "/a/commpage",
    component: Layout,
    children: [
      {
        path: "message",
        component: () => import("@/views/message/addmsg"),
        meta: { title: "新增业务事件消息模板", icon: "" }
      }
    ]
  }
];
export default message;
