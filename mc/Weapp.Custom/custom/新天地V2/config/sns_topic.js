const sns_topic = [
  {
    //话题首页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/topic\\/index',
    path: '/topic/index/index',
    isNew: true,
    subpackage: 'views/sns',
    "meta": {
      "businessSrc": 20000
    }
  },
  {
    //UGC
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/topic\\/aha',
    path: '/topic/aha/index',
    shortRule: "\\d*\\/topic\\/aha",
    isNew: true,
    subpackage: 'views/sns',
    "meta": {
      "businessSrc": 20000
    }
  },
  {
    //Aha一下选择话题
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/topic\\/choosetopic',
    path: '/topic/choosetopic_c/index',
    isNew: true,
    subpackage: 'views/sns',
    "meta": {
      "businessSrc": 20000
    }
  },
  {
    //选择话题页面
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/topic\\/selecttopic',
    path: '/topic/selecttopic/index',
    isNew: true,
    subpackage: 'views/sns',
    "meta": {
      "businessSrc": 20000
    }
  },
  {
    //发布话题
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/topic\\/publish',
    path: '/topic/publish/index',
    isNew: true,
    subpackage: 'views/sns',
    "meta": {
      "businessSrc": 20000
    }
  },
  {
    //全部评论
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/topic\\/comments',
    path: '/topic/comments/index',
    isNew: true,
    subpackage: 'views/sns',
    "meta": {
      "businessSrc": 20000
    }
  },
  {
    //团购
    rule: 'mallcoo.cn\\/a\\/tuan\\/\\d*\\/tuan\\/index',
    path: '/index_c/index',
    subpackage: 'views/tuan',
    "meta": {
      "businessSrc": 20000
    }
  },
  {
    //会员日
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/members',
    path: '/index/index',
    isNew: true,
    subpackage: 'views/members',
    "meta": {
      "businessSrc": 20000
    }
  },
  {
    //宠物详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/care',
    path: '/pets/index',
    isNew: true,
    subpackage: 'views/user',
    "meta": {
      "businessSrc": 20000
    }
  },
  {
    //宠物
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/addcare',
    path: '/addpet/index',
    isNew: true,
    subpackage: 'views/user',
    "meta": {
      "businessSrc": 20000
    }
  }
]
module.exports = sns_topic
