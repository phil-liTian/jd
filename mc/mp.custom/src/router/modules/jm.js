
import Layout from "@/layout";
const medal = [
    {
        path: "/a/custom/jm",
        component: Layout,
        redirect: "/a/custom/jindi/bonusConvertRecord",
        children: [
            {
                path: "bonusConvertRecord",
                component: () => import("@/views/custom/jm/bonusConvertRecord.vue"),
                name: "bonusConvertRecord",
                meta: { title: "会员积分转换金贝记录", icon: "bonusConvertRecord", affix: true, mall: true }
            },
            {
                path: "bonusActionMapping",
                component: () => import("@/views/custom/jm/bonusActionMapping.vue"),
                name: "bonusActionMapping",
                meta: { title: "猫酷积分类型映射大会员积分类型", icon: "bonusConvertRecord", affix: true, mall: true }
            },
            {
                path: "CategoryMapping",
                component: () => import("@/views/custom/jm/CategoryMapping.vue"),
                name: "CategoryMapping",
                meta: { title: "业态映射", icon: "CategoryMapping", affix: true, mall: false }
            }


            
        ]
    }
];
export default medal;
