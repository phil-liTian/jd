import Layout from "@/layout"

export const basic = [
  {
    path: "/a/open/basic",
    component: Layout,
    redirect: "/a/open/basic/basicData",
    name: "Basic",
    meta: { title: "基础数据字段管理", icon: "" },
    children: [
      {
        path: "basicData",
        component: () => import("@/views/basic/basicData.vue"),
        name: "basicData",
        meta: { title: "基础数据字段管理", icon: "" }
      }
    ]
  }
];

export default basic;
