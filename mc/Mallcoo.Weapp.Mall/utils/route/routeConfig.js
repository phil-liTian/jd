/**
 * 配置字段说明
 * rule: 对应web路径地址正则匹配规则
 * shortRule: 对应短路径地址正则匹配规则
 * path: 小程序页面路由地址
 * auth: 页面访问是否需要授权登录
 * meta: { // 埋点相关配置
 *  hasRef: true // 是否有关联，该页面如果类似活动、优惠、团购这种需要明确采集其具体哪一个活动/哪一个优惠的需要配置该字段
 *  businessSrc: 3 // 业务来源ID，具体枚举值参考https://joyspace.jd.com/sheets/0PdsQDmB1V5btmj8lMCc
 *  businessSrcKey: 'tid' // 一般和hasRef一起使用，hasRef标记了该页面需要明确具体哪一个，businessSrcKey则告诉底层逻辑取该页面路由参数中的哪一个参数
 * }
 */
const shop = require('./shop')
const storedCard = require('./storedCard')
const incentive = require('./incentive')
const assistant = require('./assistant')
module.exports = {
  custom: [],
  shopping: [
    {
      //积分商场首页
      //积分商场首页支持匹配https://m./a/shopping/10008?__r=310
      rule: '((/a\\/shopping\\/\\d*$)|(/a\\/shopping\\/\\d*\\?)|(/a\\/shopping\\/\\d*\\/home))',
      path: '/views/shopping/home/index',
      meta: {
        businessSrc: 3,
      },
    },
    {
      //电商首页（旧）
      rule: '/a\\/shopping\\/\\d*\\/index',
      path: '/views/shopping/index/index',
      meta: {
        businessSrc: 3,
      },
    },
    {
      //商品详情
      rule: '/a\\/shopping\\/\\d*\\/product\\/detail',
      shortRule: '\\d*\\/shpg\\/det',
      path: '/views/shopping/product/detail/detail',
      meta: {
        hasRef: true,
        businessSrc: 3,
        businessSrcKey: 'id',
      },
    },
    {
      //购物车
      rule: '/a\\/shopping\\/\\d*\\/user\\/shoppingcart',
      path: '/views/shopping/user/shoppingcart/index',
      auth: true,
      meta: {
        businessSrc: 3,
      },
    },
    {
      //分类列表
      rule: '/a\\/shopping\\/\\d*\\/product\\/categorylist',
      path: '/views/shopping/product/categorylist/index',
      meta: {
        businessSrc: 3,
      },
    },
    {
      //二级分类
      rule: '/a\\/shopping\\/\\d*\\/product\\/list',
      path: '/views/shopping/product/list/list',
      meta: {
        businessSrc: 3,
      },
    },
    {
      //聚合分类商品列表
      rule: '/a\\/shopping\\/\\d*\\/chosen\\/list',
      path: '/views/shopping/chosen/list/list',
      meta: {
        businessSrc: 3,
      },
    },
    {
      //订单确认页面
      rule: '/a\\/shopping\\/\\d*\\/order\\/confirm',
      path: '/views/shopping/order/confirm/index',
      auth: true,
      meta: {
        businessSrc: 3,
      },
    },
    {
      //订单列表
      rule: '/a\\/shopping\\/\\d*\\/order\\/list',
      path: '/views/shopping/order/list/index',
      auth: true,
      meta: {
        businessSrc: 3,
      },
    },
    {
      //订单详情
      rule: '/a\\/shopping\\/\\d*\\/order\\/detail',
      path: '/views/shopping/order/detail/index',
      auth: true,
      meta: {
        businessSrc: 3,
      },
    },
    {
      //支付结果页面
      rule: '/a\\/shopping\\/\\d*\\/order\\/payresult',
      path: '/views/shopping/order/payresult/result',
      auth: true,
      meta: {
        businessSrc: 3,
      },
    },
    {
      //申请售后退款
      rule: '/a\\/shopping\\/\\d*\\/order\\/applyrefund\\?',
      path: '/views/shopping/order/applyrefund/index',
      auth: true,
      meta: {
        businessSrc: 3,
      },
    },
    {
      //退款详情
      rule: '/a\\/shopping\\/\\d*\\/order\\/applyrefunddetail\\?',
      path: '/views/shopping/order/applyrefunddetail/index',
      auth: true,
      meta: {
        businessSrc: 3,
      },
    },
    {
      //搜索结果页面
      rule: '/a\\/shopping\\/\\d*\\/searchresult\\/list\\?',
      path: '/views/shopping/searchresult/list',
      meta: {
        businessSrc: 3,
      },
    },
    {
      //收货地址管理
      rule: '/a\\/shopping\\/\\d*\\/user\\/useraddresslist',
      path: '/views/shopping/address/manage/index',
      auth: true,
      meta: {
        businessSrc: 3,
      },
    },
    {
      //新增收货地址
      rule: '/a\\/shopping\\/\\d*\\/user\\/useraddress\\?',
      path: '/views/shopping/address/add/index',
      auth: true,
      meta: {
        businessSrc: 3,
      },
    },
    {
      //物流页面
      rule: '/a\\/shopping\\/\\d*\\/Express\\/ExpressList\\?',
      path: '/views/shopping/order/logistics/index',
      auth: true,
      meta: {
        businessSrc: 3,
      },
    },
    {
      //商户列表地址
      rule: '/a\\/shopping\\/\\d*\\/product\\/shoplist',
      path: '/views/shopping/product/shoplist/list',
      meta: {
        businessSrc: 3,
      },
    },
    {
      //商品评论列表
      rule: '/a\\/shopping\\/\\d*\\/product\\/commentlist',
      path: '/views/shopping/product/commentlist/index',
      auth: true,
      meta: {
        businessSrc: 3,
      },
    },
    {
      //商品添加评论
      rule: '/a\\/shopping\\/\\d*\\/product\\/commentadd',
      path: '/views/shopping/product/commentadd/index',
      auth: true,
      meta: {
        businessSrc: 3,
      },
    },
    {
      //搜索页面
      rule: '/a\\/shopping\\/\\d*\\/product\\/search',
      path: '/views/shopping/product/search/index',
      meta: {
        businessSrc: 3,
      },
    },
    {
      //秒杀聚合页
      rule: '/a\\/shopping\\/\\d*\\/seckill\\/aggregation',
      path: '/views/shopping/strike/grouplist/index',
      meta: {
        businessSrc: 3,
      },
    },
    {
      //秒杀活动详情页
      rule: '/a\\/shopping\\/\\d*\\/seckill\\/activity',
      path: '/views/shopping/strike/shoplist/index',
      meta: {
        businessSrc: 3,
      },
    },
    {
      //拼团聚合页
      rule: '/a\\/shopping\\/\\d*\\/pintuan\\/aggregation',
      path: '/views/shopping/pinTuan/pinTuanActiveList/pinTuanActiveList',
      meta: {
        businessSrc: 3,
      },
    },
    {
      //拼团活动详情页
      rule: '/a\\/shopping\\/\\d*\\/pintuan\\/activity',
      path: '/views/shopping/pinTuan/pinTuanProductList/pinTuanProductList',
      meta: {
        businessSrc: 3,
      },
    },
    {
      //用户分销活动分类列表页
      rule: '/a\\/shopping\\/\\d*\\/userDistribution\\/list',
      path: '/views/shopping/pinTuan/pinTuanActiveList/pinTuanActiveList',
      meta: {
        businessSrc: 3,
      },
    },
    {
      //用户分销活动活动分类详情页
      rule: '/a\\/shopping\\/\\d*\\/userDistribution\\/activity',
      path: '/views/shopping/pinTuan/pinTuanProductList/pinTuanProductList',
      meta: {
        businessSrc: 3,
      },
    },
    {
      //用户分销收益
      rule: '/a\\/shopping\\/\\d*\\/user\\/disIncome',
      path: '/views/shopping/user/disIncome/disIncome',
      auth: true,
      meta: {
        businessSrc: 3,
      },
    },
    {
      //电子发票详情
      rule: '/a\\/shopping\\/\\d*\\/invoicedetail',
      path: '/views/shopping/invoicedetail/invoicedetail',
      meta: {
        businessSrc: 3,
      },
    },
    {
      //享库存
      rule: '/a\\/shopping\\/\\d*\\/shareproductlist',
      path: '/views/shopping/shareproductlist/list',
      meta: {
        businessSrc: 3,
      },
    },
    {
      //商户资质
      rule: '/a\\/shopping\\/\\d*\\/shopqulification',
      path: '/views/shopping/shopqulification/index',
      meta: {
        businessSrc: 3,
      },
    },
  ],
  payvip: [
    {
      //付费会员新版首页
      rule: '((/a\\/vip\\/\\d*$)|(/a\\/vip\\/\\d*\\?))',
      path: '/views/payvip/home/index',
      auth: true,
      meta: {
        businessSrc: 18,
      },
    },
    {
      //付费会员首页
      rule: '/a\\/vip\\/\\d*\\/home',
      path: '/views/payvip/index/index',
      auth: true,
      meta: {
        businessSrc: 18,
      },
    },
    {
      //兑换码
      rule: '/a\\/vip\\/\\d*\\/redeemcode',
      path: '/views/payvip/redeemcode/index',
      auth: true,
      meta: {
        businessSrc: 18,
      },
    },
    {
      //购买 续费
      rule: '/a\\/vip\\/\\d*\\/order\\/confirm',
      path: '/views/payvip/order/index',
      auth: true,
      meta: {
        businessSrc: 18,
      },
    },
    {
      //支付结果页面
      rule: '/a\\/vip\\/\\d*\\/order\\/payresult',
      path: '/views/payvip/payresult/result',
      meta: {
        businessSrc: 18,
      },
    },
    {
      //权益记录
      rule: '/a\\/vip\\/\\d*\\/privilege\\/recordlist',
      path: '/views/payvip/privilegerecordlist/index',
      auth: true,
      meta: {
        businessSrc: 18,
      },
    },
    {
      //权益详情
      rule: '/a\\/vip\\/\\d*\\/privilege\\/detail',
      path: '/views/payvip/privilegedetail/index',
      auth: true,
      meta: {
        businessSrc: 18,
      },
    },
  ],
  invoicecenter: [
    {
      //发票中心 申请发票
      rule: '/a\\/invoicecenter\\/\\d*\\/invoice\\/apply\\?',
      path: '/views/invoicecenter/apply/index',
      meta: {
        businessSrc: 32,
      },
    },
    {
      //申请发票成功
      rule: '/a\\/invoicecenter\\/\\d*\\/invoice\\/applysuccess\\?',
      path: '/views/invoicecenter/applysuccess/index',
      meta: {
        businessSrc: 32,
      },
    },
    {
      //申请发票失败
      rule: '/a\\/invoicecenter\\/\\d*\\/invoice\\/applyerror\\?',
      path: '/views/invoicecenter/applyerror/index',
      meta: {
        businessSrc: 32,
      },
    },
    {
      //发票列表
      rule: '/a\\/invoicecenter\\/\\d*\\/invoice\\/list',
      path: '/views/invoicecenter/list/index',
      // "auth": true,
      meta: {
        businessSrc: 32,
      },
    },
    {
      //申请发票详情
      rule: '/a\\/invoicecenter\\/\\d*\\/invoice\\/detail',
      path: '/views/invoicecenter/detail/index',
      // "auth": true,
      meta: {
        businessSrc: 32,
      },
    },
  ],

  home: [
    {
      //首页
      rule: '(/a/home/\\d*/?$)|(/a/home/\\d*/?\\?)',
      path: '/views/home/index/index',
      auth: false,
      meta: {
        showPopJifen: 1,
        businessSrc: 15,
      },
    },
    {
      //商场简介
      rule: '/a\\/home\\/\\d*\\/mall\\/introduction',
      path: '/views/home/mall/introduction/index',
      auth: false,
      meta: {
        businessSrc: 16,
      },
    },
    {
      //关于
      rule: '/a\\/home\\/\\d*\\/mall\\/about',
      path: '/views/home/mall/about/index',
      auth: false,
      meta: {
        businessSrc: 16,
      },
    },
    {
      //收藏店铺
      rule: '/a\\/home\\/\\d*\\/Shop\\/FavouriteList',
      path: '/views/home/Shop/FavouriteList',
      auth: true,
      meta: {
        businessSrc: 34,
      },
    },
    {
      //商场选择
      rule: '/a\\/home\\/\\d*\\/chooseMall\\/index',
      path: '/views/home/chooseMall/index',
      meta: {
        businessSrc: 15,
      },
    },
  ],

  content: [
    {
      //服务列表新版本
      rule: '((/a\\/content\\/\\d*\\/service\\/index)|(/a\\/content\\/\\d*\\/service\\/list))',
      path: '/views/content/service/index/index',
      meta: {
        businessSrc: 15,
      },
    },
    {
      //服务详情
      rule: '/a\\/content\\/\\d*\\/service\\/detail',
      path: '/views/content/service/detail/index',
      meta: {
        businessSrc: 15,
      },
    }, //邀请首页
    {
      rule: '/a\\/custom\\/\\d*\\/invite\\/index',
      path: '/views/content/invitereward/index/index',
      auth: true,
      meta: {
        businessSrc: 23,
      },
    }, //邀请记录
    {
      rule: '/a\\/custom\\/\\d*\\/invite\\/record',
      path: '/views/content/invitereward/inviterecord/index',
      auth: true,
      meta: {
        businessSrc: 23,
      },
    },
    {
      //邀请奖励
      rule: '/a\\/custom\\/\\d*\\/invite\\/reward',
      path: '/views/content/invitereward/rewardlist/index',
      auth: true,
      meta: {
        businessSrc: 23,
      },
    },
    {
      //邀请海报
      rule: '/a\\/custom\\/\\d*\\/invite\\/poster',
      shortRule: '\\d*\\/ivt\\/pst',
      path: '/views/content/invitereward/poster/index',
      meta: {
        businessSrc: 23,
      },
    },
    {
      //物品租借首页
      rule: '/a\\/custom\\/\\d*\\/Lease\\/Index',
      path: '/views/content/rent/index/index',
      meta: {
        businessSrc: 24,
      },
    },
    {
      //物品租借协议
      rule: '/a\\/custom\\/\\d*\\/Lease\\/Agreement',
      path: '/views/content/rent/agreement/agreement',
      meta: {
        businessSrc: 24,
      },
    },
    {
      //物品租借列表
      rule: '/a\\/custom\\/\\d*\\/Lease\\/LeaseItemsList',
      path: '/views/content/rent/lease/index',
      meta: {
        businessSrc: 24,
      },
    },
    {
      //物品租借订单
      rule: '/a\\/custom\\/\\d*\\/Lease\\/LeaseOrdersList',
      path: '/views/content/rent/leaseOrderList/index',
      meta: {
        businessSrc: 24,
      },
    },
    {
      //支付结果
      rule: '/a\\/custom\\/\\d*\\/Lease\\/PayResult',
      path: '/views/content/rent/payresult/index',
      meta: {
        businessSrc: 24,
      },
    },
    {
      //预约结果  0押金
      rule: '/a\\/custom\\/\\d*\\/Lease\\/ReserveResult',
      path: '/views/content/rent/ReserveResult/index',
      meta: {
        businessSrc: 24,
      },
    },
    {
      //归还时 支付结果
      rule: '/a\\/custom\\/\\d*\\/Lease\\/wxPaymentResult',
      path: '/views/content/rent/PaymentResult/index',
      meta: {
        businessSrc: 24,
      },
    },
    {
      //归还时 支付选择
      rule: '/a\\/custom\\/\\d*\\/Lease\\/payment',
      path: '/views/content/rent/payment/index',
      auth: true,
      meta: {
        businessSrc: 24,
      },
    },
  ],
  user: [
    {
      //用户中心
      rule: '/a\\/user\\/\\d*\\/center',
      path: '/views/user/center/center',
      auth: false,
      meta: {
        showPopJifen: 2,
        businessSrc: 16,
      },
    },
    {
      //签到奖品列表
      rule: '/a\\/user\\/\\d*\\/checkin\\/list',
      path: '/views/user/checkin/list/index',
      auth: true,
      meta: {
        businessSrc: 10,
      },
    },
    {
      //签到规则
      rule: '/a\\/user\\/\\d*\\/checkin\\/rule',
      path: '/views/user/checkin/rule/index',
      auth: false,
      meta: {
        businessSrc: 10,
      },
    },
    {
      //签到详情/首页
      rule: '/a\\/user\\/\\d*\\/checkin\\/detail',
      path: '/views/user/checkin/index/index',
      auth: false,
      meta: {
        businessSrc: 10,
      },
    },
    {
      //登录
      rule: '/a\\/user\\/\\d*\\/Login',
      path: '/pages/identity/identity',
      meta: {
        businessSrc: 99999,
      },
    },
    {
      //oauth
      rule: '/a\\/user\\/\\d*\\/oauth',
      path: '/pages/oauth/oauth',
      meta: {
        businessSrc: 99999,
      },
    },
    {
      //pluginOauth
      rule: '/a\\/user\\/\\d*\\/pluginOauth',
      path: '/views/oauth/pluginOauth',
      meta: {
        businessSrc: 99999,
      },
    },
    {
      //拍照积分一体机(ALPHA)登录
      rule: '/a\\/user\\/\\d*\\/aim\\/login',
      path: '/pages/aim/login',
      meta: {
        businessSrc: 29,
      },
    },
    {
      //用户注册协议
      rule: '/a\\/user\\/\\d*\\/Register\\?#p=agreement',
      path: '/views/identity/agreement/agreement',
      meta: {
        businessSrc: 99999,
      },
    },
    {
      //注册
      rule: '/a\\/user\\/\\d*\\/Register',
      path: '/pages/identity/identity',
      meta: {
        businessSrc: 99999,
      },
    },
    {
      //绑定手机号码
      rule: '/a\\/user\\/\\d*\\/bindmobile',
      path: '/views/user/user/bindmobile/bindmobile',
      auth: true,
      meta: {
        businessSrc: 16,
      },
    },
    {
      //切换账号
      rule: '/a\\/user\\/\\d*\\/changeaccount',
      path: '/views/user/user/changeaccount/changeaccount',
      auth: true,
      meta: {
        businessSrc: 16,
      },
    },
    {
      //开卡——index
      rule: '/a\\/user\\/\\d*\\/obc',
      path: '/views/user/obc/index/index',
      meta: {
        businessSrc: 99999,
      },
    },
    {
      //开卡——换绑
      rule: '/a\\/user\\/\\d*\\/changecard',
      path: '/views/user/obc/index/index',
      meta: {
        businessSrc: 99999,
      },
    },
    {
      //开卡、绑卡成功页
      rule: '/a\\/user\\/\\d*\\/success',
      path: '/views/user/obc/success/success',
      meta: {
        businessSrc: 99999,
      },
    },
    {
      //开卡、绑卡成功页
      rule: '/a\\/custom\\/\\d*\\/obcsuccess',
      path: '/views/user/obc/success/success',
      meta: {
        businessSrc: 99999,
      },
    },
    {
      //开卡、绑卡成功页
      rule: '/a\\/custom\\/\\d*\\/chooseCardsuccess',
      path: '/views/user/obc/success/success',
      meta: {
        businessSrc: 99999,
      },
    },
    {
      //AI小票识别
      rule: '((/a\\/user\\/\\d*\\/selfintegralidentify$)|(/a\\/user\\/\\d*\\/selfintegralidentify\\?))',
      path: '/views/user/selfintegralidentify/index',
      auth: true,
      meta: {
        businessSrc: 19,
      },
    },
    {
      //AI小票识别信息提交
      rule: '((/a\\/user\\/\\d*\\/selfintegralup$)|(/a\\/user\\/\\d*\\/selfintegralup\\?))',
      path: '/views/user/selfintegralup/index',
      auth: true,
      meta: {
        businessSrc: 19,
      },
    },
    {
      //自助积分指南
      rule: '((/a\\/user\\/\\d*\\/selfintegralguide$)|(/a\\/user\\/\\d*\\/selfintegralguide\\?))',
      path: '/views/user/selfintegralguide/index',
      auth: true,
      meta: {
        businessSrc: 19,
      },
    },
    {
      //自助积分提交结果
      rule: '/a\\/user\\/\\d*\\/selfIntegralok\\?',
      path: '/views/user/selfintegralok/index',
      auth: true,
      meta: {
        businessSrc: 19,
      },
    },
    {
      //自助积分
      rule: '((/a\\/user\\/\\d*\\/selfintegral$)|(/a\\/user\\/\\d*\\/selfintegral\\?))',
      path: '/views/user/selfintegral/index',
      auth: true,
      meta: {
        businessSrc: 19,
      },
    },
    {
      //积分查询
      rule: '((/a\\/user\\/\\d*\\/point\\/list$)|(/a\\/user\\/\\d*\\/point\\/list\\?))',
      path: '/views/user/point/list/index',
      auth: true,
      meta: {
        businessSrc: 16,
      },
    },
    {
      //积分详情
      rule: '/a\\/user\\/\\d*\\/point\\/listDetails',
      path: '/views/user/point/details/index',
      auth: true,
      meta: {
        businessSrc: 16,
      },
    },
    {
      //积分领取（扫码积分）
      rule: '((/a\\/p\\/)|(/a\\/p1))',
      path: '/views/user/pointobtain/index',
      auth: true,
      meta: {
        businessSrc: 20,
      },
    },
    {
      //积分领取（老版）
      rule: 'api./qr\\/',
      path: '/views/user/pointobtain/index',
      auth: true,
      meta: {
        businessSrc: 20,
      },
    },
    {
      //自助积分提交表单填写
      rule: '/a\\/user\\/\\d*\\/userinfosubmit',
      path: '/views/user/userinfosubmit/index',
      auth: true,
      meta: {
        businessSrc: 19,
      },
    },
    {
      //自助积分提交结果详情页
      rule: '/a\\/user\\/\\d*\\/applyrecorddetals',
      path: '/views/user/applyrecorddetals/index',
      auth: true,
      meta: {
        businessSrc: 19,
      },
    },
    {
      //自助积分提交结果
      rule: '/a\\/user\\/\\d*\\/applyrecord',
      path: '/views/user/applyrecord/index',
      auth: true,
      meta: {
        businessSrc: 19,
      },
    },
    {
      //账户设置
      rule: '/a\\/user\\/\\d*\\/info',
      path: '/views/user/info/index',
      auth: true,
      meta: {
        businessSrc: 16,
      },
    },
    {
      //修改昵称
      rule: '/a\\/user\\/\\d*\\/nickname',
      path: '/views/user/nickname/index',
      auth: true,
      meta: {
        businessSrc: 16,
      },
    },
    // {
    //   //修改手机号
    //   "rule": "/a\\/user\\/\\d*\\/changemobile",
    //   "path": "/views/user/changemobile/index",
    //   "auth": true
    // },
    {
      //完善用户资料
      rule: '/a\\/user\\/\\d*\\/cardinfo',
      path: '/views/user/cardinfo/index',
      auth: true,
      meta: {
        businessSrc: 16,
      },
    },
    {
      //修改登录密码
      rule: '/a\\/user\\/\\d*\\/password\\?',
      path: '/views/user/password/index',
      auth: true,
      meta: {
        businessSrc: 16,
      },
    },
    {
      //手机号修改登录密码
      rule: '((/a\\/user\\/\\d*\\/passwordrest$)|(/a\\/user\\/\\d*\\/passwordrest\\?))',
      path: '/views/user/passwordrest/index',
      auth: true,
      meta: {
        businessSrc: 16,
      },
    },
    {
      //个人资料导出
      rule: '/v\\/user\\/dataexport\\/index',
      path: '/views/user/dataexport/index',
      auth: true,
      meta: {
        businessSrc: 16,
      },
    },
    {
      //更换手机号
      rule: '/a\\/user\\/\\d*\\/changemobile',
      path: '/views/user/changemobile/index',
      auth: true,
      meta: {
        businessSrc: 16,
      },
    },
    {
      //消息中心
      rule: '/a\\/user\\/\\d*\\/Notice\\/Settings',
      path: '/views/user/message/settings/index',
      auth: true,
      meta: {
        businessSrc: 16,
      },
    },
    {
      //消息中心
      rule: '/a\\/user\\/\\d*\\/Notice\\/List',
      path: '/views/user/message/index/index',
      auth: true,
      meta: {
        businessSrc: 16,
      },
    },
    {
      //定制通用积分领取
      rule: '/a\\/custom\\/\\d*\\/point\\/index',
      path: '/views/user/point/index/index',
      auth: true,
      meta: {
        businessSrc: 20,
      },
    },
    {
      //会员权益2.0
      rule: '/a\\/user\\/\\d*\\/Right\\/Privilege',
      path: '/views/user/right/privilege/index/index',
      auth: true,
      meta: {
        businessSrc: 16,
      },
    },
    {
      //权益详情2.0
      rule: '/a\\/user\\/\\d*\\/Rightdetail\\/PrivilegeDetail',
      path: '/views/user/right/privilege/detail/detail',
      auth: true,
      meta: {
        businessSrc: 16,
      },
    },
    {
      //升降级攻略2.0
      rule: '/a\\/user\\/\\d*\\/right\\/raiders',
      path: '/views/user/right/raiders/index',
      auth: true,
      meta: {
        businessSrc: 16,
      },
    },
    {
      //勋章任务中心
      rule: '/a\\/medal\\/\\d*\\/MissionList',
      path: '/views/user/medal/center/index',
      auth: true,
      meta: {
        businessSrc: 28,
      },
    },
    {
      //勋章墙
      rule: '/a\\/medal\\/\\d*\\/MedalList',
      path: '/views/user/medal/wall/index',
      auth: true,
      meta: {
        businessSrc: 28,
      },
    },
    {
      //勋章详情
      rule: '/a\\/medal\\/\\d*\\/MedalDetail',
      path: '/views/user/medal/detail/index',
      auth: true,
      meta: {
        businessSrc: 28,
      },
    },
    {
      //勋章黑名单
      rule: '/a\\/medal\\/\\d*\\/IsBlack',
      path: '/views/user/medal/blacklist/index',
      auth: true,
      meta: {
        businessSrc: 28,
      },
    },
    {
      //意见反馈
      rule: '/a\\/home\\/\\d*\\/Feedback\\/List',
      path: '/views/user/Feedback/List',
      auth: true,
      meta: {
        businessSrc: 9,
      },
    },
  ],
  gift: [
    {
      //礼品列表
      rule: '((/a\\/gift\\/\\d*(|\\/list)$)|(/a\\/gift\\/\\d*(|\\/list)\\?))',
      path: '/views/gift/index/index',
      meta: {
        businessSrc: 2,
      },
    },
    {
      //礼品详情
      rule: '/a\\/gift\\/\\d*\\/detail',
      shortRule: '\\d*\\/gift\\/det',
      path: '/views/gift/detail/detail',
      meta: {
        hasRef: true,
        businessSrc: 2,
        businessSrcKey: 'gid',
      },
    },
    {
      //确认订单页
      rule: '/a\\/gift\\/\\d*\\/Exchange',
      path: '/views/gift/confirm/confirm',
      auth: true,
      meta: {
        businessSrc: 2,
      },
    },
    {
      //兑换记录详情页
      rule: '/a\\/gift\\/\\d*\\/recorddetail',
      path: '/views/gift/order/detail',
      auth: true,
      meta: {
        businessSrc: 2,
      },
    },
    {
      //兑换记录
      rule: '/a\\/gift\\/\\d*\\/record',
      path: '/views/gift/order/list',
      auth: true,
      meta: {
        businessSrc: 2,
      },
    },
    {
      //收货地址
      rule: '/a\\/user\\/\\d*\\/ShippingAddressSelect',
      path: '/views/gift/address/addindex',
      auth: true,
      meta: {
        businessSrc: 2,
      },
    },
    {
      //管理地址
      rule: '/a\\/user\\/\\d*\\/ShippingAddressList',
      path: '/views/gift/address/manageindex',
      auth: true,
      meta: {
        businessSrc: 2,
      },
    },
    {
      //填写地址
      rule: '/a\\/user\\/\\d*\\/ShippingAddressSubmit',
      path: '/views/gift/address/fillindex',
      auth: true,
      meta: {
        businessSrc: 2,
      },
    },
    {
      //成功页
      rule: '/a\\/gift\\/\\d*\\/result',
      path: '/views/gift/payresult/result',
      auth: true,
      meta: {
        businessSrc: 2,
      },
    },
    {
      //兑换码有礼
      rule: '/a\\/gift\\/\\d*\\/RedeemCode\\/index',
      path: '/views/gift/redeemcode/index',
      meta: {
        businessSrc: 2,
      },
    },
    {
      //兑换码兑换记录
      rule: '/a\\/gift\\/\\d*\\/RedeemCode\\/list',
      path: '/views/gift/redeemcode/list',
      meta: {
        businessSrc: 2,
      },
    },
    {
      //积分换礼申请退款
      rule: '/a\\/gift\\/\\d*\\/refund\\/apply',
      path: '/views/gift/refund/apply/index',
      meta: {
        businessSrc: 2,
      },
    },
    {
      //积分换礼退款详情
      rule: '/a\\/gift\\/\\d*\\/refund\\/detail',
      path: '/views/gift/refund/detail/index',
      meta: {
        businessSrc: 2,
      },
    },
    {
      //礼品单列表
      rule: '/a\\/gift\\/\\d*\\/giftlist\\/index',
      path: '/views/gift/giftlist/index',
      meta: {
        businessSrc: 2,
      },
    },
  ],
  activity: [
    {
      //活动列表
      rule: '/a\\/hui\\/\\d*\\/promotion\\/list.*(\\?|&)t=1',
      path: '/views/activity/list/index',
      meta: {
        businessSrc: 7,
      },
    },
    {
      //活动详情
      rule: '/a\\/hui\\/\\d*\\/activity\\/detailV2',
      path: '/views/activity/detail/detail',
      meta: {
        hasRef: true,
        businessSrc: 7,
        businessSrcKey: 'id',
      },
    },
    {
      //场次选择
      rule: '/a\\/hui\\/\\d*\\/activity\\/DateChoice',
      path: '/views/activity/join/join',
      auth: true,
      meta: {
        businessSrc: 7,
      },
    },
    {
      //报名信息填写
      rule: '/a\\/hui\\/\\d*\\/activity\\/signupV2',
      path: '/views/activity/joininfor/index',
      auth: true,
      meta: {
        businessSrc: 7,
      },
    },
    {
      //确认信息
      rule: '/a\\/hui\\/\\d*\\/activity\\/InfoConfirm',
      path: '/views/activity/joininfor/infoconfirm',
      auth: true,
      meta: {
        businessSrc: 7,
      },
    },
    {
      //报名结果
      rule: '/a\\/hui\\/\\d*\\/activity\\/SignUpResult',
      path: '/views/activity/joininfor/infoend',
      auth: true,
      meta: {
        businessSrc: 7,
      },
    },
    {
      //报名记录
      rule: '/a\\/hui\\/\\d*\\/activity\\/SignUpRecord',
      path: '/views/activity/record/index',
      auth: true,
      meta: {
        businessSrc: 7,
      },
    },
    {
      //我的活动
      rule: '/a\\/hui\\/\\d*\\/activity\\/myactivity',
      path: '/views/activity/record/index',
      auth: true,
      meta: {
        businessSrc: 7,
      },
    },
    {
      //活动详情
      rule: '/a\\/hui\\/\\d*\\/activity\\/SignUpDetail',
      path: '/views/activity/record/detail',
      auth: true,
      meta: {
        hasRef: true,
        businessSrc: 7,
        businessSrcKey: 'id',
      },
    },
    {
      //支付结果
      rule: '/a\\/hui\\/\\d*\\/activity\\/payresult',
      path: '/views/activity/record/result',
      auth: true,
      meta: {
        businessSrc: 7,
      },
    },
    {
      //开发票
      rule: '/a\\/hui\\/\\d*\\/activity\\/invoice',
      path: '/views/activity/record/invoice',
      auth: true,
      meta: {
        businessSrc: 7,
      },
    },
    {
      //活动聚合
      rule: '/a\\/hui\\/\\d*\\/activity\\/polymerize',
      path: '/views/activity/polymerize/index',
      meta: {
        businessSrc: 7,
      },
    },
  ],
  payment: [
    {
      //支付明细页
      rule: '/a\\/pay\\/\\d*\\/Pay\\/PayOrder',
      path: '/views/payment/index/detail',
      meta: {
        businessSrc: 16,
      },
    },
    {
      //退款详情页
      rule: '/a\\/pay\\/\\d*\\/pay\\/refunddetail',
      path: '/views/payment/refund/detail',
      meta: {
        businessSrc: 16,
      },
    },
  ],
  tuan: [
    {
      //团购列表
      rule: '/a\\/tuan\\/\\d*\\/tuan\\/index',
      path: '/views/tuan/index/index',
      meta: {
        businessSrc: 4,
      },
    },
    {
      //团购详情
      rule: '/a\\/tuan\\/\\d*\\/tuan\\/detail',
      shortRule: '\\d*\\/tu\\/de',
      path: '/views/tuan/detail/detail',
      meta: {
        hasRef: true,
        businessSrc: 4,
        businessSrcKey: 'tid',
      },
    },
    {
      //团购订单确认
      rule: '/a\\/tuan\\/\\d*\\/order\\/create',
      path: '/views/tuan/order/create/create',
      auth: true,
      meta: {
        businessSrc: 4,
      },
    },
    {
      //团购订单列表
      rule: '/a\\/tuan\\/\\d*\\/order\\/index',
      path: '/views/tuan/order/index/index',
      auth: true,
      meta: {
        businessSrc: 4,
      },
    },
    {
      //团购订单详情
      rule: '/a\\/tuan\\/\\d*\\/order\\/detail',
      path: '/views/tuan/order/detail/detail',
      auth: true,
      meta: {
        businessSrc: 4,
      },
    },
    {
      //团购单列表
      rule: '/a\\/tuan\\/\\d*\\/order\\/TuanDetail',
      path: '/views/tuan/order/tuandetail/tuandetail',
      auth: true,
      meta: {
        businessSrc: 4,
      },
    },
    {
      //团购申请退款
      rule: '/a\\/tuan\\/\\d*\\/Refund\\/Apply\\?',
      path: '/views/tuan/refund/apply/index',
      auth: true,
      meta: {
        businessSrc: 4,
      },
    },
    {
      //团购申请退款详情
      rule: '/a\\/tuan\\/\\d*\\/Refund\\/ApplyDetail\\?',
      path: '/views/tuan/refund/applydetail/applydetail',
      auth: true,
      meta: {
        businessSrc: 4,
      },
    },
    {
      //团购支付结果
      rule: '/a\\/tuan\\/\\d*\\/order\\/payresult',
      path: '/views/tuan/order/payresult/result',
      auth: true,
      meta: {
        businessSrc: 4,
      },
    },
  ],
  shop: [
    {
      //首页
      rule: '/a\\/home\\/\\d*\\/shop\\/list',
      path: '/views/shop/index/index',
      meta: {
        businessSrc: 34,
      },
    },
    {
      //详情
      rule: '/a\\/home\\/\\d*\\/shop\\/detail',
      path: '/views/shop/detail/detail',
      meta: {
        businessSrc: 34,
      },
    },
  ],
  promotion: [
    {
      //活动优惠分类
      rule: '/a\\/hui\\/\\d*\\/promotion\\/index',
      path: '/views/promotion/index/index',
      meta: {
        businessSrc: 8,
      },
    },
    {
      //优惠列表
      rule: '/a\\/hui\\/\\d*\\/promotion\\/list.*(\\?|&)t=2',
      path: '/views/promotion/list/list',
      meta: {
        businessSrc: 7,
      },
    },
    {
      //优惠详情
      rule: '/a\\/hui\\/\\d*\\/promotion\\/detail',
      path: '/views/promotion/detail/detail',
      meta: {
        hasRef: true,
        businessSrc: 8,
        businessSrcKey: 'id',
      },
    },
    {
      //优惠券领取记录
      rule: '/a\\/hui\\/\\d*\\/promotion\\/prizelist',
      path: '/views/promotion/couponRecords/couponRecords',
      meta: {
        businessSrc: 8,
      },
    },
  ],
  park: [
    {
      //首页
      rule: '((/a\\/parking\\/\\d*$)|(/a\\/parking\\/\\d*\\?))',
      path: '/views/park/index/index',
      meta: {
        showPopJifen: 3,
        businessSrc: 5,
      },
    },
    {
      //首页
      rule: '/a\\/parking\\/\\d*\\/Home_Index',
      path: '/views/park/index/index',
      meta: {
        showPopJifen: 3,
        businessSrc: 5,
      },
    },
    {
      //首页
      rule: '/a\\/parking\\/\\d*\\/home\\/index',
      path: '/views/park/index/index',
      meta: {
        showPopJifen: 3,
        businessSrc: 5,
      },
    },
    {
      //首页
      rule: '/a\\/park\\/\\d*\\/Park\\/Details',
      path: '/views/park/index/index',
      meta: {
        showPopJifen: 3,
        businessSrc: 5,
      },
    },
    {
      //首页
      rule: '/a\\/park\\/\\d*\\/park\\/list',
      path: '/views/park/index/index',
      meta: {
        showPopJifen: 3,
        businessSrc: 5,
      },
    },
    {
      //首页
      rule: '/a\\/parking\\/\\d*\\/ParkFee\\/PayByPlate',
      path: '/views/park/index/index',
      meta: {
        showPopJifen: 3,
        businessSrc: 5,
      },
    },
    {
      //扫码缴费
      rule: '/a\\/parking\\/\\d*\\/ParkFee\\/PayByBarcode',
      path: '/views/park/ParkFee/PayByBarcode/PayByBarcode',
      meta: {
        businessSrc: 5,
      },
    },
    {
      //停车信息
      rule: '/a\\/parking\\/\\d*\\/ParkFee\\/FeeDetails',
      path: '/views/park/ParkFee/FeeDetails/FeeDetails',
      meta: {
        businessSrc: 5,
      },
    },
    {
      //快照页
      rule: '/a\\/parking\\/\\d*\\/ParkFee\\/FeeSnapShot',
      path: '/views/park/ParkFee/FeeSnapShot/FeeSnapShot',
      meta: {
        businessSrc: 5,
      },
    },
    {
      //缴费说明
      rule: '/a\\/parking\\/\\d*\\/Home\\/FeeDetails',
      path: '/views/park/Home/FeeDetails/FeeDetails',
      meta: {
        businessSrc: 5,
      },
    },
    {
      //结果页
      rule: '/a\\/parking\\/\\d*\\/Order\\/PayResult',
      path: '/views/park/Order/PayResult',
      meta: {
        businessSrc: 5,
      },
    },
    {
      //错误页
      rule: '/a\\/parking\\/\\d*\\/Error\\/Error',
      path: '/views/park/Error/Error',
      meta: {
        businessSrc: 5,
      },
    },
    {
      //删除绑定页
      rule: '/a\\/parking\\/\\d*\\/BindCar\\/BindCarManageEdit',
      path: '/views/park/BindCar/BindCarManageEdit',
      auth: true,
      meta: {
        businessSrc: 5,
      },
    },
    {
      //车辆绑定页
      rule: '/a\\/parking\\/\\d*\\/BindCar\\/BindCarManage',
      path: '/views/park/BindCar/BindCarManageV2',
      auth: true,
      meta: {
        businessSrc: 5,
      },
    },
    {
      //缴费记录页
      rule: '/a\\/park(ing)?\\/\\d*\\/Order\\/List',
      path: '/views/park/Order/List',
      // "auth": true,
      meta: {
        businessSrc: 5,
      },
    },
    {
      //缴费记录详情页
      rule: '/a\\/parking\\/\\d*\\/Order\\/Details',
      path: '/views/park/Order/Details',
      meta: {
        businessSrc: 5,
      },
    },
    {
      //申请开票
      rule: '/a\\/parking\\/\\d*\\/Invoice\\/ApplyInvoice',
      path: '/views/park/Invoice/ApplyInvoice',
      // "auth": true,
      meta: {
        businessSrc: 5,
      },
    },
    {
      //使用优惠页
      rule: '/a\\/parking\\/\\d*\\/BindCar\\/UserDeductionTypes',
      path: '/views/park/BindCar/UserDeductionTypes',
      auth: true,
      meta: {
        businessSrc: 5,
      },
    },
    {
      //绑定车辆
      rule: '/a\\/parking\\/\\d*\\/BindCar\\/AddBindCar',
      path: '/views/park/BindCar/AddBindCar',
      auth: true,
      meta: {
        businessSrc: 5,
      },
    },
    {
      //视频寻车
      rule: '/a\\/parking\\/\\d*\\/Park\\/FindCar',
      path: '/views/park/Park/FindCar',
      meta: {
        businessSrc: 5,
      },
    },
    {
      //首页
      rule: '/a\\/parking\\/\\d*\\/home',
      path: '/views/park/index/index',
      meta: {
        showPopJifen: 3,
        businessSrc: 5,
      },
    },
    {
      //首页
      rule: '/a\\/parking\\/\\d*\\/discount\\/yd',
      path: '/views/park/discount/yd/yd',
      meta: {
        businessSrc: 5,
      },
    },
    {
      // 安心码首页
      rule: '((/a\\/parking\\/\\d*\\/peaceCode\\/index)|(/a\\/park\\/\\d*\\/peaceCode\\/index))',
      path: '/views/park/peaceCode/index',
      meta: {
        businessSrc: 5,
      },
    },
    {
      // 猫管家开票扫码中转页
      rule: '((/a\\/parking\\/\\d*\\/peaceCode\\/applyInvoice)|(/a\\/park\\/\\d*\\/peaceCode\\/applyInvoice))',
      path: '/views/park/peaceCode/applyInvoice',
      meta: {
        businessSrc: 5,
      },
    },
    {
      // 服务台开票
      rule: '/v\\/park\\/invoice\\/csdApply',
      path: '/views/park/Invoice/CsdApply',
      meta: {
        businessSrc: 5,
      },
    },
    {
      // 服务台开票详情
      rule: '/v\\/park\\/invoice\\/csdDetails',
      path: '/views/park/Invoice/CsdDetails',
      meta: {
        businessSrc: 5,
      },
    },
    {
      // 无牌车入场
      rule: '/a\\/custom\\/\\d*\\/parke\\/enter(?=\\?|$)',
      path: '/views/park/parke/enter/enter',
      meta: {
        businessSrc: 5,
      },
    },
    {
      // 无牌车出场
      rule: '/a\\/custom\\/\\d*\\/parke\\/exit(?=\\?|$)',
      path: '/views/park/parke/exit/exit',
      meta: {
        businessSrc: 5,
      },
    },
    {
      // 爱笔反向寻车
      rule: '/a\\/parking\\/\\d*\\/aibee\\/findCar(?=\\?|$)',
      path: '/aibee-vr/pages/mini-car-plate/index',
      meta: {
        businessSrc: 5,
      },
    },
  ],
  coupon: [
    {
      //券包列表
      rule: '((/a\\/coupon\\/\\d*$)|(/a\\/coupon\\/\\d*\\?)|(/a\\/coupon\\/\\d*\\/mycoupon\\/index))',
      path: '/views/coupon/mycoupon/index',
      auth: true,
      meta: {
        businessSrc: 31,
      },
    },
    {
      //更早的券列表
      rule: '/a\\/coupon\\/\\d*\\/mycoupon\\/longAgo',
      path: '/views/coupon/mycoupon/longAgo',
      auth: true,
      meta: {
        businessSrc: 31,
      },
    },
    {
      //券包详情页
      rule: '/a\\/coupon\\/\\d*\\/mycoupon\\/details',
      path: '/views/coupon/mycoupon/details',
      auth: true,
      meta: {
        hasRef: true,
        businessSrc: 31,
        businessSrcKey: 'couponID',
      },
    },
    {
      //券领取结果
      rule: '/a\\/coupon\\/\\d*\\/mycoupon\\/getCouponListResult',
      path: '/views/coupon/mycoupon/getCouponListResult',
      auth: true,
      meta: {
        businessSrc: 6,
      },
    },
    {
      //券领取结果
      rule: '/a\\/catcoupon\\/\\d*\\/mycoupon\\/getCouponListResult',
      path: '/views/coupon/mycoupon/getCouponListResult',
      auth: true,
      meta: {
        businessSrc: 6,
      },
    },
    {
      //券领取
      rule: '/a\\/coupon\\/\\d*\\/mycoupon\\/getCouponList',
      path: '/views/coupon/mycoupon/getCouponList',
      auth: false,
      meta: {
        hasRef: true,
        businessSrc: 6,
        businessSrcKey: 'shopId',
      },
    },
    {
      //券领取
      rule: '/a\\/catcoupon\\/\\d*\\/mycoupon\\/getCouponList',
      path: '/views/coupon/mycoupon/getCouponList',
      auth: false,
      meta: {
        hasRef: true,
        businessSrc: 6,
        businessSrcKey: 'shopId',
      },
    },
    {
      //券赠送领取
      rule: '/a\\/coupon\\/\\d*\\/donation\\/receive',
      path: '/views/coupon/mycoupon/couponReceive',
      auth: false,
      meta: {
        businessSrc: 31,
      },
    },
    {
      //小票券领取
      rule: '/a\\/home\\/\\d*\\/SmallTicketQRCode\\/Send',
      path: '/views/coupon/mycoupon/ticketReceive',
      auth: true,
      meta: {
        businessSrc: 31,
      },
    },
  ],
  cinema: [
    {
      //电影选择
      rule: '/a\\/cinema\\/\\d*\\/home\\/selectMovie',
      path: '/views/cinema/home/selectMovie/index',
      auth: true,
      meta: {
        businessSrc: 35,
      },
    },
    {
      //电影详情页
      rule: '/a\\/cinema\\/\\d*\\/home\\/detail',
      path: '/views/cinema/home/detail/index',
      auth: true,
      meta: {
        businessSrc: 35,
      },
    },
    {
      //电影选座
      rule: '/a\\/cinema\\/\\d*\\/home\\/seat',
      path: '/views/cinema/home/seat/index',
      auth: true,
      meta: {
        businessSrc: 35,
      },
    },
    {
      //电影订单页
      rule: '/a\\/cinema\\/\\d*\\/home\\/orderpay',
      path: '/views/cinema/home/orderpay/index',
      auth: true,
      meta: {
        businessSrc: 35,
      },
    },
    {
      //电影订单列表
      rule: '/a\\/cinema\\/\\d*\\/order\\/list',
      path: '/views/cinema/order/list/index',
      auth: true,
      meta: {
        businessSrc: 35,
      },
    },
    {
      //电影订单详情
      rule: '/a\\/cinema\\/\\d*\\/order\\/detail',
      path: '/views/cinema/order/detail/index',
      auth: true,
      meta: {
        businessSrc: 35,
      },
    },
    {
      //电影支付结果
      rule: '/a\\/cinema\\/\\d*\\/home\\/payresult',
      path: '/views/cinema/home/payresult/index',
      auth: true,
      meta: {
        businessSrc: 35,
      },
    },
  ],
  comment: [
    {
      //评论列表
      rule: '/a\\/home\\/\\d*\\/Comment\\/List',
      path: '/views/comment/list/list',
      meta: {
        businessSrc: 34,
      },
    },
    {
      //新增评论
      rule: '/a\\/home\\/\\d*\\/Comment\\/Add',
      path: '/views/comment/add/add',
      auth: true,
      meta: {
        businessSrc: 34,
      },
    },
  ],
  article: [
    {
      //文章分类
      rule: '/a\\/content\\/\\d*\\/category\\/List',
      path: '/views/article/index/index',
      meta: {
        businessSrc: 14,
      },
    },
    {
      //文章列表
      rule: '/a\\/content\\/\\d*\\/article\\/List',
      path: '/views/article/classify_index/index',
      meta: {
        businessSrc: 14,
      },
    },
    {
      //文章详情
      rule: '/a\\/content\\/\\d*\\/article\\/detail',
      path: '/views/article/classify_detail/index',
      meta: {
        businessSrc: 14,
      },
    },
    {
      //评论详情
      rule: '/a\\/content\\/\\d*\\/comment\\/detail',
      path: '/views/article/commentlist/index',
      meta: {
        businessSrc: 14,
      },
    },
  ],
  general: [
    {
      //微信支付自动积分申请
      rule: '((/a\\/home\\/\\d*\\/general\\/wxBusinessCircle)|(/v\\/general\\/businesscircle\\/index)|(/a\\/home\\/\\d*\\/general\\/businessCircle))',
      path: '/views/general/wxBusinessCircle/wxBusinessCircle',
      auth: true,
      meta: {
        businessSrc: 21,
      },
    },
    {
      rule: '/a\\/home\\/\\d*\\/general\\/liveRoomList',
      path: '/views/general/liveRoomList/liveRoomList',
      meta: {
        businessSrc: 21,
      },
    },
    {
      //微信支付自动积分申请
      rule: '/a\\/home\\/\\d*\\/other\\/Comingsoon',
      path: '/views/general/comingsoon/comingsoon',
      meta: {
        businessSrc: 21,
      },
    },
    {
      // 企微码页面
      rule: '((/a\\/general\\/\\d*\\/wecom\\/code)|(/v\\/general\\/wecom\\/code))',
      path: '/views/general/wecom/code/code',
      meta: {
        businessSrc: 21,
      },
    },
    {
      // 必应鸟
      rule: '/a\\/home\\/\\d*\\/general\\/byn',
      path: '/views/general/byn/byn',
      auth: true,
      meta: {
        businessSrc: 21,
      },
    },
    {
      // 商场积分兑换京东礼品营销落地页
      rule: '/a\\/home\\/\\d*\\/general\\/jdactivity',
      path: '/views/general/jdactivity/index',
      meta: {
        businessSrc: 21,
      },
    },
    {
      // 抖音券用户注册小程序核销确认落地页面
      rule: '/a\\/general\\/\\d*\\/dyland\\/index',
      path: '/views/general/dycouponland/index',
      auth: true,
      meta: {
        businessSrc: 301,
      },
    },
    {
      // 企微领取权益结果
      rule: '((/a\\/general\\/\\d*\\/wecom\\/equityresult)|(/v\\/general\\/wecom\\/equityresult))',
      path: '/views/general/wecom/equityresult/equityresult',
      meta: {
        businessSrc: 21,
      },
    },
    {
      // 企微领取 权益
      rule: '((/a\\/general\\/\\d*\\/wecom\\/equity)|(/v\\/general\\/wecom\\/equity))',
      path: '/views/general/wecom/equity/equity',
      meta: {
        businessSrc: 21,
      },
    },
    {
      // 金币乐园落地页面
      rule: '/a\\/general\\/\\d*\\/goldland\\/index',
      path: '/views/general/goldLand/index',
      meta: {
        businessSrc: 21,
      },
    },
  ],
  lipstickmachine: [
    {
      //口红机首页
      rule: '/a\\/lipstickmachine\\/\\d*\\/index\\/index',
      path: '/views/lipstickmachine/index/index',
      meta: {
        businessSrc: 100,
      },
    },
    {
      //中奖记录
      rule: '/a\\/lipstickmachine\\/\\d*\\/winninglist\\/index',
      path: '/views/lipstickmachine/winninglist/index',
      auth: true,
      meta: {
        businessSrc: 16,
      },
    },
    {
      //兑换虚拟奖品
      rule: '/a\\/lipstickmachine\\/\\d*\\/winningrecord\\/index\\?',
      path: '/views/lipstickmachine/winningrecord/index',
      auth: true,
      meta: {
        businessSrc: 16,
      },
    },
    {
      //承载游戏的页面
      rule: '/a\\/lipstickmachine\\/\\d*\\/webview\\/index\\?',
      path: '/views/lipstickmachine/webview/index',
      auth: true,
      meta: {
        hasRef: true,
        businessSrc: 99,
        businessSrcKey: 'ID',
      },
    },
    {
      //承载游戏的页面
      rule: '/a\\/game',
      path: '/views/lipstickmachine/webview/index',
      auth: false,
      meta: {
        businessSrc: 16,
      },
    },
    {
      //物流地址查询
      rule: '/a\\/lipstickmachine\\/\\d*\\/logistics\\/index\\?',
      path: '/views/lipstickmachine/logistics/index',
      auth: true,
      meta: {
        businessSrc: 16,
      },
    },
    {
      //京东小魔方
      rule: '/a\\/lipstickmachine\\/\\d*\\/machine\\/index\\?',
      path: '/views/lipstickmachine/jdxmf/index',
      auth: false,
      meta: {
        businessSrc: 112,
      },
    },
    {
      //云鼎小魔方
      rule: '/a\\/sample\\/\\d*\\/ydmachine\\/index\\?',
      path: '/views/lipstickmachine/ydmf/index',
      auth: false,
      meta: {
        businessSrc: 112,
      },
    },
    {
      //林清轩派样机
      rule: '/a\\/lipstickmachine\\/\\d*\\/lqxmachine\\/index\\?',
      path: '/views/lipstickmachine/lqxmf/index',
      auth: false,
      meta: {
        mrk: 'wsk_home/lipstickmachine/lqxmf|lqxmf',
        hasRef: true,
        businessSrc: 112,
      },
    },
    {
      //自有派样机首页
      rule: '/a\\/sample\\/\\d*\\/index\\/index\\?',
      path: '/views/lipstickmachine/pyj/index/index',
      auth: false,
      meta: {
        mrk: 'wsk_home/lipstickmachine/pyj|index',
        hasRef: true,
        businessSrc: 112,
      },
    },
    {
      //自有派样机领取记录
      rule: '/a\\/sample\\/\\d*\\/record\\/index\\?',
      path: '/views/lipstickmachine/pyj/record/index',
      auth: false,
      meta: {
        mrk: 'wsk_home/lipstickmachine/pyj|record',
        hasRef: true,
        businessSrc: 112,
      },
    },
    {
      //自有派样机详情页
      rule: '/a\\/sample\\/\\d*\\/detail\\/index\\?',
      path: '/views/lipstickmachine/pyj/detail/index',
      auth: false,
      meta: {
        mrk: 'wsk_home/lipstickmachine/pyj|detail',
        hasRef: true,
        businessSrc: 112,
      },
    },
  ],
  lottery: [
    {
      //抽奖列表
      rule: '/a\\/fun\\/\\d*\\/lottery\\/List',
      path: '/views/lottery/list/index',
      meta: {
        businessSrc: 101,
      },
    },
    {
      //抽奖详情
      rule: '/a\\/fun\\/\\d*\\/lottery\\/detail',
      path: '/views/lottery/detail/index',
      meta: {
        hasRef: true,
        businessSrc: 101,
        businessSrcKey: 'biid',
      },
    },
    {
      //我的抽奖
      rule: '/a\\/fun\\/\\d*\\/lottery\\/mylottery',
      path: '/views/lottery/mylottery/index',
      meta: {
        businessSrc: 101,
      },
    },
    {
      //领取奖品
      rule: '/a\\/fun\\/\\d*\\/lottery\\/prize',
      path: '/views/lottery/prize/index',
      meta: {
        businessSrc: 101,
      },
    },
    {
      //虚拟奖品状态
      rule: '/a\\/fun\\/\\d*\\/lottery\\/rechargeInfo',
      path: '/views/lottery/rechargeInfo/index',
      meta: {
        businessSrc: 101,
      },
    },
  ],

  custompage: [
    {
      //自定义页面，后台配置组件
      rule: '/a\\/view\\/\\d*\\/page\\/index',
      path: '/views/index/index',
      auth: false,
      meta: {
        businessSrc: 17,
      },
    },
  ],
  mallcoopay: [
    {
      //买单首页
      rule: '((/a\\/mallcoopay\\/\\d*\\/check\\/index)|(/v\\/mallcoopay\\/check\\/index))',
      path: '/views/mallcoopay/index/index',
      meta: {
        businessSrc: 25,
      },
    },
    {
      //订单详情页
      rule: '((/a\\/mallcoopay\\/\\d*\\/check\\/orderDetail)|(/v\\/mallcoopay\\/check\\/orderDetail))',
      path: '/views/mallcoopay/orderDetail/index',
      meta: {
        businessSrc: 25,
      },
    },
    {
      //退款列表页
      rule: '((/a\\/mallcoopay\\/\\d*\\/check\\/orderList)|(/v\\/mallcoopay\\/check\\/orderList))',
      path: '/views/mallcoopay/orderList/index',
      meta: {
        businessSrc: 25,
      },
    },
    {
      //退款快照页
      rule: '((/a\\/mallcoopay\\/\\d*\\/check\\/orderSnapshot)|(/v\\/mallcoopay\\/check\\/orderSnapshot))',
      path: '/views/mallcoopay/orderSnapshot/index',
      meta: {
        businessSrc: 25,
      },
    },
    {
      //买单结果页
      rule: '((/a\\/mallcoopay\\/\\d*\\/check\\/paymentResult)|(/v\\/mallcoopay\\/check\\/paymentResult))',
      path: '/views/mallcoopay/paymentResult/index',
      meta: {
        businessSrc: 25,
      },
    },
    {
      //买单报错页
      rule: '((/a\\/mallcoopay\\/\\d*\\/check\\/error)|(/v\\/mallcoopay\\/check\\/error))',
      path: '/views/mallcoopay/error/index',
      meta: {
        businessSrc: 25,
      },
    },
  ],
  giftbag: [
    {
      //套餐大礼包首页
      rule: '/a\\/giftbag\\/\\d*\\/giftbag\\/index',
      path: '/views/giftbag/index/index',
      meta: {
        businessSrc: 2000,
      },
    },
    {
      //套餐大礼包订单页
      rule: '/a\\/giftbag\\/\\d*\\/giftbag\\/order',
      path: '/views/giftbag/order/index',
      meta: {
        businessSrc: 2000,
      },
    },
    {
      //套餐大礼包详情页
      rule: '/a\\/giftbag\\/\\d*\\/giftbag\\/detail',
      path: '/views/giftbag/detail/index',
      meta: {
        hasRef: true,
        businessSrc: 2000,
        businessSrcKey: 'id',
      },
    },
    {
      //套餐大礼包领取成功页
      rule: '/a\\/giftbag\\/\\d*\\/giftbag\\/payresult',
      path: '/views/giftbag/payresult/index',
      meta: {
        businessSrc: 2000,
      },
    },
  ],
  withdraw: [
    {
      //提现首页
      rule: '/a\\/withdraw\\/\\d*\\/withdraw\\/index',
      path: '/views/withdraw/index/index',
      auth: true,
      meta: {
        businessSrc: 27,
      },
    },
    {
      //提现列表页
      rule: '/a\\/withdraw\\/\\d*\\/withdraw\\/list',
      path: '/views/withdraw/list/list',
      meta: {
        businessSrc: 27,
      },
    },
    {
      //提现详情页
      rule: '/a\\/withdraw\\/\\d*\\/withdraw\\/detail',
      path: '/views/withdraw/detail/detail',
      meta: {
        businessSrc: 27,
      },
    },
    {
      //提现详情页
      rule: '/a\\/withdraw\\/\\d*\\/withdraw\\/confirm',
      path: '/views/withdraw/confirm/confirm',
      meta: {
        businessSrc: 27,
      },
    },
    {
      //提现结果页
      rule: '/a\\/withdraw\\/\\d*\\/withdraw\\/result',
      path: '/views/withdraw/result/result',
      meta: {
        businessSrc: 27,
      },
    },
  ],
  //领券中心
  couponCenter: [
    {
      rule: '/a\\/cougethub\\/\\d*\\/home',
      path: '/views/mix/couponCenter/home/home',
      meta: {
        businessSrc: 36,
      },
    },
  ],
  goldtransition: [
    {
      rule: '/a\\/gold\\/\\d*\\/transition',
      path: '/views/goldtransition/index',
      auth: true,
      meta: {
        businessSrc: 16,
      },
    },
  ],
  channelStats: [
    {
      rule: '/a\\/home\\/\\d*\\/ChannelStats\\/index',
      path: '/pages/channelStats/index',
      meta: {
        businessSrc: 22,
      },
    },
  ],
  // 订单中心
  order: [
    {
      rule: '/a\\/order\\/\\d*\\/index',
      path: '/pages/order/order',
      auth: true,
      meta: {
        businessSrc: 37,
      },
    },
  ],
  //智能客服
  aics: [
    {
      rule: '/a\\/ics\\/\\d*',
      path: '/views/mix/aics/index/index',
      meta: {
        businessSrc: 38,
      },
    },
  ],
  //第三方地图聚合页
  thirdMap: [
    {
      //支持多厂商地图/寻车跳转
      rule: '/v\\/thirdMap\\/index\\/index',
      path: '/pages/third-map/index',
      meta: {
        businessSrc: 3000,
      },
    },
  ],
  shop,
  storedCard,
  incentive,
  ...assistant,
}
