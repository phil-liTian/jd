import Layout from "@/layout";
const mission = [
  {
    path: "/a/medal/mission",
    component: Layout,
    redirect: "/a/medal/mission/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/medal/mission/list.vue"),
        name: "MissionList",
        meta: { title: "任务管理", icon: "missionlist", affix: true, mall: true }
      },
      {
        path: "edit",
        component: () => import("@/views/medal/mission/edit.vue"),
        name: "MissionEdit",
        meta: {
          title: "编辑任务",
          icon: "missionedit",
          affix: true,
          mall: true,
          activeMenu: "MissionList"
        }
      },
      {
        path: "joindetail",
        component: () => import("@/views/medal/mission/joindetail.vue"),
        name: "MissionJoinDetail",
        meta: {
          title: "任务参与列表",
          icon: "joindetail",
          affix: true,
          mall: true,
          activeMenu: "MissionList"
        }
      }
    ]
  }
];
export default mission;
