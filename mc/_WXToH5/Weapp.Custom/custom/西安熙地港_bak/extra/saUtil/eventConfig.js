const eventConfig = [
  // 注册登录
  {
    // 允许微信授权
    eventKey: 1,
    eventName: 'wc_authorization',
  },
  {
    // 登录按钮
    eventKey: 2,
    eventName: 'login_button',
    eventData:{
      event_type:'click',
      page_source: '$page_source',
    },
  },
  // {
  //   //登录按钮
  //   eventKey: 3,
  //   eventName: 'register_button',
  // },
  {
    // 发送验证码
    eventKey: 4,
    eventName: 'GetCode',
    eventData:{
      event_type:'click',
    },
  },
  {
    // 获取验证码结果
    eventKey: 5,
    eventName: 'GetCodeResult',
  },
  {
    // 登录结果
    eventKey: 6,
    eventName: 'login_result',
  },
  {
    // 注册结果
    eventKey: 7,
    eventName: 'log_reg_result',
  },

  // 首页
  {
    // 轮播图 *
    eventKey: 8,
    eventName: 'rotation_banner',
    eventData: {
      event_type: 'click',
    },
  },
  {
    // 头像icon*
    eventKey: 9,
    eventName: 'avatar_icon',
    eventData: {
      event_type: 'click',
      page_url: '$page_url',
    },
  },
  {
    // 当前积分*
    eventKey: 10,
    eventName: 'points_qty',
    eventData: {
      event_type: 'click',
      page_url: '$page_url',
    },
  },
  {
    // 当前优惠券数量*
    eventKey: 11,
    eventName: 'coupon_qty',
    eventData: {
      event_type: 'click',
      page_url: '$page_url',
    },
  },
  {
    // 当前会员等级
    eventKey: 12,
    eventName: 'member_status',
  },
  {
    // 首页icon
    eventKey: 13,
    eventName: 'home_icon',
    eventData: {
      event_type: 'click',
    },
  },
  {
    // 最新活动运营位
    eventKey: 14,
    eventName: 'home_whatsnew',
    eventData: {
      event_type: 'click',
    },
  },
  {
    // 积分兑换运营位
    eventKey: 15,
    eventName: 'home_points',
    eventData: {
      event_type: 'click',
    },
  },
  {
    // 领取优惠券运营位
    eventKey: 16,
    eventName: 'home_coupons',
    eventData: {
      event_type: 'click',
    },
  },
  {
    // 首页分类tab
    eventKey: 17,
    eventName: 'home_tab',
  },
  {
    // 首页运营位查看更多
    eventKey: 18,
    eventName: 'more',
    eventData: {
      event_type: 'click',
      page_url: '$page_url',
    },
  },
  // 商户
  {
    // 搜索栏*
    eventKey: 19,
    eventName: 'search_column',
    eventData: {
      event_type: 'click',
      page_url: '$page_url',
    },
  },
  {
    // 商户列表排序按钮入口*
    eventKey: 20,
    eventName: 'order_entry',
    eventData: {
      event_type: 'click',
    },
  },
  {
    // 商户列表排序按钮入口*
    eventKey: 21,
    eventName: 'order_selection',
  },
  {
    // 商户分类按钮入口*
    eventKey: 22,
    eventName: 'shop_category_entry',
    eventData: {
      event_type: 'click',
    },
  },
  {
    // 商户分类选项*
    eventKey: 23,
    eventName: 'shop_category_selection',
  },
  {
    // 楼层按钮入口*
    eventKey: 24,
    eventName: 'floor_entry',
    eventData: {
      event_type: 'click',
    },
  },
  {
    // 楼层选择*
    eventKey: 25,
    eventName: 'floor_selection',
  },
  {
    // 搜索返回结果
    eventKey: 26,
    eventName: 'search_response',
  },
  {
    // 搜索结果*
    eventKey: 27,
    eventName: 'search_result',
    eventData: {
      event_type: 'click',
    },
  },
  {
    // 商户详情页_领取优惠*
    eventKey: 28,
    eventName: 'shop_detail_discount',
    eventData: {
      event_type: 'click',
      page_source: '$page_source',
    },
  },
  {
    // 商户详情页_查看更多优惠*
    eventKey: 29,
    eventName: 'shop_detail_more_discount',
    eventData: {
      event_type: 'click',
      page_source: '$page_source',
    },
  },
  {
    // 商户详情页_点赞*
    eventKey: 30,
    eventName: 'shop_detail_like',
    eventData: {
      event_type: 'click',
      page_source: '$page_source',
    },
  },
  {
    // 商户详情页_收藏*
    eventKey: 31,
    eventName: 'shop_detail_collect',
    eventData: {
      event_type: 'click',
      page_source: '$page_source',
    },
  },
  {
    // 礼品排序方式入口*
    eventKey: 32,
    eventName: 'ranking_entry',
    eventData: {
      event_type: 'click',
    },
  },
  {
    // 礼品排序方式入口*
    eventKey: 33,
    eventName: 'ranking_selection',
  },
  {
    // 可兑换按钮入口*
    eventKey: 34,
    eventName: 'qualified_button',
    eventData: {
      event_type: 'click',
    },
  },
  {
    // 礼品分类入口*
    eventKey: 35,
    eventName: 'gift_category_entry',
    eventData: {
      event_type: 'click',
    },
  },
  {
    // 礼品分类选项*
    eventKey: 36,
    eventName: 'gift_category_selection',
  },
  {
    // 积分排序入口*
    eventKey: 37,
    eventName: 'pts_order_entry',
    eventData: {
      event_type: 'click',
    },
  },
  {
    // 积分排序选项*
    eventKey: 38,
    eventName: 'pts_order_selection',
  },
  {
    // 立即积分兑换
    eventKey: 39,
    eventName: 'gift_redeemNow',
  },
  {
    // 确认积分兑换
    eventKey: 40,
    eventName: 'confirm_gift_redeem',
  },
  {
    // 积分兑换详情
    eventKey: 41,
    eventName: 'gift_redeem_detail',
  },
  {
    // 点击领取优惠券
    eventKey: 42,
    eventName: 'coupon_getNow',
  },
  {
    // 优惠券领取结果弹窗
    eventKey: 43,
    eventName: 'coupon_get_popout',
  },
  {
    // 拍照积分*
    eventKey: 44,
    eventName: 'photo_points',
    eventData: {
      event_type: 'click',
    },
  },
  {
    // 扫码积分*
    eventKey: 45,
    eventName: 'scan_photo',
    eventData: {
      event_type: 'click',
    },
  }, {
    // 提交结果
    eventKey: 46,
    eventName: 'submission_result',
  }, {
    // 继续积分
    eventKey: 47,
    eventName: 'one_more',
    eventData: {
      event_type: 'click',
    },
  }, {
    // 拍照申请记录按钮 *
    eventKey: 48,
    eventName: 'check_record',
    eventData: {
      event_type: 'click',
    },
  },{
    // 积分明细查询*
    eventKey: 49,
    eventName: 'points_itenary',
    eventData: {
      event_type: 'click',
      page_title:'$page_url',
    },
  },{
    // 自助积分指南 *
    eventKey: 50,
    eventName: 'points_instruction',
    eventData: {
      event_type: 'click',
    },
  },
  {
    // 升等级按钮 *
    eventKey: 51,
    eventName: 'my_upgrade',
    eventData: {
      event_type: 'click',
    },
  },
  {
    // 勋章按钮 *
    eventKey: 52,
    eventName: 'my_medal',
    eventData: {
      event_type: 'click',
    },
  },
  {
    // 完善个人信息banner *
    eventKey: 53,
    eventName: 'my_ppinfo_banner',
    eventData: {
      event_type: 'click',
    },
  },
  {
    // 个人中心列表 *
    eventKey: 54,
    eventName: 'my_personal',
    eventData: {
      event_type: 'click',
    },
  },{
    // 商户详情页_分享*
    eventKey: 55,
    eventName: 'shop_detail_share',
    eventData: {
      event_type: 'click',
      page_source: '$page_source',
    },
  },{
    // 活动详情页_立即参与*
    eventKey: 56,
    eventName: 'event_detail_join',
    eventData: {
      event_type: 'click',
      page_source: '$page_source',
    },
  },
  {
    // 活动详情页_立即参与*
    eventKey: 57,
    eventName: 'event_detail_share',
    eventData: {
      event_type: 'click',
      page_source: '$page_source',
    },
   }, 
   {
    // new轮播图
    eventKey: 58,
    eventName: 'rotation_banner_new',
    eventData: {
      event_type: 'click',
    },
  }, {
    // new头像icon
    eventKey: 59,
    eventName: 'avatar_icon_new',
    eventData: {
      event_type: 'click',
      page_url:'wsk_user/center',
    },
  },{
    // new当前积分事
    eventKey: 60,
    eventName: 'points_qty_new',
    eventData: {
      event_type: 'click',
      page_url:'wsk_user/Point/List',
    },
  },
  {
    // new当前优惠券数量
    eventKey: 61,
    eventName: 'coupon_qty_new',
    eventData: {
      event_type: 'click',
      page_url:'wsk_coupon/',
    },
  },
  {
    // new当前优惠券数量
    eventKey: 62,
    eventName: 'member_status_new',
    eventData: {
      event_type: 'click',
      page_url:'wsk_custom/xtd/rights',
    },
  },
  {
    // 首页促活入口
    eventKey: 63,
    eventName: 'home_active',
    eventData: {
      event_type: 'click',
    },
  },{
    // 查看更多
    eventKey: 64,
    eventName: 'more',
    eventData: {
      event_type: 'click',
    },
  },{
    // 直播入口
    eventKey: 65,
    eventName: 'live_icon',
    eventData: {
      event_type: 'click',
    },
  },{
    // 电商入口
    eventKey: 66,
    eventName: 'sell_icon',
    eventData: {
      event_type: 'click',
    },
  },{
    // go入口
    eventKey: 67,
    eventName: 'go_icon',
    eventData: {
      event_type: 'click',
    },
  },{
    // 秒杀入口
    eventKey: 68,
    eventName: 'seckill_icon',
    eventData: {
      event_type: 'click',
    },
  },{
    // 店铺入口
    eventKey: 69,
    eventName: 'shop_icon',
    eventData: {
      event_type: 'click',
    },
  },{
    // 店铺团活惠入口
    eventKey: 70,
    eventName: 'shop_promotion_icon',
    eventData: {
      event_type: 'click',
    },
  },{
    // 悬浮
    eventKey:71,
    eventName:'entrance_icon',
    eventData: {
      event_type: 'click',
    },
  },
  {
    // 悬浮
    eventKey:72,
    eventName:'greenEnergyValueDetailClick',
    eventData: {
      event_type: 'click',
    },
  },
]
// 根据URl匹配名称
var routeUrl=[
  {
    // 我的订单
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/myordertype',
    path: '/custom/user/myordertype/index',
    name:'我的订单',
    
  },
  {
    // 账户设置
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/info',
    path: '/custom/user/info/index',
    name:'个人信息',
  },
  {
    // 会员权益处理
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/rights$',
    path: '/custom/user/rights/index',
    name:'会员权益',
  },  {
    // 积分查询
    'rule': 'mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list$',
    'path': '/views/user/point/list/index',
    'name': '积分明细',
  },{
    // 收藏店铺
    'rule': 'mallcoo.cn\\/a\\/home\\/\\d*\\/Shop\\/FavouriteList',
    'path': '/views/home/Shop/FavouriteList',
    'name': '我的收藏',
  },{
    // 收藏店铺
    'rule': 'mallcoo.cn\\/a\\/home\\/\\d*\\/Shop\\/FavouriteList',
    'path': '/views/home/Shop/FavouriteList',
    'name': '我的收藏',
  },{
    // 服务列表
    rule: 'mallcoo.cn\\/a\\/content\\/\\d*\\/service\\/list',
    path: '/custom/content/service/list/index',
    name: '商场服务',
  },
  {
    // 我是业主
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/OwnerValidate',
    name:'我是业主',
  },
  {
    // 意见反馈
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/feedbackentry',
    path: '/custom/user/feedbackentry/index',
    name:'意见反馈',
  },
  {
    // 会员权益暂时处理
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/right\\/privilege',
    path: '/custom/user/rights/index',
    name:'会员特权',
  },
]
// 默认参数
const eventParaConfig={
  $page_url: 'visit.mrk',
  $page_source: 'visit.pmrk',
}
module.exports = {
  getEventConfigByKey: function (key) {
    return eventConfig.filter(function (item) {
      return item.eventKey == key
    })
  },
  getEventConfigByName:function (name){
    return eventConfig.filter(function (item) {
      return item.eventName == name
    })
  },
  getCommonDataBykey: function (commonData, key) {
    var value = commonData
    var paraName=eventParaConfig[key]
    if (paraName) {
      var paraNames = paraName.split('.')
      paraNames.forEach(item => {
        if (!value) {
          return ''
        }
        value = value[item]
      })
    }
    return value
  },
  getRouteName:function (url){
    console.log('查询链接：',url)
    if(!url){

      return ''
    }
    for (var i = 0; i < routeUrl.length; i++) {
      let catchRule = url && new RegExp(routeUrl[i].rule, 'i').exec(url)
      if(catchRule)
      {
         return routeUrl[i].name
      }
    }
    return ''
  },
}
