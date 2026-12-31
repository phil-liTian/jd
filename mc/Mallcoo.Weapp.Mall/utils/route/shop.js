module.exports = [
  {
    //首页
    "rule": "/a\\/home\\/\\d*\\/shop\\/list",
    "path": "/views/shop/index/index",
    meta: {
      mrk: 'wsk_home/shop/list',
      businessSrc: 34
    },
  },
  {
    //详情
    "rule": "/a\\/home\\/\\d*\\/shop\\/detail",
    "path": "/views/shop/detail/detail",
    meta: {
      mrk: 'wsk_home/shop/detail|shop',
      hasRef: true,
      businessSrc: 34,
      businessSrcKey: 'id'
    },
  }
]