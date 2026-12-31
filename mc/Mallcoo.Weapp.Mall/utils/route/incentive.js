module.exports = [
  {
    // 满赠列表
    "rule": "((/a\\/incentive\\/\\d*\\/?$)|(/a\\/incentive\\/\\d*\\/?\\?))",
    "path": "/views/incentive/index/index",
    meta: {
      mrk: '15cf82',
      businessSrc: 40
    },
  },
  {
    // 满赠详情
    "rule": "/a\\/incentive\\/\\d*\\/IncentiveInfo\\/detail\\?",
    "path": "/views/incentive/detail/detail",
    meta: {
      mrk: '59a6df',
      hasRef: true,
      businessSrc: 40,
      businessSrcKey: 'ibrID'
    },
  },
  {
    // 参与活动商户
    "rule": "/a\\/incentive\\/\\d*\\/IncentiveInfo\\/detailForShopList",
    "path": "/views/incentive/groupMall/groupMall",
    meta: {
      mrk: '213208',
      businessSrc: 40
    },
  },
  {
    // 满赠领取
    "rule": "/a\\/incentive\\/\\d*\\/order\\/confirm",
    "path": "/views/incentive/receive/receive",
    meta: {
      auth: true,
      mrk: '4bbfb3',
      hasRef: true,
      businessSrc: 40,
      businessSrcKey: 'iarID'
    },
  },
  {
    // 领取结果
    "rule": "/a\\/incentive\\/\\d*\\/order\\/info",
    "path": "/views/incentive/receiveResult/receiveResult",
    meta: {
      auth: true,
      mrk: '6b10b2',
      businessSrc: 40
    },
  },
  {
    // 满赠参与记录
    "rule": "/a\\/incentive\\/\\d*\\/order\\/list",
    "path": "/views/incentive/receiveRecord/receiveRecord",
    meta: {
      auth: true,
      mrk: 'd60b9c',
      businessSrc: 40
    },
  },
  {
    // 满赠参与详情
    "rule": "/a\\/incentive\\/\\d*\\/order\\/detail",
    "path": "/views/incentive/receiveDetail/receiveDetail",
    meta: {
      auth: true,
      mrk: 'ed73c1',
      hasRef: true,
      businessSrc: 40,
      businessSrcKey: 'id'
    },
  }
]
