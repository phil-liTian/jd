import Layout from "@/layout";
const account = [
    {
        path: "/account",
        component: Layout,
        redirect: "/account/info",
        children: [
            {
                path: "/account/info",
                name: "accountInfo",
                component: () => import("@/views/account/info"),
                meta: {
                    title: "个人信息",
                    icon: "dashboard",
                    affix: true,
                    activeMenu: "accountInfo",
                    PermissionName: "--"
                },
            },
            {
                path: "/account/list",
                name: "accountList",
                component: () => import("@/views/account/list"),
                meta: { title: "用户管理", icon: "dashboard", affix: true, PermissionName: "CMSUserList" },
            },
            {
                path: "/account/edit",
                name: "accountEdit",
                hidden: true,
                component: () => import("@/views/account/edit"),
                meta: {
                    title: "账号管理",
                    icon: "dashboard",
                    affix: true,
                    activeMenu: "accountList",
                    PermissionName: "CMSUserList"
                },
            },
            {
                path: "/account/batch",
                name: "accountBatch",
                component: () => import("@/views/account/batch"),
                meta: { title: "批量开户", icon: "dashboard", affix: true, PermissionName: "CMSUserList" },
            },
            {
                path: "/account/editpwd",
                name: "accountEditpwd",
                hidden: true,
                component: () => import("@/views/account/editpwd"),
                meta: {
                    title: "修改密码",
                    icon: "dashboard",
                    affix: true,
                    activeMenu: "accountInfo",
                    PermissionName: "--"
                },
            },
        ]
    }
];
export default account;
