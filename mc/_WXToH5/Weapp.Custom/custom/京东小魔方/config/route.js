const customRoute = [
  {
    // 京东小魔方首页
    rule: 'mallcoo.cn\\/a\\/sample\\/\\d*\\/jd\\/index',
    path: '/sample/jd/index',
    auth: false,
    subpackage: 'custom',
    isNew: 'true',
    meta: {
      businessSrc: 112,
    },
  },
  {
    // 京东小魔方详情页
    rule: 'mallcoo.cn\\/a\\/sample\\/\\d*\\/jddetail\\/index',
    path: '/sample/jddetail/index',
    auth: true,
    subpackage: 'custom',
    isNew: 'true',
    meta: {
      businessSrc: 112,
    },
  },
  {
    // 京东小魔方领取记录
    rule: 'mallcoo.cn\\/a\\/sample\\/\\d*\\/jdrecord\\/index',
    path: '/sample/jdrecord/index',
    auth: true,
    subpackage: 'custom',
    isNew: 'true',
    meta: {
      businessSrc: 112,
    },
  },
  {
    // 京东小魔方兑换码详情
    rule: 'mallcoo.cn\\/a\\/sample\\/\\d*\\/jdcode\\/index',
    path: '/sample/jdcode/index',
    auth: true,
    subpackage: 'custom',
    isNew: 'true',
    meta: {
      businessSrc: 112,
    },
  },
  {
    // 混合渠道周边好礼
    rule: 'mallcoo.cn\\/a\\/sample\\/\\d*\\/mixgift\\/mixgift',
    path: '/mixsample/mixgift/mixgift',
    auth: true,
    subpackage: 'custom',
    isNew: 'true',
    meta: {
      businessSrc: 112,
    },
  },
  {
    // 混合渠道首页列表
    rule: 'mallcoo.cn\\/a\\/sample\\/\\d*\\/mixlist\\/index',
    path: '/mixsample/mixlist/index',
    auth: false,
    subpackage: 'custom',
    isNew: 'true',
    meta: {
      businessSrc: 112,
    },
  },
  {
    rule: '', // 无需提供
    path: '/pages/login/index/index',
    meta: {},
  },
  {
    rule: '', // 无需提供
    path: '/pages/login/web-view/web-view',
    meta: {},
  },
  {
    rule: '', // 无需提供
    path: '/pages/login/wv-common/wv-common',
    meta: {},
  },
]
module.exports = customRoute
