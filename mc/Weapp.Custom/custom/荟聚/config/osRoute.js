const osRoute = [
  {
    /**
     * 武汉荟聚单独定制
     * 生产环境匹配规则写死10552|10553|11916，发布生产后非武汉荟聚商场不会适用此规则
     * 测试环境匹配规则写死10296|10008，开发阶段非武汉荟聚商场会适用此规则，请自行调整
     */
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wxhj/lost-registration-list',
    path: '/origationService/lostRegistrationList/index',
    isNew: true,
    subpackage: 'newPackage',
    auth: false,
    "meta": {
      "businessSrc": 20010
    }
  },
  {
    /**
     * 武汉荟聚单独定制
     * 生产环境匹配规则写死10552|10553|11916，发布生产后非武汉荟聚商场不会适用此规则
     * 测试环境匹配规则写死10296|10008，开发阶段非武汉荟聚商场会适用此规则，请自行调整
     */
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wxhj/lost-registration',
    path: '/origationService/lostRegistration/index',
    isNew: true,
    subpackage: 'newPackage',
    auth: false,
    "meta": {
      "businessSrc": 20010
    }
  },
  {
    /**
     * 武汉荟聚单独定制
     * 生产环境匹配规则写死10552|10553|11916，发布生产后非武汉荟聚商场不会适用此规则
     * 测试环境匹配规则写死10296|10008，开发阶段非武汉荟聚商场会适用此规则，请自行调整
     */
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wxhj/broadcast-registration',
    path: '/origationService/broadcastRegistration/index',
    isNew: true,
    subpackage: 'newPackage',
    auth: false,
    "meta": {
      "businessSrc": 20009
    }
  },
]

module.exports = osRoute
