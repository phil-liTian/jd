import Layout from "@/layout";
const account = [
  {
    path: "/account",
    component: Layout,
    redirect: "/account/info",
    children: [
      {
        path: "/account/userList",
        name: "accountUserList",
        component: () => import("@/views/mdmproject/userList"),
        meta: {
          title: "成员管理",
          icon: "dashboard",
          affix: true,
          activeMenu: "accountUserList",
          PermissionName: "--",
        },
      },
      {
        path: "/account/info",
        // redirect: "/loginlog/selflist",
        name: "accountInfo",
        component: () => import("@/views/account/info"),
        meta: {
          title: "个人信息",
          icon: "dashboard",
          affix: true,
          activeMenu: "accountInfo",
          PermissionName: "--",
        },
      },
      {
        path: "/account/list",
        name: "accountList",
        component: () => import("@/views/account/list"),
        meta: {
          title: "用户管理",
          icon: "dashboard",
          affix: true,
          PermissionName: "CMSUserList",
        },
      },
      {
        path: "/account/edit",
        name: "accountEdit",
        hidden: true,
        component: () => import("@/views/account/edit"),
        meta: {
          title: "账号管理",
          icon: "dashboard",
          affix: true,
          activeMenu: "accountList",
          PermissionName: "CMSUserList",
        },
      },
      {
        path: "/account/batch",
        name: "accountBatch",
        component: () => import("@/views/account/batch"),
        meta: {
          title: "批量开户",
          icon: "dashboard",
          affix: true,
          PermissionName: "CMSUserList",
        },
      },
      {
        path: "/account/editpwd",
        name: "accountEditpwd",
        hidden: true,
        component: () => import("@/views/account/editpwd"),
        meta: {
          title: "修改密码",
          icon: "dashboard",
          affix: true,
          activeMenu: "accountInfo",
          PermissionName: "--",
        },
      },
      {
        path: "/account/shopUserList",
        name: "shopUserList",
        component: () => import("@/views/account/shopUserList"),
        meta: {
          title: "用户账号管理",
          icon: "",
          affix: true,
          PermissionName: "CMSUserList",
        },
      },
      {
        path: "/account/batchInviteMerchants",
        name: "batchInviteMerchants",
        component: () => import("@/views/account/batchInviteMerchants"),
        meta: {
          title: "批量邀请商户",
          activeMenu: "shopUserList",
          icon: "dashboard",
          affix: true,
          PermissionName: "--",
        },
      },
      {
        path: "/account/invitationResult",
        name: "invitationResult",
        component: () => import("@/views/account/invitationResult"),
        meta: {
          title: "邀请成员",
          activeMenu: "shopUserList",
          icon: "dashboard",
          affix: true,
          PermissionName: "--",
        },
      },
      {
        path: "/account/inviteMerchants",
        name: "inviteMerchants",
        component: () => import("@/views/account/inviteMerchants"),
        meta: {
          title: "邀请商户",
          icon: "dashboard",
          activeMenu: "shopUserList",
          affix: true,
          PermissionName: "--",
        },
      },
    ],
  },
];
export default account;
