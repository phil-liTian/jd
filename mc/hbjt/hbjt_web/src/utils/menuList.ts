export const routeData = [
  {
    path: '/home',
    name: '首页',
    icon: 'House',
    group: '/home'
  },
  {
    name: '商城管理',
    icon: 'Box',
    group: 'mallManage',
    groupName: 'mallManage',
    children: [
      {
        name: '商品管理',
        group: '/goodsManage',
        groupName: 'goodsManage',
        children:[
          {
            name: '中百商品管理',
            group: 'zbGoodsManage',
            to: '/mallManage/zbGoodsManage',
            meta: {
              perms: ['POST /admin/goodsManage/getBaiGoodsList'],
              title: '中百商品管理',
              noCache: true
            }
          },
          {
            name: '第三方商品管理',
            group: 'otherGoodsManage',
            to: '/mallManage/otherGoodsManage',
            meta: {
              perms: ['POST /admin/goodsManage/getThirdPartyList'],
              title: '第三方商品管理',
              noCache: true
            }
          },
          {
            name: '类目管理',
            group: 'goodsCategoryManage',
            to: '/mallManage/goodsCategoryManage',
            meta: {
              perms: ['POST /admin/goodsCategory/getGoodsCategoryList'],
              title: '类目管理',
              noCache: true
            }
          },
        ]
      },
      {
        name: '订单管理',
        group: '/orderManage',
        groupName: 'orderManage',
        children:[
          {
            name: '中百商业订单',
            group: 'zbOrder',
            to: '/mallManage/zbOrder',
            meta: {
              perms: ['POST /admin/order/listOfZB'],
              title: '中百商业订单',
              noCache: true
            }
          },
          {
            name: '第三方商家订单',
            group: 'otherOrder',
            to: '/mallManage/otherOrder',
            meta: {
              perms: ['POST /admin/order/listOfOther'],
              title: '第三方商家订单',
              noCache: true
            }
          },
        ]
      },
      {
        name: '热敏打印机管理',
        group: '/mallManage',
        to: '/mallManage/thermalPrinterManage',
        meta: {
          perms: ['POST /admin/serviceArea/getThermalPrinterList'],
          title: '热敏打印机管理',
          noCache: true
        }
      },
    ]
  },
  {
    name: '服务区管理',
    icon: 'ForkSpoon',
    group: 'serviceManage',
    groupName: 'serviceManage',
    children: [
      {
        name: '服务区管理',
        group: '/serviceArea',
        to: '/serviceManage/serviceArea',
        meta: {
          perms: ['POST /admin/serviceArea/list'],
          title: '服务区管理',
          noCache: true
        }
      },
      {
        name: '服务类目管理',
        group: '/serviceManage',
        to: '/serviceManage/serviceCategory',
        meta: {
          perms: ['POST /admin/serviceCategory/getList','POST /admin/serviceCategory/sort'],
          title: '服务类目管理',
          noCache: true
        }
      },
    ]
  },
  {
    name: '内容中心',
    icon: 'ChatLineSquare',
    group: 'contentCenter',
    groupName: 'contentCenter',
    children: [
      /*{
        name: '资讯管理',
        group: '/contentCenter',
        to: '/contentCenter/informationManage',
        meta: {
          perms: ['POST /admin/informationManage/selectPage','POST /admin/informationManage/upOrDownShelf'],
          title: '资讯管理',
          noCache: true
        }
      },*/
      {
        name: '高速路况管理',
        group: '/contentCenter',
        to: '/contentCenter/highwayConditionManagement',
        meta: {
          perms: ['POST /admin/informationManage/highwayConditionsPage'],
          title: '高速路况管理',
          noCache: true
        }
      },
      {
        name: '景区推荐管理',
        group: '/contentCenter',
        to: '/contentCenter/scenicSpotRecommendManagement',
        meta: {
          perms: ['POST /admin/informationManage/scenicSpotsPage'],
          title: '景区推荐管理',
          noCache: true
        }
      },
      {
        name: '住宿餐饮管理',
        group: '/contentCenter',
        to: '/contentCenter/accommodationAndCateringManagement',
        meta: {
          perms: ['POST /admin/informationManage/hotelDiningPage'],
          title: '住宿餐饮管理',
          noCache: true
        }
      },
      {
        name: '交投专区管理',
        group: '/contentCenter',
        to: '/contentCenter/informationList',
        meta: {
          perms: ['POST /admin/informationManage/jiaotouZonePage'],
          title: '交投专区管理',
          noCache: true
        }
      },
      {
        name: '活动专区管理',
        group: '/contentCenter',
        to: '/contentCenter/activityList',
        meta: {
          perms: ['POST /admin/informationManage/activityZonePage'],
          title: '活动专区管理',
          noCache: true
        }
      },
    ]
  },
  {
    name: '营销中心',
    icon: 'Connection',
    group: 'marketingCenter',
    groupName: 'marketingCenter',
    children: [
      {
        name: '广告素材管理',
        group: '/marketingCenter',
        to: '/marketingCenter/advertisingManagement',
        meta: {
          perms: ['POST /admin/advertisingManagement/getList'],
          title: '广告素材管理',
          noCache: true
        }
      },
      {
        name: '卡券管理',
        group: '/marketingCenter',
        to: '/marketingCenter/couponManage',
        meta: {
          perms: ['POST /admin/coupon/getList'],
          title: '卡券管理',
          noCache: true
        }
      },
      {
        name: '第三方优惠券',
        group: '/marketingCenter',
        to: '/marketingCenter/thirdCouponManage',
        meta: {
          perms: ['POST /admin/coupon/getChargingList'],
          title: '第三方优惠券',
          noCache: true
        }
      },
    ]
  },
  { //其他页面路由配置到上方
    name: '审核中心',
    icon: 'DocumentChecked',
    group: '/check',
    groupName: 'check',
    children: [
      {
        name: '商品审核',
        group: '/check',
        to: '/check/goodsCheck',
        meta: {
          perms: ['POST /admin/auditCenter/getWaitForReviewList', 'POST /admin/auditCenter/getAuditedList'],
          title: '商品审核',
          noCache: true
        }
      },
      {
        name: '优惠券审核',
        group: '/check',
        to: '/check/couponCheck',
        meta: {
          perms: ['GET /admin/auditCenter/getCouponReviewList'],
          title: '商品审核',
          noCache: true
        }
      },

    ]
  },
  {
    name: '会员中心',
    icon: 'User',
    group: 'memberCenter',
    groupName: 'memberCenter',
    children: [
      {
        name: '会员管理',
        group: '/memberCenterManage',
        to: '/memberCenter/memberCenterManage',
        meta: {
          perms: ['POST /admin/memberCenter/getMemberList'],
          title: '会员管理',
          noCache: true
        }
      },
      {
        name: '会员权益管理',
        group: '/memberEquity',
        to: '/memberCenter/memberEquity',
        meta: {
          perms: ['GET /admin/memberCenter/getMemberLevelConfig'],
          title: '会员权益管理',
          noCache: true
        }
      },
    ]
  },
  {
    name: '客服中心',
    icon: 'Headset',
    group: 'customerServiceCenter',
    groupName: 'customerServiceCenter',
    children: [
      {
        name: '意见反馈管理',
        group: '/opinionFeedbackManage',
        to: '/memberCenter/opinionFeedback',
        meta: {
          perms: ['POST /admin/opinionFeedback/select'],
          title: '意见反馈管理',
          noCache: true
        }
      },
      {
        name: '理赔申请管理',
        group: '/claimManage',
        to: '/memberCenter/claimManage',
        meta: {
          perms: ['POST /admin/applyClaims/select'],
          noCache: true
        }
      },
      {
        name: '失物招领查看',
        group: '/customerLose',
        to: '/memberCenter/customerLose',
        meta: {
          perms: ['POST /admin/lostFoundManager/selectLostFound'],
          noCache: true
        }
      },
      {
        name: '失物招领发布',
        group: '/loseManage',
        to: '/memberCenter/loseManage',
        meta: {
          perms: ['POST /admin/lostFoundManager/select'],
          title: '失物招领',
          noCache: true
        }
      },
    ]
  },
  {
    name: '数据中心',
    icon: 'Histogram',
    group: 'dataCenter',
    groupName: 'dataCenter',
    children: [
      {
        name: '财务数据',
        group: '/financeData',
        groupName: 'financeData',
        children:[
          {
            name: '订单明细',
            group: 'orderDetails',
            to: '/dataCenter/orderDetails',
            meta: {
              perms: ['POST /admin/order/statement'],
              title: '订单明细',
              noCache: true
            }
          },
          {
            name: '商品销售明细',
            group: 'goodsSalesDetails',
            to: '/dataCenter/goodsSalesDetails',
            meta: {
              perms: ['POST /admin/order/getGoodsSalesDetails'],
              title: '商品销售明细',
              noCache: true
            }
          },
          {
            name: '优惠券明细',
            group: 'couponDetails',
            to: '/dataCenter/couponDetails',
            meta: {
              perms: ['POST /admin/dataCenter/getList'],
              title: '优惠券明细',
              noCache: true
            }
          },
        ]
      },
    ]
  },
  { //其他页面路由配置到上方
    name: '系统管理',
    icon: 'Setting',
    group: '/sys',
    groupName: 'sys',
    children: [
      {
        name: '账号管理',
        group: '/sys',
        to: '/sys/admin',
        meta: {
          perms: ['POST /admin/admin/list'],
          title: '账号管理',
          noCache: true
        }
      },
      {
        name: '角色管理',
        group: '/sys',
        to: '/sys/role',
        meta: {
          perms: ['GET /admin/role/list'],
          title: '角色管理',
          noCache: true
        }
      },
      // {
      //   name: '店员账号管理',
      //   group: '/sys',
      //   to: '/sys/clerk',
      //   meta: {
      //     perms: ['POST /admin/admin/clerkList'],
      //     title: '店员账号管理',
      //     noCache: true
      //   }
      // },
      // {
      //   name: '店员角色管理',
      //   group: '/sys',
      //   to: '/sys/clerkRole',
      //   meta: {
      //     perms: ['GET /admin/role/clerkRoleList'],
      //     title: '店员角色管理',
      //     noCache: true
      //   }
      // },
      {
        name: '组织部门管理',
        group: 'department',
        groupName: 'department',
        to: '/sys/org',
        meta: {
          perms: [
            'POST /admin/dept/treeList'
          ]
        }
      },
      {
        name: '门店管理',
        group: 'storeManagement',
        groupName: 'storeManagement',
        children: [
          {
            name: '自营门店管理',
            to: '/sys/shopManager',
            meta: {
              perms: ['POST /admin/admin/allShopList'],
              title: '自营门店管理',
              noCache: true
            }
          },
          {
            name: '第三方门店管理',
            to: '/sys/thirdShopManage',
            meta: {
              perms: ['POST /admin/thirdShop/getThirdShopList'],
              title: '第三方门店管理',
              noCache: true
            }
          },
          {
            name: '门店账号管理',
            to: '/sys/shopAdmin',
            meta: {
              perms: ['POST /admin/admin/shopManagerList'],
              title: '门店账号管理',
              noCache: true
            }
          },
        ]
      },
      {
        name: '首页频道管理',
        group: '/sys',
        to: '/sys/homeChannel',
        meta: {
          perms: ['POST /admin/channel/getList'],
          title: '首页频道管理',
          noCache: true
        }
      },
      {
        name: '自定义页面管理',
        group: '/sys',
        to: '/sys/diyPage',
        meta: {
          perms: ['GET /admin/diyPageManage/getList'],
          title: '自定义页面管理',
          noCache: true
        }
      },
      {
        name: '标签管理',
        group: '/sys',
        to: '/sys/crowdManage',
        meta: {
          perms: ['POST /admin/crowdManage/selectPage'],
          title: '标签管理',
          noCache: true
        }
      },
      // {
      //   name: '数据导入',
      //   group: '/sys',
      //   to: '/sys/dataImport',
      //   meta: {
      //     perms: ['POST /admin/importData/importServiceArea'],
      //     noCache: true
      //   }
      // },
    ]
  },
]

interface TagNav {
  routeName?: string,
  title?: string
}
interface MenuItem {
  path: string,
  icon?: string,
  name: string,
  title: string,
  children?: MenuItem[]
}
const tagNavList: TagNav[] = [];
export const getTagNavList = (data: MenuItem[]): TagNav[] => {
  data.forEach((e: MenuItem) => {
    if (e.children) {
      getTagNavList(e.children);
    } else {
      tagNavList.push({
        routeName: e.name,
        title: e.name,
      });
    }
  });
  return tagNavList;
};
