import Layout from "@/layout";
const wushang = [
    {
        path: "/a/custom/wushang",
        component: Layout,
        redirect: "/a/custom/wushang/misCouponMapping",
        children: [
            {
                path: "misCouponMapping",
                component: () => import("@/views/custom/wushang/misCouponMapping.vue"),
                name: "misCouponMapping",
                meta: { title: "武商MIS券映射", icon: "page", affix: true, mall: true }
            },
            {
                path: "MisCouponRecordList",
                component: () => import("@/views/custom/wushang/MisCouponRecordList.vue"),
                name: "MisCouponRecordList",
                meta: { title: "武商MIS券领取记录", icon: "page", affix: true, mall: true }
            },
            {
                path: "cardScheduleConfig",
                component: () => import("@/views/custom/wushang/cardScheduleConfig.vue"),
                name: "cardScheduleConfig",
                meta: { title: "升降级配置", icon: "page", affix: true, mall: true }
            },
            {
                path: "Actinfo",
                component: () => import("@/views/custom/wushang/Actinfo.vue"),
                name: "Actinfo",
                meta: { title: "武商活动编码配置", icon: "page", affix: true, mall: true }
            }
        ]
    }
];
export default wushang;
