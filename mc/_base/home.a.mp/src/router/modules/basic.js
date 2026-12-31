import Layout from "@/layout";
export const basic = [
  {
    path: "/a/home/basic",
    component: Layout,
    redirect: "/a/home/basic/datalist",
    children: [
      {
        path: "datalist",
        component: () => import("@/views/basic/datalist.vue"),
        name: "basicData",
        meta: { title: "基础数据字典管理", icon: "",PermissionName: "BasicList"}
      }
    ]
  }
];
export default basic;
