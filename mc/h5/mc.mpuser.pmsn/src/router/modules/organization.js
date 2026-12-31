import Layout from "@/layout";
const organization = [
    {
        path: "/organization",
        component: Layout,
        redirect: "/organization/list",
        children: [
            {
                path: "/organization/list",
                name: "organizationList",
                component: () => import("@/views/organization/list"),
                meta: {
                    title: "组织架构管理",
                    icon: "dashboard",
                    affix: true,
                    PermissionName: "OrganizationList",
                    activeMenu: "organizationList"
                },
            },
        ]
    }
];
export default organization;
