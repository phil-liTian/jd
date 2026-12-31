const giftRoute = require('./modules/gift.js')
const parkRoute = require('./modules/park.js')
const cleaningRoute = require('./modules/cleaning.js')
const visitorRoute = require('./modules/visitor.js')
const newPackageRoute = require('./modules/newPackage')
const shopRecommendedProducts = require('./shopRecommendedProducts')
const selfintegralhome = require('./user/selfintegralhome')
const selfintegralphoto = require('./user/selfintegralphoto')
const unconsciouspoints = require('./user/unconsciouspoints')

const lease = require('./lease')

/* customRoute 同时承担两件事：
 *   1. h5 URL → 小程序页面的路由映射（createRouteConfig）
 *   2. app.json pages 注册，isHome 项会被前置（createPageConfig）
 * 新增页面必须在这里登记，否则构建产物里没有该页面，navigateTo 会失败。 */
const customRoute = [
  ...cleaningRoute,
  ...visitorRoute,
  ...giftRoute,
  ...parkRoute,
  ...newPackageRoute,
  ...lease,
  ...shopRecommendedProducts,
  ...selfintegralhome,
  ...selfintegralphoto,
  ...unconsciouspoints,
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
    // 精彩西岸列表
    // 全新页面（平台 routeConfig 无同 rule 项可替换），必须标 isNew: true，
    // 否则 bin/a.js createRouteConfig 既不会替换平台路由、也不会 push 进
    // routeConfig.custom，规则被静默丢弃 → goRoutePage 匹配不到、兜底走 H5。
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/westbund\\/list',
    path: '/views/westBund/list/index',
    auth: false,
    isNew: true,
    meta: {
      businessSrc: 15,
    },
  },
  {
    // 个人中心（定制版，替换平台 views/user/center/center 的路由指向）
    // rule 必须与平台 Mall/utils/route/routeConfig.js 中 user.center 那条字面一致，
    // bin/a.js 靠字符串相等才能认出是「替换」而不是新增；
    // views/user 是分包，path 写分包内相对路径。
    // retain: true 保留平台个人中心文件，避免别处硬编码跳转后白屏。
    rule: '/a\\/user\\/\\d*\\/center',
    path: '/center_c/index',
    subpackage: 'views/user',
    retain: true,
    auth: false,
    meta: {
      businessSrc: 15,
    },
  },
  {
    rule: '/a\\/user\\/\\d*\\/Right\\/Privilege',
    path: '/right/privilege/index_c/index',
    subpackage: 'views/user',
    auth: false,
    meta: {
      businessSrc: 16,
    },
  },
  {
    rule: '/a\\/user\\/\\d*\\/Rightdetail\\/PrivilegeDetail',
    path: '/right/privilege/detail_c/detail',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 16,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/yunjingMap(?:[?]|$)',
    path: '/index/index',
    subpackage: 'views/yunjingMap',
    isNew: true,
    auth: false,
  },
]
module.exports = customRoute
