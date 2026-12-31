import Layout from "@/layout";
// 接口工具
const Interface = [
    {
        path: "/interface",
        component: Layout,
        redirect: "/interface/InterfaceIndex",
        children: [
            {
                path: "InterfaceIndex",
                component: () => import("@/views/interface/InterfaceIndex.vue"),
                name: "InterfaceIndex",
                meta: { title: "会员接口", icon: "InterfaceIndex", affix: true, activeMenu: "InterfaceIndex" }
            },
            {
                path: "InterfaceDetail",
                component: () => import("@/views/interface/InterfaceDetail.vue"),
                name: "InterfaceDetail",
                meta: { title: "接口详情", icon: "InterfaceDetail", affix: true, activeMenu: "InterfaceDetail" }
            },
            {
                path: "HttpConfigList",
                component: () => import("@/views/interface/HttpConfigList.vue"),
                name: "HttpConfigList",
                meta: { title: "配置列表", icon: "HttpConfigList", affix: true, activeMenu: "HttpConfigList" }
            },
            {
                path: "HttpMessageClone",
                component: () => import("@/views/interface/HttpMessageClone.vue"),
                name: "HttpMessageClone",
                meta: { title: "接口克隆", icon: "HttpMessageClone", affix: true, activeMenu: "HttpMessageClone" }
            },
            {
                path: "InterruptLock",
                component: () => import("@/views/interface/InterruptLock.vue"),
                name: "InterruptLock",
                meta: { title: "熔断锁查询", icon: "InterruptLock", affix: true, activeMenu: "InterruptLock" }
            },
            {
                path: "GetFreezHttpMessageList",
                component: () => import("@/views/interface/GetFreezHttpMessageList.vue"),
                name: "GetFreezHttpMessageList",
                meta: { title: "熔断恢复", icon: "GetFreezHttpMessageList", affix: true, activeMenu: "GetFreezHttpMessageList" }
            },
            {
                path: "Any",
                component: () => import("@/views/interface/Any.vue"),
                name: "Any",
                meta: { title: "Any调用", icon: "Any", affix: true, activeMenu: "Any" }
            },
            {
                path: "QueryUser",
                component: () => import("@/views/interface/QueryUser.vue"),
                name: "QueryUser",
                meta: { title: "会员查询", icon: "QueryUser", affix: true, activeMenu: "QueryUser" }
            },  
            {
                path: "QueryUsers",
                component: () => import("@/views/interface/QueryUsers.vue"),
                name: "QueryUsers",
                meta: { title: "多卡查询", icon: "QueryUsers", affix: true, activeMenu: "QueryUsers" }
            },
            {
                path: "QueryBonusList",
                component: () => import("@/views/interface/QueryBonusList.vue"),
                name: "QueryBonusList",
                meta: { title: "积分查询", icon: "QueryBonusList", affix: true, activeMenu: "QueryBonusList" }
            },
            
        ]
    },
    {
        path: "/httpWatch",
        component: Layout,
        redirect: "/httpWatch/MonitorNotifier",
        children: [
            {
                path: "MonitorNotifier",
                component: () => import("@/views/httpWatch/MonitorNotifier.vue"),
                name: "MonitorNotifier",
                meta: { title: "监控通知", icon: "MonitorNotifier", affix: true, activeMenu: "MonitorNotifier" }
            },
            {
                path: "MeltdownContacts",
                component: () => import("@/views/httpWatch/MeltdownContacts.vue"),
                name: "MeltdownContacts",
                meta: { title: "熔断联系人", icon: "MeltdownContacts", affix: true, activeMenu: "MeltdownContacts" }
            },
            {
                path: "ContactDetail",
                component: () => import("@/views/httpWatch/ContactDetail.vue"),
                name: "ContactDetail",
                meta: { title: "熔断预警联系人编辑", icon: "ContactDetail", affix: true, activeMenu: "ContactDetail" }
            },
            {
                path: "InterruptLog",
                component: () => import("@/views/httpWatch/InterruptLog.vue"),
                name: "InterruptLog",
                meta: { title: "熔断预警短信记录", icon: "InterruptLog", affix: true, activeMenu: "InterruptLog" },
                props: (route) => ({ id: route.params.id || '0' }) // 设置默认参数
            }
        ]
    },
    {
        path: "/GroupSetting",
        component: Layout,
        redirect: "/GroupSetting/UpdateMallcooCRMConfig",
        children: [
            {
                path: "UpdateMallcooCRMConfig",
                component: () => import("@/views/GroupSetting/UpdateMallcooCRMConfig.vue"),
                name: "UpdateMallcooCRMConfig",
                meta: { title: "猫酷集团CRM配置", icon: "UpdateMallcooCRMConfig", affix: true, activeMenu: "UpdateMallcooCRMConfig" }
            },
            {
                path: "GroupSettingList",
                component: () => import("@/views/GroupSetting/GroupSettingList.vue"),
                name: "GroupSettingList",
                meta: { title: "集团配置", icon: "GroupSettingList", affix: true, activeMenu: "GroupSettingList" }
            },
            {
                path: "GroupMallSettingList",
                component: () => import("@/views/GroupSetting/GroupMallSettingList.vue"),
                name: "GroupMallSettingList",
                meta: { title: "集团商场配置", icon: "GroupMallSettingList", affix: true, activeMenu: "GroupMallSettingList" }
            }
        ]
    },
    {
        path: "/MallMapper",
        component: Layout,
        redirect: "/MallMapper/MallMap",
        children: [
            {
                path: "MallMap",
                component: () => import("@/views/MallMapper/index.vue"),
                name: "MallMap",
                meta: { title: "自定义商场", icon: "MallMap", affix: true, activeMenu: "MallMap" }
            },
            {
                path: "MallIDMapperList",
                component: () => import("@/views/MallMapper/MallIDMapperList.vue"),
                name: "MallIDMapperList",
                meta: { title: "测试环境MallID映射", icon: "MallIDMapperList", affix: true, activeMenu: "MallIDMapperList" }
            }
        ]
    }
];
export default Interface;
