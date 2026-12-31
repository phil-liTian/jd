import Layout from "@/layout";
export const mallapply = [
  {
    path: "/a/pms/mall/apply",
    component: Layout,
    redirect: "/a/pms/mall/apply/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/mallapply/list.vue"),
        name: "mallApplyList",
        meta: { title: "项目开通管理", icon: "", PermissionName: "QueryMallApplyList" }
      },
      {
        path: "add",
        component: () => import("@/views/mallapply/add.vue"),
        name: "mallApplyAdd",
        meta: {
          title: "项目申请管理",
          icon: "",
          activeMenu: "mallApplyList",
          PermissionName: "--"
        }
      },
      {
        path: "addformal",
        component: () => import("@/views/mallapply/addformal.vue"),
        name: "mallApplyAddFormal",
        meta: {
          title: "项目申请管理",
          icon: "",
          activeMenu: "mallApplyList",
          PermissionName: "--"
        }
      },
      {
        path: "detail",
        component: () => import("@/views/mallapply/detail.vue"),
        name: "mallApplyDetail",
        meta: { title: "查看工单", icon: "", activeMenu: "mallApplyList", PermissionName: "--" }
      }
    ]
  }
];
export default mallapply;
