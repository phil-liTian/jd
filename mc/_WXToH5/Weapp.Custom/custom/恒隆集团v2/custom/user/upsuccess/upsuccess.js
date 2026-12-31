const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
var siteCommon = require('../../../utils/config/site.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      inviteUid: '', //邀请人的UID
      inviteFrom: '', //邀请来源
      inViteAid: '', //邀请的活动ID
      inviteUserData: {}, //邀请人的信息
      isShow: false,
      url: '', //二维码链接
      centerUrl: getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/center',
      homeUrl: getApp().globalData.domain + 'a/home/' + getApp().globalData.mallId,// 改为返回首页
    },
    //
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {},

    gotoHomePage: function(){
      // common.goRoutePage(this.data.homeUrl, "reLaunch")
      common.goHomePage("reLaunch");
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},
  })
)
