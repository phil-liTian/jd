/** When your routing table is too long, you can split it into small modules**/
/**
 * Code: 320  Message: "您还未开通此服务"
 * Code: 321  Message: "该商场未购买该插件"
 * x 您的系统已被冻结,请立即联系您的客户经理
 */

import Layout from "@/layout";
const project = [
  {
    path: "/projectriskcontrol",
    component: Layout,
    redirect: "/projectriskcontrol/list",
    children: [
      {
        path: "list",
        name: "ProjectRiskControl",
        component: () => import("@/views/project/riskcontrol"),
        meta: { title: "风控中心工作台", icon: "riskcontrol", appid: 11, PermissionName: 'RCWorkspace', activeMenu: 'ProjectRiskControl' },
      },
      {
        path: "abintegral",
        name: "ProjectAbIntegral",
        component: () => import("@/views/project/abintegral"),
        meta: {
          title: "异常积分审核",
          icon: "abintegral",
          appid: 11,
          PermissionName: 'BonusHistoryUserLimitList',
          activeMenu: 'ProjectAbIntegral'
        },
      },
      {
        path: "abuser",
        name: "ProjectAbUser",
        component: () => import("@/views/project/abuser"),
        meta: {
          title: "异常用户审核",
          icon: "abuser",
          appid: 11,
          PermissionName: 'RiskUserAuditList',
          activeMenu: 'ProjectAbUser'
        },
      },
      {
        path: "riskrules",
        name: "ProjectRiskRules",
        component: () => import("@/views/project/riskrules"),
        meta: { title: "风控规则管理", icon: "riskrules", appid: 11, PermissionName: 'RiskRuleManage', activeMenu: 'ProjectRiskRules' },
      },
      {
        path: "speciallist",
        name: "ProjectSpecialList",
        component: () => import("@/views/project/speciallist"),
        meta: {
          title: "特殊名单用户管理",
          icon: "speciallist",
          appid: 11,
          PermissionName: 'RiskUserRecordList',
          activeMenu: 'ProjectSpecialList'
        },
      },
      {
        path: "addrules",
        name: "Projectaddrules",
        component: () => import("@/views/project/addrules"),
        meta: {
          title: "异常积分规则新增",
          icon: "addrules",
          appid: 11,
          PermissionName: '--',
          activeMenu: 'ProjectRiskRules'
        },
      },
      {
        path: "addblackrules",
        name: "Projectaddrules",
        component: () => import("@/views/project/addblackrules"),
        meta: {
          title: "黑名单限制子规则新增",
          icon: "addblackrules",
          appid: 11,
          PermissionName: '--',
          activeMenu: 'ProjectBlackRiskRules'
        },
      },
      {
        path: "checkrules",
        name: "Projectcheckrules",
        component: () => import("@/views/project/checkrules"),
        meta: {
          title: "异常积分规则查看",
          icon: "checkrules",
          appid: 11,
          PermissionName: '--',
          activeMenu: 'ProjectRiskRules'
        },
      },
      {
        path: "checkblackrules",
        name: "checkblackrules",
        component: () => import("@/views/group/checkblackrules"),
        meta: {
          title: "黑名单限制子规则查看",
          icon: "checkblackrules",
          appid: 11,
          PermissionName: '--',
          activeMenu: 'ProjectRiskRules'
        },
      },
    ],
    // hidden: true,
  },
];
export default project;
