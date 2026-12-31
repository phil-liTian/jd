import Layout from "@/layout";
const gh = [
    {
        path: "/a/custom/gh",
        component: Layout,
        redirect: "/a/custom/gh",
        children: [
            {
                path: "ownerList",
                component: () => import("@/views/custom/gh/ownerList.vue"),
                name: "GHOwnerList",
                meta: { title: "业主", icon: "medaltype", affix: true, mall: true }
            },
            {
                path: "ownerInviteRecord",
                component: () => import("@/views/custom/gh/ownerInviteRecord.vue"),
                name: "GHQwnerInviteRecord",
                meta: { title: "业主邀请列表", icon: "medaltype", affix: true, mall: true }
            },
            {
                path: "orderList",
                component: () => import("@/views/custom/gh/orderList.vue"),
                name: "GHOrderList",
                meta: { title: "活动订单列表", icon: "medaltype", affix: true, mall: true }
            },
            {
                path: "refundOrderList",
                component: () => import("@/views/custom/gh/refundOrderList.vue"),
                name: "GHRefundOrderList",
                meta: { title: "活动退单列表", icon: "medaltype", affix: true, mall: true }
            },
            {
                path: "greenConventionShop",
                component: () => import("@/views/custom/gh/greenConventionShop.vue"),
                name: "GHGreenConventionShop",
                meta: { title: "绿色公约商户", icon: "medaltype", affix: true, mall: true }

            }

        ]
    }
];
export default gh;