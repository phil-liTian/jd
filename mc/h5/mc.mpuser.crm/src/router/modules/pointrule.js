/** When your routing table is too long, you can split it into small modules**/
/**
 * 
 */

import Layout from "@/layout";


const pointRule = [
  {
    path: "/pointrule",
    component: Layout,
    redirect: "/pointrule/consumepointrules",
    children: [
      {
        path: "pointupperlimit",
        name: "pointUpperLimit",
        component: () => import("@/views/pointrule/pointUpperLimit"),
        meta: { title: "积分上限管理", icon: "list", PermissionName: 'BonusRuleList' },
      },


      {
        path: "returnpointrule",
        name: "returnPointRule",
        component: () => import("@/views/pointrule/returnPointRule"),
        meta: { title: "退货退积分规则管理", icon: "list", PermissionName: 'BonusRuleList' },
      },
      {
        path: "consumepointrules",
        name: "consumePointRules",
        component: () => import("@/views/pointrule/consumePointRules"),
        meta: { title: "消费积分规则管理", icon: "list", PermissionName: 'BonusRuleList' },
      },
      {
        path: "consumepointruleedit",
        name: "consumePointRuleEdit",
        component: () => import("@/views/pointrule/consumePointRuleEdit"),
        meta: { title: "消费积分规则编辑", icon: "list", PermissionName: 'BonusRuleList', activeMenu: 'consumePointRules' },
      },
      {
        path: "pointactivityrules",
        name: "pointActivityRules",
        component: () => import("@/views/pointrule/pointActivityRules"),
        meta: { title: "消费积分活动规则管理", icon: "list", PermissionName: 'BonusActivityRuleList' },
      },
      {
        path: "pointactivityruleedit",
        name: "pointActivityRuleEdit",
        component: () => import("@/views/pointrule/pointActivityRuleEdit"),
        meta: { title: "消费积分活动规则管理", icon: "list", PermissionName: 'BonusActivityRuleList', activeMenu: 'pointActivityRules' },
      },
    ],
    // hidden: true,
  },
];
export default pointRule;
