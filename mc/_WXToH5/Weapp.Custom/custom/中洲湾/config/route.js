let sns_route = require('./sns_route.js')
const customRoute = [
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/zzw/qrcodeGrade',
    path: '/qrcodegrade/index',
    isNew: true,
    subpackage: 'newPackage',
  },
  {
    //首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
  },
  ...sns_route,
]
module.exports = customRoute
