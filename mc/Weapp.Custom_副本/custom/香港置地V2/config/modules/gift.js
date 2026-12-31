module.exports = [
  {
    // 礼品列表
    rule: '((/a\\/gift\\/\\d*(|\\/list)$)|(/a\\/gift\\/\\d*(|\\/list)\\?))',
    auth: true,
    replaceattr: true,
  },
  {
    // 礼品详情（同时保留标准版短链接）
    rule: '/a\\/gift\\/\\d*\\/detail',
    auth: true,
    replaceattr: true,
  },
  {
    // 兑换码有礼
    rule: '/a\\/gift\\/\\d*\\/RedeemCode\\/index',
    auth: true,
    replaceattr: true,
  },
  {
    // 兑换码兑换记录
    rule: '/a\\/gift\\/\\d*\\/RedeemCode\\/list',
    auth: true,
    replaceattr: true,
  },
  {
    // 申请退款
    rule: '/a\\/gift\\/\\d*\\/refund\\/apply',
    auth: true,
    replaceattr: true,
  },
  {
    // 退款详情
    rule: '/a\\/gift\\/\\d*\\/refund\\/detail',
    auth: true,
    replaceattr: true,
  },
  {
    // 礼品单列表
    rule: '/a\\/gift\\/\\d*\\/giftlist\\/index',
    auth: true,
    replaceattr: true,
  },
]