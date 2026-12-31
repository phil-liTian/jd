const snsCircle = require('./sns_circle')
const snsTopic = require('./sns_topic')
const drawing = require('./drawing')
const clock = require('./clock')
const fashionTrade = require('./fashionTrade')

const customRoute = [
  {
    // 首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
  },
  {
    // 个人中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
  },
  {
    // m-t.mallcoo.cn/a/user/11692/Right/Privilege
    // 会员权益
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Right\\/Privilege',
    path: '/right/privilege/index_c/index',
    subpackage: 'views/user',
    isNew: false,
    auth: true,
  },
  {
    // 权益详情
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Rightdetail\\/PrivilegeDetail',
    path: '/right/privilege/detail_c/detail',
    subpackage: 'views/user',
    isNew: true,
    auth: true,
  },
  // 热门活动
  {
    // rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/index',
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/index',
    path: '/promotion/index/index',
    subpackage: 'newPackage',
    isNew: true,
  },
  // 活动详情
  {
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/detailV2',
    path: '/activity/detail/detail',
    subpackage: 'newPackage',
    isNew: true,
  },
  // 积分换礼
  {
    rule: '((mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)$)|(mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)\\?))',
    path: '/gift/index/index',
    subpackage: 'newPackage',
    isNew: true,
  },
  // 积分换礼详情
  {
    rule: 'mallcoo.cn\\/a\\/gift\\/\\d*\\/detail',
    path: '/gift/detail/detail',
    subpackage: 'newPackage',
    isNew: true,
  },
  // 优惠详情
  {
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/detail',
    path: '/promotion/detail/detail',
    subpackage: 'newPackage',
    isNew: true,
  },
  // 团购列表
  {
    rule: 'mallcoo.cn\\/a\\/tuan\\/\\d*\\/tuan\\/index',
    path: '/tuan/index/index',
    subpackage: 'newPackage',
    isNew: true,
  },
  // 团购详情
  {
    rule: 'mallcoo.cn\\/a\\/tuan\\/\\d*\\/tuan\\/detail',
    path: '/tuan/detail/detail',
    subpackage: 'newPackage',
    isNew: true,
  },
  {
    // 线上投诉功能--意见反馈
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/complaint\\/index',
    path: '/complaint/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
      mrk: '07bedc',
    },
  },
  {
    // 线上投诉功能--反馈列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/complaint\\/list',
    path: '/complaint/list/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
    meta: {
      businessSrc: 20000,
      mrk: '1cfc5a',
    },
  },
  ...snsCircle,
  ...snsTopic,
  ...drawing,
  ...fashionTrade,
  ...clock,
]
module.exports = customRoute
