const customRoute = [
  {
    //开卡——index
    rule: "mallcoo.cn\\/a\\/user\\/\\d*\\/obc",
    path: "/identity/getUserInfo/getUserInfo",
    subpackage: 'custom',
    retain:true
  },
]
module.exports = customRoute
