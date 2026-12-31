import Layout from "@/layout";
const authconfig = [
    {
        path: "/authconfig",
        component: Layout,
        redirect: "/authconfig/list",
        children: [
          {
            path: "/authconfig/list",
            name: "authConfigList",
            component: () => import("@/views/authconfig/list"),
            meta: { title: "登录设置", icon: "dashboard", affix: true, PermissionName: "AuthConfigList" },
          },
          {
            path: "/authconfig/edit",
            name: "authConfigEdit",
            hidden: true,
            component: () => import("@/views/authconfig/edit"),
            meta: {
              title: "登录设置编辑",
              icon: "dashboard",
              affix: true,
              activeMenu: "authConfigList",
              PermissionName: ""
            },
          },
        ]
    }
];
export default authconfig;
