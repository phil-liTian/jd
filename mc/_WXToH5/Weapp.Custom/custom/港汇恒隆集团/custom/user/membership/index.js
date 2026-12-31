const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
var siteCommon = require('../../../utils/config/site.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight:  getApp().globalData.statusBarHeight + 44,
      inviteUid: '', //邀请人的UID
      inviteFrom: '', //邀请来源
      inViteAid: '', //邀请的活动ID
      inviteUserData: {}, //邀请人的信息
      isShow: false,
      url: '', //二维码链接
      RegisterUrl:'',
    },

    gotoRegister: function(){

      if(common.isNullOrEmpty(this.data.RegisterUrl)){
        common.showToast('FN码为空');
      }else{
        common.goRoutePage(this.data.RegisterUrl);
      
      }

    },
    //
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      if (options && options.c_fn) {
        if(common.isNullOrEmpty(options.c_fn)){
          common.showToast('FN码为空');
        }else{
          var cfn = decodeURIComponent(options.c_fn)
          var url = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/HL/Register?c_fn=' + encodeURIComponent(cfn)
          this.setData({
            RegisterUrl: url
          })
        }
      }else{
        common.showToast('FN码为空');
      }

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
