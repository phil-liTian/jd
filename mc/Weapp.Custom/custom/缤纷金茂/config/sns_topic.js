const sns_topic = [
  {
    //话题首页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/topic\\/index',
    path: '/sns/topic/index/index',
    isNew: true,
    subpackage: 'newPackage',
    meta: {
      businessSrc: 20000
    },
  },
  {
    //UGC
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/topic\\/aha',
    path: '/sns/topic/aha/index',
    shortRule: "\\d*\\/topic\\/aha",
    isNew: true,
    subpackage: 'newPackage',
    meta: {
      businessSrc: 20000
    },
  },
  {
    //Aha一下选择话题
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/topic\\/choosetopic',
    path: '/sns/topic/choosetopic/index',
    isNew: true,
    subpackage: 'newPackage',
    meta: {
      businessSrc: 20000
    },
  },
  {
    //发布话题选择关联页面
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/topic\\/relation',
    path: '/sns/topic/relation/index',
    isNew: true,
    subpackage: 'newPackage',
    meta: {
      businessSrc: 20000
    },
  },
  {
    //发布话题
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/topic\\/publish',
    path: '/sns/topic/publish/index',
    isNew: true,
    subpackage: 'newPackage',
    meta: {
      businessSrc: 20000
    },
  },
]
module.exports = sns_topic
