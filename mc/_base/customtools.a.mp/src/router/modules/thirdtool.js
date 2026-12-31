import Layout from "@/layout";
const thirdtool = [
  {
    path: "/trdtool",
    component: Layout,
    redirect: "/trdtool/providerlist",
    children: [
      {
        path: "mallcardinterface",
        component: () => import("@/views/trdtool/mallcardinterface.vue"),
        name: "mallcardinterface",
        meta: { title: "禁用日志", icon: "mallcardinterface", affix: true, activeMenu: "MallCardInterFace" }
      },
      {
        path: "httpconfiglist",
        component: () => import("@/views/trdtool/httpconfiglist.vue"),
        name: "httpconfiglist",
        meta: { title: "接口地址", icon: "httpconfiglist", affix: true, activeMenu: "HttpMessageList" }
      },
      {
        path: "httpmessagelist",
        component: () => import("@/views/trdtool/httpmessagelist.vue"),
        name: "httpmessagelist",
        meta: { title: "接口配置", icon: "httpmessagelist", affix: true, activeMenu: "HttpMessageList" }
      },
      {
        path: "interfaceedit",
        component: () => import("@/views/trdtool/interfaceedit.vue"),
        name: "InterfaceEdit",
        meta: { title: "接口模板", icon: "InterfaceEdit", affix: true, activeMenu: "ProviderList" }
      },
      {
        path: "interfacelist",
        component: () => import("@/views/trdtool/interfacelist.vue"),
        name: "InterfaceList",
        meta: { title: "接口模板列表", icon: "InterfaceList", affix: true, activeMenu: "ProviderList" }
      },
      {
        path: "providerlist",
        component: () => import("@/views/trdtool/providerlist.vue"),
        name: "ProviderList",
        meta: { title: "服务商列表", icon: "ProviderList", affix: true }
      },
      {
        path: "provideredit",
        component: () => import("@/views/trdtool/provideredit.vue"),
        name: "ProviderEdit",
        meta: { title: "服务商管理", icon: "ProviderList", affix: true, activeMenu: "ProviderList" }
      },
      {
        path: "mallopenservicelist",
        component: () => import("@/views/trdtool/mallopenservicelist.vue"),
        name: "MallOpenServiceList",
        meta: { title: "项目服务列表", icon: "MallOpenServiceList", affix: true }
      },
      {
        path: "mallopenserviceedit",
        component: () => import("@/views/trdtool/mallopenserviceedit.vue"),
        name: "MallOpenServiceEdit",
        meta: { title: "服务项目管理", icon: "MallOpenServiceEdit", affix: true, activeMenu: "MallOpenServiceList" }
      },
      {
        path: "mallopenserviceotheredit",
        component: () => import("@/views/trdtool/mallopenserviceotheredit.vue"),
        name: "MallOpenServiceOtherEdit",
        meta: { title: "服务项目管理", icon: "MallOpenServiceOtherEdit", affix: true, activeMenu: "MallOpenServiceList" }
      },
      {
        path: "mallopenserviceinvoke",
        component: () => import("@/views/trdtool/mallopenserviceinvoke.vue"),
        name: "MallOpenServiceInvoke",
        meta: { title: "接口模拟调用", icon: "MallOpenServiceOtherEdit", affix: true, activeMenu: "MallOpenServiceList" }
      }
    ]
  }
];
export default thirdtool;
