const osRoute = [
  {
    rule: '/a\\/custom\\/\\d*\\/lost-registration-list',
    path: '/origationService/lostRegistrationList/index',
    isNew: true,
    subpackage: 'newPackage',
    auth: false,
    'meta': {
      'businessSrc': 20010,
    },
  },
  {
    rule: '/a\\/custom\\/\\d*\\/lost-registration',
    path: '/origationService/lostRegistration/index',
    isNew: true,
    subpackage: 'newPackage',
    auth: false,
    'meta': {
      'businessSrc': 20010,
    },
  },  {
    rule: '/a\\/custom\\/\\d*\\/myOrder',
    subpackage: 'newPackage',
    path: '/origationService/myOrder/index',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    rule: '/a\\/custom\\/\\d*\\/orderDetail',
    subpackage: 'newPackage',
    path: '/origationService/orderDetail/index',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },  {
    rule: '/a\\/custom\\/\\d*\\/agreement',
    subpackage: 'newPackage',
    path: '/origationService/agreement/index',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },{
    rule: '/a\\/custom\\/\\d*\\/payResult',
    subpackage: 'newPackage',
    path: '/origationService/payResult/index',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
]

module.exports = osRoute
