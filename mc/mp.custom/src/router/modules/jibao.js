import Layout from "@/layout";
const medal = [
    {
        path: "/a/custom/jibao",
        component: Layout,
        redirect: "/a/custom/jibao/taskget",
        children: [           
            {
                path: "taskget",
                component: () => import("@/views/custom/jibao/taskget.vue"),
                name: "taskget",
                meta: { title: "领取任务记录", icon: "medaltype", affix: true, mall: true }
            },
            {
                path: "wechatstep",
                component: () => import("@/views/custom/jibao/wechatstep.vue"),
                name: "wechatstep",
                meta: { title: "微信步数记录", icon: "medaltype", affix: true, mall: true }
            },
            {
                path: "newenergy",
                component: () => import("@/views/custom/jibao/newenergy.vue"),
                name: "newenergy",
                meta: { title: "新能源消费记录", icon: "medaltype", affix: true, mall: true }
            },
            {
                path: "carbonbonusaward",
                component: () => import("@/views/custom/jibao/carbonbonusaward.vue"),
                name: "carbonbonusaward",
                meta: { title: "绿色积分奖励记录", icon: "medaltype", affix: true, mall: true }
            },
            {
                path: "browsereceive",
                component: () => import("@/views/custom/jibao/browsereceive.vue"),
                name: "browsereceive",
                meta: { title: "浏览奖励记录", icon: "medaltype", affix: true, mall: true }
            }
        ]
    }
];
export default medal;
