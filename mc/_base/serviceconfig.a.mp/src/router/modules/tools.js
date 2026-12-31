import Layout from "@/layout";
const Tools = [
  {
    path: "/a/serviceconfig/tools",
    component: Layout,
    children: [
      // 生成页面地址
      {
        path: "generatePageUrl",
        name: 'GeneratePageUrl',
        component: () => import('@/views/tools/generatePageUrl.vue'),
        meta: {
          title: "通用页面地址获取工具",
          mall: true,
          PermissionName: "--"
        }
      }
    ]
  },
];
export default Tools;
