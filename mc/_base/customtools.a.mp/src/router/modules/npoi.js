/** When your routing table is too long, you can split it into small modules**/
/**
 * Code: 320  Message: "您还未开通此服务"
 * Code: 321  Message: "该项目未购买该插件"
 * x 您的系统已被冻结,请立即联系您的客户经理
 */

import Layout from "@/layout";
const npoi = [
  {
    path: "/npoi",
    component: Layout,
    redirect: "/npoi/index",
    children: [
      {
        path: "index",
        component: () => import("@/views/npoi/index.vue"),
        name: "Index",
        meta: { title: "数据迁移日历", icon: "calendarindex", affix: true }
      },
      {
        path: "projectlist",
        component: () => import("@/views/npoi/projectlist.vue"),
        name: "ProjectList",
        meta: { title: "项目列表", icon: "projectlist", affix: true }
      },
      {
        path: "projectedit",
        component: () => import("@/views/npoi/projectedit.vue"),
        name: "ProjectEdit",
        meta: { title: "项目编辑", icon: "projectedit", affix: true }
      },
      {
        path: "operationSteps",
        component: () => import("@/views/npoi/operationSteps.vue"),
        name: "OperationSteps",
        meta: { title: "操作流程", icon: "OperationSteps", affix: true }
      },
      {
        path: "uploadData",
        component: () => import("@/views/npoi/uploadData.vue"),
        name: "UploadData",
        meta: { title: "上传源数据", icon: "UploadData", affix: true }
      },
      {
        path: "memberMapping",
        component: () => import("@/views/npoi/memberMapping.vue"),
        name: "MemberMapping",
        meta: { title: "会员信息表", icon: "MemberMapping", affix: true }
      },
      {
        path: "pointMapping",
        component: () => import("@/views/npoi/pointMapping.vue"),
        name: "PointMapping",
        meta: { title: "积分明细表", icon: "PointMapping", affix: true }
      },
      {
        path: "upgradeMapping",
        component: () => import("@/views/npoi/upgradeMapping.vue"),
        name: "UpgradeMapping",
        meta: { title: "升降级记录表", icon: "UpgradeMapping", affix: true }
      },
      {
        path: "mapping",
        component: () => import("@/views/npoi/mapping.vue"),
        name: "Mapping",
        meta: { title: "映射关系建立", icon: "Mapping", affix: true }
      }
    ]
  }
];
export default npoi;
