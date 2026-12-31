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
      authPath: '',
      mallCode: '',
      env: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      var requestData = { MallID: getApp().globalData.mallId }
      let that = this
      let userInfo = this.data.userInfo
      common.invokeAPI(`${api.ApiRootUrl_User}user/GetMallCard`, requestData, {
        successCallback: function (res) {
          that.setData({
            isShow: true,
          })
        },
        errorCallback: function (res) {
          // 如果没有会员卡的话，就跳转到开卡页面
          if (res.m == 403) {
            let localurl = `${getApp().globalData.domain}a/custom/${
              getApp().globalData.mallId
            }/tgl/yuanjing`
            var url = `${getApp().globalData.domain}a/user/${
              getApp().globalData.mallId
            }/obc?redirectUrl=${encodeURIComponent(localurl)}`
            common.goRoutePage(url, 'redirectTo')
          } else {
            common.showToast(common.errMsg(res.e))
          }
        },
      })

      this.getYuanjingConfig()
    },

    /**
     * 获取远景配置
     */
    getYuanjingConfig: function () {
      let that = this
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
          that.setData({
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