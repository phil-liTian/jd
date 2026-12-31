import Layout from "@/layout";
const cddyc = [
  {
    path: "/a/custom/cddyc",
    component: Layout,
    redirect: "/a/custom/cddyc/giftPackage",
    children: [
      {
        path: "giftPackage",
        component: () => import("@/views/custom/cddyc/giftPackage.vue"),
        name: "CDDYCGiftPackage",
        meta: { title: "新人礼包配置", icon: "custom", affix: true, mall: true }
      }
    ]
  }
];
export default cddyc;