const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      resultData: {},
      isShow: false,
      recommendData: {},
    },

    /**
     * 生命周期函数--监听页面加载
     */
    //获取商场推荐位
    getrecommend: function() {
      var self = this
      common.invokeAPI(
        api.ApiRootUrl_Content + 'Recommend/GetRecommend',
        { MallID: getApp().globalData.mallId, ModuleID: 6, RefID: '', SubModuleID: 61 },
        {
          successCallback: function(res) {
            if (res != null && res.d != null) {
              var imgUrl = common.formatImgUrl(res.d.Photo)
              res.d.Photo = imgUrl
              if (!common.isNullOrEmpty(res.d.ResUrl)) {
                // var dataHref = res.d.ResUrl.replace("{PPRID}", res.d.ID);
                // res.d.ResUrl = dataHref;
              } else {
                res.d.ResUrl = ''
              }
              self.setData({
                recommendData: res.d,
              })
            }
          },
        },
      )
    },
    onLoad: function(options) {
      //console.log(JSON.stringify(options))
      let state = options.state
      let id = options.id
      if (!common.isNullOrEmpty(options.errMsg)) {
        this.setData({
          errMsg: options.errMsg,
        })
      }
      this.setData({
        id: id,
        jifen: getApp().globalData.jifen,
      })
      this.getStates(state)
      this.getrecommend()
    },

    getStates: function(state) {
      let resultData = {}
      switch (state) {
        case '3':
        case '4':
          resultData.statusText = '二维码有误请到服务台进行人工' + getApp().globalData.jifen + '！'
          resultData.btnCount = 0
          resultData.iconType = 'warn'
          // resultData.iconColor = '#fd6a5f'
          break
        case '5':
        case '6':
          resultData.statusText = '该小票已被领取'
          resultData.isCustomSlot = true
          resultData.iconType = 'warn'
          // resultData.iconColor = '#fd6a5f'
          break
        case '7':
          resultData.statusText = getApp().globalData.jifen + '领取成功'
          resultData.btnCount = 1
          resultData.iconType = 'success'
          // resultData.iconColor = '#45bb44'
          resultData.primaryBtnText = '查看' + getApp().globalData.jifen + '详情'
          resultData.bindprimaryevent = 'checkPoint'
          break
        case '8':
          resultData.statusText = getApp().globalData.jifen + '领取失败'
          resultData.describeText = '很抱歉，服务器开小差了，请稍后再试！'
          resultData.btnCount = 1
          resultData.iconType = 'warn'
          // resultData.iconColor = '#fd6a5f'
          resultData.primaryBtnText = '立即重试'
          resultData.bindprimaryevent = 'getBonus'
          break
        case '9':
          resultData.statusText = '已过有效期，下次请尽早领取！'
          resultData.isCustomSlot = true
          resultData.iconType = 'warn'
          // resultData.iconColor = '#fd6a5f'
          break
        case '10':
          resultData.statusText =
            '您的' +
            getApp().globalData.jifen +
            '申请已提交，系统正在处理中，您可以稍后在' +
            getApp().globalData.jifen +
            '详情中查看结果。请保留您的二维码小票直至确认' +
            getApp().globalData.jifen +
            '成功'
          resultData.btnCount = 1
          resultData.iconType = 'success'
          // resultData.iconColor = '#45bb44'
          resultData.primaryBtnText = '查看' + getApp().globalData.jifen + '详情'
          resultData.bindprimaryevent = 'checkPoint'
          break
        case '-100':
          resultData.statusText = this.data.errMsg
          resultData.btnCount = 0
          resultData.iconType = 'warn'
          // resultData.iconColor = '#fd6a5f'
          break
      }
      this.setData({
        resultData: resultData,
      })
    },

    checkPoint: function() {
      var mybonusUrl = this.domain + 'a/user/' + getApp().globalData.mallId + '/Point/List'
      common.goRoutePage(mybonusUrl)
    },

    getBonus: function() {
      let self = this
      let postdata = {
        MallID: getApp().globalData.mallId,
        PprID: this.data.id,
      }
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      common.invokeAPI(self.domain + 'a/p/api/Consume/GetBonus', postdata, {
        successCallback: function(res) {
          wx.hideLoading()
          let state = res.d.State
          self.getStates(state)
        },
        errorCallback: function(res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },

    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      console.log(1111111111)
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},
  }),
)
