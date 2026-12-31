import Layout from "@/layout";
const medal = [
  {
    path: "/a/medal",
    component: Layout,
    redirect: "/a/medal/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/medal/medal/list.vue"),
        name: "MedalList",
        meta: { title: "勋章管理", icon: "medallist", affix: true, mall: true }
      },
      {
        path: "edit",
        component: () => import("@/views/medal/medal/edit.vue"),
        name: "MedalEdit",
        meta: {
          title: "编辑勋章",
          icon: "medaledit",
          affix: true,
          mall: true,
          activeMenu: "MedalList"
        }
      },
      {
        path: "getdetail",
        component: () => import("@/views/medal/medal/getdetail.vue"),
        name: "MedalGetDetail",
        meta: {
          title: "勋章获取列表",
          icon: "getdetail",
          affix: true,
          mall: true,
          activeMenu: "MedalList"
        }
      }
    ]
  }
];
export default medal;
