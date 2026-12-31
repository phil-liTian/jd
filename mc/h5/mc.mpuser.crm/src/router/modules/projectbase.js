import Layout from "@/layout";

const projectbase = [
  {
    path: "/projectbase",
    component: Layout,
    redirect: "/projectbase/message",
    children: [
      {
        path: "message",
        name: "projectbase-message",
        component: () => import("@/views/projectbase/index"),
        meta: {
          title: "项目信息",
          icon: "list",
          PermissionName: "ProjectView"
        }
      },
      {
        path: "formatlist",
        name: "ProjectbaseFormatlist",
        component: () => import("@/views/projectbase/format/list"),
        meta: {
          title: "业态列表",
          icon: "list",
          PermissionName: "CategoryList"
        }
      },
      {
        path: "formatadd",
        name: "projectbase-formatadd",
        component: () => import("@/views/projectbase/format/add"),
        meta: {
          title: "新增业态",
          icon: "list",
          activeMenu: "ProjectbaseFormatlist",
          PermissionName: "CategoryList"
        }
      },
      {
        path: "formatedit",
        name: "projectbase-formatedit",
        component: () => import("@/views/projectbase/format/edit"),
        meta: {
          title: "编辑业态",
          icon: "list",
          activeMenu: "ProjectbaseFormatlist",
          PermissionName: "CategoryList"
        }
      },
      {
        path: "merchantlist",
        name: "ProjectbaseMerchantlist",
        component: () => import("@/views/projectbase/merchants/list"),
        meta: {
          title: "商户列表",
          icon: "list",
          PermissionName: "ShopList"
        }
      },
      {
        path: "merchantadd",
        name: "projectbase-merchantadd",
        component: () => import("@/views/projectbase/merchants/add"),
        meta: {
          title: "新增商户",
          icon: "list",
          activeMenu: "ProjectbaseMerchantlist",
          PermissionName: "ShopList"
        }
      },
      {
        path: "merchantedit",
        name: "projectbase-merchantedit",
        component: () => import("@/views/projectbase/merchants/edit"),
        meta: {
          title: "编辑商户",
          icon: "list",
          activeMenu: "ProjectbaseMerchantlist",
          PermissionName: "ShopList"
        }
      }
    ]
  }
];
export default projectbase;
