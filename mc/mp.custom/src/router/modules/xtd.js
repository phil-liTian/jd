import Layout from "@/layout";
const xtd = [
  {
    path: "/a/custom/xtd",
    component: Layout,
    redirect: "/a/custom/xtd/relegationRecord",
    children: [
      {
        path: "relegationRecord",
        component: () => import("@/views/custom/xtd/relegation/relegationRecord.vue"),
        name: "XTDRelegationRecord",
        meta: { title: "保级记录", icon: "custom", affix: true, mall: true }
      },
      {
        path: "relegationDetailed",
        component: () => import("@/views/custom/xtd/relegation/relegationDetailed.vue"),
        name: "XTDrelegationDetailed",
        meta: { title: "保级记录明细", icon: "custom", affix: true, mall: true }
      },
      {
        path: "updateCardLevelRecord",
        component: () => import("@/views/custom/xtd/updateCardLevel/updateCardLevelRecord.vue"),
        name: "XTDUpdateCardLevelRecord",
        meta: { title: "调整卡级记录", icon: "custom", affix: true, mall: true }
      },
      {
        path: "updateCardLevelDetailed",
        component: () => import("@/views/custom/xtd/updateCardLevel/updateCardLevelDetailed.vue"),
        name: "XTDUpdateCardLevelDetailed",
        meta: { title: "调整卡级记录明细", icon: "custom", affix: true, mall: true }
      },
      {
        path: "batchProcessing",
        component: () => import("@/views/custom/xtd/batchProcessing.vue"),
        name: "XTDBatchProcessing",
        meta: { title: "批量处理", icon: "custom", affix: true, mall: true }
      },
      {
        path: "donationProjectList",
        component: () => import("@/views/custom/xtd/donationProject/donationProjectList.vue"),
        name: "DonationProjectList",
        meta: { title: "捐赠项目管理", icon: "custom", affix: true, mall: true }
      },
      {
        path: "donationProjectEdit",
        component: () => import("@/views/custom/xtd/donationProject/donationProjectEdit.vue"),
        name: "DonationProjectEdit",
        meta: {
          title: "捐赠项目编辑",
          icon: "custom",
          affix: true,
          mall: true,
          activeMenu: "DonationProjectList"
        }
      },
      {
        path: "donationRecord",
        component: () => import("@/views/custom/xtd/donationProject/donationRecord.vue"),
        name: "DonationRecord",
        meta: {
          title: "捐赠记录",
          icon: "custom",
          affix: true,
          mall: true,
          activeMenu: "DonationProjectList"
        }
      },
      {
        path: "conventionShopList",
        component: () => import("@/views/custom/xtd/conventionShop/conventionShopList.vue"),
        name: "ConventionShopList",
        meta: { title: "公约商户", icon: "custom", affix: true, mall: true }
      },
      {
        path: "conventionShopEdit",
        component: () => import("@/views/custom/xtd/conventionShop/conventionShopEdit.vue"),
        name: "ConventionShopEdit",
        meta: {
          title: "公约商户编辑",
          icon: "custom",
          affix: true,
          mall: true,
          activeMenu: "ConventionShopList"
        }
      },
      {
        path: "greenIntegralConfig",
        component: () => import("@/views/custom/xtd/greenIntegral/config.vue"),
        name: "GreenIntegralConfig",
        meta: { title: "全局配置", icon: "custom", affix: true, mall: true }
      },
      {
        path: "integralExchangeRule",
        component: () => import("@/views/custom/xtd/greenIntegral/integralExchangeRule.vue"),
        name: "IntegralExchangeRule",
        meta: { title: "能量值兑换规则配置", icon: "custom", affix: true, mall: true }
      },
      {
        path: "integralRuleList",
        component: () => import("@/views/custom/xtd/greenIntegral/integralRuleList.vue"),
        name: "IntegralRuleList",
        meta: { title: "绿心消费规则配置", icon: "custom", affix: true, mall: true }
      },
      {
        path: "integralRuleEdit",
        component: () => import("@/views/custom/xtd/greenIntegral/integralRuleEdit.vue"),
        name: "IntegralRuleEdit",
        meta: { title: "绿心消费规则配置", icon: "custom", affix: true, mall: true }
      },
      {
        path: "integralChangeRecord",
        component: () => import("@/views/custom/xtd/greenIntegral/integralChangeRecord.vue"),
        name: "IntegralChangeRecord",
        meta: { title: "绿心变更记录", icon: "custom", affix: true, mall: true }
      },
      {
        path: "userConsumeRecord",
        component: () => import("@/views/custom/xtd/greenIntegral/userConsumeRecord.vue"),
        name: "UserConsumeRecord",
        meta: { title: "消费能量值记录", icon: "custom", affix: true, mall: true }
      },
      {
        path: "integralUser",
        component: () => import("@/views/custom/xtd/greenIntegral/integralUser.vue"),
        name: "IntegralUser",
        meta: { title: "绿心用户列表", icon: "custom", affix: true, mall: true }
      },
      {
        path: "memberQuestList",
        component: () => import("@/views/custom/xtd/memberQuest/memberQuestList.vue"),
        name: "MemberQuestList",
        meta: { title: "任务系统", icon: "custom", affix: true, mall: true }
      },
      {
        path: "memberQuestEdit",
        component: () => import("@/views/custom/xtd/memberQuest/memberQuestEdit.vue"),
        name: "MemberQuestEdit",
        meta: {
          title: "任务系统",
          icon: "custom",
          affix: true,
          mall: true,
          activeMenu: "MemberQuestList"
        }
      },
      {
        path: "memberQuestRecord",
        component: () => import("@/views/custom/xtd/memberQuest/memberQuestRecord.vue"),
        name: "MemberQuestRecord",
        meta: {
          title: "任务系统-奖励记录",
          icon: "custom",
          affix: true,
          mall: true,
          activeMenu: "MemberQuestList"
        }
      },
      {
        path: "amountExchangeRule",
        component: () => import("@/views/custom/xtd/amountExchangeRule/amountExchangeRule.vue"),
        name: "AmountExchangeRule",
        meta: {
          title: "优惠核心规则",
          icon: "custom",
          affix: true,
          mall: true,
          activeMenu: "MemberQuestList"
        }
      },
      {
        path: "inviteNewConfig",
        component: () => import("@/views/custom/xtd/invitenew/config.vue"),
        name: "InviteNewConfig",
        meta: { title: "邀新活动-全局配置", icon: "custom", affix: true, mall: true }
      },
      {
        path: "inviteNewActivityList",
        component: () => import("@/views/custom/xtd/invitenew/activityList.vue"),
        name: "InviteNewActivityList",
        meta: { title: "邀新活动-活动列表", icon: "custom", affix: true, mall: true }
      },
      {
        path: "inviteNewActivityEdit",
        component: () => import("@/views/custom/xtd/invitenew/activityEdit.vue"),
        name: "InviteNewActivityEdit",
        meta: { title: "邀新活动-活动列表", icon: "custom", affix: true, mall: true }
      },
      {
        path: "inviteNewActivityCouponList",
        component: () => import("@/views/custom/xtd/invitenew/activityCouponList.vue"),
        name: "InviteNewActivityCouponList",
        meta: { title: "邀新活动-活动券列表", icon: "custom", affix: true, mall: true }
      },
      {
        path: "inviteNewRecord",
        component: () => import("@/views/custom/xtd/invitenew/record.vue"),
        name: "InviteNewRecord",
        meta: { title: "邀新活动-领取记录", icon: "custom", affix: true, mall: true }
      },
      {
        path: "parkHomeConfig",
        component: () => import("@/views/custom/xtd/parkHomeConfig.vue"),
        name: "XTDParkHomeConfig",
        meta: { title: "车场首页配置", icon: "custom", affix: true, mall: true }
      },
      {
        path: "rightsList",
        component: () => import("@/views/custom/xtd/rights/list.vue"),
        name: "XTD3RightsList",
        meta: { title: "会员权益", icon: "custom", affix: true, mall: true }
      },
      {
        path: "rightsEdit",
        component: () => import("@/views/custom/xtd/rights/edit.vue"),
        name: "XTD3RightsEdit",
        meta: {
          title: "权益编辑",
          icon: "custom",
          affix: true,
          mall: true,
          activeMenu: "XTD3RightsList"
        }
      },
      {
        path: "rightsCategory",
        component: () => import("@/views/custom/xtd/rights/category.vue"),
        name: "XTD3RightsCategory",
        meta: {
          title: "权益分类",
          icon: "custom",
          affix: true,
          mall: true,
          activeMenu: "XTD3RightsList"
        }
      },
      {
        path: "rightsGlobalConfig",
        component: () => import("@/views/custom/xtd/rights/globalConfig.vue"),
        name: "XTD3RightsGlobalConfig",
        meta: {
          title: "全局配置",
          icon: "custom",
          affix: true,
          mall: true,
          activeMenu: "XTD3RightsList"
        }
      },
      {
        path: "contentConfigList",
        component: () => import("@/views/custom/xtd/contentConfig/contentConfigList.vue"),
        name: "XTDContentConfigList",
        meta: { title: "内容管理", icon: "custom", affix: true, mall: true }
      }
    ]
  },
  {
    path: "/a/custom/xtd/employee",
    component: Layout,
    redirect: "/a/custom/xtd/employee/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/custom/xtd/employee/list.vue"),
        name: "XTDEmployeeList",
        meta: { title: "员工信息", icon: "custom", affix: true, mall: true }
      },
      {
        path: "receiveRecord",
        component: () => import("@/views/custom/xtd/employee/receiveRecord.vue"),
        name: "XTDReceiveRecord",
        meta: { title: "领取记录", icon: "custom", affix: true, mall: true }
      }
    ]
  },
  {
    path: "/a/custom/xtd/importRecord",
    component: Layout,
    redirect: "/a/custom/xtd/importRecord/index",
    children: [
      {
        path: "index",
        component: () => import("@/views/custom/xtd/importRecord.vue"),
        name: "XTDImportRecordList",
        meta: { title: "导入记录", icon: "custom", affix: true, mall: true }
      }
    ]
  },
  {
    path: "/a/custom/xtd/batchProcessingDetail",
    component: Layout,
    redirect: "/a/custom/xtd/batchProcessingDetail/index",
    children: [
      {
        path: "index",
        component: () => import("@/views/custom/xtd/batchProcessingDetail.vue"),
        name: "XTDBatchProcessingDetail",
        meta: { title: "批量处理明细", icon: "custom", affix: true, mall: true }
      }
    ]
  },
  {
    path: "/a/custom/xtd/langTing",
    component: Layout,
    redirect: "/a/custom/xtd/langTing/recordList",
    children: [
      {
        path: "recordList",
        component: () => import("@/views/custom/xtd/langTing/recordList.vue"),
        name: "XTDLangTingRecordList",
        meta: { title: "活动记录", icon: "custom", affix: true, mall: true }
      }
    ]
  },
  {
    path: "/a/custom/xtd/cztd",
    component: Layout,
    redirect: "/a/custom/xtd/cztd/shopPositionList",
    children: [
      {
        path: "shopPositionList",
        component: () => import("@/views/custom/xtd/cztd/shopPositionList.vue"),
        name: "XTDCZTDShopPositionList",
        meta: { title: "商户落位配置", icon: "custom", affix: true, mall: true }
      }
    ]
  },
  {
    path: "/a/custom/xtd/bindcar",
    component: Layout,
    redirect: "/a/custom/xtd/bindcar/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/custom/xtd/bindcar/list.vue"),
        name: "XTDBindCarList",
        meta: { title: "黑金卡车牌绑定", icon: "custom", affix: true, mall: true }
      }
    ]
  },
  {
    path: "/a/custom/xtd/group/bindCar",
    component: Layout,
    redirect: "/a/custom/xtd/group/bindCar/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/custom/xtd/bindcar/list.vue"),
        name: "XTDGroupBindCarList",
        meta: { title: "黑金卡车牌绑定", icon: "", affix: true }
      },
      {
        path: "setting",
        component: () => import("@/views/custom/xtd/bindcar/setting.vue"),
        name: "XTDGroupBindCarSetting",
        meta: { title: "黑金卡车牌绑定配置", icon: "", affix: true, activeMenu: "BindCarList" }
      }
    ]
  },
  {
    path: "/a/custom/xtd/hj",
    component: Layout,
    redirect: "/a/custom/xtd/hj/auditList",
    children: [
      {
        path: "auditList",
        component: () => import("@/views/custom/xtd/hj/auditList.vue"),
        name: "XTDHJAuditList",
        meta: { title: "会籍审核列表", icon: "custom", affix: true, mall: true }
      }
    ]
  },
  {
    path: "/a/custom/xtd/shop",
    component: Layout,
    redirect: "/a/custom/xtd/shop/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/custom/xtd/shop/list.vue"),
        name: "XTDShopList",
        meta: { title: "商户定制", icon: "custom", affix: true, mall: true }
      },
      {
        path: "edit",
        component: () => import("@/views/custom/xtd/shop/edit.vue"),
        name: "XTDShopEdit",
        meta: {
          title: "商户定制编辑",
          icon: "custom",
          affix: true,
          mall: true,
          activeMenu: "XTDShopList"
        },
        hidden: true
      },
      {
        path: "category",
        component: () => import("@/views/custom/xtd/shop/category.vue"),
        name: "XTDShopCategory",
        meta: { title: "业态功能维护增值服务", icon: "custom", affix: true, mall: true }
      }
    ]
  },
  {
    path: "/a/custom/xtd/communityAuth",
    component: Layout,
    redirect: "/a/custom/xtd/communityAuth/auditList",
    children: [
      {
        path: "auditList",
        component: () => import("@/views/custom/xtd/communityAuth/auditList.vue"),
        name: "XTD3CommunityAuthAuditList",
        meta: { title: "社区身份认证审核", icon: "custom", affix: true, mall: true }
      }
    ]
  },
  {
    path: "/a/custom/xtd/communityConfig",
    component: Layout,
    redirect: "/a/custom/xtd/communityConfig/index",
    children: [
      {
        path: "index",
        component: () => import("@/views/custom/xtd/communityConfig/index.vue"),
        name: "XTD3CommunityConfigList",
        meta: { title: "社区认证页配置", icon: "custom", affix: true, mall: true }
      },
      {
        path: "building",
        component: () => import("@/views/custom/xtd/communityConfig/building.vue"),
        name: "XTD3CommunityConfigBuilding",
        meta: {
          title: "楼宇管理",
          icon: "custom",
          affix: true,
          mall: true,
          activeMenu: "XTD3CommunityConfigList"
        }
      }
    ]
  },
  {
    path: "/a/custom/xtd/service",
    component: Layout,
    redirect: "/a/custom/xtd/service/index",
    children: [
      {
        path: "index",
        component: () => import("@/views/custom/xtd/service/index.vue"),
        name: "XTDServiceIndex",
        meta: { title: "服务管理", icon: "custom", affix: true, mall: true }
      },
      {
        path: "serviceCategory",
        component: () => import("@/views/custom/xtd/service/category.vue"),
        name: "XTDServiceCategory",
        meta: {
          title: "服务分类",
          icon: "custom",
          affix: true,
          mall: true,
          activeMenu: "XTDServiceIndex"
        }
      }
    ]
  },
  {
    path: "/a/custom/xtd/park",
    component: Layout,
    redirect: "/a/custom/xtd/park/list",
    children: [
      {
        path: "list",
        component: () => import("@/views/custom/xtd/park/list.vue"),
        name: "XTDParkList",
        meta: { title: "停车场配置", icon: "custom", affix: true, mall: true }
      }
    ]
  },
  {
    path: "/a/custom/xtd/points",
    component: Layout,
    redirect: "/a/custom/xtd/points/exchangePointsRule",
    children: [
      {
        path: "exchangePointsRule",
        component: () => import("@/views/custom/xtd/points/exchangeRule.vue"),
        name: "XTDExchangePointsRule",
        meta: { title: "住宅积分转化规则", icon: "custom", affix: true, mall: true }
      },
      {
        path: "exchangePointsRecordList",
        component: () => import("@/views/custom/xtd/points/exchangeRecordList.vue"),
        name: "XTDExchangePointsRecordList",
        meta: { title: "住宅积分转化记录", icon: "custom", affix: true, mall: true }
      }
    ]
  }
];
export default xtd;
