const MALL = [
  {
    path: '/serviceManage',
    name: '服务区中心',
    component: () => import('@/layouts/LzDefaultLayout.vue'),
    children: [
      {
        path: 'serviceCategory',
        name: '服务类目管理',
        component: () => import('@/pages/serviceManage/serviceCategory.vue'),
      }, {
        path: 'serviceArea',
        name: '服务区管理',
        component: () => import('@/pages/serviceManage/serviceArea.vue'),
      },
    ],
  },
  {
    path: '/contentCenter',
    name: '内容中心',
    component: () => import('@/layouts/LzDefaultLayout.vue'),
    children: [
      /* {
        path: 'informationManage',
        name: '资讯管理',
        component: () => import('@/pages/contentCenter/informationManage/informationManage.vue'),
      },
      {
        path: 'createInformation',
        name: '详情编辑',
        component: () => import('@/pages/contentCenter/informationManage/createInformation.vue'),
      }, */
      {
        path: 'highwayConditionManagement',
        name: '高速路况管理',
        component: () => import('@/pages/contentCenter/highwayConditionManagement/highwayConditionManagement.vue'),
      },
      {
        path: 'createHighwayCondition',
        name: '高速路况详情编辑',
        component: () => import('@/pages/contentCenter/highwayConditionManagement/createHighwayCondition.vue'),
      },
      {
        path: 'scenicSpotRecommendManagement',
        name: '景区推荐管理',
        component: () => import('@/pages/contentCenter/scenicSpotRecommendManagement/scenicSpotRecommendManagement.vue'),
      },
      {
        path: 'createScenicSpotRecommend',
        name: '景区推荐详情编辑',
        component: () => import('@/pages/contentCenter/scenicSpotRecommendManagement/createScenicSpotRecommend.vue'),
      },
      {
        path: 'accommodationAndCateringManagement',
        name: '住宿餐饮管理',
        component: () => import('@/pages/contentCenter/accommodationAndCateringManagement/accommodationAndCateringManagement.vue'),
      },
      {
        path: 'createAccommodationAndCatering',
        name: '住宿餐饮详情编辑',
        component: () => import('@/pages/contentCenter/accommodationAndCateringManagement/createAccommodationAndCatering.vue'),
      },
      {
        path: 'informationList',
        name: '交投专区管理',
        component: () => import('@/pages/contentCenter/trafficPut/informationList.vue'),
      },
      {
        path: 'trafficPutCreateInformation',
        name: '交投详情',
        component: () => import('@/pages/contentCenter/trafficPut/createInformation.vue'),
      },
      {
        path: 'activityList',
        name: '活动专区管理',
        component: () => import('@/pages/contentCenter/activityZone/activityList.vue'),
      },
      {
        path: 'createActivity',
        name: '活动详情',
        component: () => import('@/pages/contentCenter/activityZone/createActivity.vue'),
      },
    ],
  },
  {
    path: '/mallManage',
    name: '商城管理',
    component: () => import('@/layouts/LzDefaultLayout.vue'),
    children: [
      {
        path: 'zbGoodsManage',
        name: '中百商品管理',
        component: () => import('@/pages/mallManage/goodsManage/zbGoodsManage.vue'),
      },
      {
        path: 'goodsImages',
        name: '商品图片管理',
        component: () => import('@/pages/mallManage/goodsManage/goodsImages.vue'),
      },
      {
        path: 'otherGoodsManage',
        name: '第三方商品管理',
        component: () => import('@/pages/mallManage/goodsManage/otherGoodsManage.vue'),
      },
      {
        path: 'goodsCategoryManage',
        name: '类目管理',
        component: () => import('@/pages/mallManage/CategoryManage/goodsCategoryManage.vue'),
      },
      {
        path: 'zbOrder',
        name: '中百商业订单',
        component: () => import('@/pages/mallManage/zbOrder.vue'),
      },
      {
        path: 'zbOrderDetail',
        name: '中百商业订单详情',
        component: () => import('@/pages/mallManage/zbOrderDetail.vue'),
      },
      {
        path: 'otherOrder',
        name: '第三方商家订单',
        component: () => import('@/pages/mallManage/otherOrder.vue'),
      },
      {
        path: 'otherOrderDetail',
        name: '第三方商家订单详情',
        component: () => import('@/pages/mallManage/otherOrderDetail.vue'),
      },
      {
        path: 'thermalPrinterManage',
        name: '热敏打印机管理',
        component: () => import('@/pages/mallManage/thermalPrinterManage/thermalPrinterManage.vue'),
      },
    ],
  },
  {
    path: '/dataCenter',
    name: '数据中心',
    component: () => import('@/layouts/LzDefaultLayout.vue'),
    children: [
      {
        path: 'orderDetails',
        name: '订单明细',
        component: () => import('@/pages/dataCenter/financeData/orderDetails.vue'),
      },
      {
        path: 'goodsSalesDetails',
        name: '商品销售明细',
        component: () => import('@/pages/dataCenter/financeData/goodsSalesDetails.vue'),
      },
      {
        path: 'couponDetails',
        name: '优惠券明细',
        component: () => import('@/pages/dataCenter/financeData/couponDetails.vue'),
      },
      {
        path: 'couponCheckDetail',
        name: '优惠券核销明细',
        component: () => import('@/pages/dataCenter/financeData/couponCheckDetail.vue'),
      },
    ],
  },
  {
    path: '/memberCenter',
    name: '会员中心',
    component: () => import('@/layouts/LzDefaultLayout.vue'),
    children: [
      {
        path: 'memberCenterManage',
        name: '会员管理',
        component: () => import('@/pages/memberCenter/memberCenterManage.vue'),
      },
      {
        path: 'memberCenterManageDetail',
        name: '会员信息详情',
        component: () => import('@/pages/memberCenter/memberCenterManageDetail.vue'),
      },
      {
        path: 'opinionFeedback',
        name: '意见反馈管理',
        component: () => import('@/pages/memberCenter/opinionFeedback.vue'),
      },
      {
        path: 'claimManage',
        name: '理赔申请管理',
        component: () => import('@/pages/memberCenter/claimManage.vue'),
      },
      {
        path: 'customerLose',
        name: '失物招领查看',
        component: () => import('@/pages/memberCenter/customerLose.vue'),
      },
      {
        path: 'loseManage',
        name: '失物招领',
        component: () => import('@/pages/memberCenter/loseManage.vue'),
      },
      {
        path: 'loseCreate',
        name: '发布失物招领',
        component: () => import('@/pages/memberCenter/loseCreate.vue'),
      },
      {
        path: 'loseEdit',
        name: '编辑失物招领',
        component: () => import('@/pages/memberCenter/loseEdit.vue'),
      },
      {
        path: 'loseEdit',
        name: '编辑失物招领',
        component: () => import('@/pages/memberCenter/loseEdit.vue'),
      },
      {
        path: 'memberEquity',
        name: '会员权益管理',
        component: () => import('@/pages/memberCenter/memberEquity.vue'),
      },
    ],
  },
  {
    path: '/marketingCenter',
    name: '营销中心',
    component: () => import('@/layouts/LzDefaultLayout.vue'),
    children: [
      {
        path: 'advertisingManagement',
        name: '广告素材管理',
        component: () => import('@/pages/marketingCenter/advertisingManagement.vue'),
      },
      {
        path: 'advertisementPutting',
        name: '广告投放一览',
        component: () => import('@/pages/marketingCenter/advertisementPutting.vue'),
      },
      {
        path: 'couponManage',
        name: '卡券管理',
        component: () => import('@/pages/marketingCenter/couponManage.vue'),
      },
      {
        path: 'collectionRecord',
        name: '领取/核销记录',
        component: () => import('@/pages/marketingCenter/collectionRecord.vue'),
      },
      {
        path: 'thirdCouponManage',
        name: '第三方优惠券',
        component: () => import('@/pages/marketingCenter/thirdCouponManage.vue'),
      },
      {
        path: 'thirdCollectionRecord',
        name: '第三方优惠券领取/核销记录',
        component: () => import('@/pages/marketingCenter/thirdCollectionRecord.vue'),
      },
    ],
  },
  {
    path: '/sys',
    name: '系统设置',
    component: () => import('@/layouts/LzDefaultLayout.vue'),
    children: [
      {
        path: 'homeChannel',
        name: '首页频道管理',
        component: () => import('@/pages/sys/homeChannel.vue'),
      },
      {
        path: 'diyPage',
        name: '自定义页面管理',
        component: () => import('@/pages/sys/diyPage.vue'),
      },
      {
        path: 'admin',
        name: '账号管理',
        component: () => import('@/pages/sys/admin.vue'),
      },
      {
        path: 'clerk',
        name: '店员账号管理',
        component: () => import('@/pages/sys/clerkManage.vue'),
      },
      {
        path: 'clerkRole',
        name: '店员角色管理',
        component: () => import('@/pages/sys/clerkRole.vue'),
      },
      {
        path: 'Changepassword',
        name: '修改密码',
        component: () => import('@/pages/sys/Changepassword.vue'),
        meta: {
          keepAlive: false,
        },
      },
      {
        path: 'role',
        name: '角色管理',
        component: () => import('@/pages/sys/role.vue'),
      },
      {
        path: 'shopManager',
        name: '自营门店管理',
        component: () => import('@/pages/sys/shopManager.vue'),
      },
      {
        path: 'thirdShopManage',
        name: '第三方门店管理',
        component: () => import('@/pages/sys/shopManage/thirdShopManage.vue'),
      },
      {
        path: 'shopAdmin',
        name: '门店账号管理',
        component: () => import('@/pages/sys/shopAdmin.vue'),
      },
      {
        path: 'org',
        name: '组织部门管理',
        component: () => import('@/pages/sys/department/Index.vue'),
      },
      {
        path: 'crowdManage',
        name: '标签管理',
        component: () => import('@/pages/sys/crowdManage.vue'),
      },
      {
        path: 'dataImport',
        name: '数据导入',
        component: () => import('@/pages/sys/dataImport.vue'),
      },
    ],
  },
  // {
  //   path: '/goods',
  //   name: '商品管理',
  //   component: () => import('@/layouts/LzDefaultLayout.vue'),
  //   children: [
  //     {
  //       path: 'catering',
  //       name: '餐饮管理',
  //       component: () => import('@/pages/goods/catering.vue'),
  //     },
  //     {
  //       path: 'supermarketManage',
  //       name: '商超管理',
  //       component: () => import('@/pages/goods/supermarketManage.vue'),
  //     },
  //
  //   ],
  // },
  {
    path: '/check',
    name: '审核中心',
    component: () => import('@/layouts/LzDefaultLayout.vue'),
    children: [
      {
        path: 'goodsCheck',
        name: '商品审核',
        component: () => import('@/pages/check/goodsCheck.vue'),
      }, {
        path: 'couponCheck',
        name: '优惠券审核',
        component: () => import('@/pages/check/couponCheck.vue'),
      },
    ],
  },

];
export default MALL;
