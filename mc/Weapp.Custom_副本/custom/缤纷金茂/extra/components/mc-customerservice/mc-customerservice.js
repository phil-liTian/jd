// components/mc-customerservice/mc-customerservice.js
const common = require('../../../utils/common.js')
const app = getApp()

Component({
  properties: {
    //标题
    page: {
      type: String,
      value: '',
    },
    itemId: {
      type: Number,
      value: 0,
    },

    //只显示back键，点击不做跳转，一般配合headBackEvent事件一起使用
    backshow: {
      type: Boolean,
      value: false,
    },
  },

  data: {
    isShow: false,
    moduleName: 'GoToWechatCustomerServiceModule',
    moduleData: {},
    isShowCustomerServiceMcComfirm: false,
    customdata: 'aaa',
    statusBarHeight: app.globalData.statusBarHeight,
    navigationBarHeight: app.globalData.statusBarHeight + 44,
    homeUrl: app.globalData.homePageUrl,
  },

  // 组件所在页面的生命周期函数
  pageLifetimes: {
    // attached:function(){
    //   this.getModuleData();
    // },
    show: function() {
      this.getModuleData()
    },
  },

  methods: {
    getModuleData: function() {
      var that = this
      var postData = {
        MallID: app.globalData.mallId,
        Page: that.data.page,
        ItemID:that.data.itemId,
        Name: that.data.moduleName,
        UserToken: common.getAuthToken(),
      }
      common.invokeAPI(app.globalData.domain + 'api/custom/CustomMiniProgramModule/GetModule', postData, {
        successCallback: function(res) {
          if (res.d.BtnImage != null && res.d.BtnImage.length > 0) {
            res.d.BtnImage = common.formatImgUrl(res.d.BtnImage, 100, 40, 1, 100, '_raw')
            res.d.BtnStyle = `background-image:url(${res.d.BtnImage});` + res.d.BtnStyle
          }
          if (res.d.ModalBGImage != null && res.d.ModalBGImage.length > 0) {
            res.d.ModalBGImage = common.formatImgUrl(res.d.ModalBGImage, 300, 0, 3, 100, '_raw')
            res.d.ModalStyle = `background-image:url(${res.d.ModalBGImage});` + res.d.ModalStyle
          }
          if (res.d.ModalContentImage != null && res.d.ModalContentImage.length > 0) {
            res.d.ModalContentImage = common.formatImgUrl(res.d.ModalContentImage, 300, 300, 3, 100, '_raw')
          }
          if (res.d.ModalConfirmBtnImage != null && res.d.ModalConfirmBtnImage.length > 0) {
            res.d.ModalConfirmBtnImage = common.formatImgUrl(res.d.ModalConfirmBtnImage, 300, 45, 1, 100, '_raw')
            res.d.ModalConfirmBtnStyle = `background-image:url(${res.d.ModalConfirmBtnImage});` + res.d.ModalConfirmBtnStyle
          }
          that.setData({
            moduleData: res.d,
            isShow: true,
          })
        },
        errorCallback: function(res) {
          wx.showModal({
            content: res.e,
            showCancel: false,
            success: function(res) {},
          })
        },
      })
    },

    customerServiceTap: function() {
      this.setData({
        isShowCustomerServiceMcComfirm: true,
      })
    },

    /**
     * 返回首页
     */
    backHome: function() {
      var that = this
      const common = require('../../utils/common.js')
      common.goRoutePage(that.data.homeUrl, 'reLaunch')
    },
  },
})
