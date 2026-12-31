const customRoute = [
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bjgm\\/gift\\/index',
    path: '/gift/index/index',
    isNew: true,
    auth: true,
    subpackage: 'newPackage',
    meta: {
      mrk: 'a705af',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bjgm\\/gift\\/detail',
    path: '/gift/detail/detail',
    isNew: true,
    auth: true,
    subpackage: 'newPackage',
    meta: {
      mrk: '882d06',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bjgm\\/gift\\/confirm',
    path: '/gift/confirm/confirm',
    isNew: true,
    auth: true,
    subpackage: 'newPackage',
    meta: {
      mrk: 'ab85d7',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bjgm\\/gift\\/result',
    path: '/gift/result/index',
    isNew: true,
    auth: true,
    subpackage: 'newPackage',
    meta: {
      mrk: '23e19e',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bjgm\\/gift\\/collection',
    path: '/gift/collection/index',
    isNew: true,
    auth: true,
    subpackage: 'newPackage',
    meta: {
      mrk: '44d37c',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bjgm\\/gift\\/order\\/list',
    path: '/gift/order/list',
    isNew: true,
    auth: true,
    subpackage: 'newPackage',
    meta: {
      mrk: '917634',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bjgm\\/gift\\/order\\/detail',
    path: '/gift/order/detail',
    isNew: true,
    auth: true,
    subpackage: 'newPackage',
    meta: {
      mrk: '6e2c04',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bjgm\\/shop\\/index',
    path: '/shop/index/index',
    isNew: true,
    auth: false,
    subpackage: 'newPackage',
    meta: {
      mrk: 'c9d229',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bjgm\\/shop\\/detail',
    path: '/shop/detail/detail',
    isNew: true,
    auth: false,
    subpackage: 'newPackage',
    meta: {
      mrk: '20febe',
    },
  },
  {
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))',
    path: '/selfintegral_c/index',
    auth: true,
    subpackage: 'views/user',
    meta: {
      mrk: 'f145a3',
    },
  },
  {
    rule: '/a\\/user\\/\\d*\\/applyrecord',
    path: '/applyrecord_c/index',
    auth: true,
    meta: {
      businessSrc: 19,
    },
    subpackage: 'views/user',
  },
  {
    rule: '/a\\/user\\/\\d*\\/applyrecorddetals',
    path: '/applyrecorddetals_c/index',
    auth: true,
    meta: {
      businessSrc: 19,
    },
    subpackage: 'views/user',
  },
  {
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/photobonus\\/index',
    path: '/photobonus/index',
    auth: true,
    subpackage: 'newPackage',
    isNew: true,
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/parkRedirect',
    path: '/redirect/index',
    auth: true,
    subpackage: 'views/park',
    isNew: true,
  },
  {
    // 车场首页
    rule: '((mallcoo.cn\\/a\\/parking\\/\\d*$)|(mallcoo.cn\\/a\\/parking\\/\\d*\\?))',
    path: '/index_c/index',
    subpackage: 'views/park',
    meta: {
      showPopJifen: 3,
      businessSrc: 5,
    },
  },
  {
    // 车场首页
    rule: '/a\\/parking\\/\\d*\\/Home_Index',
    path: '/index_c/index',
    subpackage: 'views/park',
    meta: {
      showPopJifen: 3,
      businessSrc: 5,
    },
  },
  {
    // 车场首页
    rule: '/a\\/parking\\/\\d*\\/home\\/index',
    path: '/index_c/index',
    subpackage: 'views/park',
    meta: {
      showPopJifen: 3,
      businessSrc: 5,
    },
  },
  {
    // 车场首页
    rule: '/a\\/park\\/\\d*\\/Park\\/Details',
    path: '/index_c/index',
    subpackage: 'views/park',
    meta: {
      showPopJifen: 3,
      businessSrc: 5,
    },
  },
  {
    // 车场首页
    rule: '/a\\/park\\/\\d*\\/park\\/list',
    path: '/index_c/index',
    subpackage: 'views/park',
    meta: {
      showPopJifen: 3,
      businessSrc: 5,
    },
  },
  {
    // 车场首页
    rule: '/a\\/parking\\/\\d*\\/ParkFee\\/PayByPlate',
    path: '/index_c/index',
    subpackage: 'views/park',
    meta: {
      showPopJifen: 3,
      businessSrc: 5,
    },
  },
  {
    // 车场首页
    rule: '/a\\/parking\\/\\d*\\/home',
    path: '/index_c/index',
    subpackage: 'views/park',
    meta: {
      showPopJifen: 3,
      businessSrc: 5,
    },
  }, {
    rule: '/a\\/custom\\/\\d*\\/realName',
    path: '/realName/index',
    subpackage: 'views/user',
    isNew: true,
    meta: {
      mrk: '4d8935',
    },
  },
  {
    // 写字楼优惠活动
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/office\\/offer',
    path: '/offer/index',
    subpackage: 'views/office',
    isNew: true,
    auth: false,
    meta: {},
  },
  {
    // 写字楼员工身份认证申请
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/office\\/auth',
    path: '/auth/index',
    subpackage: 'views/office',
    isNew: true,
    auth: true,
    meta: {},
  },
  {
    // 写字楼员工身份认证成功
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/office\\/success',
    path: '/success/index',
    subpackage: 'views/office',
    isNew: true,
    auth: true,
    meta: {},
  },
  {
    // 国贸 × 香格里拉 会员关联计划权益详情（查看更多）
    // 注意：本条 rule 必须在 slcPlan 条目【之前】——路由按顺序匹配且无结尾锚定，
    // 'slcPlan' 会抢先匹配 'slcPlanDetail'（前缀包含），顺序颠倒会导致跳错页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/slcPlanDetail',
    path: '/slcPlanDetail/index',
    subpackage: 'views/user',
    isNew: true,
    meta: {},
  },
  {
    // 国贸 × 香格里拉 会员关联计划
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/slcPlan',
    path: '/slcPlan/index',
    subpackage: 'views/user',
    isNew: true,
    auth: true,
    meta: {},
  },
  {
    // 国贸 × 香格里拉 积分兑换
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/slcExchange',
    path: '/slcExchange/index',
    subpackage: 'views/user',
    isNew: true,
    auth: true,
    meta: {},
  },
]
module.exports = customRoute
