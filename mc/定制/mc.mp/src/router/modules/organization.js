import Layout from "@/layout";
const organization = [
  {
    path: "/a/home/organization",
    redirect: "/a/home/organization/list",
    component: Layout,
    children: [
      {
        path: "list",
        component: () => import("@/views/organization/list"),
        name: "organizationList",
        meta: {
          title: "组织架构管理",
          icon: "",
          PermissionName: "OrganizationList",
          activeMenu: "organizationList"
        }
      }
    ]
  }
];
export default organization;
