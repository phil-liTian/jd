import Layout from "@/layout";
const thirdUser = [
    {
        path: "/thirdUser",
        component: Layout,
        redirect: "/thirdUser/list",
        children: [
            {
                path: "/thirdUser/list",
                name: "thirdUser",
                component: () => import("@/views/thirdUser/list"),
                meta: { title: "第三方用户管理", icon: "dashboard", affix: true, PermissionName: "ThirdUserList" },
            },
        ]
    }
];
export default thirdUser;
