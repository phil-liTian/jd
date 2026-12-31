const app = getApp();
module.exports = {
  //下面的对象最终会覆盖到上面目录中所有的页面js中
  layoutConfig: {
    data: {
      home_api: '/api/home/',
      home_website: '/a/home/',
      map_website : '/a/map/',
      isIphoneX: app.globalData.isIphoneX || false,
      headerHeight: app.globalData.statusBarHeight + 44
    },
    invoke: function () {

    }
  }
};