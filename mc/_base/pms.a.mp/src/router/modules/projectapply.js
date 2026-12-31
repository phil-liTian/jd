import Layout from "@/layout";
export const projectapply = [
  {
    path: "/a/pms/project/apply",
    component: Layout,
    redirect: "/a/pms/mall/apply/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/mallapply/list.vue"),
        name: "projectApplyList",
        meta: { title: "项目开通管理", icon: "", PermissionName: "QueryMallApplyList" }
      },
      {
        path: "add",
        component: () => import("@/views/projectapply/add.vue"),
        name: "projectApplyAdd",
        meta: {
          title: "项目开通管理",
          icon: "",
          activeMenu: "mallApplyList",
          PermissionName: "AddMallApply"
        }
      },
      {
        path: "edit",
        component: () => import("@/views/projectapply/edit.vue"),
        name: "projectApplyEdit",
        meta: {
          title: "项目开通管理",
          icon: "",
          activeMenu: "mallApplyList",
          PermissionName: "UpdateMallApply"
        }
      },
      {
        path: "approval",
        component: () => import("@/views/projectapply/approval.vue"),
        name: "projectApplyApproval",
        meta: {
          title: "项目开通管理",
          icon: "",
          activeMenu: "mallApplyList",
          PermissionName: "ProAndOperAudit"
        }
      },
      {
        path: "detail",
        component: () => import("@/views/projectapply/detail.vue"),
        name: "projectApplyDetail",
        meta: { title: "查看工单", icon: "", activeMenu: "mallApplyList", PermissionName: "--" }
      },
      {
        path: "update",
        component: () => import("@/views/projectapply/update.vue"),
        name: "projectUpdate",
        meta: { title: "编辑", icon: "", activeMenu: "mallApplyList", PermissionName: "--" }
      },
      {
        path: "bind",
        component: () => import("@/views/projectapply/bindMall.vue"),
        name: "projectBind",
        meta: { title: "绑定项目", icon: "", activeMenu: "mallApplyList", PermissionName: "--" }
      }
    ]
  }
];
export default projectapply;
