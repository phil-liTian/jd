module.exports = [
  {
    //
    rule: '(/a\\/parking\\/\\d*\\/BindCar\\/addBindCar)|(/a\\/custom\\/\\d*\\/parking\\/addBindCar)',
    path: '/BindCar_c/AddBindCar',
    subpackage: 'views/park',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 5,
      mrk: '81c3e1',
    },
  },
  {
    //
    rule: '(/a\\/parking\\/\\d*\\/BindCar\\/BindCarManage)|(/a\\/custom\\/\\d*\\/parking\\/bindCarManageV2)',
    path: '/BindCar_c/BindCarManageV2',
    isNew: true,
    subpackage: 'views/park',
    meta: {
      businessSrc: 5,
      mrk: '2ee332',
    },
  },
  {
    // 智慧停车
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/parking\\/smartPark',
    path: '/smartPark/index',
    subpackage: 'views/park',
    isNew: true,
    meta: {
      businessSrc: 5,
      mrk: '67692a',
    },
  },
  {
    // 智慧停车
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/parking\\/smartFindCar',
    path: '/smartFindCar/index',
    subpackage: 'views/park',
    isNew: true,
    meta: {
      businessSrc: 5,
      mrk: '67692a',
    },
  }, {
    // 山姆停车券
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/parking\\/smCoupon',
    path: '/smCoupon/index',
    subpackage: 'views/park',
    isNew: true,
    meta: {
      businessSrc: 5,
      mrk: '98512d',
    },
  },
]
