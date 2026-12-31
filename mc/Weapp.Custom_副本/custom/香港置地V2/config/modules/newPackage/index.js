const service = require('./service')
const apartment = require('./apartment')
const office = require('./office')
const officeIdentity = require('./officeIdentity')
const apartmentServices = require('./apartmentServices')
const officeServices = require('./officeServices')
const navigation = require('./navigation')

module.exports = [
  ...service,
  ...apartment,
  ...office,
  ...officeIdentity,
  ...apartmentServices,
  ...officeServices,
  ...navigation,
]
