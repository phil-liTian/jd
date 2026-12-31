/** CDP 页面路由模块 **/
/**
 * 说明：由 cdp/mp.msg 合并而来。
 * - 统一前缀 /a/msg2/cdp/
 * - 所有 route name 加 Cdp 前缀，避免与 mall 原生路由冲突
 * - meta.cdp = true 标记为 cdp 页面（供 permission / 请求头等区分）
 */

import Layout from "@/layout";

const configure = {
  path: "/a/msg2/cdp/configure",
  component: Layout,
  children: [
    {
      path: "masslist",
      name: "CdpMsgMassList",
      component: () => import("@/views/cdp/configure/masslist.vue"),
      meta: { title: "主动通知列表", mall: true, cdp: true }
    },
    {
      path: "massdetail",
      name: "CdpMsgMassDetail",
      component: () => import("@/views/cdp/configure/massdetail.vue"),
      meta: { title: "主动通知配置", mall: true, cdp: true, activeMenu: "CdpMsgMassList" }
    },
    {
      path: "index",
      name: "CdpConfigureIndex",
      component: () => import("@/views/cdp/configure/index.vue"),
      meta: { title: "业务事件模板配置", mall: true, cdp: true }
    },
    {
      path: "add",
      name: "CdpConfigureAdd",
      component: () => import("@/views/cdp/configure/add.vue"),
      meta: { title: "新增模板配置", mall: true, cdp: true, activeMenu: "CdpConfigureIndex" }
    },
    {
      path: "subscribelist",
      name: "CdpSubscribeList",
      component: () => import("@/views/cdp/configure/subscribe.vue"),
      meta: { title: "订阅节点关联事件配置（订阅类消息）", icon: "list", affix: true, mall: true, cdp: true }
    },
    {
      path: "subscribeevent",
      name: "CdpSubscribeEvent",
      component: () => import("@/views/cdp/configure/subscribeevent.vue"),
      meta: { title: "业务订阅节点关联业务事件配置", icon: "list", affix: true, mall: true, cdp: true, activeMenu: "CdpSubscribeList" }
    },
    {
      path: "msgsendlist",
      name: "CdpMsgsendList",
      component: () => import("@/views/cdp/configure/msgsend.vue"),
      meta: { title: "消息发送记录", cdp: true }
    },
    {
      path: "msgsenddetails",
      name: "CdpMsgsendDetails",
      component: () => import("@/views/cdp/configure/msgsenddetails.vue"),
      meta: { title: "消息发送详情", cdp: true }
    },
    {
      path: "businesslist",
      name: "CdpBusinessList",
      component: () => import("@/views/cdp/configure/businesslist.vue"),
      meta: { title: "业务管理", cdp: true }
    },
    {
      path: "parameterlist",
      name: "CdpParameterList",
      component: () => import("@/views/cdp/configure/parameterlist.vue"),
      meta: { title: "事件参数管理", cdp: true }
    },
    {
      path: "addparameter",
      name: "CdpAddParameter",
      component: () => import("@/views/cdp/configure/addparameter.vue"),
      meta: { title: "新增事件", cdp: true, activeMenu: "CdpParameterList" }
    },
    {
      path: "nodelist",
      name: "CdpNodeListPage",
      component: () => import("@/views/cdp/configure/nodelist.vue"),
      meta: { title: "节点管理", cdp: true }
    },
    {
      path: "antidisturbance",
      name: "CdpAntidisturbance",
      component: () => import("@/views/cdp/configure/antidisturbance.vue"),
      meta: { title: "防骚扰规则配置", cdp: true }
    }
  ]
};

const auth = {
  path: "/a/msg2/cdp/nopurchased",
  component: Layout,
  children: [
    {
      path: "index",
      name: "CdpNopurchasedIndex",
      component: () => import("@/views/cdp/auth/nopurchased"),
      meta: { title: "您还未开通此服务", cdp: true }
    }
  ]
};

const noauth = {
  path: "/a/msg2/cdp/noauth",
  component: Layout,
  children: [
    {
      path: "index",
      name: "CdpNoauthIndex",
      component: () => import("@/views/cdp/auth/noauth"),
      meta: { title: "暂无权限", cdp: true }
    }
  ]
};

const aioutcall = {
  path: "/a/msg2/cdp/aioutcall",
  component: Layout,
  children: [
    {
      path: "accountlist",
      name: "CdpMsgAccountlist",
      component: () => import("@/views/cdp/aioutcall/accountlist.vue"),
      meta: { title: "账号列表", cdp: true }
    },
    {
      path: "account",
      name: "CdpMsgAccount",
      component: () => import("@/views/cdp/aioutcall/account.vue"),
      meta: { title: "账号管理", cdp: true, activeMenu: "CdpMsgAccountlist" }
    },
    {
      path: "rechargelist",
      name: "CdpMsgRechargelist",
      component: () => import("@/views/cdp/aioutcall/rechargelist.vue"),
      meta: { title: "账号列表", cdp: true }
    },
    {
      path: "rechargerecord",
      name: "CdpMsgRechargerecord",
      component: () => import("@/views/cdp/aioutcall/rechargerecord.vue"),
      meta: { title: "订单记录", cdp: true, activeMenu: "CdpMsgRechargelist" }
    }
  ]
};

const custom = {
  path: "/a/msg2/cdp/customgroup",
  component: Layout,
  children: [
    {
      path: "list",
      name: "CdpCustomgroupList",
      component: () => import("@/views/cdp/custom/list"),
      meta: { title: "客户群发", mall: true, cdp: true, menuidentify: "/a/wecom/", activeMenu: "CdpCustomgroupList", pushName: "CdpCustomgroupConfigs" }
    },
    {
      path: "configs",
      name: "CdpCustomgroupConfigs",
      component: () => import("@/views/cdp/custom/configs"),
      meta: { title: "客户群发配置", mall: true, cdp: true, activeMenu: "CdpCustomgroupList", menuidentify: "/a/wecom/" }
    },
    {
      path: "grouplist",
      name: "CdpCustomgroupGroupList",
      component: () => import("@/views/cdp/custom/list"),
      meta: { title: "客户群群发", mall: true, cdp: true, menuidentify: "/a/wecom/", activeMenu: "CdpCustomgroupGroupList", pushName: "CdpCustomgroupConfigsGroup" }
    },
    {
      path: "groupconfigs",
      name: "CdpCustomgroupConfigsGroup",
      component: () => import("@/views/cdp/custom/configsGroup"),
      meta: { title: "客户群群发配置", mall: true, cdp: true, activeMenu: "CdpCustomgroupGroupList", menuidentify: "/a/wecom/" }
    },
    {
      path: "momentlist",
      name: "CdpCustomgroupMomentList",
      component: () => import("@/views/cdp/custom/list"),
      meta: { title: "朋友圈群发", mall: true, cdp: true, menuidentify: "/a/wecom/", activeMenu: "CdpCustomgroupMomentList", pushName: "CdpCustomgroupConfigsMoment" }
    },
    {
      path: "momentconfigs",
      name: "CdpCustomgroupConfigsMoment",
      component: () => import("@/views/cdp/custom/configsMoment"),
      meta: { title: "朋友圈群发配置", mall: true, cdp: true, activeMenu: "CdpCustomgroupMomentList", menuidentify: "/a/wecom/" }
    }
  ]
};

export default [configure, auth, noauth, aioutcall, custom];