import Layout from "@/layout"

const ghPet = [
  {
    path: "/a/custom/gh/pet",
    component: Layout,
    redirect: "/a/custom/gh/pet/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/custom/gh/pet/list"),
        name: "GHPetList",
        meta: { title: "宠物列表", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "breed",
        component: () => import("@/views/custom/gh/pet/breed"),
        name: "GHPetBreed",
        meta: { title: "品种维护", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "tagConfig",
        component: () => import("@/views/custom/gh/pet/tagConfig"),
        name: "GHPetTagConfig",
        meta: { title: "标签配置", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "agreement",
        component: () => import("@/views/custom/gh/pet/agreement"),
        name: "GHPetAgreement",
        meta: { title: "服务协议", icon: "medaltype", affix: true, mall: true }
      }
    ]
  }
]

export default ghPet
