const customRoute = [
  {
    //首页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/shenmu\\/index',
    path: '/shenmu/index/index',
    subpackage: 'custom',
    auth: false,
    isNew: true,
    meta: {
      businessSrc: 20000
    },
  },
]
module.exports = customRoute
