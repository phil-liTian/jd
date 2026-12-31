import Layout from "@/layout";
const medalLevel = [
  {
    path: "/a/medal/medalLevel",
    component: Layout,
    redirect: "/a/medal/medalLevel/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/medal/medalLevel/list.vue"),
        name: "MedalLevelList",
        meta: { title: "升降级关系", icon: "medalLevelList", affix: true, mall: true }
      },
      {
        path: "edit",
        component: () => import("@/views/medal/medalLevel/edit.vue"),
        name: "MedalLevelEdit",
        meta: {
          title: "编辑升降级关系",
          icon: "medalLevelEdit",
          affix: true,
          mall: true,
          activeMenu: "MedalLevelList"
        }
      }
    ]
  }
];
export default medalLevel;
