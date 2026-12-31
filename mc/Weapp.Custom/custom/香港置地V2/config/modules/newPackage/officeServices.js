module.exports = [
  {
    rule: '/a\\/custom\\/\\d*\\/officeIdentity\\/officeServices(?:\\?|$)',
    path: '/officeIdentity/OfficeServices/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
]
