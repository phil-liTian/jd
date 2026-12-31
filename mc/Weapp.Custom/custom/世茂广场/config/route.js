const customRoute = [
  {//跳转AI插件
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/SMGC\\/imctmIndex',
    path: '/imctm/index',
    subpackage: 'views/arservice',
    isNew: true
  },
   {//跳转AI插件
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/SMGC\\/imctmwebview',
    path: '/imctm/webview',
    subpackage: 'views/arservice',
    isNew: true
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/SMGC\\/imctmopenbox',
    path: '/imctm/openbox',
    subpackage: 'views/arservice',
    isNew: true
  }
]
module.exports = customRoute