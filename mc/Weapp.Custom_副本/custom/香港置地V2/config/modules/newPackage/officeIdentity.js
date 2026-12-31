module.exports = [
  {
    rule: '/a\\/custom\\/\\d*\\/officeIdentity\\/index(?:\\?|$)',
    path: '/officeIdentity/index/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
]
