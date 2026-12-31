import Layout from "@/layout";
const huaxi = [
    {
        path: "/a/custom/huaxi",
        component: Layout,
        redirect: "/a/custom/huaxi",
        children: [
            {
                path: "ownerList",
                component: () => import("@/views/custom/huaxi/owner/list.vue"),
                name: "OwnerList",
                meta: { title: "业主", icon: "medaltype", affix: true, mall: true }
            }
        ]
    }
];
export default huaxi;