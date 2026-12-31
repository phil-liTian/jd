import Layout from "@/layout";
const medal = [
  {
    path: "/a/custom/jindi",
    component: Layout,
    redirect: "/a/custom/jindi/accountlist",
    children: [
      {
        path: "accountlist",
        component: () => import("@/views/custom/jindi/accountList.vue"),
        name: "accountList",
        meta: { title: "第三方账号管理", icon: "accountList", affix: true, mall: false }
      },
      {
        path: "addAccount",
        component: () => import("@/views/custom/jindi/addAccount.vue"),
        name: "addAccount",
        meta: {
          title: "新增账号",
          icon: "addAccount",
          affix: true,
          mall: false,
          activeMenu: "accountList"
        }
      }
    ]
  }
];
export default medal;
