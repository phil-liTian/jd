/**
 * 香港置地V2 停车分包路由
 * rule 完全复制自 Mall/utils/route/routeConfig.js 的 park 段（禁止杜撰）
 * path 为分包 views/park_c 内的相对路径
 */
module.exports = [
  {
    // 车场列表
    rule: '/a\\/parking\\/\\d*\\/park\\/parkList',
    path: '/ParkList/index',
    isNew: true,
    subpackage: 'views/park',
    meta: {
      businessSrc: 5,
    },
  },
]
