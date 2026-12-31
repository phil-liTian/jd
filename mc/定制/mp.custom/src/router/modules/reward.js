import Layout from "@/layout";
const reward = [
    {
        path: "/a/custom/reward",
        component: Layout,
        redirect: "/a/custom/reward/list",
        children: [
            {
                path: "list",
                component: () => import("@/views/custom/reward/list.vue"),
                name: "reward",
                meta: {
                    title: "奖励列表",
                    icon: "reward",
                    affix: true,
                    mall: true
                }
            },
            {
                path: "edit",
                component: () => import("@/views/custom/reward/edit.vue"),
                name: "edit",
                meta: {
                    title: "编辑奖励",
                    icon: "reward",
                    affix: true,
                    mall: true
                }
            },
            {
                path: "CouponChannel",
                component: () => import("@/views/custom/reward/CouponChannel.vue"),
                name: "reward",
                meta: {
                    title: "券渠道列表",
                    icon: "reward",
                    affix: true,
                    mall: false
                }
            },
            {
                path: "rewardList",
                component: () => import("@/views/custom/reward/rewardList.vue"),
                name: "rewardList",
                meta: { title: "奖励详情", icon: "page", affix: true, mall: true }
            }
        ]
    }
];
export default reward;
