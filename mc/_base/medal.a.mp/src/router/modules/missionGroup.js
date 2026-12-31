import Layout from "@/layout";
const missionGroup = [
  {
    path: "/a/medal/missionGroup",
    component: Layout,
    redirect: "/a/medal/missionGroup/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/medal/missionGroup/list.vue"),
        name: "MissionGroupList",
        meta: { title: "任务分组管理", icon: "missionGroupList", affix: true, mall: true }
      },
      {
        path: "edit",
        component: () => import("@/views/medal/missionGroup/edit.vue"),
        name: "MissionGroupEdit",
        meta: {
          title: "编辑任务分组",
          icon: "missioneGroupEdit",
          affix: true,
          mall: true,
          activeMenu: "MissionGroupList"
        }
      }      
    ]
  }
];
export default missionGroup;
