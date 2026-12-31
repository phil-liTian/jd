const customRoute = [
  // {
  //   rule: '/a\\/custom\\/\\d*\\/actSquare/index',
  //   path: '/views/promotion/actSquare/index',
  //   isNew: true,
  //   isHome: false,
  // },

  {
    // 活动广场
    rule: 'mallcoo.cn\\/a\\/promotion\\/\\d*\\/actSquare\\/index',
    path: '/promotion/actSquare/index',
    subpackage: 'custom',
    auth: false,
    isNew: true
  },
  {
    // 活动日历
    rule: 'mallcoo.cn\\/a\\/promotion\\/\\d*\\/actCalendar\\/index',
    path: '/promotion/actCalendar/index',
    subpackage: 'custom',
    auth: false,
    isNew: true
  },
]
module.exports = customRoute
