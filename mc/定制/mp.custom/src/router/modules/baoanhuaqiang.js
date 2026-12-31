import Layout from "@/layout";

const baoanhuaqiang = [
    {
        path: "/a/custom/baoanhuaqiang",
        component: Layout,
        redirect: "/a/custom/baoanhuaqiang/authRecordList",
        
        children: [
            {
                path: "authRecordList",
                component: () => import("@/views/custom/baoanhuaqiang/authRecordList.vue"),
                name: "BaoAnHuaQiangAuthRecordList",
                meta: { title: "认证申请记录", icon: "list", affix: true, mall: true ,}
            },
            {
                path: "ownerManagement",
                component: () => import("@/views/custom/baoanhuaqiang/ownerManagement.vue"),
                name: "BaoAnHuaQiangOwnerManagement",
                meta: { title: "业主身份管理", icon: "user", affix: true, mall: true }
            },
            {
                path: "image/:id",
                component: () => import("@/views/custom/baoanhuaqiang/image.vue"),
                name: "BaoAnHuaQiangImageDisplay",
                meta: { title: "图片展示", icon: "picture", affix: true, mall: true },
                hidden: true,
            }
        ]
    }
];

export default baoanhuaqiang;