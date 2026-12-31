const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')
const api = require('../../../utils/config/api.js')
import { getMallExtentionConfig } from '../../../extra/apis/common'

const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      userToken: '',
      title: '',
      showConfirm: false,
      redirectUrl: '',
      isShow: false,
      extraParams: null,
      authPath: '',
      mallCode: '',
      env: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      // 根据入口参数设置游戏状态与参数
      try {
        const optionsObj = options || {}
        const extraParams = optionsObj.extraParams
        if(extraParams){
          this.setData({
            extraParams: JSON.parse(decodeURIComponent(extraParams)),
          })
        }
        console.log('==================')
        console.log(JSON.stringify(this.data.extraParams))
      } catch (e) {
        console.warn('parse playGame/gameParams failed', e)
      }
      // var self = this
      // var thirdpartyUrl = "https://wechatplat.cn/sanlitun/index.html"
      // if (options && options.url) {
      //   var decodeUrl = decodeURIComponent(options.url)
      //   if (!common.isNullOrEmpty(decodeUrl)) {
      //     thirdpartyUrl = decodeUrl
      //   }
      // }
      var requestData = { MallID: getApp().globalData.mallId }
      common.invokeAPI(`${api.ApiRootUrl_User}user/GetMallCard`, requestData, {
        successCallback: () => {
          // this.gotoUrl(thirdpartyUrl,res.d.CardNo,res.d.UserName)
          this.setData({
            isShow: true,
          })
        },
        errorCallback: res => {
          // 如果没有会员卡的话，就跳转到开卡页面
          if (res.m === 403) {
            // self.gotoOBC()
            let localurl = `${getApp().globalData.domain}a/custom/${
              getApp().globalData.mallId
            }/tgl/yuanjing`
            var url = `${getApp().globalData.domain}a/user/${
              getApp().globalData.mallId
            }/obc?redirectUrl=${encodeURIComponent(localurl)}`
            common.goRoutePage(url, 'redirectTo')
          } else {
            common.showToast(common.errMsg(res.e))
            // ui_ctrl.showError(errMsg(res.e));
          }
        },
      })

      this.getYuanjingConfig()
    },

    /**
     * 获取远景配置
     */
    getYuanjingConfig: function () {
      getMallExtentionConfig({
        ConfigKey: 'yuanjing_config',
      }).then(res => {
        if (res.d && res.d.ConfigValue) {
          let config = {}
          try {
            config = JSON.parse(res.d.ConfigValue)
          } catch (e) {
            config = {}
          }
          this.setData({
            authPath: config.authPath || '',
            mallCode: config.mallCode || '',
            env: config.env || '',
          })
        }
      })
    },

    gotoUrl: function (thirdpartyUrl, cardNo, userName) {
      let pageurl = thirdpartyUrl
      if (thirdpartyUrl.indexOf('?') >= 0) {
        pageurl = `${thirdpartyUrl}&cardNo=${cardNo}&userName=${userName}` //跳转h5的地址
      } else {
        pageurl = `${thirdpartyUrl}?cardNo=${cardNo}&userName=${userName}` //跳转h5的地址
      }
      console.log('==============================================')
      console.log(pageurl)
      console.log('==============================================')
      common.goRoutePage(pageurl, 'redirectTo', true)
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {},
  })
)
