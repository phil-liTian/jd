import Layout from "@/layout";
const taikoo = [
  {
    path: "/a/custom/Taikoo",
    component: Layout,
    redirect: "/a/custom/Taikoo/MemberSyncList",
    children: [
      {
        path: "MemberSyncList",
        component: () => import("@/views/custom/Taikoo/MemberSyncList.vue"),
        name: "TaikooMemberSyncList",
        meta: { title: "会员同步记录", icon: "MemberSyncList", affix: true, mall: true }
      },
      {
        path: "DoorConfigList",
        component: () => import("@/views/custom/Taikoo/DoorConfigList.vue"),
        name: "DoorConfigList",
        meta: { title: "门禁列表", icon: "DoorConfigList", affix: true, mall: true }
      },
      {
        path: "DoorRecordList",
        component: () => import("@/views/custom/Taikoo/DoorRecordList.vue"),
        name: "DoorRecordList",
        meta: { title: "门禁记录", icon: "DoorRecordList", affix: true, mall: true }
      },
      {
        path: "MemberLevelSetting",
        component: () => import("@/views/custom/Taikoo/MemberLevelSetting.vue"),
        name: "MemberLevelSetting",
        meta: { title: "会员等级配置", icon: "MemberLevelSetting", affix: true, mall: true }
      },
      {
        path: "ExchangeCouponCategory",
        component: () => import("@/views/custom/Taikoo/ExchangeCouponCategory.vue"),
        name: "ExchangeCouponCategory",
        meta: { title: "券目录页配置", icon: "ExchangeCouponCategory", affix: true, mall: true }
      },
      {
        path: "ExchangeCouponSettingList",
        component: () => import("@/views/custom/Taikoo/ExchangeCouponSettingList.vue"),
        name: "ExchangeCouponSettingList",
        meta: { title: "权益详情配置", icon: "ExchangeCouponSettingList", affix: true, mall: true }
      },
      {
        path: "ExchangeCouponSettingEdit",
        component: () => import("@/views/custom/Taikoo/ExchangeCouponSettingEdit.vue"),
        name: "ExchangeCouponSettingEdit",
        meta: { title: "权益详情配置", icon: "ExchangeCouponSettingEdit",activeMenu: "ExchangeCouponSettingList", affix: true, mall: true }
      },
      {
        path: "ExchangeCouponOrderList",
        component: () => import("@/views/custom/Taikoo/ExchangeCouponOrderList.vue"),
        name: "ExchangeCouponOrderList",
        meta: { title: "权益领取记录", icon: "ExchangeCouponOrderList", affix: true, mall: true }
      },
      {
        path: "ExchangeCouponRefundOrderList",
        component: () => import("@/views/custom/Taikoo/ExchangeCouponRefundOrderList.vue"),
        name: "ExchangeCouponRefundOrderList",
        meta: { title: "权益退单记录", icon: "ExchangeCouponRefundOrderList", affix: true, mall: true }
      }
    ]
  }
];
export default taikoo;