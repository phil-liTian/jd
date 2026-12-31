const customRoute = [
  {//跳转第三方h5
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/Common\\/ToThirParty',
    path: '/ToThirParty/index',
    subpackage: 'custom',
    auth: true,
    isNew: true
  }
]
module.exports = customRoute