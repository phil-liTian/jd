/** When your routing table is too long, you can split it into small modules**/
/**
 * Code: 320  Message: "您还未开通此服务"
 * Code: 321  Message: "该商场未购买该插件"
 * x 您的系统已被冻结,请立即联系您的客户经理
 */

import Layout from "@/layout";
const group = [
  {
    path: "/group",
    component: Layout,
    redirect: "/group/list",
    children: [
      {
        path: "list",
        name: "groupList",
        component: () => import("@/views/group/list"),
        meta: { title: "集团列表", icon: "list", appid: 4, PermissionName: 'GroupList' },
      },
      {
        path: "add",
        name: "addGroup",
        component: () => import("@/views/group/add"),
        meta: {
          title: "创建集团",
          icon: "add",
          appid: 4,
          activeMenu: "groupList",
          PermissionName: 'GroupList'
        },
      },
      {
        path: "detail",
        name: "detailGroup",
        component: () => import("@/views/group/detail"),
        meta: {
          title: "集团信息",
          icon: "detail",
          appid: 4,
          activeMenu: "groupList",
          PermissionName: 'GroupList'
        },
      },
      {
        path: "poollist",
        name: "listPool",
        component: () => import("@/views/group/poollist"),
        meta: { title: "业务池管理", icon: "poollist", appid: 4, PermissionName: 'BusinessPoolList' },
      },
      {
        path: "addpool",
        name: "addPool",
        component: () => import("@/views/group/addpool"),
        meta: {
          title: "添加业务池",
          icon: "addpool",
          appid: 4,
          activeMenu: "listPool",
          PermissionName: 'BusinessPoolList'
        },
      },
      {
        path: "detailpool",
        name: "detailPool",
        component: () => import("@/views/group/pooldetail"),
        meta: {
          title: "业务池管理",
          icon: "pooldetail",
          appid: 4,
          activeMenu: "listPool",
          PermissionName: 'BusinessPoolList'
        },
      },
      {
        path: "accountconfig",
        name: "accountConfig",
        component: () => import("@/views/group/accountconfig"),
        meta: {
          title: "外部平台开发者账号",
          icon: "accountconfig",
          appid: 4,
          PermissionName: 'OpenConfigList',
          keepAlive: true
        },
      },
      {
        path: "addconfig",
        name: "addConfig",
        component: () => import("@/views/group/addconfig"),
        meta: {
          title: "新增外部平台开发者账号",
          icon: "addConfig",
          appid: 4,
          activeMenu: "accountConfig",
          PermissionName: 'OpenConfigList'
        },
      },
      {
        path: "updateconfig",
        name: "updateConfig",
        component: () => import("@/views/group/updateconfig"),
        meta: {
          title: "编辑外部平台开发者账号",
          icon: "updateConfig",
          appid: 4,
          activeMenu: "accountConfig",
          PermissionName: 'OpenConfigList'
        },
      },
      {
        path: "smschannel",
        name: "smsChannel",
        component: () => import("@/views/group/smschannel"),
        meta: {
          title: "短信通道配置",
          icon: "smsChannel",
          appid: 4,
          PermissionName: 'SmsSenderConfigList'
        },
      },
      {
        path: "addsms",
        name: "addSms",
        component: () => import("@/views/group/addsms"),
        meta: {
          title: "新增短信通道账号",
          icon: "addSms",
          appid: 4,
          activeMenu: "smsChannel",
          PermissionName: 'SmsSenderConfigList'
        },
      },
      {
        path: "updateSms",
        name: "updateSms",
        component: () => import("@/views/group/updatesms"),
        meta: {
          title: "编辑短信通道账号",
          icon: "updateSms",
          appid: 4,
          activeMenu: "smsChannel",
          PermissionName: 'SmsSenderConfigList'
        },
      },
    ],
    // hidden: true,
  },
];
export default group;
