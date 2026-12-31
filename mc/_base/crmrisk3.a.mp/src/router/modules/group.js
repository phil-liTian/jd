/** When your routing table is too long, you can split it into small modules**/
/**
 * Code: 320  Message: "您还未开通此服务"
 * Code: 321  Message: "该项目未购买该插件"
 * x 您的系统已被冻结,请立即联系您的客户经理
 */

import Layout from "@/layout";
const group = [
  {
    path: "/groupriskcontrol",
    component: Layout,
    redirect: "/groupriskcontrol/list",
    children: [
      {
        path: "list",
        name: "RiskControl",
        component: () => import("@/views/group/riskcontrol"),
        meta: { title: "风控中心工作台", icon: "riskcontrol", appid: 9, PermissionName: 'RCWorkspace', activeMenu: 'RiskControl' },
      },
      {
        path: "abintegral",
        name: "AbIntegral",
        component: () => import("@/views/group/abintegral"),
        meta: {
          title: "异常积分审核",
          icon: "abintegral",
          appid: 9,
          PermissionName: 'BonusHistoryUserLimitList',
          activeMenu: 'AbIntegral'
        },
      },
      {
        path: "abuser",
        name: "AbUser",
        component: () => import("@/views/group/abuser"),
        meta: {
          title: "异常用户审核",
          icon: "abuser",
          appid: 9,
          PermissionName: 'RiskUserAuditList',
          activeMenu: 'AbUser'
        },
      },
      {
        path: "riskrules",
        name: "RiskRules",
        component: () => import("@/views/group/riskrules"),
        meta: { title: "风控规则管理", icon: "riskrules", appid: 9, PermissionName: 'RiskRuleManage', activeMenu: 'RiskRules' },
      },
      {
        path: "speciallist",
        name: "SpecialList",
        component: () => import("@/views/group/speciallist"),
        meta: {
          title: "特殊名单用户管理",
          icon: "speciallist",
          appid: 9,
          PermissionName: 'RiskUserRecordList',
          activeMenu: 'SpecialList'
        },
      },
      {
        path: "addrules",
        name: "addrules",
        component: () => import("@/views/group/addrules"),
        meta: {
          title: "异常积分规则新增",
          icon: "addrules",
          appid: 9,
          PermissionName: '--',
          activeMenu: 'RiskRules'
        },
      },
      {
        path: "addblackrules",
        name: "addblackrules",
        component: () => import("@/views/group/addblackrules"),
        meta: {
          title: "黑名单限制子规则新增",
          icon: "addblackrules",
          appid: 8,
          PermissionName: '--',
          activeMenu: 'RiskRules'
        },
      },
      {
        path: "checkrules",
        name: "checkrules",
        component: () => import("@/views/group/checkrules"),
        meta: {
          title: "异常积分规则查看",
          icon: "checkrules",
          appid: 9,
          PermissionName: '--',
          activeMenu: 'RiskRules'
        },
      },
      {
        path: "checkblackrules",
        name: "checkblackrules",
        component: () => import("@/views/group/checkblackrules"),
        meta: {
          title: "黑名单限制子规则查看",
          icon: "checkblackrules",
          appid: 8,
          PermissionName: '--',
          activeMenu: 'RiskRules'
        },
      },
    ],
    // hidden: true,
  },
];
export default group;
