import Layout from "@/layout";
const hj = [
  {
    path: "/a/custom/hj",
    component: Layout,
    redirect: "/a/custom/hj",
    children: [
      {
        path: "broadcastConfig",
        component: () => import("@/views/custom/hj/broadcast/broadcastConfig.vue"),
        name: "BroadcastConfig",
        meta: { title: "广播服务全局配置", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "broadcastRecord",
        component: () => import("@/views/custom/hj/broadcast/broadcastRecord.vue"),
        name: "BroadcastRecord",
        meta: { title: "广播订单列表", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "lostArticleConfig",
        component: () => import("@/views/custom/hj/lostArticle/lostArticleConfig.vue"),
        name: "LostArticleConfig",
        meta: { title: "失物/拾捡全局配置", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "lostArticleCategory",
        component: () => import("@/views/custom/hj/lostArticle/lostArticleCategory.vue"),
        name: "LostArticleCategory",
        meta: { title: "失物/拾捡分类", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "LostAndFoundRecord",
        component: () => import("@/views/custom/hj/lostArticle/lostAndFoundRecord.vue"),
        name: "LostAndFoundRecord",
        meta: { title: "客服台招领登记列表", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "LostArticleRecord",
        component: () => import("@/views/custom/hj/lostArticle/lostArticleRecord.vue"),
        name: "LostArticleRecord",
        meta: { title: "失物订单列表", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "AggregateList",
        component: () => import("@/views/custom/hj/aggregate/aggregateList.vue"),
        name: "AggregateList",
        meta: { title: "服务聚合页", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "AggregateEdit",
        component: () => import("@/views/custom/hj/aggregate/aggregateEdit.vue"),
        name: "AggregateEdit",
        meta: {
          title: "新增聚合页功能",
          icon: "medaltype",
          affix: true,
          mall: true,
          activeMenu: "AggregateList"
        }
      },
      {
        path: "ConvenientConfig",
        component: () => import("@/views/custom/hj/convenient/convenientConfig.vue"),
        name: "ConvenientConfig",
        meta: { title: "服务配置页", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "ConvenientList",
        component: () => import("@/views/custom/hj/convenient/convenientList.vue"),
        name: "ConvenientList",
        meta: { title: "便民服务列表", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "ConvenientEdit",
        component: () => import("@/views/custom/hj/convenient/convenientEdit.vue"),
        name: "ConvenientEdit",
        meta: {
          title: "新增物品",
          icon: "medaltype",
          affix: true,
          mall: true,
          activeMenu: "ConvenientList"
        }
      },
      {
        path: "ConvenientRecord",
        component: () => import("@/views/custom/hj/convenient/convenientRecord.vue"),
        name: "ConvenientRecord",
        meta: { title: "便民服务订单列表", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "AppCommentLabelList",
        component: () => import("@/views/custom/hj/appComment/labelList.vue"),
        name: "AppCommentLabelList",
        meta: { title: "小程序评分-标签列表", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "AppCommentRecordList",
        component: () => import("@/views/custom/hj/appComment/commentList.vue"),
        name: "AppCommentRecordList",
        meta: { title: "小程序评分-反馈记录", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "exportRecordList",
        component: () => import("@/views/custom/hj/exportRecord.vue"),
        name: "ExportRecordList",
        meta: { title: "导出日志", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "activityConfig",
        component: () => import("@/views/custom/hj/activity/activityConfig.vue"),
        name: "activityConfig",
        meta: { title: "活动配置页", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "queueList",
        component: () => import("@/views/custom/hj/activity/queueList.vue"),
        name: "queueList",
        meta: { title: "员工叫号", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "historyQueueList",
        component: () => import("@/views/custom/hj/activity/historyQueueList.vue"),
        name: "historyQueueList",
        meta: { title: "历史叫号列表", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "blacklistPage",
        component: () => import("@/views/custom/hj/activity/blacklistPage.vue"),
        name: "blacklistPage",
        meta: { title: "黑名单列表", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "employee",
        component: () => import("@/views/custom/hj/employee/index.vue"),
        name: "employee",
        meta: { title: "员工认证", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "leaseItemList",
        component: () => import("@/views/custom/hj/lease/leaseItemList.vue"),
        name: "leaseItemList",
        meta: { title: "租借物品列表", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "leaseItemEdit",
        component: () => import("@/views/custom/hj/lease/leaseItemEdit.vue"),
        name: "leaseItemEdit",
        meta: { title: "编辑物品", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "leaseItemDetail",
        component: () => import("@/views/custom/hj/lease/leaseItemDetail.vue"),
        name: "leaseItemDetail",
        meta: { title: "查看物品", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "leaseOrderList",
        component: () => import("@/views/custom/hj/lease/leaseOrderList.vue"),
        name: "leaseOrderList",
        meta: { title: "租借订单", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "green/basic/config",
        component: () => import("@/views/custom/hj/green/basic/config.vue"),
        name: "config",
        meta: { title: "基础配置", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "green/taskManage/index",
        component: () => import("@/views/custom/hj/green/taskManage/index.vue"),
        name: "taskManage",
        meta: { title: "任务管理", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "green/taskManage/add",
        component: () => import("@/views/custom/hj/green/taskManage/add.vue"),
        name: "taskAdd",
        meta: {
          title: "新增任务",
          icon: "medaltype",
          affix: true,
          mall: true,
          activeMenu: "taskManage"
        }
      },
      {
        path: "green/taskProgress",
        component: () => import("@/views/custom/hj/green/taskProgress.vue"),
        name: "taskProgress",
        meta: { title: "任务进度", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "green/carbonDetail",
        component: () => import("@/views/custom/hj/green/carbonDetail.vue"),
        name: "carbonDetail",
        meta: { title: "碳明细", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "green/examineManage",
        component: () => import("@/views/custom/hj/green/examineManage.vue"),
        name: "examineManage",
        meta: { title: "审核管理", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "green/greenAccount",
        component: () => import("@/views/custom/hj/green/greenAccount.vue"),
        name: "greenAccount",
        meta: { title: "绿能账户", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "green/greenDetail",
        component: () => import("@/views/custom/hj/green/greenDetail.vue"),
        name: "greenDetail",
        meta: { title: "绿能明细", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "green/redeemOrder",
        component: () => import("@/views/custom/hj/green/redeemOrder.vue"),
        name: "redeemOrder",
        meta: { title: "兑换订单", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "unsubscribeUser/userList",
        component: () => import("@/views/custom/hj/unsubscribeUser/userList.vue"),
        name: "userList",
        meta: { title: "退订用户列表", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "parkingRental/index",
        component: () => import("@/views/custom/hj/parkingRental/index.vue"),
        name: "parkingRentalIndex",
        meta: { title: "月租车", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "parkingRental/orderList",
        component: () => import("@/views/custom/hj/parkingRental/orderList.vue"),
        name: "parkingRentalOrderList",
        meta: { title: "月租车", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "parkingRental/monthCarAuthList",
        component: () => import("@/views/custom/hj/parkingRental/monthCarAuthList.vue"),
        name: "monthCarAuthList",
        meta: { title: "协议授权列表", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "promotionPark/promotionConfig",
        component: () => import("@/views/custom/hj/promotionPark/promotionConfig.vue"),
        name: "promotionConfig",
        meta: { title: "优惠配置", icon: "medaltype", affix: true, mall: true }
      },
      {
        path: "shopImage/index",
        component: () => import("@/views/custom/hj/shopImage/index.vue"),
        name: "shopImageIndex",
        meta: { title: "商户图片管理", icon: "medaltype", affix: true, mall: true }
      },
    ]
  }
];
export default hj;
