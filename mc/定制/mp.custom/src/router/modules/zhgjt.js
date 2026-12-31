import Layout from "@/layout";
const zhgjt = [
    {
        path: "/a/custom/zhgjt",
        component: Layout,
        redirect: "/a/custom/zhgjt",
        children: [
            {
                path: "fuelConsumptionRecord",
                component: () => import("@/views/custom/zhgjt/fuelConsumptionRecord.vue"),
                name: "zhgjtFuelConsumptionRecord",
                meta: { title: "加油消费记录", icon: "list", affix: true, mall: true }
            },
            {
                path: "rechargeRecord",
                component: () => import("@/views/custom/zhgjt/rechargeRecord.vue"),
                name: "zhgjtRechargeRecord",
                meta: { title: "充值记录", icon: "list", affix: true, mall: true }
            }
        ]
    }
];
export default zhgjt;