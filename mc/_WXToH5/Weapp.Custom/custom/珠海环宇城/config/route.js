const ownerCertification = require('./ownerCertifitcation')
const customRoute = [
  ...ownerCertification,
  {
    // 首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
  },
  {
    // 一码付协议
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/ZHHYC\\/protocolpg',
    path: '/protocol/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
  },
  {
    // 商店首页
    rule: 'mallcoo.cn/a\\/storedCard\\/\\d*\\/index',
    path: '/index_c/index',
    subpackage: 'views/storedCard',
    auth: true,
    isNew: true,
    meta: {
      mrk: 'wsk_home/storedCard/index',
      businessSrc: 39,
    },
  },
  // 隐私协议
  {
    rule: 'mallcoo.cn/a\\/storedCard\\/\\d*\\/agreement',
    path: '/agreement_c/index',
    subpackage: 'views/storedCard',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 39,
    },
  },
  {
    rule: 'mallcoo.cn/a/storedCard/\\d*/mywallet',
    path: '/mywallet_c/index',
    subpackage: 'views/storedCard',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 39,
    },
  },
  //我的储值卡
  {
    rule: '/a\\/storedCard\\/\\d*\\/storedlist',
    path: '/storedlist_c/index',
    subpackage: 'views/storedCard',
    isNew: true,
    meta: {
      mrk: 'wsk_home/storedCard/storedlist/index',
      businessSrc: 39,
    },
  },
]

module.exports = customRoute
