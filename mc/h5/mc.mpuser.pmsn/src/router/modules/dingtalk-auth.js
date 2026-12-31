/**
 * 钉钉免登路由 - 无权限要求
 */

const DingTalkAuth = () => import("@/views/dingtalk/auth");

const dingtalkAuthRouter = [
  {
    path: "/dingtalauth",
    component: DingTalkAuth,
    name: "DingTalkAuth",
    meta: {
      title: "钉钉免登",
      icon: "list",
      mall: false,
      PermissionName: "--",
    },
  },
];

export default dingtalkAuthRouter;
