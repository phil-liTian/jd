import Layout from "@/layout";
const shjl = [
    {
        path: "/a/custom/shjl",
        component: Layout,
        redirect: "/a/custom/shjl/taskConfigList",
        children: [
            {
                path: "taskConfigList",
                component: () => import("@/views/custom/shjl/taskConfigList.vue"),
                name: "taskConfigList",
                meta: { title: "任务配置", icon: "page", affix: true, mall: true }
            },
            {
                path: "taskBaseConfig",
                component: () => import("@/views/custom/shjl/taskBaseConfig.vue"),
                name: "taskBaseConfig",
                meta: { title: "基本配置", icon: "page", affix: true, mall: true }
            },
            {
                path: "taskConfigEdit",
                component: () => import("@/views/custom/shjl/taskConfigEdit.vue"),
                name: "taskConfigEdit",
                meta: { title: "任务配置", icon: "page", affix: true, mall: true }
            },
            {
                path: "userManagerList",
                component: () => import("@/views/custom/shjl/userManagerList.vue"),
                name: "userManagerList",
                meta: { title: "账号管理", icon: "page", affix: true, mall: true }
            },
            {
                path: "taskStatisticsList",
                component: () => import("@/views/custom/shjl/taskStatisticsList.vue"),
                name: "taskStatisticsList",
                meta: { title: "任务统计", icon: "page", affix: true, mall: true }
            },
            {
                path: "taskStatisticsDetail",
                component: () => import("@/views/custom/shjl/taskStatisticsDetail.vue"),
                name: "taskStatisticsDetail",
                meta: { title: "任务统计详情", icon: "page", affix: true, mall: true }
            },
            {
                path: "taskAwardList",
                component: () => import("@/views/custom/shjl/taskAwardList.vue"),
                name: "taskAwardList",
                meta: { title: "奖励发放", icon: "page", affix: true, mall: true }
            },
            {
                path: "taskAwardDetail",
                component: () => import("@/views/custom/shjl/taskAwardDetail.vue"),
                name: "taskAwardDetail",
                meta: { title: "结算明细", icon: "page", affix: true, mall: true }
            },
            {
                path: "taskInfoList",
                component: () => import("@/views/custom/shjl/taskInfoList.vue"),
                name: "taskInfoList",
                meta: { title: "任务审核", icon: "page", affix: true, mall: true }
            },
            {
                path: "taskToPeopleList",
                component: () => import("@/views/custom/shjl/taskToPeopleList.vue"),
                name: "taskToPeopleList",
                meta: { title: "任务审核列表", icon: "page", affix: true, mall: true }
            },
        ]
    }
];
export default shjl;
