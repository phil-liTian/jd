// views/general/comingsoon.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      backgroundValue: 'transparent',
      agreeId: '',
      topHeight: '',
      bgHeight: '',
      RunwayDesc: '',
      agrees: [],
      agreeDetail: '',
      isAllSel: true,
      showPopup: false,
      showPage: true,
      RunwayPicture: '',
      agreeName: '',
      RunwayDesc2:'',
      subscribeMessageConfig: [
        {
          msgkey: 10012, // key值根据msg.js中的来
          template: null,
        },
      ],
    },
    closeModal () {
      this.setData({
        showPopup: false,
      })
    },
    checkAll () {
      const agrees = this.data.agrees
      let isAllSel = this.data.isAllSel
      for (const item of agrees) {
        item.selected = isAllSel
      }
      this.setData({
        agrees: this.data.agrees,
      })
      this._isAll()
    },
    _check (e) {
      console.log('e', e)
      const selected = e.currentTarget.dataset.selected
      const index = e.currentTarget.dataset.index
      const agrees = this.data.agrees
      agrees[index].selected = !selected
      this.setData({
        agrees: this.data.agrees,
      })
      this._isAll()
    },
    _isAll () {
      const agrees = this.data.agrees
      const isAllSel = agrees.every(ele => ele.selected)
      this.setData({
        isAllSel: !isAllSel,
      })
    },
    showDetail (e) {
      const detail = e.currentTarget.dataset.detail
      const agreeName = e.currentTarget.dataset.name

      this.setData({
        agreeDetail: detail,
        agreeName,
        showPopup: true,
      })
    },
    goRunWay (e) {
      const agreeId = this.data.agreeId
      const postData = {
        AgreementID: agreeId,
        Mallid: getApp().globalData.mallId,
      }
      common.invokeAPI(`${this.domain}api/custom/TGL/ConfirmRunwayAgreement`, postData, {
        successCallback: res => {
          console.log('确认协议', res)
        },
      })
      const url = `${this.domain}a/custom/${getApp().globalData.mallId}/runway/runHome`
      common.goRoutePage(url)
    },
    goHome () {
      const url = getApp().globalData.homePageUrl
      common.goRoutePage(url, 'reLaunch')
    },
    _queryAgree () {
      const postData = {
        Mallid: getApp().globalData.mallId,
      }
      common.invokeAPI(`${this.domain}api/custom/TGL/GetRunwayAgreement`, postData, {
        successCallback: res => {
          console.log('res', res)
          const RunwayDesc = res.d?.RunwayDesc?.replace(/\n/g, '<br />')
          const RunwayDesc2 = res.d?.RunwayDescV2?.replace(/\n/g, '<br />')
          const Agreements = res.d?.Agreements
          const RunwayPicture = res.d.RunwayPicture
          if (RunwayPicture) {
            this.setData({
              RunwayPicture: common.formatImgUrl(RunwayPicture, 654, 280, 1, 100, '_raw'),
            })
          }
          const IsConfirm = res.d.IsConfirm
          const IsRealTimeAuth = res.d.IsRealTimeAuth
          if (!IsRealTimeAuth && IsConfirm) {
            const url = `${this.domain}a/custom/${getApp().globalData.mallId}/runway/runHome`
            common.goRoutePage(url, 'reLaunch')
            return
          }
          const agreeId = res.d.ID
          Agreements.map(ele => {
            ele.selected = false
            return ele
          })
          this.setData({
            showPage: false,
            RunwayDesc,
            RunwayDesc2,
            agrees: Agreements,
            agreeId,
          })
          this._queryRect()
        },
      })
    },
    _queryRect () {
      var query = wx.createSelectorQuery()
      // 选择id
      var that = this
      query
        .select('.intro')
        .boundingClientRect(function (rect) {
          console.log('rect', rect)
          // console.log(rect.width)
          const height = `${rect.height}px`
          const bgHeight = `calc(100% - ${height})`
          that.setData({
            topHeight: height,
            bgHeight,
          })
        })
        .exec()
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      this._queryAgree()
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
  })
)
