import Layout from "@/layout";
const Authorization = [
  {
    path: "/a/serviceconfig/authorization",
    component: Layout,
    children: [
      // 集团授权管理
      {
        path: "groupAuthManage",
        name: 'GroupAuthManage',
        component: () => import('@/views/authorization/groupAuthManage.vue'),
        meta: {
          title: "集团授权管理",
          PermissionName: "MallGroupAuthorize"
        }
      }
    ]
  },
];
export default Authorization;
