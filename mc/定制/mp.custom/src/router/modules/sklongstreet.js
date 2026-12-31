import Layout from "@/layout";
const medal = [
    {
        path: "/a/custom/sklongstreet",
        component: Layout,
        redirect: "/a/custom/sklongstreet/activitiesconfig",
        children: [           
            {
                path: "activitiesconfig",
                component: () => import("@/views/custom/sklongstreet/ActivitiesConfig.vue"),
                name: "activitiesconfig",
                meta: { title: "营销活动列表", icon: "medaltype", affix: true, mall: true }
            },   
            {
                path: "receiverecordslist",
                component: () => import("@/views/custom/sklongstreet/ReceiveRecordsList.vue"),
                name: "receiverecordslist",
                meta: { title: "营销活动列表", icon: "medaltype", affix: true, mall: true }
            }
        ]
    }
];
export default medal;
