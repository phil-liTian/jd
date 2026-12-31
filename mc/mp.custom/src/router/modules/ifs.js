import Layout from "@/layout";
const medal = [
    {
        path: "/a/custom/ifs",
        component: Layout,
        redirect: "/a/custom/ifs/medaltype",
        children: [
           
            {
                path: "medaltype",
                component: () => import("@/views/custom/ifs/MedalType.vue"),
                name: "medaltype",
                meta: { title: "IFS定制勋章分类", icon: "medaltype", affix: true, mall: true }
            },
            {
                path: "medal",
                component: () => import("@/views/custom/ifs/Medal.vue"),
                name: "medal",
                meta: { title: "IFS定制勋章", icon: "medal", affix: true, mall: true }
            },
            {
                path: "EditMedal",
                component: () => import("@/views/custom/ifs/EditMedal.vue"),
                name: "EditMedal",
                meta: { title: "修改勋章", icon: "EditMedal", affix: true, mall: true }
            },
            {
                path: "SaveMedal",
                component: () => import("@/views/custom/ifs/EditMedal.vue"),
                name: "SaveMedal",
                meta: { title: "新增勋章", icon: "SaveMedal", affix: true, mall: true }
            },
            {
                path: "CompanyIndex",
                component: () => import("@/views/custom/ifs/officeclub/CompanyIndex.vue"),
                name: "CompanyIndex",
                meta: { title: "公司列表", icon: "SaveMedal", affix: true, mall: true }
            },
            {
                path: "UserList",
                component: () => import("@/views/custom/ifs/officeclub/UserList.vue"),
                name: "UserList",
                meta: { title: "OfficeClub用户列表", icon: "SaveMedal", affix: true, mall: true }
            }
            ,
            {
                path: "HomePageConfig",
                component: () => import("@/views/custom/ifs/homepage/HomeConfig.vue"),
                name: "HomePageConfig",
                meta: { title: "小程序首页", icon: "SaveMedal", affix: true, mall: true }
            }
            ,
            {
                path: "manzeng",
                component: () => import("@/views/custom/ifs/manzeng.vue"),
                name: "manzeng",
                meta: { title: "满赠配置", icon: "SaveMedal", affix: true, mall: true }
            }
            ,
            {
                path: "IFSBabyInfoList",
                component: () => import("@/views/custom/ifs/IFSBabyInfoList.vue"),
                name: "IFSBabyInfoList",
                meta: { title: "宝贝信息", icon: "IFSBabyInfoList", affix: true, mall: true }
            }

            
        ]
    },
    {
        path: "/a/custom/ifs/medalDiscount",
        component: Layout,
        redirect: "/a/custom/ifs/medalDiscount/ruleList",
        children: [
           
            {
                path: "ruleList",
                component: () => import("@/views/custom/ifs/medaldiscount/ruleList.vue"),
                name: "RuleList",
                meta: { title: "规则列表", icon: "rulelist", affix: true, mall: true }
            },
            {
                path: "ruleEdit",
                component: () => import("@/views/custom/ifs/medaldiscount/ruleEdit.vue"),
                name: "RuleEdit",
                meta: { title: "规则列表-编辑", icon: "rulelist", affix: true, mall: true }
            },
            {
                path: "order",
                component: () => import("@/views/custom/ifs/medaldiscount/order.vue"),
                name: "Order",
                meta: { title: "抵扣记录", icon: "rulelist", affix: true, mall: true }
            },
        ]
    },
    {
        path: "/a/custom/ifs/member",
        component: Layout,
        redirect: "/a/custom/ifs/member/userInfoEdit",
        children: [
           
            {
                path: "userInfoEdit",
                component: () => import("@/views/custom/ifs/member/userInfoEdit.vue"),
                name: "UserInfoEdit",
                meta: { title: "用户编辑", icon: "userInfoEdit", affix: true, mall: true }
            },
        ]
    },
     {
        path: "/a/custom/ifs/consume",
        component: Layout,
        redirect: "/a/custom/ifs/consume/consumeBonusList",
        children: [
            {
                path: "consumeBonusList",
                component: () => import("@/views/custom/ifs/consume/consumeBonusList.vue"),
                name: "IFSConsumeBonusList",
                meta: { title: "消费积分记录", icon: "consumeBonusList", affix: true, mall: true }
            },
            {
                path: "refundConsumeBonusList",
                component: () => import("@/views/custom/ifs/consume/refundConsumeBonusList.vue"),
                name: "IFSRefundConsumeBonusList",
                meta: { title: "退货退积分记录", icon: "refundConsumeBonusList", affix: true, mall: true }
            },
        ]
    }
];
export default medal;
