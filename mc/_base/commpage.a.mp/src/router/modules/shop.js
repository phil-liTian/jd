import Layout from "@/layout";
const shop = [
  {
    path: "/a/commpage",
    component: Layout,
    children: [
      {
        path: "shop",
        component: () => import("@/views/shop/index"),
        meta: { title: "商户列表", icon: "" }
      }
    ]
  }
];
export default shop;
