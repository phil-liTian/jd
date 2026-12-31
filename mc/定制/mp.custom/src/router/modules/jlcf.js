
import Layout from "@/layout";
const jlcf = [
    {
        path: "/a/custom/jlcf",
        component: Layout,
        redirect: "/a/custom/jlcf/shopInfoExt",
        children: [
            {
                path: "shopInfoExt",
                component: () => import("@/views/custom/jlcf/shopInfoExt.vue"),
                name: "JLCFShopInfoExt",
                meta: { title: "商户自定义编号", icon: "JLCFShopInfoExt", affix: true, mall: true }
            },
        ]
    }
];
export default jlcf;
