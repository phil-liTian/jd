import Layout from "@/layout";
const wecom = [
  {
    path: "/a/commpage/wecom",
    component: Layout,
    children: [
      {
        path: "selectcode",
        component: () => import("@/views/wecom/selectcode"),
        meta: { title: "", icon: "" }
      },
      {
        path: "selectcustomer",
        component: () => import("@/views/wecom/selectcustomer"),
        meta: { title: "", icon: "" }
      },
      {
        path: "selectcorp",
        component: () => import("@/views/wecom/selectcorp"),
        meta: { title: "", icon: "" }
      },
      {
        path: "selectcontact",
        component: () => import("@/views/wecom/selectcontact"),
        meta: { title: "", icon: "" }
      },
      {
        path: "selectservice",
        component: () => import("@/views/wecom/selectservice"),
        meta: { title: "", icon: "" }
      }
    ]
  }
];
export default wecom;
