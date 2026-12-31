import Layout from "@/layout";
const tianhuan = [
    {
        path: "/a/custom/tianhuan",
        component: Layout,
        redirect: "/a/custom/tianhuan/CradBackGroundList",
        children: [
            {
                path: "CradBackGroundList",
                component: () => import("@/views/custom/tianhuan/CradBackGroundList.vue"),
                name: "CradBackGroundList",
                meta: { title: "等级背景图", icon: "page", affix: true, mall: true }
            },
            {
                path: "Preferential",
                component: () => import("@/views/custom/tianhuan/Preferential.vue"),
                name: "Preferential",
                meta: { title: "优惠配置", icon: "page", affix: true, mall: true }
            },
            {
                path: "giftList",
                component: () => import("@/views/custom/tianhuan/giftList.vue"),
                name: "giftList",
                meta: { title: "礼品配置", icon: "page", affix: true, mall: true }
            },
            {
                path: "THGreenActiveList",
                component: () => import("@/views/custom/tianhuan/THGreenActiveList.vue"),
                name: "THGreenActiveList",
                meta: { title: "绿色能量活动", icon: "page", affix: true, mall: true }
            },
            {
                path: "THGreenActiveEdit",
                component: () => import("@/views/custom/tianhuan/THGreenActiveEdit.vue"),
                name: "THGreenActiveEdit",
                meta: { title: "编辑绿色能量活动", icon: "page", affix: true, mall: true }
            },
            {
                path: "rewardList",
                component: () => import("@/views/custom/tianhuan/rewardList.vue"),
                name: "rewardList",
                meta: { title: "绿色能量活动奖励", icon: "page", affix: true, mall: true }
            },
            {
                path: "CheckPointRecord",
                component: () => import("@/views/custom/tianhuan/CheckPointRecord.vue"),
                name: "CheckPointRecord",
                meta: { title: "绿色能量活动打卡记录", icon: "page", affix: true, mall: true }
            },

        ]
    },
    {
        path: "/a/custom/tianhuan/nationalCoupon",
        component: Layout,
        redirect: "/a/custom/tianhuan/nationalCoupon/categoryList",
        children: [
            {
                path: "categoryList",
                component: () => import("@/views/custom/tianhuan/nationalCoupon/categoryList.vue"),
                name: "nationalCoupon_categoryList",
                meta: { title: "活动分类", icon: "page", affix: true, mall: true }
            },
            {
                path: "activityList",
                component: () => import("@/views/custom/tianhuan/nationalCoupon/activityList.vue"),
                name: "nationalCoupon_activityList",
                meta: { title: "活动管理", icon: "page", affix: true, mall: true }
            },
            {
                path: "activityEdit",
                component: () => import("@/views/custom/tianhuan/nationalCoupon/activityEdit.vue"),
                name: "nationalCoupon_activityEdit",
                meta: { title: "活动管理-编辑", icon: "page", affix: true, mall: true }
            },
            {
                path: "activityCopy",
                component: () => import("@/views/custom/tianhuan/nationalCoupon/activityCopy.vue"),
                name: "nationalCoupon_activityCopy",
                meta: { title: "活动管理-复制", icon: "page", affix: true, mall: true }
            },
            {
                path: "activityPut",
                component: () => import("@/views/custom/tianhuan/nationalCoupon/activityPut.vue"),
                name: "nationalCoupon_activityPut",
                meta: { title: "活动投放", icon: "page", affix: true, mall: true }
            }, {
                path: "categoryBanner",
                component: () => import("@/views/custom/tianhuan/nationalCoupon/categoryBanner.vue"),
                name: "nationalCoupon_categoryBanner",
                meta: { title: "轮播图配置", icon: "page", affix: true, mall: true }
            }, {
                path: "exchangeRecord",
                component: () => import("@/views/custom/tianhuan/nationalCoupon/exchangeRecord.vue"),
                name: "nationalCoupon_exchangeRecord",
                meta: { title: "订单列表", icon: "page", affix: true, mall: true }
            }, {
                path: "importRecord",
                component: () => import("@/views/custom/tianhuan/nationalCoupon/importRecord.vue"),
                name: "nationalCoupon_importRecord",
                meta: { title: "导入记录", icon: "page", affix: true, mall: true }
            }, {
                path: "stockRuleList",
                component: () => import("@/views/custom/tianhuan/nationalCoupon/stockRuleList.vue"),
                name: "nationalCoupon_stockRuleList",
                meta: { title: "库存定时释放", icon: "page", affix: true, mall: true }
            }, {
                path: "stockRuleEdit",
                component: () => import("@/views/custom/tianhuan/nationalCoupon/stockRuleEdit.vue"),
                name: "nationalCoupon_stockRuleEdit",
                meta: { title: "库存定时释放配置", icon: "page", affix: true, mall: true }
            }
        ]
    }, {
        path: "/a/custom/tianhuan/xingDongPlan",
        component: Layout,
        redirect: "/a/custom/tianhuan/xingDongPlan/activityList",
        children: [
            {
                path: "activityList",
                component: () => import("@/views/custom/tianhuan/xingDongPlan/activityList.vue"),
                name: "xingDongPlan_activityList",
                meta: { title: "活动管理", icon: "page", affix: true, mall: true }
            },
            {
                path: "activityEdit",
                component: () => import("@/views/custom/tianhuan/xingDongPlan/activityEdit.vue"),
                name: "xingDongPlan_activityEdit",
                meta: { title: "活动管理", icon: "page", affix: true, mall: true }
            },
              {
                path: "activityCopy",
                component: () => import("@/views/custom/tianhuan/xingDongPlan/activityCopy.vue"),
                name: "xingDongPlan_activityCopy",
                meta: { title: "活动管理", icon: "page", affix: true, mall: true }
            },
              {
                path: "rightsCategoryList",
                component: () => import("@/views/custom/tianhuan/xingDongPlan/rightsCategoryList.vue"),
                name: "xingDongPlan_rightsCategoryList",
                meta: { title: "权益管理", icon: "page", affix: true, mall: true }
            },
              {
                path: "rightsList",
                component: () => import("@/views/custom/tianhuan/xingDongPlan/rightsList.vue"),
                name: "xingDongPlan_rightsList",
                meta: { title: "权益管理", icon: "page", affix: true, mall: true }
            },
              {
                path: "exchangeRecord",
                component: () => import("@/views/custom/tianhuan/xingDongPlan/exchangeRecord.vue"),
                name: "xingDongPlan_exchangeRecord",
                meta: { title: "领取记录", icon: "page", affix: true, mall: true }
            },
        ]
    }
];
export default tianhuan;
