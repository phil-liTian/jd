/** When your routing table is too long, you can split it into small modules**/

import Layout from "@/layout";

const growthvalue = [
  {
    path: "/growthvalue",
    component: Layout,
    redirect: "/growthvalue/accountlist",
    children: [
      // 成长值账户列表-集团层
      {
        path: "accountlist",
        name: "accountList",
        component: () => import("@/views/growthvalue/accountlist"),
        meta: {
          title: "会员成长值",
          icon: "list",
          appid: 9,
          PermissionName: 'GvUserAccountList'
        },
      },
       // 成长值账户列表-项目层
      {
        path: "accountlog",
        name: "accountLog",
        component: () => import("@/views/growthvalue/project/accountlog"),
        meta: {
          title: "会员成长值",
          icon: "list",
          appid: 9,
          PermissionName: 'GvUserAccountList'
        },
      },
      // 成长值发放明细-集团层
      {
        path: "historylist",
        name: "historyList",
        component: () => import("@/views/growthvalue/historylist"),
        meta: {
          title: "成长值记录",
          icon: "list",
          appid: 9,
          PermissionName: 'GvUserHistoryList'
        },
      },
      // 成长值发放明细-项目层
      {
        path: "historylog",
        name: "historylog",
        component: () => import("@/views/growthvalue/project/historylog"),
        meta: {
          title: "成长值记录",
          icon: "list",
          PermissionName: 'GvUserHistoryList'
        },
      },
      // 会员等级进度列表-集团层
      {
        path: "preupdelist",
        name: "preupdeList",
        component: () => import("@/views/growthvalue/preupdelist"),
        meta: {
          title: "会员成长进度",
          icon: "list",
          appid: 9,
          PermissionName: 'GvPreUpdeList'
        },
      },
      // 会员等级进度列表-项目层
      {
        path: "preupdelog",
        name: "preupdeLog",
        component: () => import("@/views/growthvalue/project/preupdelog"),
        meta: {
          title: "会员成长进度",
          icon: "list",
          appid: 9,
          PermissionName: 'GvPreUpdeList'
        },
      }
    ],
  },
];

export default growthvalue;