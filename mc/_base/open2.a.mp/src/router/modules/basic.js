import Layout from "@/layout";
export const basic = [
  {
    path: "/a/open2/basic",
    component: Layout,
    redirect: "/a/open2/basic/basicData",
    children: [
      {
        path: "basicData",
        component: () => import("@/views/basic/basicData.vue"),
        name: "basicData",
        meta: { title: "基础数据字段管理", icon: ""}
      }
    ]
  }
];
export default basic;
