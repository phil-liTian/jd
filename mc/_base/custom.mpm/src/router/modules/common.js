import Layout from "@/layout";
const common = [
  {
    path: "/a/custom/common",
    component: Layout,
    redirect: "/a/custom/common/batchopencard",
    children: [
      {
        path: "templatepage/templatelist",
        component: () => import("@/views/custom/common/templatepage/templatelist.vue"),
        name: "templatelist",
        meta: { title: "定制页面配置列表", icon: "QRCodeSetting", affix: true, mall: true }
      },
      {
        path: "templatepage/templatemodule",
        component: () => import("@/views/custom/common/templatepage/templatemodule.vue"),
        name: "templatemodule",
        meta: { title: "编辑定制页面配置", icon: "QRCodeSetting", affix: true, mall: true }
      }
    ]
  }
];
export default common;
