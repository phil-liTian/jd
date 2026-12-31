import Layout from "@/layout";
const medal = [
  {
    path: "/a/custom/wuyue",
    component: Layout,
    redirect: "/a/custom/wuyue/happinsSysConf",
    children: [
      {
        path: "happinsSysConf",
        component: () => import("@/views/custom/wuyue/happinsSysConf.vue"),
        name: "happinsSysConf",
        meta: { title: "幸福值体系等级", icon: "happinsSysConf", affix: true, mall: true }
      },
      {
        path: "HappinessValueRecord",
        component: () => import("@/views/custom/wuyue/HappinessValueRecord.vue"),
        name: "HappinessValueRecord",
        meta: { title: "幸福值流水", icon: "HappinessValueRecord", affix: true, mall: true }
      },
      {
        path: "HappinessRight",
        component: () => import("@/views/custom/wuyue/HappinessRight.vue"),
        name: "HappinessRight",
        meta: { title: "幸福值权益", icon: "HappinessRight", affix: true, mall: true }
      },
      {
        path: "HappinessRight2",
        component: () => import("@/views/custom/wuyue/HappinessRight2.vue"),
        name: "HappinessRight2",
        meta: { title: "幸福值权益", icon: "HappinessRight2", affix: true, mall: true }
      },
      {
        path: "WYInterestTagList",
        component: () => import("@/views/custom/wuyue/WYInterestTagList.vue"),
        name: "WYInterestTagList",
        meta: { title: "兴趣标签", icon: "dashboard", affix: true, mall: true }
      },{
        path:"BannerConfig",
        component: () => import("@/views/custom/wuyue/BannerConfig.vue"),
        name: "BannerConfig",
        meta: { title: "Banner配置", icon: "dashboard", affix: true, mall: true }
      },{
        path:"InterestTag",
        component: () => import("@/views/custom/wuyue/InterestTag.vue"),
        name: "InterestTag",
        meta: { title: "用户兴趣标签", icon: "dashboard", affix: true, mall: true }
      },{
        path:"memberRightList",
        component: () => import("@/views/custom/wuyue/memberRightList.vue"),
        name: "memberRightList",
        meta: { title: "吾悦会员权益", icon: "dashboard", affix: true, mall: true }
      },{
        path:"memberRightEdit",
        component: () => import("@/views/custom/wuyue/memberRightEdit.vue"),
        name: "memberRightEdit",
        meta: { title: "吾悦会员权益编辑", icon: "dashboard", affix: true, mall: true }
      },{
        path:"memberRightAdd",
        component: () => import("@/views/custom/wuyue/memberRightEdit.vue"),
        name: "memberRightAdd",
        meta: { title: "新增吾悦会员权益", icon: "dashboard", affix: true, mall: true }
      },{
        path:"ComponentConfig",
        component: () => import("@/views/custom/wuyue/ComponentConfig.vue"),
        name: "ComponentConfig",
        meta: { title: "首页组件配置", icon: "dashboard", affix: true, mall: true }
      },{
        path:"BestTradingList",
        component: () => import("@/views/custom/wuyue/BestTradingList.vue"),
        name: "BestTradingList",
        meta: { title: "潮物交易", icon: "dashboard", affix: true, mall: true }
      },{
        path:"BestTradingEdit",
        component: () => import("@/views/custom/wuyue/BestTradingEdit.vue"),
        name: "BestTradingEdit",
        meta: { title: "潮物编辑", icon: "dashboard", affix: true, mall: true }
      },{
        path:"DrawLotsList",
        component: () => import("@/views/custom/wuyue/DrawLotsList.vue"),
        name: "DrawLotsList",
        meta: { title: "预约抽签", icon: "dashboard", affix: true, mall: true }
      },{
        path:"DrawLotsEdit",
        component: () => import("@/views/custom/wuyue/DrawLotsEdit.vue"),
        name: "DrawLotsEdit",
        meta: { title: "编辑抽签", icon: "dashboard", affix: true, mall: true }
      },{
        path:"DrawLotsCopy",
        component: () => import("@/views/custom/wuyue/DrawLotsCopy.vue"),
        name: "DrawLotsCopy",
        meta: { title: "编辑抽签", icon: "dashboard", affix: true, mall: true }
      },{
        path:"DrawLotsRecordList",
        component: () => import("@/views/custom/wuyue/DrawLotsRecordList.vue"),
        name: "DrawLotsRecordList",
        meta: { title: "参与记录", icon: "dashboard", affix: true, mall: true }
      },{
        path:"PunchInActivityList",
        component: () => import("@/views/custom/wuyue/punchIn/PunchInActivityList.vue"),
        name: "PunchInActivityList",
        meta: { title: "到店打卡", icon: "dashboard", affix: true, mall: true }
      },{
        path:"PunchInActivityEdit",
        component: () => import("@/views/custom/wuyue/punchIn/PunchInActivityEdit.vue"),
        name: "PunchInActivityEdit",
        meta: { title: "活动管理", icon: "dashboard", affix: true, mall: true }
      },{
        path:"PunchInRecord",
        component: () => import("@/views/custom/wuyue/punchIn/PunchInRecord.vue"),
        name: "PunchInRecord",
        meta: { title: "打卡记录", icon: "dashboard", affix: true, mall: true }
      },{
        path:"DrawLotsOwnList",
        component: () => import("@/views/custom/wuyue/DrawLotsOwnList.vue"),
        name: "DrawLotsOwnList",
        meta: { title: "中奖记录", icon: "dashboard", affix: true, mall: true }
      },
      {
        path:"PunchInActivityDetail",
        component: () => import("@/views/custom/wuyue/punchIn/PunchInActivityDetail.vue"),
        name: "PunchInActivityDetail",
        meta: { title: "活动详情", icon: "dashboard", affix: true, mall: true }
      },
      {
        path:"PunchInConfig",
        component: () => import("@/views/custom/wuyue/punchIn/punchInConfig.vue"),
        name: "PunchInConfig",
        meta: { title: "全局配置", icon: "dashboard", affix: true, mall: true }
	  },{
        path:"employeeList",
        component: () => import("@/views/custom/wuyue/employeeList.vue"),
        name: "employeeList",
        meta: { title: "员工清单", icon: "dashboard", affix: true, mall: true }
      },{
        path:"employeeEdit",
        component: () => import("@/views/custom/wuyue/employeeEdit.vue"),
        name: "employeeEdit",
        meta: { title: "员工信息编辑", icon: "dashboard", affix: true, mall: true }
      }
    ]
  }
];
export default medal;
