module.exports = [{
  rule: '((/a\\/user\\/\\d*\\/selfintegral$)|(/a\\/user\\/\\d*\\/selfintegral\\?))',
  path: '/selfintegralhome/index',
  subpackage: 'views/user',
  auth: true,
  meta: {
    businessSrc: 5,
    mrk: '', // 第4步:埋点流程回填
  },
}]
