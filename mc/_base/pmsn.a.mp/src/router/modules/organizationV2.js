import Layout from "@/layout";

const organizationV2 = [
  {
    path: "/organization",
    component: Layout,
    children: [
      {
        path: "/organization/new",
        name: "organizationV2Index",
        component: () => import("@/views/organizationV2/index"),
        meta: {
          // title: "组织架构",
          // icon: "dashboard",
          // PermissionName: "OrganizationV2List",
          // activeMenu: "organizationV2Index",
          title: "组织架构管理",
                    icon: "dashboard",
                    affix: true,
                    PermissionName: "OrganizationList",
                    activeMenu: "organizationList"
        },
      },
      {
        path: "/organization/group",
        name: "groupV2Index",
        component: () => import("@/views/groupV2/index"),
        meta: {
          title: "项目组管理",
          icon: "dashboard",
          PermissionName: "GroupV2List",
          activeMenu: "groupV2Index",
        },
      },
    ],
  },
];

export default organizationV2;
