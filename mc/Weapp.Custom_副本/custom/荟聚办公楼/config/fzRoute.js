const fzRoute = [
  {
    //自助积分
    rule: '((mallcoo.cn\\/a\\/user\\/(12068|12069|10008|12036|12170|12481)\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/(12068|12069|10008|12036|12170|12481)\\/selfintegral\\?))',
    path: '/selfintegral_12068/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
    "meta": {
      "businessSrc": 19
    }
  },
  {
    //自助积分提交结果详情页
    rule: 'mallcoo.cn\\/a\\/user\\/(12068|12069|10008|12036|12170|12481)\\/applyrecorddetals',
    path: '/applyrecorddetals_12068/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
    "meta": {
      "businessSrc": 19
    }
  },
  {
    //自助积分提交结果详情页
    rule: 'mallcoo.cn\\/a\\/user\\/(12068|12069|10008|12036|12170|12481)\\/applyrecord',
    path: '/applyrecord_12068/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
    "meta": {
      "businessSrc": 19
    }
  },
  {
    //商户列表
    rule: 'mallcoo.cn\\/a\\/home\\/(12068|12069|10008|12036|12170|12481)\\/shop\\/list',
    subpackage: 'views/shop',
    path: '/index_12068/index',
    isNew: true,
    "meta": {
      "mrk": "wsk_home/shop/list",
      "businessSrc": 34
    }
  },
  {
    //自助积分提交信息页
    rule: "mallcoo.cn\\/a\\/user\\/(12068|12069|10008|12036|12170|12481)\\/userinfosubmit",
    path: '/userinfosubmit_12068/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
    "meta": {
      "businessSrc": 19
    }
  }
]

module.exports = fzRoute
