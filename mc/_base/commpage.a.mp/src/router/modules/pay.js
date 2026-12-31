import Layout from "@/layout";
const pay = [
  {
    path: "/a/commpage",
    component: Layout,
    children: [
      {
        path: "pay",
        component: () => import("@/views/pay/index"),
        meta: { title: "", icon: "" }
      }
    ]
  }
];
export default pay;
