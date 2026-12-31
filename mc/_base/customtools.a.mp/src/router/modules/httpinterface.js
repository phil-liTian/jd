import Layout from "@/layout";
// 接口配置
const httpinterface = [
  {
    path: "/interface",
    component: Layout,
    redirect: "/interface/List",
    children: [
      {
        path: "List",
        component: () => import("@/views/interface/list.vue"),
        name: "interfaceList",
        meta: { title: "接口配置", icon: "interfaceList", affix: true, activeMenu: "interfaceList" }
      }
    ]
  }
];
export default httpinterface;
