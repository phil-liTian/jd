/** When your routing table is too long, you can split it into small modules**/
/**
 * Code: 320  Message: "您还未开通此服务"
 * Code: 321  Message: "该商场未购买该插件"
 * x 您的系统已被冻结,请立即联系您的客户经理
 */

import Layout from "@/layout";
const demo = [
  {
    path: "/a/msg2/configure",
    component: Layout,
    children: [
      {
        path: "masslist",
        name: "MsgMassList",
        component: () => import("@/views/configure/masslist.vue"),
        meta: { title: "主动通知列表", mall: true }
      },
      {
        path: "massdetail",
        name: "MsgMassDetail",
        component: () => import("@/views/configure/massdetail.vue"),
        meta: { title: "主动通知配置", mall: true, activeMenu: "MsgMassList" }
      },
      {
        path: "index",
        name: "ConfigureIndex",
        component: () => import("@/views/configure/index.vue"),
        meta: { title: "业务事件模板配置", mall: true }
      },
      {
        path: "add",
        name: "ConfigureAdd",
        component: () => import("@/views/configure/add.vue"),
        meta: {
          title: "新增模板配置",
          mall: true,
          activeMenu: "ConfigureIndex"
        }
      },
      {
        path: "subscribelist",
        name: "SubscribeList",
        component: () => import("@/views/configure/subscribe.vue"),
        meta: { title: "订阅节点关联事件配置（订阅类消息）", icon: "list", affix: true, mall: true }
      },
      {
        path: "subscribeevent",
        name: "SubscribeEvent",
        component: () => import("@/views/configure/subscribeevent.vue"),
        meta: {
          title: "业务订阅节点关联业务事件配置",
          icon: "list",
          affix: true,
          mall: true,
          activeMenu: "SubscribeList"
        }
      },
      {
        path: "msgsendlist",
        name: "MsgsendList",
        component: () => import("@/views/configure/msgsend.vue"),
        meta: { title: "消息发送记录", icon: "list", affix: true, mall: true }
      },
      {
        path: "msgsenddetails",
        name: "MsgsendDetails",
        component: () => import("@/views/configure/msgsenddetails.vue"),
        meta: {
          title: "消息发送详情",
          icon: "list",
          affix: true,
          mall: true,
          activeMenu: "MsgsendList"
        }
      },
      {
        path: "businesslist",
        name: "BusinessList",
        component: () => import("@/views/configure/businesslist.vue"),
        meta: { title: "业务管理" }
      },
      {
        path: "parameterlist",
        name: "ParameterList",
        component: () => import("@/views/configure/parameterlist.vue"),
        meta: { title: "事件参数管理" }
      },
      {
        path: "addparameter",
        name: "AddParameter",
        component: () => import("@/views/configure/addparameter.vue"),
        meta: { title: "新增事件", activeMenu: "ParameterList" }
      },
      {
        path: "nodelist",
        name: "NodeListPage",
        component: () => import("@/views/configure/nodelist.vue"),
        meta: { title: "节点管理" }
      }
    ]
  }
];
export default demo;
