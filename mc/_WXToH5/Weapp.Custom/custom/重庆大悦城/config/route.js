const customRoute = [{
  // 跳转七鱼客服插件
  rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/cqdyc\\/redirectQY',
  path: '/redirect/index',
  subpackage: 'newPackage',
  auth: true,
  isNew: true,
}, 
{
  rule: '\\/a\\/custom\\/\\d*\\/tonew',
  path: '/pages/tonew/index',
},
]

module.exports = customRoute