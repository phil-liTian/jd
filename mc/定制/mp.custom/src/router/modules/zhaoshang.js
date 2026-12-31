import Layout from "@/layout";
const ZhaoShang = [
    {
        path: "/a/custom/zhaoshang/door",
        component: Layout,
        redirect: "/a/custom/zhaoshang/door/configList",
        children: [
            {
                path: "configList",
                component: () => import("@/views/custom/zhaoshang/door/doorConfigList.vue"),
                name: "zhaoshangDoorConfigList",
                meta: { title: "门禁管理", icon: "company", affix: true, mall: true }
            },
            {
                path: "configEdit",
                component: () => import("@/views/custom/zhaoshang/door/doorConfigEdit.vue"),
                name: "zhaoshangDoorConfigEdit",
                meta: { title: "门禁管理", icon: "company", affix: true, mall: true }
            },
            {
                path: "openDoorRecord",
                component: () => import("@/views/custom/zhaoshang/door/openDoorRecord.vue"),
                name: "zhaoshangOpenDoorRecord",
                meta: { title: "开门记录", icon: "company", affix: true, mall: true }
            },
            {
                path: "agreementAutoRecord",
                component: () => import("@/views/custom/zhaoshang/door/agreementAutoRecord.vue"),
                name: "zhaoshangAgreementAutoRecord",
                meta: { title: "授权记录", icon: "company", affix: true, mall: true }
            },
        ]
    }
];
export default ZhaoShang;
