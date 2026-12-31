import Layout from "@/layout";
const xinghe = [
  {
    path: "/a/custom/xinghe/usualProblem",
    component: Layout,
    redirect: "/a/custom/xinghe/usualProblem/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/custom/xinghe/usualProblem/usualProblemList.vue"),
        name: "UsualProblemList",
        meta: { title: "常见问题", icon: "usualProblemList", affix: true, mall: true }
      }
    ]
  },
  {
    path: "/a/custom/xinghe",
    component: Layout,
    redirect: "/a/custom/xinghe/componentConfig",
    children: [
      {
        path: "componentConfig",
        component: () => import("@/views/custom/xinghe/componentConfig.vue"),
        name: "ComponentConfig",
        meta: { title: "首页配置", icon: "ComponentConfig", affix: true, mall: true }
      }
    ]
  },
  {
    path: "/a/custom/xinghe/billboard",
    component: Layout,
    redirect: "/a/custom/xinghe/billboard/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/custom/xinghe/billboard/billboardList.vue"),
        name: "BillboardList",
        meta: { title: "榜单", icon: "ShoppingmallList", affix: true, mall: true }
      }
    ]
  },
  {
    path: "/a/custom/xinghe/managernotice",
    component: Layout,
    redirect: "/a/custom/xinghe/managernotice/edit",
    children: [
      {
        path: "list",
        component: () => import("@/views/custom/xinghe/wecom/managerNoticeList.vue"),
        name: "ManagerNoticeList",
        meta: { title: "客户经理通知", icon: "", affix: true, mall: true }
      },
      {
        path: "edit",
        component: () => import("@/views/custom/xinghe/wecom/managerNoticeEdit.vue"),
        name: "ManagerNoticeEdit",
        meta: { title: "通知配置", icon: "", affix: true, mall: true, activeMenu: 'ManagerNoticeList' },
      },
      {
        path: "recordList",
        component: () => import("@/views/custom/xinghe/wecom/managerNoticeRecordList.vue"),
        name: "ManagerNoticeRecordList",
        meta: { title: "通知记录", icon: "", affix: true, mall: true, activeMenu: 'ManagerNoticeList' }
      }
    ]
  },
  {
    path: "/a/custom/xinghe/bindCar",
    component: Layout,
    redirect: "/a/custom/xinghe/bindCar/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/custom/xinghe/bindCar/list.vue"),
        name: "BindCarList",
        meta: { title: "车牌管理", icon: "", affix: true, mall: true }
      }
    ]
  },
  {
    path: "/a/custom/xinghe/group/bindCar",
    component: Layout,
    redirect: "/a/custom/xinghe/group/bindCar/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/custom/xinghe/bindCar/list.vue"),
        name: "GroupBindCarList",
        meta: { title: "车牌管理", icon: "", affix: true}
      },
      {
        path: "setting",
        component: () => import("@/views/custom/xinghe/bindCar/setting.vue"),
        name: "GroupBindCarSetting",
        meta: { title: "车牌绑定配置", icon: "", affix: true, activeMenu: 'BindCarList' },
      },
    ]
  },
  {
    path: "/a/custom/xinghe/blackCardRecord",
    component: Layout,
    redirect: "/a/custom/xinghe/blackCardRecord/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/custom/xinghe/blackCardRecord/list.vue"),
        name: "blackCardRecord",
        meta: { title: "黑钻卡手动升级", icon: "", affix: true}
      }
    ]
  }
];
export default xinghe;
