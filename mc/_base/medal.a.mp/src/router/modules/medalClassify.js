import Layout from "@/layout";
const medalClassify = [
  {
    path: "/a/medal/medalClassify",
    component: Layout,
    redirect: "/a/medal/medalClassify/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/medal/medalClassify/list.vue"),
        name: "MedalClassifyList",
        meta: { title: "勋章分类管理", icon: "medalClassifyList", affix: true, mall: true }
      },
      {
        path: "edit",
        component: () => import("@/views/medal/medalClassify/edit.vue"),
        name: "MedalClassifyEdit",
        meta: {
          title: "编辑勋章分类",
          icon: "medalClassifyEdit",
          affix: true,
          mall: true,
          activeMenu: "MedalClassifyList"
        }
      }
    ]
  }
];
export default medalClassify;
