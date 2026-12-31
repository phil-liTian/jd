/** When your routing table is too long, you can split it into small modules**/

import Layout from "@/layout";
const group = [
  {
    path: "/a/home/group",
    redirect: "/a/home/group/list",
    component: Layout,
    children: [
      {
        path: "list",
        component: () => import("@/views/group/grouplist"),
        name: "groupList",
        meta: {
          title: "集团列表",
          icon: "list",
          PermissionName: "MallGroupList"
        }
      },
      {
        path: "edit",
        component: () => import("@/views/group/groupedit"),
        name: "groupEdit",
        meta: {
          title: "集团管理",
          icon: "edit",
          activeMenu: "groupList",
          PermissionName: "MallGroupEdit"
        }
      },
      {
        path: "add",
        component: () => import("@/views/group/groupedit"),
        name: "groupAdd",
        meta: {
          title: "新增集团",
          icon: "add",
          activeMenu: "groupList",
          PermissionName: "MallGroupAdd"
        }
      },
      {
        path: "manage",
        component: () => import("@/views/organization/groupmanage"),
        name: "groupManage",
        meta: {
          title: "集团管理",
          icon: "",
          PermissionName: "MallGroupList"
        }
      }
    ]
  }
];
export default group;
