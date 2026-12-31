import Layout from "@/layout";
const projectbusinesspool = [
  {
    path: "/a/home/projectbusinesspool",
    component: Layout,
    redirect: "/a/home/projectbusinesspool/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/projectbusinesspool/poollist"),
        name: "ProjectBusinessPoolList",
        meta: {
          title: "项目组管理",
          icon: "poollist",
          PermissionName: "--"
        }
      },
      {
        path: "add",
        name: "ProjectBusinessPoolAdd",
        component: () => import("@/views/projectbusinesspool/pooledit"),
        meta: {
          title: "新增项目组",
          icon: "pooladd",
          activeMenu: "ProjectBusinessPoolList",
          PermissionName: "--"
        }
      },
      {
        path: "edit",
        name: "ProjectBusinessPoolEdit",
        component: () => import("@/views/projectbusinesspool/pooledit"),
        meta: {
          title: "编辑项目组",
          icon: "pooledit",
          activeMenu: "ProjectBusinessPoolList",
          PermissionName: "--"
        }
      }
    ]
  }
];
export default projectbusinesspool;
