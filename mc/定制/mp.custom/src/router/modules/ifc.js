import Layout from "@/layout";
const medal = [
    {
        path: "/a/custom/ifc",
        component: Layout,
        redirect: "/a/custom/ifc",
        children: [
            {
                path: "ConsumeConfig",
                component: () => import("@/views/custom/ifc/ConsumeConfig.vue"),
                name: "ConsumeConfig",
                meta: { title: "IFC客服台消费积分换券配置", icon: "medaltype", affix: true, mall: true }
            },
            {
                path: "Consume",
                component: () => import("@/views/custom/ifc/ConsumeV2.vue"),
                name: "Consume",
                meta: { title: "IFC客服台消费积分换券", icon: "medaltype", affix: true, mall: true }
            },
            {
                path: "EditConsume",
                component: () => import("@/views/custom/ifc/ConsumeV2.vue"),
                name: "EditConsume",
                meta: { title: "IFC客服台消费积分换券详情", icon: "medaltype", affix: true, mall: true }
            },
            {
                path: "ConsumeList",
                component: () => import("@/views/custom/ifc/ConsumeList.vue"),
                name: "Consume",
                meta: { title: "IFC客服台消费积分换券列表", icon: "medaltype", affix: true, mall: true }
            },
            {
                path: "VenueList",
                component: () => import("@/views/custom/ifc/VenueList.vue"),
                name: "VenueList",
                meta: { title: "IFC场馆列表", icon: "medaltype", affix: true, mall: true }
            },
            {
                path: "VenueDetail",
                component: () => import("@/views/custom/ifc/VenueDetail.vue"),
                name: "VenueDetail",
                meta: { title: "IFC场馆配置", icon: "medaltype", affix: true, mall: true }
            },
            {
                path: "VenueOrderList",
                component: () => import("@/views/custom/ifc/VenueOrderList.vue"),
                name: "VenueOrderList",
                meta: { title: "IFC订单列表", icon: "medaltype", affix: true, mall: true }
            },
            {
                path:"ReserveBasicConfig",
                component: () => import("@/views/custom/ifc/ReserveBasicConfig.vue"),
                name: "ReserveBasicConfig",
                meta: { title: "车位预约基础配置", icon: "dashboard", affix: true, mall: true }
              },
              {
                path:"OrderList",
                component: () => import("@/views/custom/ifc/OrderList.vue"),
                name: "ReserveOrderList",
                meta: { title: "车位预约记录", icon: "dashboard", affix: true, mall: true }
              },
              {
                path:"BlackList",
                component: () => import("@/views/custom/ifc/BlackList.vue"),
                name: "ReserveBlackList",
                meta: { title: "黑名单管理", icon: "dashboard", affix: true, mall: true }
              },
              {
                path:"StafferList",
                component: () => import("@/views/custom/ifc/staffer/index.vue"),
                name: "IFCStafferList",
                meta: { title: "员工信息表", icon: "dashboard", affix: true, mall: true }
              }
        ]
    }
];
export default medal;
