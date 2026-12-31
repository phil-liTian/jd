import Layout from "@/layout";
const xgll = [
    {
        path: "/a/custom/xgll",
        component: Layout,
        redirect: "/a/custom/xgll/slcbindcardlist",
        children: [
            {
                path: "slcbindcardlist",
                component: () => import("@/views/custom/xgll/slcbindcardlist.vue"),
                name: "slcbindcardlist",
                meta: { title: "SLC会员卡绑定明细", icon: "slcbindcardlist", affix: true, mall: true }
            }
        ]
    }
];
export default xgll;
