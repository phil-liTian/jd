import Layout from "@/layout";
const Member = [
  {
    path: "/a/serviceconfig/member",
    component: Layout,
    children: [
      // 微信会员卡配置 - 商场层
      {
        path: "mallWxCardConfig",
        name: 'MallWxCardConfig',
        component: () => import('@/views/member/mallWxCardConfig.vue'),
        meta: {
          title: "商场微信会员卡配置",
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
