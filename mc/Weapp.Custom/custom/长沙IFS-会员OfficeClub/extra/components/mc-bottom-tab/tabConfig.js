const { mallId } = getApp().globalData
const tabBarList = [
  {
    name: '精美礼券',
    url: `https://m.mallcoo.cn/a/custom/${mallId}/ifs-officeClub/gift/list_c`,
    route: 'views/gift/list_c/index',
    icon: 'liquan',
  },
  {
    name: '首页',
    icon: 'home',
    url: '',
    route: 'views/home/index_c/index',
  },
  {
    name: '我的账户',
    url: `https://m.mallcoo.cn/a/custom/${mallId}/ifs-officeClub/user/center_c`,
    icon: 'my',
    route: 'views/user/center_c/index',
  },
]

module.exports = tabBarList
