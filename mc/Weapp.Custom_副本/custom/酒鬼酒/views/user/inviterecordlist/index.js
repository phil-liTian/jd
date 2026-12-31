const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44 - 112,
      listdata: [],
      pageindex: 1,
      refreshtitm: '',
      timedata: {},
      endtime: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad() {
      let nowdata = new Date()
      let months = nowdata.getMonth() + 1
      this.setData({
        timedata: {
          year: nowdata.getFullYear(),
          month: months,
          timeDesName: `${nowdata.getFullYear()}年${months}月`,
          timeDes: `${nowdata.getFullYear()}-${months}`,
        },
        endtime: `${nowdata.getFullYear()}年${months}月`,
      })
      this.pullDownComponent = this.selectComponent('#pulldown')
      this.getdata()
    },
    changedate(e) {
      let self = this
      let value = e.detail.value
      let years = value.split('-')[0]
      let months = value.split('-')[1]
      self.data.timedata.timeDesName = `${years}年${months}月`
      self.data.timedata.timeDes = `${years}-${months}`
      self.data.timedata.year = years
      self.data.timedata.month = months
      if (!common.isNullOrEmpty(value)) {
        self.setData({
          timedata: self.data.timedata,
        })
        self.handleRefresh()
      }
    },
    handleRefresh() {
      this.setData({
        pageindex: 1,
        listdata: [],
      })
      this.getdata()
      this.pullDownComponent.loadingStatus(2, false)
    },
    handleLoadMore() {
      this.getdata()
    },

    getdata() {
      wx.showLoading()
      this.pullDownComponent.loadingStatus(1)
      let url = api.ApiRootUrl_Shopping + 'UserInfo/InviteRecord?_mid=' + getApp().globalData.mallId
      common.invokeAPI(
        url,
        { PageIndex: this.data.pageindex, PageSize: '10', year: this.data.timedata.year, month: this.data.timedata.month },
        {
          successCallback: res => {
            wx.hideLoading()
            this.setData({
              isshowdata: true,
            })
            if (res?.d && res?.d?.List.length) {
              let result = res.d
              let list = this.data.listdata
              result.RefreshTime = common.dateFormat(result.RefreshTime, 'MM月dd HH:mm更新')
              result.List.forEach(item => {
                item.InviteeAvatar = common.isNullOrEmpty(item.InviteeAvatar)
                  ? 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                  : common.formatImgUrl(item.InviteeAvatar, 176, 176, 0, 100, 'jpg')
                item.InviteTime = common.dateFormat(item.InviteTime, 'yyyy-MM-dd HH:mm:ss')
                list.push(item)
              })
              this.setData({
                listdata: list,
                refreshtitm: result.RefreshTime,
                pageindex: (this.data.pageindex += 1),
              })
              this.pullDownComponent.loadingStatus(2, res.d.List.length == 10)
            } else {
              if (this.data.pageindex === 1) {
                this.setData({
                  list: [],
                })
              }
              this.pullDownComponent.loadingStatus(0, this.data.pageindex === 1)
            }
          },
          errorCallback: err => {
            wx.hideLoading()
            common.showToast(err?.e || '请求失败')
            this.pullDownComponent.loadingStatus(-1)
          },
        },
      )
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {},

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh() {},
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage() {},
  }),
)
