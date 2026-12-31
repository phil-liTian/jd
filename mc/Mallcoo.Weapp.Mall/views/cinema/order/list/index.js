const common = require('../../../../utils/common.js')
const master = require('../../../../utils/app/master.js')
const app = getApp()
const util = require('../../utils/util.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      pageTitle: '电影订单',
      list: [],
      isShow: 0,
      pageIndex: 1,
      pageSize: 10,
      type: 1, //类型tab

      dataNow: 0, //服务器当前时间
      timeDiff: 0, //服务器当前时间与手机当前时间差
      intervalStarted: false, //定时器是否开启
      setTimeInterval: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      let that = this
      that.setData({
        type: options.type || 1,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      let that = this
      that.setData({
        scrollHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44 - 49,
      })

      wx.createSelectorQuery()
        .select('#tabs')
        .boundingClientRect(rect => {
          if (rect != null) {
            that.setData({
              scrollHeight: that.data.scrollHeight + 49 - rect.height,
            })
          }
        })
        .exec()

      that.setData({
        pageIndex: 1,
        list: [],
        isShow: 0,
        isOver: false,
      })
      that.getList()
    },
    changeType(e) {
      let type = e.currentTarget.dataset.type
      this.setData({
        type: type,
        pageIndex: 1,
        list: [],
        isShow: 0,
        isOver: false,
      })
      this.getList()
    },
    loadMore() {
      let that = this,
        index = that.data
      that.getList()
    },
    getList() {
      let that = this,
        postData = {
          MallID: getApp().globalData.mallId,
          pageIndex: that.data.pageIndex,
          pageSize: that.data.pageSize,
          CinemaOrderStatus: that.data.type,
          UID: that.uid,
        }
      if (that.data.isSeach || that.data.isOver) {
        return
      }
      that.data.isSeach = true

      this.setData({
        hasLoadingText: true,
        loadText: '正在加载中...',
      })
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      common.invokeAPI(`${util.constObject().apiDomain}CinemaOrder/GetOrderList`, postData, {
        successCallback: function(res) {
          wx.hideLoading()
          console.log('GetOrderList', res)
          if (res.m == 1) {
            let data = res.d
            if (data.length > 0) {
              that.setData({
                list: that.data.list.concat(data),
                isShow: 1,
                hasLoadingText: data.length < that.data.pageSize,
                isOver: data.length < that.data.pageSize,
                loadText: data.length < that.data.pageSize ? '以上为全部' : '',
              })
              that.data.pageIndex++
              that.handleInterval()
            } else {
              if (that.data.list.length == 0) {
                that.setData({
                  isShow: 2,
                  hasLoadingText: false,
                })
                that.data.intervalStarted = false
                clearInterval(that.data.setTimeInterval)
              } else {
                that.setData({
                  isOver: true,
                  loadText: '以上为全部',
                })
              }
            }
          }
          that.data.isSeach = false
        },
        errorCallback: function(res) {
          wx.hideLoading()
          that.data.isSeach = false
        },
      })
    },
    itemTap(e) {
      let orderno = e.currentTarget.dataset.orderno
      let url = `${util.constObject().mDomain}order/detail?orderTradeNo=${orderno}`
      util.newGoToPage(url)
    },
    //处理定时器
    handleInterval: function() {
      if (this.data.type == 0 || this.data.type == 1) {
        if (this.data.list == null || this.data.list.length == 0) {
          return
        }
        if (this.data.intervalStarted) {
          return
        }
        this.data.intervalStarted = true
        //todo 开启定时器
        this.timeInterval()
      } else {
        this.data.intervalStarted = false
        clearInterval(this.data.setTimeInterval)
      }
    },
    timeInterval: function() {
      var that = this

      that.data.setTimeInterval = setInterval(function() {
        that.countDown()
      }, 1000)
    },
    countDown: function() {
      console.log('countDown')
      let that = this,
        list = that.data.list,
        isClose = true
      if (list.length == 0) return
      for (var i in list) {
        if (list[i].CinemaOrderStatus == 1) {
          isClose = false
          let time = this.wen(list[i].TimeDesc)
          if (time.leftTime <= 0) {
            list[i].TimeDesc_New = `订单已超时`
            list[i].CinemaOrderStatus = 0
          } else {
            list[i].TimeDesc_New = `剩余支付时间 ${time.minute}分${time.second}秒`
          }
          that.setData({
            [`list[${i}].TimeDesc_New`]: list[i].TimeDesc_New,
            [`list[${i}].CinemaOrderStatus`]: list[i].CinemaOrderStatus,
          })
        }
      }
      if (isClose) {
        this.data.intervalStarted = false
        clearInterval(that.data.setTimeInterval)
      }
      // this.setData({
      //   list: list,
      // });
    },
    zeroFill: function(str) {
      //补零方法，str为数字字符串 ，不够补零
      if (str < 10) {
        str = '0' + str
      }
      return str
    },
    wen: function(end) {
      const curHandle = this
      if (typeof end === 'String' || typeof end === 'string') {
        end = end.replace(/-/g, '/')
      } else {
        return
      }
      var endD = +new Date(end)
      var now = +new Date()
      var leftTime = parseInt((endD - now) / 1000)
      var time = {}
      if (leftTime <= 0) {
        time.minute = '00'
        time.second = '00'
      } else {
        var s = leftTime % 60
        var m = parseInt((leftTime / 60) % 60)
        time.minute = this.zeroFill(m)
        time.second = this.zeroFill(s)
      }
      time.leftTime = leftTime
      return time
    },
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      this.data.intervalStarted = false
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      this.data.intervalStarted = false
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},
  })
)
