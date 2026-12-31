const master = require('../../../utils/app/master.js')
const { getVIPParkingArea, reservationParkingPlace } = require('../../../extra/apis/parking/index')
const { getUserAndMallCard } = require('../../../extra/apis/common')
const common = require('../../../utils/common.js')
const { statusBarHeight, windowHeight } = getApp().globalData
Page(
  master.build({
    data: {
      isIng: false,
      userInfo: {},
      MallCardTypesName: '',
      reserveStatusOptions: ['', '可预约', '已预约', '预约车位已满', '今日预约次数已达上限', '积分不足', '等级不足','当前时间段不可预约'],
      ReservedDuration: null,
      time1: '',
      time2: '',
      parkDetail: {},
      title: '会员车位预约',
      navigationBarHeight: statusBarHeight + 44,
      windowHeight: windowHeight - statusBarHeight - 44,
      loading: false, //上拉加载更多的loading
      refreshLoading: false, //下拉刷新页面的loading
      IsShowKeybord: 2, // 0都不显示，1显示绑定车辆，2显示输入车牌
      IsShowKeybordD: false,
      dfPlateNo: '',
      plateNo: '',
      isDisable: false,
      isshowbottom: false,
      plateList: JSON.parse(wx.getStorageSync('bookedPlatList') || '[]'),
      timer: null,
    },
    _tapEvent(e) {
      const { plateNo, isDisabled } = e.detail
      this.setData({
        plateNo: plateNo,
        isDisable: isDisabled,
      })
    },
    history_tap(e) {
      this.setData({
        dfPlateNo: e.currentTarget.dataset.plateno,
      })
    },
    onLoad: function(options) {
      // 处理token过期
      this.hooks.tokenInvalid = this.tokenInvalid

      this.setData({
        mallID: getApp().globalData.mallId,
        pid: options.pid || this.data.pidD,
        oMCOpendID: options.MCOpendID || '',
      })
      if (this.data.pid === 'undefined') {
        this.data.pid = this.data.pidD
      }
    },
    getVIPParkingArea() {
      getVIPParkingArea({}).then(res => {
        if (res.d && res.m) {
          this.setData({
            MallCardTypesName: res.d.MallCardTypes?.reduce((res, item, i) => (res += `${i === 0 ? '' : ','}${item.Name}会员`), ''),
            parkDetail: res.d,
            ...this.getTime(res.d.ReservedDuration),
          })
          let { timer } = this.data
          timer && clearInterval(timer)
          this.data.timer = setInterval(() => {
            this.setData({
              ...this.getTime(res.d.ReservedDuration),
            })
          }, 20 * 1000)
        }
      })
    },
    setValue(origin = [], no) {
      const value = [...new Set([...origin, no])]
      console.log(value, this)
      wx.setStorageSync('bookedPlatList', JSON.stringify(value))
      this.setData({
        plateList: value,
      })
    },
    storePlat(plateNo) {
      const value = [plateNo]
      wx.setStorageSync('bookedPlatList', JSON.stringify(value))
      this.setData({
        plateList: value,
      })
    },
    reservationParkingPlace() {
      if (this.data.isIng) {
        wx.showToast({
          icon: 'none',
          title: '请勿重复提交',
        })
        return
      }
      this.data.isIng = true
      setTimeout(() => {
        this.data.isIng = false
      }, 5000)
      const { parkDetail, plateNo } = this.data
      reservationParkingPlace({
        PlateNo: plateNo,
        ParkID: parkDetail.ParkID,
        AreaID: parkDetail.AreaID,
      }).then(res => {
        if (res.m) {
          this.storePlat(plateNo)

          wx.showToast({
            title: '预约成功',
            icon: 'none',
            duration: 3000,
          })
          this.gotoPage({
            currentTarget: {
              dataset: {
                url: `https://mallcoo.cn/a/custom/${getApp().globalData.mallId}/xtd/bookingParkingReport`,
              },
            },
          })
        }
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    addZero(number) {
      return number < 10 ? '0' + number : number
    },
    getHoursMinutes(date) {
      return `${this.addZero(date.getHours())}:${this.addZero(date.getMinutes())}`
    },
    getTime(ReservedDuration) {
      const time = Date.now()
      const date1 = new Date()
      const date2 = new Date(time + ReservedDuration * 1000)
      return {
        time1: this.getHoursMinutes(date1),
        time2: this.getHoursMinutes(date2),
      }
    },
    onShow: function() {
      this.getVIPParkingArea()
      const ReservedDuration = this.data.parkDetail.ReservedDuration
      if (!ReservedDuration) {
        return
      }
      this.setData(this.getTime(ReservedDuration))

      if (common.isLogin()) {
        getUserAndMallCard().then(res => {
          if (res.d && res.m) {
            this.userInfo = res.d
          }
        })
      }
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
    // initList: function() {
    //   this.setData({
    //     refreshLoading: true,
    //   })
    //   this._pullRefresh()
    //   setTimeout(() => {
    //     this.setData({
    //       refreshLoading: false,
    //     })
    //   }, 1000)
    // },
    // _pullRefresh() {
    //   wx.stopPullDownRefresh()
    // },
  }),
)
