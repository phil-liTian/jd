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
      isGHHL: false,
      title: '会员积分',
      submitUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/HL/Submit`,
      pointSetting:null,//自助积分配置信息
    },
    //
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      var ghhl =
        getApp().globalData.mallId == 11053 ||
          getApp().globalData.mallId == 11092 ||
          getApp().globalData.mallId == 10209 ||
          getApp().globalData.mallId == 10208 ||
          getApp().globalData.mallId == 10211 ||
          getApp().globalData.mallId == 10210 ||
          getApp().globalData.mallId == 10132 ||
          getApp().globalData.mallId == 10131 ||
          getApp().globalData.mallId == 10243 ||
          getApp().globalData.mallId == 10202 ||
          getApp().globalData.mallId == 10207 || 
          getApp().globalData.mallId == 10206 ||
          getApp().globalData.mallId == 10086 || 
          getApp().globalData.mallId == 10087 ||
          getApp().globalData.mallId == 10204 || 
          getApp().globalData.mallId == 10205 || 
          getApp().globalData.mallId == 10127 || 
          getApp().globalData.mallId == 10126 ||
          getApp().globalData.mallId == 11407 ||
          getApp().globalData.mallId == 13159 ||
          getApp().globalData.mallId == 11408
          ? true
          : false
      // var ghtitle = ghhl ? '扫码积分' : '上传小票'
      this.setData({
        isGHHL: ghhl,
        // title: ghtitle,
      })

      this.getPointSetting()
    },
    uploadFunction: function () {
      if (this.data.isGHHL) {
        common.scanQRCode(function (res) {
          console.log(res.result)
          common.checkIntegral(res.result, common)
        })
      } else {
        common.goRoutePage(this.data.submitUrl)
      }
    },
    scanCode:function (){
      common.scanQRCode(function (res) {
        console.log(res.result)
        common.checkIntegral(res.result, common)
      })
    },
    photoUpload:function (){
      common.goRoutePage(this.data.submitUrl)
    },
    getPointSetting: function () {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      // common.invokeAPI('https://m-t.mallcoo.cn/api/custom/HL/GetPointSetting', postData, {
      common.invokeAPI(`${getApp().globalData.domain}api/custom/HL/GetPointSetting`, postData, {
        successCallback: function (res) {
          if (res.d) {
            var setting = res.d
            if(res.d.IsPhotoPoint){
              setting.PhotoIcon = common.formatImgUrl(res.d.PhotoIcon,148,148,1,100,'png')
            }
            if(res.d.IsScanPoint){
              setting.ScanIcon = common.formatImgUrl(res.d.ScanIcon,148,148,1,100,'png')
            }
            self.setData({
              title: common.isNullOrEmpty(res.d.Title) ? '会员积分' : res.d.Title,
              pointSetting:setting,
            })
          }

        }, errorCallback: function () { },
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () { },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },
  })
)
