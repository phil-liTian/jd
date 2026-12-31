const customParkRoute=[
  {
    //首页
    rule: "((mallcoo.cn\\/a\\/parking\\/\\d*$)|(mallcoo.cn\\/a\\/parking\\/\\d*\\?))",
    auth: true,
    replaceattr:true
  },
  {
    //首页
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/Home_Index',
    auth: true,
    replaceattr:true
  },
  {
    //首页
    rule: "mallcoo.cn\\/a\\/parking\\/\\d*\\/home\\/index",
    auth: true,
    replaceattr:true
  },
  {
    //首页
    rule: "mallcoo.cn\\/a\\/park\\/\\d*\\/Park\\/Details",
    auth: true,
    replaceattr:true
  },
  {
    //首页
    rule: "mallcoo.cn\\/a\\/park\\/\\d*\\/park\\/list",
    auth: true,
    replaceattr:true
  },
  {
    //首页
    rule: "mallcoo.cn\\/a\\/parking\\/\\d*\\/ParkFee\\/PayByPlate",
    auth: true,
    replaceattr:true
  }
]
module.exports = customParkRoute