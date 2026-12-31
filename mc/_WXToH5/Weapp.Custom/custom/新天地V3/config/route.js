let greenEnergy = require('./greenEnergy.js')
let memberRights = require('./memberRights.js')
let selfintegral = require('./selfintegral.js')
let promotion = require('./promotion.js')
let shop = require('./shop.js')
let communityAuth = require('./communityAuth.js')
let pointsExchange = require('./pointsExchange.js')
const customRoute = [
  ...greenEnergy,
  ...memberRights,
  ...selfintegral,
  ...promotion,
  ...shop,
  ...communityAuth,
  ...pointsExchange,
]
module.exports = customRoute