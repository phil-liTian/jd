let greenEnergy = require('./greenEnergy.js')
let weRunGame = require('./weRunGame.js')
let memberRights = require('./memberRights.js')
let selfintegral = require('./selfintegral.js')
let promotion = require('./promotion.js')
let shop = require('./shop.js')
let communityAuth = require('./communityAuth.js')
let pointsExchange = require('./pointsExchange.js')
const customRoute = [
  {
    /* 联名活动 */
    rule: '/a\\/custom\\/\\d*\\/jointActivity/index',
    path: '/jointActivity/index',
    auth: false,
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      mrk: '9900ef',
    },
  },

  {
    /* 免费升级会员 */
    rule: '/a\\/custom\\/\\d*\\/jointActivity/upLevel',
    path: '/jointActivity/upLevel/index',
    auth: false,
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      mrk: '9f1a29',
    },
  },
  {
    /* 联合活动结果 */
    rule: '/a\\/custom\\/\\d*\\/jointActivity/result',
    path: '/jointActivity/result/index',
    auth: true,
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      mrk: '0243b5',
    },
  },
  {
    /* 选择商场 */
    rule: '/a\\/custom\\/\\d*\\/jointActivity/chooseMall',
    path: '/jointActivity/chooseMall/index',
    auth: false,
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      mrk: '59b34a',
    },
  },
  ...greenEnergy,
  ...weRunGame,
  ...memberRights,
  ...selfintegral,
  ...promotion,
  ...shop,
  ...communityAuth,
  ...pointsExchange,
]
module.exports = customRoute