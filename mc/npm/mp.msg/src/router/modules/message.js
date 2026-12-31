import Layout from "@/layout";

const message = [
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
