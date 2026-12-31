/** When your routing table is too long, you can split it into small modules**/

import Layout from "@/layout";

const activityUpload = [
  {
    path: "/a/home/activityUpload",
    redirect: "/a/home/activityUpload/list",
    component: Layout,
    children: [
      {
        path: "list",
        component: () => import("@/views/activityUpload/list.vue"),
        name: "activityUploadList",
        meta: {
          title: "上传活动管理",
          mall: true,
          PermissionName: ["ActivityUploadManageView", "ActivityUploadManageEdit"]
        }
      }
    ]
  }
];

export default activityUpload;
