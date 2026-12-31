const customRoute = [
  {
    //首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    subpackage: 'custom',
    path: "/shopping/home/index",
    auth: false,
    isHome: true,
  },
   {
    //积分商场首页
    rule: "mallcoo.cn\\/a\\/shopping\\/\\d*$",
    subpackage: 'custom',
    path: "/shopping/home/index",
  },
  {
    //积分商场首页
    rule: "mallcoo.cn\\/a\\/shopping\\/\\d*\\/home",
    subpackage: 'custom',
    path: "/shopping/home/index",
  },
]
module.exports = customRoute
