/** When your routing table is too long, you can split it into small modules**/
/**
 * 
 */

import Layout from "@/layout";


const msd = [
  {
    path: "/msd",
    component: Layout,
    redirect: "/msd/show",
    children: [
      {
        path: "config",
        name: "config",
        component: () => import("@/views/msd/config"),
        meta: { title: "客服台配置", icon: "updateConfig", PermissionName: 'MemberServiceDeskConfig' },
      },

      {
        path: "show",
        name: "show",
        component: () => import("@/views/msd/show"),
        meta: { title: "会员客服台", icon: "show", PermissionName: 'MemberServiceDeskShow' },
      }
    ],
  },
];
export default msd;
