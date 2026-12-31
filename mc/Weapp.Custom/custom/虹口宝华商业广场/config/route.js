/*
 * @Author: lqiao
 * @Date: 2021-12-30 16:09:57
 * @LastEditTime: 2022-01-14 20:02:02
 * @LastEditors: lqiao
 * @FilePath: \Weapp.Custom\custom\锦沧文华广场\config\route.js
 */
const customRoute = [
  {
    //首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
  },
  {
    //个人中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
  },
  {
    //会员权益
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Right\\/Privilege',
    path: '/right/privilege_c/index',
    subpackage: 'views/user',
    auth: true,
  },
  {
    //自助积分
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))',
    path: '/selfintegral_c/index',
    subpackage: 'views/user',
    auth: true,
  },
]
module.exports = customRoute
