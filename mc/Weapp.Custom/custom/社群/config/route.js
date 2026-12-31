const snsCircle = require('./sns_circle')
const snsTopic = require('./sns_topic')
const customRoute = [...snsCircle, ...snsTopic]

module.exports = customRoute
