import Layout from "@/layout";
const bandao = [
  {
    path: "/a/custom/bandao",
    component: Layout,
    redirect: "/a/custom/bandao/couponList",
    children: [
      {
        path: "couponList",
        component: () => import("@/views/custom/bandao/couponList.vue"),
        name: "BanDaoCouponList",
        meta: { title: "券配置列表", icon: "custom", affix: true, mall: true }
      },{
        path:"visaConsume",
        component: () => import("@/views/custom/bandao/visaConsume.vue"),
        name: "visaConsumeConfig",
        meta: { title: "visa消费配置", icon: "custom", affix: true, mall: true }
      }
    ]
  }
];
export default bandao;