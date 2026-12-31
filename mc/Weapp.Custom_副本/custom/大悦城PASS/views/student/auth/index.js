//const { lastRun } = require('gulp');
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      config: {},
      popData: {
        showImg: false,
        image: '',
        width: '',
        height: '',
      },
      shareData: {
        Title: '',
        Picture: '',
      },
      showRule: false,
      showStudentVerifyDialog: false,
      studentcheckCode: '',
      showVerifyAlert: false,
    },

    onLoad(options) {
      if(options._ops_data) {
        this.setData({
          scanParam: decodeURIComponent(options._ops_data)
        })
      }
      if(options.uid){
        this.setData({
          uid: options.uid
        })
      }
      this.checkStudentPluginForUpdate()
    },
    checkStudentPluginForUpdate() {
      if (!wx.getPluginUpdateManager || !wx.getUpdateManager) {
        return
      }
      // 检查学生验证插件更新
      const pluginManager = wx.getPluginUpdateManager({
        pluginId: 'wxa16657d57059e0f0',
      })
      const weappManager = wx.getUpdateManager()
      console.log('pluginManager', pluginManager, 'weapp manager', weappManager)
      pluginManager.onUpdateReady(() => {
        console.log('onUpdateReady pluginManager')
        weappManager.applyUpdate()
      })
      pluginManager.onUpdateFailed(() => {
        console.log('onUpdateFailed pluginManager')
        // TODO: 更新失败开发者可做上报，方便监控
      })
    },
    verifyAlertCancel() {
      this.setData({
        showVerifyAlert: false,
      })
    },
    onShowStudentVerifyDialog() {
      this.setData({
        showVerifyAlert: true,
      })
    },
    verifyAlertConfirm() {
      this.setData({
        showStudentVerifyDialog: true,
        showVerifyAlert: false,
      })
    },
    onStudentVerifyClose() {
      if (!this.data.studentcheckCode) {
        return
      }
      // 验证学生身份
      this.checkStudentIdentity()
    },
    onStudentVerifyAuth(e) {
      const code = e.detail.wx_studentcheck_code
      if (code) {
        this.setData({
          studentcheckCode: code,
        })
        // 验证学生身份
        this.checkStudentIdentity()
      }
    },
    checkStudentIdentity() {
      if (this.data.config.verified) {
        return
      }
      let postData = {
        mallId: getApp().globalData.mallId,
        studentCheckCode: this.data.studentcheckCode,
        appId: getApp().globalData.appId,
        miniOpenId: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
      }
      if(this.data.scanParam) {
        postData.scanParam = this.data.scanParam
      }
      if(this.data.uid) {
        postData.inviteUserId = this.data.uid
      }
      let self = this
      common.invokeAPI(getApp().globalData.domain + 'api/paas-custom/student/studentVerify', postData, {
        successCallback: function(res) {
          if (res.d.bizCode == 1 && res.d.data.success) {
            common.showToast('认证成功')
            self.setData({
              config: {}
            })
            self.getConfig()
            return
          }
          common.showToast(res.d.msg)
        },
        errorCallback: function(res) {
          common.showToast(res.e)
        },
      })
    },
    //获取海报
    getConfig() {
      let postData = { mallId: getApp().globalData.mallId }
      let self = this
      let shareData = this.data.shareData

      common.invokeAPI(getApp().globalData.domain + 'api/paas-custom/student/verifyPageConfig', postData, {
        successCallback: function(res) {
          if(res.d.bizCode != 1) {
            common.showToast(res.d.msg)
            return
          }
          let result = res.d.data
          result.bgColor = common.hexify(result.bgColor)
          result.bgImage = common.formatImgUrl(result.bgImage, 750, 0, 3)
          result.unVerifyIcon = common.formatImgUrl(result.unVerifyIcon, 750, 0, 3)
          result.verifiedIcon = common.formatImgUrl(result.verifiedIcon, 750, 0, 3)
          result.moduleConfigs.forEach(element => {
            element.openContents.forEach(ele => {
              ele.image = common.formatImgUrl(ele.image, 750, 0, 3)
              if (ele.responseType == 4) {
                ele.responseContent = common.formatImgUrl(ele.responseContent, 750, 0, 3)
              }
            })
          })
          result.btmImg = result.verified ? result.verifiedIcon : result.unVerifyIcon
          if (result.shareConfig) {
            shareData.Title = result.shareConfig.title
            shareData.Picture = common.formatImgUrl(result.shareConfig.image, 500, 400, 1)
          }
          self.setData({
            config: result,
            shareData,
          })
        },
      })
    },
    handloadImage(e) {
      const { height, width } = e.detail
      const { idx, index } = e.currentTarget.dataset
      this.setData({
        [`config.moduleConfigs[${index}].openContents[${idx}].width`]: 670,
        [`config.moduleConfigs[${index}].openContents[${idx}].height`]: height * (670 / width),
      })
    },
    handloadBtImage(e) {
      const { height, width } = e.detail
      this.setData({
        [`config.btWidth`]: 670,
        [`config.btHeight`]: height * (670 / width),
      })
    },
    handloadPopImage(e) {
      const { height, width } = e.detail
      this.setData({
        [`popData.width`]: 720,
        [`popData.height`]: height * (720 / width),
      })
    },
    moreTap() {
      if (!this.data.config.verified) {
        this.onShowStudentVerifyDialog()
        return
      }
      this.setData({
        showRule: true,
      })
    },
    contentTap(e) {
      if (!this.data.config.verified) {
        this.onShowStudentVerifyDialog()
        return
      }
      const { type, content, url } = e.currentTarget.dataset
      if (type == 4) {
        this.setData({
          ['popData.image']: common.formatImgUrl(content, 750, 0, 3),
          ['popData.showImg']: true,
        })
        return
      }
      if (type != 0) {
        common.goRoutePage(url)
      }
    },
    authTap() {
      if (!this.data.config.verified) {
        this.onShowStudentVerifyDialog()
      }
    },
    popClose() {
      this.setData({
        ['popData.image']: '',
        ['popData.showImg']: false,
        [`popData.width`]: '',
        [`popData.height`]: '',
      })
    },
    ruleClose() {
      this.setData({
        showRule: false,
      })
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.getConfig()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},
    onShareAppMessage: function() {
      return {
        title: this.data.shareData.Title,
        path: this.shareUrl,
        imageUrl: this.data.shareData.Picture,
      }
    },
  }),
)
