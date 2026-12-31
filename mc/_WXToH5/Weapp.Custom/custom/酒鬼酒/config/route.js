const roles = require('./roles.js')
const customRoute = [
  {
    // 首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
    meta: {
      businessSrc: 15,
    },
  },
  {
    // 首页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/home-desc',
    path: '/home/desc2/index',
    isNew: true,
    subpackage: 'newPackage',
    meta: {
      businessSrc: 15,
    },
  },
  {
    // 定制藏酒
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/shopping\\/custommade',
    path: '/custommade/index',
    subpackage: 'views/shopping',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  {
    // 我的酒窖
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/shopping\\/bodega\\/index',
    path: '/index/index',
    subpackage: 'views/bodega',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  {
    // 酒窖详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/shopping\\/bodega\\/detail',
    path: '/detail/detail',
    subpackage: 'views/bodega',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  {
    // 转赠记录
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/shopping\\/bodega\\/translist',
    path: '/translist/index',
    subpackage: 'views/bodega',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  {
    // 全部订单
    rule: 'mallcoo.cn\\/a\\/shopping\\/\\d*\\/order\\/list',
    path: '/order/list_c/index',
    subpackage: 'views/shopping',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  {
    // 订单详情页
    rule: 'mallcoo.cn\\/a\\/shopping\\/\\d*\\/order\\/detail',
    path: '/order/detail_c/index',
    subpackage: 'views/shopping',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  {
    // 订单确认
    rule: 'mallcoo.cn\\/a\\/shopping\\/\\d*\\/order\\/confirm',
    path: '/order/confirm_c/index',
    subpackage: 'views/shopping',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  {
    // 转赠或者储存
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/shopping\\/order\\/transorstore',
    path: '/order/transorstore/index',
    subpackage: 'views/shopping',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  {
    // 购物车
    rule: 'mallcoo.cn\\/a\\/shopping\\/\\d*\\/user\\/shoppingcart',
    path: '/shoppingcart/index',
    subpackage: 'views/shopping',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  {
    // 用户中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    meta: {
      businessSrc: 16,
    },
  },
  // 创始版本详情
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/shopping\\/\\d*\\/product\\/detail',
    path: '/detail_c/detail',
    subpackage: 'views/shopping',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 物流
  {
    rule: 'mallcoo.cn\\/a\\/shopping\\/\\d*\\/Express\\/ExpressList\\?',
    path: '/order/logistics_c/index',
    subpackage: 'views/shopping',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 邀请记录
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/user\\/inviterecordlist',
    path: '/inviterecordlist/index',
    subpackage: 'views/user',
    isNew: true,
    meta: {
      businessSrc: 16,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/info',
    path: '/info_c/index',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 16,
    },
  },
  // 支付结果
  {
    rule: 'mallcoo.cn\\/a\\/shopping\\/\\d*\\/order\\/payresult',
    path: '/order/payresult_c/result',
    subpackage: 'views/shopping',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 分销app跳转小程序的支付页
  {
    rule: 'mallcoo.cn\\/a\\/shopping\\/\\d*\\/order\\/payappIndex',
    path: '/order/payapp/index/index',
    subpackage: 'views/shopping',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 分销app跳转小程序的支付结果页
  {
    rule: 'mallcoo.cn\\/a\\/shopping\\/\\d*\\/order\\/payappResult',
    path: '/order/payapp/result/index',
    subpackage: 'views/shopping',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 分销app跳转小程序的支付页
  {
    rule: 'mallcoo.cn\\/a\\/shopping\\/\\d*\\/order\\/payapp',
    path: '/order/payapp/index',
    subpackage: 'views/shopping',
    isNew: true,
  },
  // 券领取页面
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/shopping\\/coupon\\/index',
    path: '/coupon/index',
    subpackage: 'views/bodega',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 酒瓶扫码跳转券领取首页
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/shopping\\/coupon\\/detail',
    path: '/coupon/detail',
    subpackage: 'views/bodega',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 生日有礼
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/user\\/birthdayGift',
    path: '/birthdayGift/birthdayGift',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 16,
    },
  },
  // 线下转账
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/shopping\\/order\\/transferAcount\\/index',
    path: '/order/transferAcount/index',
    subpackage: 'views/shopping',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 申请退款
  {
    rule: 'mallcoo.cn\\/a\\/shopping\\/\\d*\\/order\\/applyrefund\\?',
    path: '/order/applyrefund_c/index',
    subpackage: 'views/shopping',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 创始版商品列表
  {
    rule: 'mallcoo.cn\\/a\\/shopping\\/\\d*\\/cusProductList',
    path: '/cusProductList/index',
    subpackage: 'views/shopping',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 酒局首页缺省页
  {
    rule: '(mallcoo.cn\\/a\\/shopping\\/\\d*\\/winegroup\\/index)|(mallcoo.cn\\/a\\/shopping\\/\\d*\\/winegroup\\/windex)',
    path: '/winegroup/index/index',
    subpackage: 'views/general',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 我的酒局列表缺省页
  {
    rule: '(mallcoo.cn\\/a\\/shopping\\/\\d*\\/winegroup\\/mygroup)|(mallcoo.cn\\/a\\/shopping\\/\\d*\\/winegroup\\/wmygroup)',
    path: '/winegroup/mygroup/index',
    subpackage: 'views/general',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 酒局新首页
  {
    rule: 'mallcoo.cn\\/a\\/shopping\\/\\d*\\/winegroup\\/qwindex',
    path: '/winegroup/windex/index',
    subpackage: 'views/general',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 我的酒局列表新
  {
    rule: 'mallcoo.cn\\/a\\/shopping\\/\\d*\\/winegroup\\/qwmygroup',
    path: '/winegroup/wmygroup/index',
    subpackage: 'views/general',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 品鉴会酒局首页
  {
    rule: 'mallcoo.cn\\/a\\/shopping\\/\\d*\\/winegroup\\/tasingIndex',
    path: '/winegroup/tasingIndex/index',
    subpackage: 'views/general',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 品鉴会酒局列表
  {
    rule: 'mallcoo.cn\\/a\\/shopping\\/\\d*\\/winegroup\\/tasingList',
    path: '/winegroup/tastingList/index',
    subpackage: 'views/general',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  {
    // 新年敬酒送祝福首页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/shopping\\/invite\\/index',
    path: '/invite/index',
    subpackage: 'views/general',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  {
    // 我的祝福
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/shopping\\/mybless\\/index',
    path: '/mybless/index',
    subpackage: 'views/general',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  {
    // 祝福榜
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/shopping\\/blessrank\\/index',
    path: '/blessrank/index',
    subpackage: 'views/general',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  {
    // 收下祝福
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/shopping\\/accept\\/index',
    path: '/accept/index',
    subpackage: 'views/general',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  {
    // ai客服
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/shopping\\/aiservice\\/index',
    path: '/aiservice/index',
    subpackage: 'views/general',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 发票详情
  {
    rule: 'mallcoo.cn\\/a\\/shopping\\/\\d*\\/invoicedetail',
    path: '/invoicedetail_c/invoicedetail',
    subpackage: 'views/shopping',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 批量下单页面中间页
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/shopping\\/batchorders\\/infobatch',
    path: '/batchorders/infobatch/index',
    subpackage: 'views/shopping',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 批量下单选择选择sku
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/shopping\\/batchorders\\/ordersgoods',
    path: '/batchorders/ordersgoods/index',
    subpackage: 'views/shopping',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 批量下单订单确认页
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/shopping\\/batchorders\\/confirmborders',
    path: '/batchorders/confirmborders/index',
    subpackage: 'views/shopping',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 批量下单订单列表页面
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/shopping\\/batchorders\\/olist',
    path: '/batchorders/olist/index',
    subpackage: 'views/shopping',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 批量下单支付结果页
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/shopping\\/batchorders\\/payresult',
    path: '/batchorders/payresult/index',
    subpackage: 'views/shopping',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 批量下单记录页
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/shopping\\/batchorders\\/batchlist',
    path: '/batchorders/batchlist/index',
    subpackage: 'views/shopping',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 批量下单详情页
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/shopping\\/batchorders\\/batchdetail',
    path: '/batchorders/batchdetail/index',
    subpackage: 'views/shopping',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 批量下单申请退款
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/shopping\\/batchorders\\/applyrefund',
    path: '/batchorders/applyrefund/index',
    subpackage: 'views/shopping',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 批量下单退款详情
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/shopping\\/batchorders\\/refundDetail',
    path: '/batchorders/applyrefunddetail/index',
    subpackage: 'views/shopping',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 品鉴活动申请
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/appreciationactive\\/join',
    path: '/join',
    subpackage: 'views/appreciationactive',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  // 品鉴活动申请记录
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/appreciationactive\\/recordlist',
    path: '/recordlist',
    subpackage: 'views/appreciationactive',
    isNew: true,
    meta: {
      businessSrc: 3,
    },
  },
  {
    // 券详情
    rule: 'mallcoo.cn\\/a\\/coupon\\/\\d*\\/mycoupon\\/details',
    path: '/mycoupon/details_c',
    subpackage: 'views/coupon',
    isNew: true,
    meta: {
      businessSrc: 31,
    },
  },
  ...roles,
]

module.exports = customRoute
