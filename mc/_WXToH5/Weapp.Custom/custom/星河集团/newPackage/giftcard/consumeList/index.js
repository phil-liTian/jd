const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

const app = getApp()

Page(
  master.build({
    data: {
      showDatePickerPlus: false,
      datastart: '',
      orderlist: null,
      typeidx: 0,
      dindex: 0,
      typenum: 1,
      datearray: ['本月', '三个月内', '一年内', '三年内'],
      typearray: ['消费记录', '购卡记录', '转赠记录', '退货记录'],
      pageIndex: 1,
      pageSize: 10,
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 100,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.getDateTime()
    },

    // 跳转退款页
    gopayback (e) {
      let tranid = e.currentTarget.dataset.tranid
      let url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/payback?tranid=${tranid}`
      common.goRoutePage(url)
    },

    // 取当前时间
    getDateTime () {
      let date = new Date()
      let year = date.getFullYear()
      let month = date.getMonth() + 1
      let datestr = `${year}年${month}月`
      this.setData({
        datastart: datestr,
      })
      this.handleDateTime1(datestr)
    },

    //过滤数字
    filterNumbers (str) {
      return str.match(/\d+/g);
    },

    // 处理本月日期
    handleDateTime1 (time) {
      let timeStart = this.data.timeStart
      let timeEnd = this.data.timeEnd
      let arrs = this.filterNumbers(time)
      let y = arrs[0]
      let m = arrs[1]
      if (m == 1) {
        // 一月
        timeStart = `${y}-01-01 00:00:00`
        timeEnd = `${y}-01-31 23:59:59`
      } else if (m == 2) {
        // 二月
        if (y % 4 === 0 && (y % 100 !== 0 || y % 400 === 0)) {
          timeEnd = `${y}-02-29 23:59:59`
        } else {
          timeEnd = `${y}-02-28 23:59:59`
        }
        timeStart = `${y}-02-01 00:00:00`
      } else if (m == 3) {
        // 三月
        timeStart = `${y}-03-01 00:00:00`
        timeEnd = `${y}-03-31 23:59:59`
      } else if (m == 4) {
        // 四月
        timeStart = `${y}-04-01 00:00:00`
        timeEnd = `${y}-04-30 23:59:59`
      } else if (m == 5) {
        // 五月
        timeStart = `${y}-05-01 00:00:00`
        timeEnd = `${y}-05-31 23:59:59`
      } else if (m == 6) {
        // 六月
        timeStart = `${y}-06-01 00:00:00`
        timeEnd = `${y}-06-30 23:59:59`
      } else if (m == 7) {
        // 七月
        timeStart = `${y}-07-01 00:00:00`
        timeEnd = `${y}-07-31 23:59:59`
      } else if (m == 8) {
        // 八月
        timeStart = `${y}-08-01 00:00:00`
        timeEnd = `${y}-08-31 23:59:59`
      } else if (m == 9) {
        // 九月
        timeStart = `${y}-09-01 00:00:00`
        timeEnd = `${y}-09-30 23:59:59`
      } else if (m == 10) {
        // 十月
        timeStart = `${y}-10-01 00:00:00`
        timeEnd = `${y}-10-31 23:59:59`
      } else if (m == 11) {
        // 十一月
        timeStart = `${y}-11-01 00:00:00`
        timeEnd = `${y}-11-30 23:59:59`
      } else if (m == 12) {
        // 十二月
        timeStart = `${y}-12-01 00:00:00`
        timeEnd = `${y}-12-31 23:59:59`
      }
      this.setData({
        timeStart,
        timeEnd,
      }, () => {
        this.getconsumelist()
      })
    },

    // 处理三个月内日期
    handleDateTime2 (time) {
      let timeStart = this.data.timeStart
      let timeEnd = this.data.timeEnd
      let arrs = this.filterNumbers(time)
      let y = arrs[0]
      let m = arrs[1]
      if (m == 1) {
        timeStart = `${y}-11-01 00:00:00`
        timeEnd = `${y}-01-31 23:59:59`
      } else if (m == 2) {
        // 二月
        if (y % 4 === 0 && (y % 100 !== 0 || y % 400 === 0)) {
          timeEnd = `${y}-02-29 23:59:59`
        } else {
          timeEnd = `${y}-02-28 23:59:59`
        }
        timeStart = `${y}-12-01 00:00:00`
      } else if (m == 3 || m == 5 || m == 7 || m == 8) {
        timeStart = `${y}-0${m - 2}-01 00:00:00`
        timeEnd = `${y}-0${m}-31 23:59:59`
      } else if (m == 10) {
        timeStart = `${y}-0${m - 2}-01 00:00:00`
        timeEnd = `${y}-${m}-31 23:59:59`
      } else if (m == 12) {
        timeStart = `${y}-${m - 2}-01 00:00:00`
        timeEnd = `${y}-${m}-31 23:59:59`
      } else if (m == 4 || m == 6 || m == 9) {
        timeStart = `${y}-0${m - 2}-01 00:00:00`
        timeEnd = `${y}-0${m}-30 23:59:59`
      } else if (m == 11) {
        timeStart = `${y}-0${m - 2}-01 00:00:00`
        timeEnd = `${y}-${m}-30 23:59:59`
      }
      this.setData({
        timeStart,
        timeEnd,
      })
      this.getconsumelist()
    },

    // 处理一年内日期
    handleDateTime3 (time) {
      let timeStart = this.data.timeStart
      let timeEnd = this.data.timeEnd
      let arrs = this.filterNumbers(time)
      let y = arrs[0]
      let m = arrs[1]
      let d = arrs[2]

      if (m < 10) {
        timeStart = d < 10 ? `${y - 1}-0${m}-0${d} 00:00:00` : `${y - 1}-0${m}-${d} 00:00:00`
        timeEnd = d < 10 ? `${y}-0${m}-0${d} 00:00:00` : `${y}-0${m}-${d} 00:00:00`
      } else {
        timeStart = d < 10 ? `${y - 1}-${m}-0${d} 00:00:00` : `${y - 1}-${m}-${d} 00:00:00`
        timeEnd = d < 10 ? `${y}-${m}-0${d} 00:00:00` : `${y}-${m}-${d} 00:00:00`
      }

      this.setData({
        timeStart,
        timeEnd,
      })
      this.getconsumelist()
    },

    // 处理三年内日期
    handleDateTime4 (time) {
      let timeStart = this.data.timeStart
      let timeEnd = this.data.timeEnd
      let arrs = this.filterNumbers(time)
      let y = arrs[0]
      let m = arrs[1]
      let d = arrs[2]
      if (m < 10) {
        timeStart = d < 10 ? `${y - 3}-0${m}-0${d} 00:00:00` : `${y - 3}-0${m}-${d} 00:00:00`
        timeEnd = d < 10 ? `${y}-0${m}-0${d} 00:00:00` : `${y}-0${m}-${d} 00:00:00`
      } else {
        timeStart = d < 10 ? `${y - 3}-${m}-0${d} 00:00:00` : `${y - 3}-${m}-${d} 00:00:00`
        timeEnd = d < 10 ? `${y}-${m}-0${d} 00:00:00` : `${y}-${m}-${d} 00:00:00`
      }
      this.setData({
        timeStart,
        timeEnd,
      })
      this.getconsumelist()
    },

    // 查询消费记录
    getconsumelist () {
      let pageIndex = this.data.pageIndex
      let orderlist = this.data.orderlist || []
      wx.showLoading({
        title: '加载中...',
      })
      // 订单类型:ISLV-售卖（包括充值）; IDAD-消费
      // 订单类型:1:消费记录; 2:购卡记录(充值和购卡); 3:转赠记录(转赠和领取); 4:退货记录;
      let postData = {
        MallID: getApp().globalData.mallId,
        pageIndex: this.data.pageIndex,
        pageSize: 10,
        isPager: 'Y',
        orderType: this.data.typenum,
        dateFrom: this.data.timeStart,
        dateTo: this.data.timeEnd,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/QryMemberTransList`, postData, {
        successCallback: res => {
          wx.hideLoading()
          if (res.d.bizCode == 1) {
            let result = res.d.data
            result.map(item => {
              if (item.orderType == 3) {
                // 转赠记录数据给的是标准格式
                let a = new Date(Number(item.tranDate))
                item.tranDate = common.formatTime(a, "yyyy-MM-DD HH:mm:ss")
                item.tranDatenew = `${item.tranDate.slice(5, 7)}.${item.tranDate.slice(8, 10)}`
                item.tranDate = item.tranDate.substr(11, 8)
              } else {
                item.tranDatenew = `${item.tranDate.slice(5, 7)}.${item.tranDate.slice(8, 10)}`
                item.tranDate = item.tranDate.substr(11, 8)
              }
            })
            pageIndex += 1
            orderlist = orderlist.concat(result)
            if (result.length < 10) {
              this.data.loadover = true
            } else {
              this.data.loadover = false
            }
            this.setData({
              orderlist: orderlist,
              pageIndex,
            })
          } else {
            //第一次加载就没有数据
            if (common.isNullOrEmpty(this.data.orderlist)) {
              this.setData({
                orderlist: [],
              })
            }
          }
        },
      })
    },

    handleRefresh () {
      this.setData({
        orderlist: null,
        pageIndex: 1,
      })
      this.getconsumelist()
    },

    // 加载更多
    handleLoadMore () {
      if (this.data.loadover) return
      this.getconsumelist()
    },

    // 选择时间
    choosetime (e) {
      let val = e.detail.value
      let date = new Date()
      let year = date.getFullYear()
      let month = date.getMonth() + 1
      let day = date.getDate()
      let str = `${year}年${month}月${day}日`
      this.resetData()
      this.setData({
        dindex: val,
      })
      if (val == 0) {
        this.handleDateTime1(str)
      } else if (val == 1) {
        this.handleDateTime2(str)
      } else if (val == 2) {
        this.handleDateTime3(str)
      } else {
        this.handleDateTime4(str)
      }
    },

    // 选择类型
    choosetype (e) {
      let val = e.detail.value
      let num = Number(val) + 1
      this.setData({
        typeidx: val,
        typenum: num,
      })
      this.resetData()
      this.getconsumelist()
    },
    // 重置数据
    resetData () {
      this.setData({
        pageIndex: 1,
        orderlist: null,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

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
    /**
  * 用户点击右上角分享
  */
    onShareAppMessage: function () {
      let shareUrl = this.shareUrl;
      return {
        path: shareUrl
      }
    },
    onShareTimeline: function () {
      return {
        title: '账单明细',
      }
    },
  })
)
