import Layout from "@/layout";
export const exportFile = [
  {
    path: "/a/home/export",
    component: Layout,
    redirect: "/a/home/export/list",
    children: [
      {
        // 运营层和集团层公用一个router
        path: "list",
        component: () => import("@/views/exportFile/list.vue"),
        name: "exportFileList",
        meta: { title: "下载中心", PermissionName: "ExportExcelList" }
      },
      {
        // 商场层单独一个router
        path: "mlist",
        component: () => import("@/views/exportFile/list.vue"),
        name: "exportFileMallList",
        meta: { title: "下载中心", PermissionName: "ExportExcelList", mall: true }
      }
    ]
  }
];
export default exportFile;
