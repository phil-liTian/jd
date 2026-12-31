const customRoute = [
      {
        rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/longstreet\\/wxsports',
        path: '/wxsports/index',
        subpackage: 'newPackage',
        isNew: true,
        auth:true,
      },
      {
        rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/longstreet\\/reveiverecord',
        path: '/record/index',
        subpackage: 'newPackage',
        isNew: true,
        auth:true,
      },
]
module.exports = customRoute
