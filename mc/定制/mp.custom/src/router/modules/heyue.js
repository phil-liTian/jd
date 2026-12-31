import Layout from "@/layout";
const heyue = [
    {
        path: "/a/custom/heyue",
        component: Layout,
        redirect: "/a/custom/heyue/",
        children: [
            {
                path: "CommunityTag",
                component: () => import("@/views/custom/heyue/CommunityTag.vue"),
                name: "CommunityTag",
                meta: { title: "标签管理", icon: "custom", affix: true, mall: true }
            },
            {
                path: "topicManager",
                component: () => import("@/views/custom/heyue/topicManager.vue"),
                name: "topicManager",
                meta: { title: "话题管理", icon: "custom", affix: true, mall: true }
            },
            {
                path: "EvaluationType",
                component: () => import("@/views/custom/heyue/EvaluationType.vue"),
                name: "EvaluationType",
                meta: { title: "测评分类", icon: "custom", affix: true, mall: true }
            },
            {
                path: "Clause",
                component: () => import("@/views/custom/heyue/Clause.vue"),
                name: "Clause",
                meta: { title: "测评条款", icon: "custom", affix: true, mall: true }
            },
            {
                path: "QrCodeManagerList",
                component: () => import("@/views/custom/heyue/QrCodeManagerList.vue"),
                name: "QrCodeManagerList",
                meta: { title: "二维码图设置", icon: "custom", affix: true, mall: true }
            },
            {
                path: "MainComment",
                component: () => import("@/views/custom/heyue/MainComment.vue"),
                name: "MainComment",
                meta: { title: "评论审核", icon: "custom", affix: true, mall: true }
            },
            {
                path: "ViceComment",
                component: () => import("@/views/custom/heyue/ViceComment.vue"),
                name: "ViceComment",
                meta: { title: "回复评论审核", icon: "custom", affix: true, mall: true }
            },
            {
                path: "LuckyDrawList",
                component: () => import("@/views/custom/heyue/LuckyDrawList.vue"),
                name: "LuckyDrawList",
                meta: { title: "抽奖配置", icon: "custom", affix: true, mall: true }
            }
        ]
    }
];
export default heyue;
