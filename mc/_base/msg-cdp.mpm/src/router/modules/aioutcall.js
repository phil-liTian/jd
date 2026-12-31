import Layout from "@/layout";

const AIOUTCALL = [
  {
    path: "/a/msg2/aioutcall",
    component: Layout,
    children: [
      {
        path: "accountlist",
        name: "MsgAccountlist",
        component: () => import("@/views/aioutcall/accountlist.vue"),
        meta: { title: "账号列表" }
      },
      {
        path: "account",
        name: "MsgAccount",
        component: () => import("@/views/aioutcall/account.vue"),
        meta: { title: "账号管理", activeMenu: "MsgAccountlist" }
      },
      {
        path: "rechargelist",
        name: "MsgRechargelist",
        component: () => import("@/views/aioutcall/rechargelist.vue"),
        meta: { title: "账号列表" }
      },
      {
        path: "rechargerecord",
        name: "MsgRechargerecord",
        component: () => import("@/views/aioutcall/rechargerecord.vue"),
        meta: { title: "订单记录", activeMenu: "MsgRechargelist" }
      },
    ]
  }
];

export default AIOUTCALL;
