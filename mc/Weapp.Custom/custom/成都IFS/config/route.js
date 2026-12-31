const customRoute = [
  {
    //首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
  },
  {
    //自定义页面
    rule: 'mallcoo.cn\\/a\\/view\\/\\d*\\/page\\/index',
    path: '/views/index_c/index',
    auth: false,
  },
  {
    //勋章首页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/csifs\\/medalHome',
    path: '/medalHome/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
  },
  {
    //我的勋章
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/csifs\\/myMedal',
    path: '/myMedal/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
  },
  {
    //限定勋章
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/csifs\\/actMedals',
    path: '/actMedals/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
  },
  {
    // 个人资料页面
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    auth: false,
    isNew: false,
  },
  {
    //账户设置
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/csifs\\/setting',
    path: '/setting_c/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
  },
  {
    //券包列表
    rule:
      '((mallcoo.cn\\/a\\/coupon\\/\\d*$)|(mallcoo.cn\\/a\\/coupon\\/\\d*\\?)|(mallcoo.cn\\/a\\/coupon\\/\\d*\\/mycoupon\\/index))',
    subpackage: 'views/coupon',
    path: '/mycoupon_c/index',
    isNew: true,
    auth: true,
  },

  {
    //礼品列表
    rule:
      '((mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)$)|(mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)\\?))',
    path: '/index_c/index',
    subpackage: 'views/gift',
  },
  {
    //礼品详情
    rule: 'mallcoo.cn\\/a\\/gift\\/\\d*\\/detail',
    shortRule: '\\d*\\/gift\\/det',
    path: '/detail_c/detail',
    subpackage: 'views/gift',
  },
  {
    //确认订单页
    rule: 'mallcoo.cn\\/a\\/gift\\/\\d*\\/Exchange',
    path: '/confirm_c/confirm',
    subpackage: 'views/gift',
    auth: true,
  },
  {
    //兑换记录详情页
    rule: 'mallcoo.cn\\/a\\/gift\\/\\d*\\/recorddetail',
    path: '/order_c/detail',
    subpackage: 'views/gift',
    auth: true,
  },
  {
    //兑换记录
    rule: 'mallcoo.cn\\/a\\/gift\\/\\d*\\/record',
    path: '/order_c/list',
    subpackage: 'views/gift',
    auth: true,
  },
  {
    //收货地址
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/ShippingAddressSelect',
    path: '/address_c/addindex',
    subpackage: 'views/gift',
    auth: true,
  },
  {
    //管理地址
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/ShippingAddressList',
    path: '/address_c/manageindex',
    subpackage: 'views/gift',
    auth: true,
  },
  {
    //填写地址
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/ShippingAddressSubmit',
    path: '/address_c/fillindex',
    subpackage: 'views/gift',
    auth: true,
  },
  {
    //成功页
    rule: 'mallcoo.cn\\/a\\/gift\\/\\d*\\/result',
    path: '/payresult_c/result',
    subpackage: 'views/gift',
    auth: true,
  },
  {
    //积分查询
    rule:
      '((mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list\\?))',
    subpackage: 'views/user',
    path: '/point_c/list/index',
    isNew: true,
    auth: true,
  },
  {
    //积分详情
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/listDetails',
    subpackage: 'views/user',
    path: '/point_c/details/index',
    isNew: true,
    auth: true,
  },
  {
    //消息中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Notice\\/List',
    path: '/message_c/index/index',
    auth: true,
    subpackage: 'views/user',
  },
  {
    //活动分类
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/index.*(\\?|&)t=1',
    subpackage: 'views/activity',
    path: '/index/index',
    isNew: true,
  },
  {
    //活动列表
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/list.*(\\?|&)t=1',
    subpackage: 'views/activity',
    path: '/list_c/index',
    isNew: true,
  },
  {
    //活动详情
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/detailV2',
    subpackage: 'views/activity',
    path: '/detail_c/detail',
    isNew: true,
  },
  {
    //报名信息填写
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/signupV2',
    subpackage: 'views/activity',
    path: '/joininfor_c/index',
    auth: true,
    isNew: true,
  },
  {
    //报名结果
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/payresult',
    subpackage: 'views/activity',
    path: '/record_c/result',
    auth: true,
    isNew: true,
  },
  {
    //报名记录
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/SignUpRecord',
    subpackage: 'views/activity',
    path: '/record_c/index',
    auth: true,
    isNew: true,
  },
  {
    //报名详情
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/SignUpDetail',
    subpackage: 'views/activity',
    path: '/record_c/detail',
    auth: true,
    isNew: true,
  },
  {
    //优惠分类
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/index.*(\\?|&)t=2',
    subpackage: 'views/promotion',
    path: '/index_c/index',
    isNew: true,
  },
  {
    //优惠详情
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/detail',
    subpackage: 'views/promotion',
    path: '/detail_c/detail',
    isNew: true,
  },
  {
    //优惠领取结果
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/result',
    subpackage: 'views/promotion',
    path: '/result/result',
    auth: true,
    isNew: true,
  },
  {
    //自助积分提交结果
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/selfIntegralok\\?',
    subpackage: 'views/user',
    path: '/selfintegralok_c/index',
    isNew: true,
    auth: true,
  },
  {
    //自助积分
    rule:
      '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))',
    subpackage: 'views/user',
    path: '/selfintegral_c/index',
    isNew: true,
    auth: true,
  },
  {
    //自助积分提交结果详情页
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/applyrecorddetals',
    subpackage: 'views/user',
    path: '/applyrecorddetals_c/index',
    isNew: true,
    auth: true,
  },
  {
    //自助积分提交结果
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/applyrecord',
    subpackage: 'views/user',
    path: '/applyrecord_c/index',
    isNew: true,
    auth: true,
  },
  {
    //自助积分提交表单填写
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/userinfosubmit',
    subpackage: 'views/user',
    path: '/userinfosubmit_c/index',
    isNew: true,
    auth: true,
  },
  {
    //积分领取
    rule: '((mallcoo.cn\\/a\\/p\\/)|(api.mallcoo.cn\\/qr\\/))',
    subpackage: 'views/user',
    path: '/pointobtain_c/index',
    isNew: true,
    auth: true,
  },
  {
    //通用积分领取结果（扫码积分）
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/point\\/index',
    subpackage: 'views/user',
    path: '/point_c/index_c/index',
    isNew: true,
    auth: true,
  },
  {
    //积分领取结果
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/pointresult',
    subpackage: 'views/user',
    path: '/pointresult_c/index',
    isNew: true,
    auth: true,
  },
  {
    //收藏店铺
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/Shop\\/FavouriteList',
    subpackage: 'views/shop',
    path: '/favouriteList/index',
    isNew: true,
    auth: true,
  },
  {
    //商户列表地址
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/list',
    subpackage: 'views/shop',
    path: '/index_c/index',
    isNew: true,
    auth: false,
  },
  {
    //商户详情
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/detail',
    subpackage: 'views/shop',
    path: '/detail_c/detail',
    isNew: true,
    auth: false,
  },
  {
    // 登录
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Login',
    path: '/pages/identity_c/identity',
    meta: {
      businessSrc: 99999,
      mrk: 'wsk_user/login',
    },
  },
  {
    //关于
    rule: '/a\\/home\\/\\d*\\/mall\\/about',
    path: '/views/home/mall/about_c/index',
    auth: true,
    meta: {
      businessSrc: 16,
    },
  },
  {
    rule: '/a\\/home\\/\\d*\\/mall\\/introduction',
    path: '/views/home/mall/introduction_c/index',
    auth: false,
    meta: {
      businessSrc: 16,
    },
  },
].map(n => {
  if (!n.meta || !n.meta.businessSrc) {
    n.meta = {
      ...(n.meta || {}),
      businessSrc: 20000,
    }
  }
  return n
})

module.exports = customRoute
