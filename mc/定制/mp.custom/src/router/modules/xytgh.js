import Layout from "@/layout";
const xytgh = [
  {
    path: "/a/custom/xytgh",
    component: Layout,
    redirect: "/a/custom/xytgh/adsMask",
    children: [
      {
        path: "adsMask",
        component: () => import("@/views/custom/xytgh/adsMask.vue"),
        name: "XYTGHAdsMask",
        meta: { title: "遮罩广告", icon: "custom", affix: true, mall: true }
      }
    ]
  }
];
export default xytgh;
