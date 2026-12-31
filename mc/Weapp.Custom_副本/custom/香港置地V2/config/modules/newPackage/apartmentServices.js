module.exports = [
  {
    rule: '/a\\/custom\\/\\d*\\/officeIdentity\\/apartmentServices(?:\\?|$)',
    path: '/officeIdentity/Services/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
]
