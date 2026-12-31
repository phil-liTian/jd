module.exports = {
  //下面的对象最终会覆盖到上面目录中所有的页面js中
  layoutConfig: {
    data: {
     
      isIphoneX: getApp().globalData.isIphoneX || false,
      headerHeight: getApp().globalData.statusBarHeight + 44,
      scrollBodyHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44)
    },
    invoke: function () {

    }
  }
};