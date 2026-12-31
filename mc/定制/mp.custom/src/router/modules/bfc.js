import Layout from "@/layout";
const bfc = [
  {
    path: "/a/custom/bfc",
    component: Layout,
    redirect: "/a/custom/bfc/petsinfo",
    children: [
      {
        path: "petsinfo",
        component: () => import("@/views/custom/bfc/PetsInfoList.vue"),
        name: "BFCPetsInfo",
        meta: { title: "宠物信息列表", icon: "custom", affix: true, mall: true }
      },
      {
        path: "petsconfig",
        component: () => import("@/views/custom/bfc/PetsConfig.vue"),
        name: "BFCPetsConfig",
        meta: { title: "宠物信息列表", icon: "custom", affix: true, mall: true }
      },
      {
        path: "AddPetsConfig",
        component: () => import("@/views/custom/bfc/AddPetsConfig.vue"),
        name: "BFCAddPetsConfig",
        meta: { title: "宠物信息列表", icon: "custom", affix: true, mall: true, activeMenu: "BFCPetsConfig" }
      }
    ]
  }
];
export default bfc;
