import Layout from "@/layout";
const yidigang = [
    {
        path: "/a/custom/yidigang",
        component: Layout,
        redirect: "/a/custom/yidigang/company",
        children: [
            {
                path: "company",
                component: () => import("@/views/custom/yidigang/company.vue"),
                name: "company",
                meta: { title: "公司管理", icon: "company", affix: true, mall: true }
            },
            {
                path: "employee",
                component: () => import("@/views/custom/yidigang/employee.vue"),
                name: "employee",
                meta: { title: "员工管理", icon: "employee", affix: true, mall: true }
            },
            {
                path: "audit",
                component: () => import("@/views/custom/yidigang/audit.vue"),
                name: "audit",
                meta: { title: "审核管理", icon: "audit", affix: true, mall: true }
            },
            {
                path: "globalConfig",
                component: () => import("@/views/custom/yidigang/globalConfigV2.vue"),
                name: "globalConfig",
                meta: { title: "月租车全局配置", icon: "audit", affix: true, mall: true }
            },
            {
                path: "globalConfigv2",
                component: () => import("@/views/custom/yidigang/globalConfig.vue"),
                name: "globalConfig",
                meta: { title: "月租车全局配置", icon: "audit", affix: true, mall: true }
            },
            {
                path: "monthCarUser",
                component: () => import("@/views/custom/yidigang/monthCarUser.vue"),
                name: "monthCarUser",
                meta: { title: "月租车用户列表", icon: "page", affix: true, mall: true }
            },
            {
                path: "monthCarInfo",
                component: () => import("@/views/custom/yidigang/monthCarInfo.vue"),
                name: "monthCarInfo",
                meta: { title: "月租车辆列表", icon: "page", affix: true, mall: true }
            },
            {
                path: "payOrderInfo",
                component: () => import("@/views/custom/yidigang/payOrderInfo.vue"),
                name: "payOrderInfo",
                meta: { title: "缴费订单列表", icon: "page", affix: true, mall: true }
            },
            {
                path: "whiteuser",
                component: () => import("@/views/custom/yidigang/whiteuser.vue"),
                name: "whiteuser",
                meta: { title: "白名单", icon: "page", affix: true, mall: true }
            },
            {
                path: "selectShop",
                component: () => import("@/views/custom/yidigang/selectShop.vue"),
                name: "selectShop",
                meta: { title: "精选商户列表", icon: "page", affix: true, mall: true }
            },  
            {
                path: "selectProduct",
                component: () => import("@/views/custom/yidigang/selectProduct.vue"),
                name: "selectProduct",
                meta: { title: "精选商品列表", icon: "page", affix: true, mall: true }
            },
            {
                path: "activityTicket",
                component: () => import("@/views/custom/yidigang/activityTicket.vue"),
                name: "activityTicket",
                meta: { title: "活动售票配置", icon: "page", affix: true, mall: true }
            },
            {
                path: "greenTasks",
                component: () => import("@/views/custom/yidigang/greentask/greenTasks.vue"),
                name: "greenTasks",
                meta: { title: "绿意值任务列表", icon: "page", affix: true, mall: true }
            },
            {
                path: "greenTaskUpdate",
                component: () => import("@/views/custom/yidigang/greentask/greenTaskUpdate.vue"),
                name: "greenTaskUpdate",
                meta: { title: "绿意值任务", icon: "page", affix: true, mall: true }
            },
            {
                path: "greenValueRecord",
                component: () => import("@/views/custom/yidigang/greentask/greenValueRecord.vue"),
                name: "greenValueRecord",
                meta: { title: "绿意值明细", icon: "page", affix: true, mall: true }
            },
            {
                path: "UserGreenValue",
                component: () => import("@/views/custom/yidigang/greentask/UserGreenValue.vue"),
                name: "UserGreenValue",
                meta: { title: "用户绿意值记录", icon: "page", affix: true, mall: true }
            },
            {
                path: "UserTaskRecord",
                component: () => import("@/views/custom/yidigang/greentask/UserTaskRecord.vue"),
                name: "UserTaskRecord",
                meta: { title: "绿意值任务完成记录", icon: "page", affix: true, mall: true }
            },

            
        ]
    }
];
export default yidigang;
