import Layout from "@/layout";
// 接口工具
const httptool = [
  {
    path: "/httptool",
    component: Layout,
    redirect: "/httptool/member",
    children: [
      {
        path: "member",
        component: () => import("@/views/httptool/member.vue"),
        name: "memberTool",
        meta: { title: "会员接口", icon: "interfaceList", affix: true, activeMenu: "memberTool" }
      }
    ]
  }
];
export default httptool;
