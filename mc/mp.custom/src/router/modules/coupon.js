import Layout from "@/layout";
const coupon = [
    {
        path: "/a/custom/coupon",
        component: Layout,
        redirect: "/a/custom/coupon/voucherstoresubsidy",
        children: [
            {
                path: "VoucherStoreSubsidy",
                component: () => import("@/views/custom/coupon/VoucherStoreSubsidy.vue"),
                name: "VoucherStoreSubsidy",
                meta: { title: "代金券店铺补贴", icon: "custom", affix: true, mall: true }
            }
        ]
    },
    {
        path: "/a/custom/coupon",
        component: Layout,
        redirect: "/a/custom/coupon/editvoucherstoresubsidystorerule",
        children: [
            {
                path: "EditVoucherStoreSubsidyStoreRule",
                component: () => import("@/views/custom/coupon/EditVoucherStoreSubsidyStoreRule.vue"),
                name: "EditVoucherStoreSubsidyStoreRule",
                meta: { title: "编辑店铺补贴规则", icon: "custom", affix: true, mall: true }
            }
        ]
    }
];
export default coupon;