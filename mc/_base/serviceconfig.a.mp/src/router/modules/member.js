import Layout from "@/layout";
const Member = [
  {
    path: "/a/serviceconfig/member",
    component: Layout,
    children: [
      // 微信会员卡配置 - 项目层
      {
        path: "mallWxCardConfig",
        name: 'MallWxCardConfig',
        component: () => import('@/views/member/mallWxCardConfig.vue'),
        meta: {
          title: "项目微信会员卡配置",
          mall: true,
          PermissionName: "WxMemberCardConfig"
        }
      },
      // 微信会员卡配置 - 集团层
      {
        path: "groupWxCardConfig",
        name: 'GroupWxCardConfig',
        component: () => import('@/views/member/groupWxCardConfig.vue'),
        meta: {
          title: "集团微信会员卡配置",
          PermissionName: "WxMemberCardConfig"
        }
      }
    ]
  },
];
export default Member;
