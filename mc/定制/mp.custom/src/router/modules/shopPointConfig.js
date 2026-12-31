import Layout from "@/layout";
const shopPointConfig = [
    {
        path: "/a/custom/shopPointConfig",
        component: Layout,
        redirect: "/a/custom/shopPointConfig/index",
        children: [
            {
                path: "index",
                component: () => import("@/views/custom/shopPointConfig/index.vue"),
                name: "ShopPointConfigIndex",
                meta: { title: "商户积分配置", icon: "page", affix: true, mall: true }
            }
        ]
    }
];
export default shopPointConfig;
