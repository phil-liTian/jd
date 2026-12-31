/** When your routing table is too long, you can split it into small modules**/
/**
 * Code: 320  Message: "您还未开通此服务"
 * Code: 321  Message: "该商场未购买该插件"
 * x 您的系统已被冻结,请立即联系您的客户经理
 */

import Layout from "@/layout";
const user = [
  {
    path: "/user",
    component: Layout,
    redirect: "/user/list",
    children: [
      {
        path: "list",
        name: "UserList",
        component: () => import("@/views/user/userlist"),
        meta: { title: "用户列表", icon: "userlist", appid: 9, PermissionName: "UserList" }
      },
      {
        path: "detail",
        name: "detailUser",
        component: () => import("@/views/user/userdetail"),
        meta: {
          title: "用户详情",
          icon: "detailuser",
          appid: 9,
          activeMenu: "memberCardList",
          PermissionName: "UserDetail"
        },
      },
      {
        path: "add",
        name: "addMember",
        component: () => import("@/views/user/addmember"),
        meta: {
          title: "新增会员卡",
          icon: "addmember",
          appid: 9,
          activeMenu: "memberCardList",
          PermissionName: "MemberList"
        }
      },
      {
        path: "memberdetail",
        name: "detailMember",
        component: () => import("@/views/user/memberdetail"),
        meta: {
          title: "会员卡信息",
          icon: "detailmember",
          appid: 9,
          activeMenu: "memberCardList",
          PermissionName: "MemberList"
        }
      },
      {
        path: "memberlist",
        name: "memberCardList",
        component: () => import("@/views/user/memberlist"),
        meta: { title: "会员列表", icon: "memberlist", appid: 9, PermissionName: "MemberList" }
      },
      {
        path: "userpoint",
        name: "userPointList",
        component: () => import("@/views/user/userpoint"),
        meta: {
          title: "用户可用积分",
          icon: "userpointlist",
          appid: 9,
          PermissionName: "UserBonusList"
        }
      },
      {
        path: "memberdemotion",
        name: "memberDemotionList",
        component: () => import("@/views/user/memberdemotion"),
        meta: {
          title: "会员降级进度查询",
          icon: "memberdemotionlist",
          appid: 9,
          PermissionName: "DegradeProgressList"
        }
      },
      {
        path: "projectmemberdemotion",
        name: "projectMemberDemotionList",
        component: () => import("@/views/user/projectmemberdemotion"),
        meta: {
          title: "会员降级进度查询",
          icon: "memberdemotionlist",
          PermissionName: "DegradeProgressList"
        }
      },
      {
        path: "levelchangelog",
        name: "levelchangelog",
        component: () => import("@/views/user/levelchangelog"),
        meta: {
          title: "升降级记录",
          icon: "",
          appid: 9,
          PermissionName: "GradeRecordList"
        }
      },
      {
        path: "pointchangelog",
        name: "bonuschangelog",
        component: () => import("@/views/user/bonuschangelog"),
        meta: {
          title: "积分变更记录",
          icon: "",
          appid: 9,
          PermissionName: "BonusHistoryUserList"
        }
      },
      {
        path: "custompointlog",
        name: "custombonuslog",
        component: () => import("@/views/user/custombonuslog"),
        meta: {
          title: "消费积分记录",
          icon: "",
          appid: 9,
          PermissionName: "ConsBonusHistoryList"
        }
      },
      {
        path: "refundlog",
        name: "returnbonuslog",
        component: () => import("@/views/user/returnbonuslog"),
        meta: {
          title: "退货退积分记录",
          icon: "",
          appid: 9,
          PermissionName: "ReturnBonusHistoryList"
        }
      },
      {
        path: "projectrulesummary",
        name: "projectrulesummary",
        component: () => import("@/views/user/projectrulesummary"),
        meta: {
          title: "项目规则汇总",
          icon: "",
          appid: 9,
          PermissionName: "ProjectRuleSummaryList"
        }
      }
    ]
    // hidden: true,
  },
  {
    path: "/middle",
    component: () => import("@/views/middle"),
    meta: {
      PermissionName: "--"
    }
  }
];
export default user;
