import Layout from "@/layout";
const shangjia = [
  {
    path: "/a/custom/shangjia",
    component: Layout,
    redirect: "/a/custom/shangjia/RuleList",
    children: [
      {
        path: "RuleList",
        component: () => import("@/views/custom/shangjia/RuleList.vue"),
        name: "SJRuleList",
        meta: { title: "车场积分规则", icon: "RuleList", affix: true, mall: true }
      }, 
      {
        path: "RuleEdit",
        component: () => import("@/views/custom/shangjia/RuleEdit.vue"),
        name: "SJRuleEdit",
        meta: { title: "编辑车场积分规则", icon: "RuleEdit", affix: true, mall: true }
      },
      {
        path: "PlateNoList",
        component: () => import("@/views/custom/shangjia/PlateNoList.vue"),
        name: "SJPlateNoList",
        meta: { title: "车牌绑定列表", icon: "PlateNoList", affix: true, mall: true }
      },
      {
        path: "PhotoPointConfig",
        component: () => import("@/views/custom/shangjia/PhotoPointConfig.vue"),
        name: "PhotoPointConfig",
        meta: { title: "拍照积分配置", icon: "PlateNoList", affix: true, mall: true }
      },
      {
        path: "CancelCoupon",
        component: () => import("@/views/custom/shangjia/CancelCoupon.vue"),
        name: "CancelCoupon",
        meta: { title: "券作废", icon: "CancelCoupon", affix: true, mall: true }
      },
      {
        path: "CancelList",
        component: () => import("@/views/custom/shangjia/CancelList.vue"),
        name: "CancelList",
        meta: { title: "券作废列表", icon: "CancelList", affix: true, mall: true }
      },
      {
        path: "UserBindingList",
        component: () => import("@/views/custom/shangjia/UserBindingList.vue"),
        name: "UserBindingList",
        meta: { title: "用户绑定列表", icon: "UserBindingList", affix: true, mall: true }
      }
    ]
  }
];
export default shangjia;
