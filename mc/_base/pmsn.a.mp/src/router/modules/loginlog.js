import Layout from "@/layout";
const loginlog = [
    {
        path: "/loginlog",
        component: Layout,
        redirect: "/loginlog/list",
        children: [
            {
                path: "/loginlog/list",
                name: "loginLogList",
                component: () => import("@/views/loginlog/list"),
                meta: { title: "登录审计", icon: "dashboard", affix: true, PermissionName: "LoginLogList" },
              },
              {
                path: "/loginlog/selflist",
                name: "loginLogSelfList",
                component: () => import("@/views/loginlog/selflist"),
                meta: { title: "登录日志", icon: "dashboard", affix: true, PermissionName: "--" },
              },
        ]
    }
];
export default loginlog;
