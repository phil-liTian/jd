import Layout from "@/layout";

const gradewhite = [
  {
    path: "/gradewhite",
    component: Layout,
    redirect: "/gradewhite/list",
    children: [
      // 集团层
      {
        path: "list",
        name: "gradewhiteList",
        component: () => import("@/views/memberpool/gradewhite"),
        meta: {
          title: "降级白名单",
          icon: "list",
          appid: 9,
          activeMenu: "gradewhiteList",
          PermissionName: 'MemberPoolList'
        },
      },
      // 项目层
      {
        path: "projectlist",
        name: "projectGradewhiteList",
        component: () => import("@/views/memberpool/gradewhite"),
        meta: { title: "降级白名单", icon: "manage", activeMenu: "gradewhiteList", PermissionName: 'MemberPoolList' },
      }
    ],
    // hidden: true,
  },
];
export default gradewhite;
