/**
 * 香港置地V2 导航地图（迁移自 custom/香港置地/views/navigation，分包改为 newPackage）。
 * 要点同 apartment.js：isNew + subpackage: 'newPackage'，path 为分包内相对路径。
 */
module.exports = [
  {
    // 导航地图（web-view 嵌 bt-location.hklring.com，park/shop 分支由页面参数区分）
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/navigation\\/index',
    path: '/navigation/index',
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
]