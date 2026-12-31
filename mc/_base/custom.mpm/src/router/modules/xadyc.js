import Layout from "@/layout";
const xadyc = [
  {
    path: "/a/custom/xadyc",
    component: Layout,
    redirect: "/a/custom/xadyc/MemberDiscount",
    children: [
      {
        path: "MemberDiscount",
        component: () => import("@/views/custom/xadyc/MemberDiscount"),
        name: "MemberDiscount",
        meta: { title: "会员折扣管理", icon: "custom", affix: true, mall: true }
      }
    ]
  }
  // {
  //   path: "/a/custom/xadyc",
  //   component: Layout,
  //   redirect: "/a/custom/xadyc/TSShopIdConfig",
  //   children: [
  //     {
  //       path: "TSShopIdConfig",
  //       component: () => import("@/views/custom/xadyc/TSShopIdConfig"),
  //       name: "TSShopIdConfig",
  //       meta: { title: "统收商户配置", icon: "custom", affix: true, mall: true }
  //     }
  //   ]
  // }
];
export default xadyc;