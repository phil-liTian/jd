import Layout from "@/layout";

const memberpool = [
  {
    path: "/member",
    component: Layout,
    redirect: "/member/list",
    children: [
      {
        path: "list",
        name: "MemberList",
        component: () => import("@/views/member/list"),
        meta: {
          title: "会员列表",
          icon: "list",
          PermissionName: "ProjectMemberList"
        }
      },
      {
        path: "detail",
        name: "memberDetail",
        component: () => import("@/views/member/detail"),
        meta: {
          title: "会员详情",
          icon: "list",
          activeMenu: "MemberList",
          PermissionName: "ProjectMemberList"
        }
      },
      {
        path: "freezereason/list",
        name: "freezeReasonList",
        component: () => import("@/views/member/freezereasonlist"),
        meta: {
          title: "冻结备注列表",
          icon: "list",
          activeMenu: "MemberList",
          PermissionName: "MemberFreezeReasonConfig"
        }
      },
      {
        path: "add",
        name: "memberAdd",
        component: () => import("@/views/member/add"),
        meta: {
          title: "会员新增",
          icon: "list",
          activeMenu: "memberList",
          PermissionName: "ProjectMemberList"
        }
      },
      {
        path: "log",
        name: "memberLog",
        component: () => import("@/views/member/log"),
        meta: {
          title: "升降级记录",
          icon: "list",
          PermissionName: "GradeRecordList"
        }
      },
      {
        path: "rules",
        name: "memberRules",
        component: () => import("@/views/member/rules"),
        meta: {
          title: "会员规则",
          icon: "list",
          PermissionName: "MemberPoolConfigView"
        }
      }
    ]
  }
];
export default memberpool;
