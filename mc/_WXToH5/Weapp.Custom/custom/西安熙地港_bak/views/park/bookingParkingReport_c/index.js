const master = require('../../../utils/app/master.js')
const { getReservationOrder, cancelReservationParkingPlace } = require('../../../extra/apis/parking/index')
const { statusOptions } = require('./options')
const { statusBarHeight, windowHeight } = getApp().globalData

Page(
  master.build({
    data: {
      statusOptions,
      currentItem: {},
      PageSize: 10,
      title: '预约记录',
      statusBarHeight: statusBarHeight + 44,
      windowHeight: windowHeight - statusBarHeight - 44,
      loading: false, //上拉加载更多的loading
      refreshLoading: false, //下拉刷新页面的loading
      list: [],
      // 弹出展示判断
      showModal: false,
      showModal2: false,
      // 选中的撤销原因
      revokeReason: '',
      showPopupSelect: false,
      revokeReasonList: [
        {
          label: '行程取消',
          value: 0,
        },
        {
          label: '交通不便',
          value: 1,
        },
        {
          label: '去其他商场',
          value: 2,
        },
        {
          label: '预留时间不够',
          value: 3,
        },
        {
          label: '其他原因取消',
          value: 4,
        },
      ],
    },
    getStatusLabel(value) {
      const fundItem = statusOptions.find(n => value === n.value)
      return fundItem?.label
    },
    formatDate(date, formatStr) {
      return formatStr
        .replace('YYYY', date.getFullYear())
        .replace('MM', this.addZero(date.getMonth() + 1))
        .replace('DD', this.addZero(date.getDate()))
    },
    addZero(number) {
      return number < 10 ? `0${number}` : number
    },
    getDay(date) {
      const timeFormat = this.formatDate(new Date(date.replace(/-/g, '/')), 'MM月DD日')
      const today = this.formatDate(new Date(), 'MM月DD日')
      if (timeFormat === today) {
        return '今天'
      }
      const yestday = this.formatDate(new Date(new Date().getTime() - 24 * 60 * 60 * 1000), 'MM月DD日')
      if (timeFormat === yestday) {
        return '昨天'
      }
      // const beforeYestday = this.formatDate(new Date(new Date().getTime() - 2 * 24 * 60 * 60 * 1000), 'MM月DD日')
      // if (timeFormat === beforeYestday) {
      //   return '前天'
      // }
      return timeFormat
    },
    getTime(date) {
      const dateObj = new Date(date.replace(/-/g, '/'))
      return `${this.addZero(dateObj.getHours())}:${this.addZero(dateObj.getMinutes())}`
    },
    getReservationOrder() {
      const { PageIndex, PageSize } = this.data
      getReservationOrder({
        PageIndex,
        PageSize,
      }).then(res => {
        if (res.d && res.m) {
          this.setData({
            list: res.d.map(n => {
              const start = n.ReservationTime
              const end = n.FailureTime
              n.showTime = `${this.getDay(start)} ${this.getTime(start)}-${this.getTime(end)}`
              return n
            }),
          })
        }
      })
    },
    revokeHandler() {
      this.setData({ showPopupSelect: true })
    },
    closeModal2() {
      this.setData({
        showModal2: false,
      })
    },
    showRevokeModal(e) {
      this.data.currentItem = e.currentTarget.dataset.item
      this.setData({ showModal: true })
    },
    showRevokeModal2(e) {
      console.log(e)
      this.setData({
        currentItem: e.currentTarget.dataset.item,
      })
      this.setData({ showModal2: true })
    },
    submit() {
      const { currentItem, revokeReason, revokeReasonList } = this.data
      cancelReservationParkingPlace({
        OrderId: currentItem.ID,
        CancelReason: revokeReasonList[revokeReason]?.label,
      }).then(res => {
        if (res.m) {
          this.setData({
            showPopupSelect: false,
          })
          this.getReservationOrder()
          wx.showToast({
            title: '撤销成功',
            icon: 'none',
            duration: 3000,
          })
        }
      })
    },
    // 选中的撤销原因
    changeSelect(e) {
      this.setData({
        revokeReason: e.detail,
      })
    },
    closePopup() {
      this.setData({ showPopupSelect: false })
    },
    onLoad: function() {},

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.getReservationOrder()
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

    /**
     * 用户点击右上角分享
     */
    // onShareAppMessage: function() {},
    initList: function() {
      this.setData({
        refreshLoading: true,
      })
      this.getReservationOrder()
      this._pullRefresh()
      setTimeout(() => {
        this.setData({
          refreshLoading: false,
        })
      }, 1000)
    },
    _pullRefresh() {
      wx.stopPullDownRefresh()
    },
  }),
)
