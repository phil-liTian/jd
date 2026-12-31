import Layout from "@/layout";

const organizationlist = [
  {
    path: "/organization",
    name: "organizationList",
    component: Layout,
    redirect: "/organization/list",
    children: [
      {
        path: "list",
        name: "organizationList",
        component: () => import("@/views/organization/list"),
        meta: {
          title: "组织架构管理",
          icon: "list",
          appid: 4,
          PermissionName: '--'
        },
      }, {
        path: "groupmanage",
        name: "groupmanage",
        component: () => import("@/views/organization/groupmanage"),
        meta: {
          title: "集团管理平台",
          icon: "list",
          appid: 9,
          PermissionName: '--'
        },
      }
    ],
  },
];
export default organizationlist;
