import Layout from "@/layout";

const message = [
  {
    path: "/message",
    name: "message",
    component: Layout,
    redirect: "/message/group/smscodelist",
    children: [
      {
        path: "group/smscodelist",
        name: "groupSmsCodeList",
        component: () => import("@/views/message/smscodelist"),
        meta: {
          title: "验证码发送记录",
          icon: "list",
          appid: 9,
          PermissionName: "SmsCodeList"
        },
      },
      {
        path: "project/smscodelist",
        name: "projectSmsCodeList",
        component: () => import("@/views/message/smscodelist"),
        meta: {
          title: "验证码发送记录",
          icon: "list",
          appid: 5,
          PermissionName: "SmsCodeList"
        },
      }
    ],
  },
];
export default message;
