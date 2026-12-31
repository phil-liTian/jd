// 香港置地V2 物品租借（覆盖标准版 views/content/rent 下同名页面）
// 要点：
// 1. subpackage 固定 'views/content'（文件实际所在分包）
// 2. path 用分包内相对路径（/rent/xxx/index），不要带 /views/content 前缀，否则 copyCustom 源路径拼错
// 3. 不写 isNew（标准 routeConfig 已有这些路由，isNew 会重复添加）
// 4. 必须 retain: true —— 文件是同名覆盖（非 _c 后缀），不加 retain 会被 createRouteConfig 清空成空文件
const osRoute = [
  {
    //物品租借首页
    rule: '/a\\/custom\\/\\d*\\/Lease\\/Index',
    path: '/rent/index/index',
    subpackage: 'views/content',
    retain: true,
    auth: false,
    meta: {
      businessSrc: 24,
    },
  },
  {
    //物品租借协议
    rule: '/a\\/custom\\/\\d*\\/Lease\\/Agreement',
    path: '/rent/agreement/agreement',
    subpackage: 'views/content',
    retain: true,
    auth: false,
    meta: {
      businessSrc: 24,
    },
  },
  {
    //物品租借列表
    rule: '/a\\/custom\\/\\d*\\/Lease\\/LeaseItemsList',
    path: '/rent/lease/index',
    subpackage: 'views/content',
    retain: true,
    auth: true,
    meta: {
      businessSrc: 24,
    },
  },
  {
    //物品租借订单
    rule: '/a\\/custom\\/\\d*\\/Lease\\/LeaseOrdersList',
    path: '/rent/leaseOrderList/index',
    subpackage: 'views/content',
    retain: true,
    auth: true,
    meta: {
      businessSrc: 24,
    },
  },
  {
    //支付结果
    rule: '/a\\/custom\\/\\d*\\/Lease\\/PayResult',
    path: '/rent/payresult/index',
    subpackage: 'views/content',
    retain: true,
    auth: true,
    meta: {
      businessSrc: 24,
    },
  },
  {
    //预约结果 0押金
    rule: '/a\\/custom\\/\\d*\\/Lease\\/ReserveResult',
    path: '/rent/ReserveResult/index',
    subpackage: 'views/content',
    retain: true,
    auth: true,
    meta: {
      businessSrc: 24,
    },
  },
  {
    //归还时 支付结果
    rule: '/a\\/custom\\/\\d*\\/Lease\\/wxPaymentResult',
    path: '/rent/PaymentResult/index',
    subpackage: 'views/content',
    retain: true,
    auth: true,
    meta: {
      businessSrc: 24,
    },
  },
  {
    //归还时 支付选择
    rule: '/a\\/custom\\/\\d*\\/Lease\\/payment',
    path: '/rent/payment/index',
    subpackage: 'views/content',
    retain: true,
    auth: true,
    meta: {
      businessSrc: 24,
    },
  },
]

module.exports = osRoute
