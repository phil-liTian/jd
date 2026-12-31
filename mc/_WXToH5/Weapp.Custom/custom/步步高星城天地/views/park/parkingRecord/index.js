const master = require('../../../utils/app/master.js')
// const { getReservationOrder, cancelReservationParkingPlace } = require('../../../extra/apis/parking/index')
const { statusOptions } = require('./options')
const { statusBarHeight, windowHeight } = getApp().globalData
const common = require('../../../utils/common.js')
let PageIndex = 1;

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
      hasNextPage:false,
    },
    onShow: function() {
      PageIndex=1;
      this.getParkOrder()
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
      console.log('data',date)
      console.log('data2',date.replace(/\./g,'/'))

      // const timeFormat = this.formatDate(new Date(date.replace(/./g, '/')), 'MM月DD日')
      const timeFormat = common.dateFormat(date.replace(/\./g,'/'),'MM月dd日')

      // const today = this.formatDate(new Date(), 'MM月DD日')
      const today =  common.dateFormat(new Date(), 'MM月dd日')
      console.log('timeFormat',timeFormat)
      console.log('today',today)

      if (timeFormat === today) {
        return '今天'
      }
      const yestday = this.formatDate(new Date(new Date().getTime() - 24 * 60 * 60 * 1000), 'MM月DD日')
      if (timeFormat === yestday) {
        return '昨天'
      }
      const beforeYestday = this.formatDate(new Date(new Date().getTime() - 2 * 24 * 60 * 60 * 1000), 'MM月DD日')
      if (timeFormat === beforeYestday) {
        return '前天'
      }
      return timeFormat
    },
    getTime(date) {
      const dateObj = new Date(date.replace(/\./g, '/'))
      return `${this.addZero(dateObj.getHours())}:${this.addZero(dateObj.getMinutes())}`
    },
    loadmore () {
      console.log('loadmore')
      const {hasNextPage} = this.data;
      if (hasNextPage) {
        PageIndex++
        this.getParkOrder()
      } else {
        return;
      }
    },
    getParkOrder() {
      const { PageSize } = this.data
      const postdata = {
        PageIndex,
        PageSize,
        MallID:getApp().globalData.mallId,
        UID:common.getUid()
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/Parking/ParkingReservationOrderList`,postdata,{
        successCallback:(res) => {
        
          const parkList = res.d.map(ele => {
            const ReservationMinute = ele.ReservationMinute;  //时长
            const end = new Date(new Date(ele.Time.replace(/\./g,'/')).setMinutes(new Date(ele.Time.replace(/\./g,'/')).getMinutes() + ReservationMinute))
            const ednTime = common.dateFormat(end,'HH:mm')
            ele.showTime = `${this.getDay(ele.Time)} ${this.getTime(ele.Time)}-${ednTime}`
            return ele;
          });
          if (parkList.length < PageSize) {
            this.setData({
              hasNextPage:false
            })
          } else {
            this.setData({
              hasNextPage:true
            })
          }
         
          const list = [...this.data.list,...parkList]
          this.setData({
            list
          })
        }
      })
    },
    revokeHandler() {
     const {currentItem} = this.data;
     const postdata = {
       MallID:getApp().globalData.mallId,
       UID:common.getUid(),
       OrderNo:currentItem.OrderNo
     }
     common.invokeAPI(`${getApp().globalData.domain}api/custom/Parking/ParkingReservationCancel`,postdata,{
       successCallback:(res) => {
            PageIndex=1
            this.data.list = []
            this.getParkOrder()
       },
       errorCallback:(err)=> {
         common.showToast(err.e)
       }
     })
    },
    closeModal2() {
      this.setData({
        showModal2: false,
      })
    },
    showRevokeModal(e) {
      this.setData({
        currentItem: e.currentTarget.dataset.item
      })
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

    /**
     * 用户点击右上角分享
     */
    // onShareAppMessage: function() {},
    initList: function() {
      this.setData({
        refreshLoading: true,
      })
      PageIndex = 1;
      this.data.list = []
      this.getParkOrder()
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
