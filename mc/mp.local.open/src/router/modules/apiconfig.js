import Layout from "@/layout"

const apiconfig = [
  {
    path: "/a/open/apiconfig",
    component: Layout,
    redirect: "/a/open/apiconfig/list",
    name: "ApiConfig",
    meta: { title: "接口配置管理", icon: "" },
    children: [
      {
        path: "list",
        component: () => import("@/views/apiconfig/list.vue"),
        name: "apiConfigList",
        meta: { title: "接口配置管理", icon: "" }
      },
      {
        path: "add",
        component: () => import("@/views/apiconfig/add.vue"),
        name: "addApiConfig",
        meta: { title: "接口配置管理", icon: "", activeMenu: "apiConfigList" }
      },
      {
        path: "edit",
        component: () => import("@/views/apiconfig/edit.vue"),
        name: "editApiConfig",
        meta: { title: "接口配置管理", icon: "", activeMenu: "apiConfigList" }
      },
      {
        path: "editSim",
        component: () => import("@/views/apiconfig/editSim.vue"),
        name: "editSimApiConfig",
        meta: { title: "接口配置管理", icon: "", activeMenu: "apiConfigList" }
      },
      {
        path: "limitEdit",
        component: () => import("@/views/apiconfig/limitEdit.vue"),
        name: "limitEditApiConfig",
        meta: { title: "接口配置管理", icon: "", activeMenu: "apiConfigList" }
      },
      {
        path: "detail",
        component: () => import("@/views/apiconfig/detail.vue"),
        name: "apiConfigDetail",
        meta: { title: "接口配置详情", icon: "", activeMenu: "apiConfigList" }
      },
      {
        path: "debug",
        component: () => import("@/views/apiconfig/debug.vue"),
        name: "apiConfigDebug",
        meta: { title: "接口调试", icon: "", activeMenu: "apiConfigList" }
      },
      {
        path: "editHistory",
        component: () => import("@/views/apiconfig/editHistory.vue"),
        name: "apiConfigHistory",
        meta: { title: "热更新记录", icon: "", activeMenu: "apiConfigList" }
      },
      {
        path: "addImport",
        component: () => import("@/views/apiconfig/addImport.vue"),
        name: "addImportApiConfig",
        meta: { title: "接口配置管理", icon: "", activeMenu: "apiConfigList" }
      }
    ]
  }
];

export default apiconfig;
