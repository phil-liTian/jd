const sns_topic = [
  {
    //话题首页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/topic\\/index',
    path: '/topic/index/index',
    isNew: true,
    subpackage: 'views/sns',
  },
  {
    //UGC
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/topic\\/aha',
    path: '/topic/aha/index',
    shortRule: '\\d*\\/topic\\/aha',
    isNew: true,
    subpackage: 'views/sns',
  },
  {
    //Aha一下选择话题
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/topic\\/choosetopic',
    path: '/topic/choosetopic/index',
    isNew: true,
    subpackage: 'views/sns',
  },
  {
    //发布话题选择关联页面
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/topic\\/relation',
    path: '/topic/relation/index',
    isNew: true,
    subpackage: 'views/sns',
  },
]
module.exports = sns_topic
