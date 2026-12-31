const customRoute = [
  {
    //礼品列表
    rule: '((mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)$)|(mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)\\?))',
    path: '/index_c/index',
    isNew: true,
    subpackage: 'views/gift',
    "meta": {
      "businessSrc": 2
    }
  },
]
module.exports = customRoute
