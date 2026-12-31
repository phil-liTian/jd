// views/user/obc/index/index.js
const master = require('../../../../utils/app/master.js')
const api = require('../../../../utils/config/api.js')
const common = require('../../../../utils/common.js')
const siteCommon = require('../../../../utils/config/site.js')
const Card = require('./card.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      firstName: '',
      lastName: '',
      switch1Checked: false,
      switch2Checked: false,
      mallCardSetting: {
        HavePassword: false,
        IsThirdCRM: false,
        IsOpenCard: false,
        IsBindCard: false,
        RequiredFieldsList: [],
        BindCardFieldsList: [],
      },
      bindCardFieldsList: {},
      refID: '',
      showDialog: false,
      agreement1: `${getApp().globalData.domain}a/content/${getApp().globalData.mallId}/article/detail?id=31686`,//半岛臻伴条款及细则
      agreement2: `${getApp().globalData.domain}a/content/${getApp().globalData.mallId}/article/detail?id=31687`,//资料隐私与安全政策
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: async function (options) {
      wx.showLoading({
        title: '加载中',
      })
      let redirectUrl = options.redirectUrl || ''
      redirectUrl = decodeURIComponent(redirectUrl)
      common.setCookie(siteCommon.Cookie_User_Login_BackUrl, encodeURIComponent(redirectUrl))
      let opsdata = common.addParametsForLoginAndOpencard(getCurrentPages(), redirectUrl, options)
      let cookieRedirectUrl = common.getCookie(siteCommon.Cookie_User_Login_BackUrl)
      if (!redirectUrl && !!cookieRedirectUrl) {
        redirectUrl = decodeURIComponent(cookieRedirectUrl)
      }
      this.setData({
        mobile: common.getCookie(siteCommon.Cookie_Mobile),
        redirectUrl: redirectUrl,
        params: {
          businessSourceID: opsdata.ops_id || 0,
          businessSourceData: opsdata.ops_data || '',
        },
      })
      await this.getMallCardSetting()
      wx.hideLoading()
    },

    // 获取商场配置
    getMallCardSetting: function () {
      let self = this
      return new Promise(function (resolve) {
        common.invokeAPI(
          api.UserGetMallCardSetting,
          { MallID: getApp().globalData.mallId },
          {
            successCallback: function (res) {
              self.setData({
                'mallCardSetting.HavePassword': res.d.HaveAppPassword,
                'mallCardSetting.IsThirdCRM': res.d.IsThirdCRM,
                'mallCardSetting.IsOpenCard': res.d.IsThirdCRM ? res.d.IsOpenCard : true,
                'mallCardSetting.IsBindCard': res.d.IsBindCard,
                'mallCardSetting.RequiredFieldsList': res.d.RequiredFieldsList,
                'mallCardSetting.BindCardFieldsList': res.d.BindCardFieldsList,
                bindCardFieldsList: res.d.RequiredFieldsList,
              })
              resolve()
            },
            errorCallback: function () {
              resolve()
            },
          },
        )
      })
    },

    nameInput(e) {
      let type = e.currentTarget.dataset.type
      this.setData({
        [type]: e.detail.value,
      })
    },

    switchChange(e) {
      let type = e.currentTarget.dataset.type
      this.setData({
        [type]: e.detail.value,
      })
    },

    async submit() {
      if (!this.data.firstName) {
        common.showToast('请输入您的名')
        return
      }
      if (!this.data.lastName) {
        common.showToast('请输入您的姓')
        return
      }
      if (!this.data.switch1Checked || !this.data.switch2Checked) {
        common.showToast('请勾选协议')
        return
      }
      let cardFieldsList = this.data.bindCardFieldsList
      let settings = '{'
      for (let item of cardFieldsList) {
        let each = `"${item.Name}":"${item.Name == 'Remark10' ? this.data.firstName : this.data.lastName}",`
        settings += each
      }
      settings = settings.lastIndexOf(',') > -1 ? settings.substring(0, settings.lastIndexOf(',')) + '}' : '{ }'
      this.setData({
        settings: settings,
      })
      await this.requestSubscribeMessageByMsgkey(200)
      Card.checkMallCard(this)
    },

    goback() {
      common.goRoutePage(this.data.redirectUrl, 'reLaunch')
    },

    gotoCardInfo() {
      common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/cardinfo?redirectUrl=${encodeURIComponent(this.data.redirectUrl)}`, 'reLaunch')
    },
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

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },
  }),
)
