import Layout from "@/layout";
const bdmap = [
  {
    path: "/a/commpage",
    component: Layout,
    children: [
      {
        path: "bdmap",
        component: () => import("@/views/bdmap/index"),
        meta: { title: "", icon: "" }
      }
    ]
  }
];
export default bdmap;
