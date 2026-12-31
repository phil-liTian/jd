import Layout from "@/layout";
const points = [
  {
    path: "/a/custom/points",
    component: Layout,
    redirect: "/a/custom/points/exchangerecordlist",
    children: [
      {
        path: "ExchangeRecordList",
        component: () => import("@/views/points/exchangerecordlist.vue"),
        name: "ExchangeRecordList",
        meta: { title: "积分兑换记录", icon: "ExchangeRecordList", affix: true, mall: true }
      },
      {
        path: "ExchangeRule",
        component: () => import("@/views/points/exchangerule.vue"),
        name: "ExchangeRule",
        meta: { title: "积分兑换规则", icon: "ExchangeRule", affix: true, mall: true }
      },
      {
        path: "BatchChangeBonus",
        component: () => import("@/views/points/batchchangebonus.vue"),
        name: "BatchChangeBonus",
        meta: { title: "批量调整积分", icon: "BatchChangeBonus", affix: true, mall: true }
      },
      {
        path: "ChangeBonusRecords",
        component: () => import("@/views/points/changebonusrecords.vue"),
        name: "ChangeBonusRecords",
        meta: { title: "积分调整记录", icon: "ChangeBonusRecords", affix: true, mall: true }
      }

    ]
  }
];
export default points;
