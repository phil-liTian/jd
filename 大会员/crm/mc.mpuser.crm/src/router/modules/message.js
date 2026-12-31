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
          title: "验证码短信历史",
          icon: "list",
          appid: 8,
          PermissionName: 'SmsCodeList'
        },
      },
      {
        path: "project/smscodelist",
        name: "projectSmsCodeList",
        component: () => import("@/views/message/smscodelist"),
        meta: {
          title: "验证码短信历史",
          icon: "list",
          appid: 11,
          PermissionName: 'SmsCodeList'
        },
      }
    ],
  },
];
export default message;
