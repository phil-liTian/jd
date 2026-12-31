import Layout from "@/layout";

const invitation = [
  {
    path: "/invitation",
    component: Layout,
    redirect: "/invitation/list",
    children: [
      // 集团层
      {
        path: "list",
        name: "invitationList",
        component: () => import("@/views/invitation/list"),
        meta: {
          title: "邀约会员列表",
          icon: "list",
          appid: 9,
          activeMenu: "invitationList",
          PermissionName: 'InvitationList'
        },
      },
      // 集团层
      {
        path: "manage",
        name: "invitationManage",
        component: () => import("@/views/invitation/manage"),
        meta: {
          title: "邀约管理",
          icon: "manage",
          appid: 9,
          activeMenu: "invitationList",
          PermissionName: 'InvitationList'
        },
      },
      // 项目层
      {
        path: "projectManage",
        name: "projectinvitationManage",
        component: () => import("@/views/invitation/manage"),
        meta: { title: "邀约管理", icon: "manage", activeMenu: "invitationList", PermissionName: 'InvitationList' },
      },
      // 集团层
      {
        path: "records",
        name: "invitationrecords",
        component: () => import("@/views/invitation/changeRecord"),
        meta: {
          title: "会员邀约状态变更记录",
          icon: "manage",
          appid: 9,
          activeMenu: "invitationList",
          PermissionName: 'InvitationList'
        },
      },
      // 项目层
      {
        path: "projectRecords",
        name: "projectinvitationRecords",
        component: () => import("@/views/invitation/changeRecord"),
        meta: { title: "会员邀约状态变更记录", icon: "manage", activeMenu: "invitationList", PermissionName: 'InvitationList' },
      }
    ],
    // hidden: true,
  },
];
export default invitation;
