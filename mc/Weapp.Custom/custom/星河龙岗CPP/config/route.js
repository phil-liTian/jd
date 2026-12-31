const customRoute = [
  {
    //付费会员首页
    "rule": "((mallcoo.cn\\/a\\/vip\\/\\d*$)|(mallcoo.cn\\/a\\/vip\\/\\d*\\?))",
    "path": "/index_c/index",
    subpackage: 'views/payvip',
  },
]

module.exports = customRoute
