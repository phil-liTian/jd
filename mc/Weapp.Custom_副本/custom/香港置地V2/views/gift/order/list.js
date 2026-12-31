const giftPageRefresh = require('../utils/pageRefresh')
const { formatNonZeroMoney } = require('../../../extra/extraUtils/money')
// views/tuan/order/list.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

function formatGiftRecordDate(value) {
  const match = String(value || '').match(/^(\d{4})-(\d{1,2})-(\d{1,2})/)
  return match ? `${match[1]}年${Number(match[2])}月${Number(match[3])}日` : value || ''
}

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      currentTab: '',
      giftListRefreshing: false,
      items: [
        {
          id: '',
          name: '全部',
          isSelected: true,
        },
        {
          id: '2',
          name: '待支付',
          isSelected: false,
        },
        {
          id: '1',
          name: '兑换成功',
          isSelected: false,
        },
        {
          id: '12',
          name: '兑换失败',
          isSelected: false,
        },
        {
          id: '22',
          name: '退款',
          isSelected: false,
        },
      ],
      pageIndex: 1,
      pageSize: 10,
      giftAPIDomain: api.ApiRootUrl_Gift, //api域名
      giftWebDomain: getApp().globalData.domain + 'a/gift/', //web域名
      listdata: [], //数据
      intervalStarted: false, //定时器是否开启
      setTimeInterval: '', //定时器
      over: false, //是否加载完成  true表示加载全部
      loadText: '', //加载提醒文案
      loading: false, //加载状态   true表示加载中
      windowHeight: '',
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      dataNone: 'none',
      isFadeIn: false,
      refundOrderInfo: [],
    },
    //tab切换
    onRefresh: function() {
      if (this.data.loading) return
      this.setData({ giftListRefreshing: true })
      this.getGiftOrderList(true)
    },
    selectedtab: function(e) {
      if (this.data.currentTab != e.currentTarget.dataset.index) {
        this.setData({
          currentTab: e.currentTarget.dataset.index,
        })
        this.getGiftOrderList(true)
      }
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      let _this = this
      this.setData({ jifen: getApp().globalData.jifen })
      //获取页面高度用于scroll分页加载
      wx.getSystemInfo({
        success: function(res) {
          _this.setData({
            windowHeight: res.windowHeight - _this.data.navigationBarHeight,
          })
        },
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
      const refresh = giftPageRefresh.shouldRefresh(this)
      const expired = giftPageRefresh.resumeCountdown(this, this.data.listdata)
      if (refresh || expired) this.getGiftOrderList(true)
      else this.handleInterval()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      this._giftHiddenAt = Date.now()
      this.setData({ intervalStarted: false })
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      this.setData({
        intervalStarted: false,
      })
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
    /**
     * 获取兑换列表
     */
    getGiftOrderList: function(first) {
      let _this = this
      if (_this.data.loading) {
        //加载中
        return
      }
      if (first) {
        //如果重新加载则初始化pageIndex=1；items=[]
        _this.setData({
          pageIndex: 1,
          listdata: [],
          over: false,
          dataNone: 'none',
        })
      }
      if (_this.data.over) {
        //加载完成
        return
      }
      var postData = {
        mid: getApp().globalData.mallId,
        pi: _this.data.pageIndex,
        ps: _this.data.pageSize,
        m: common.getUid(),
        st: _this.data.currentTab,
      }
      // 加载中
      this.setData({
        loading: true,
        loadText: '正在加载中...',
      })
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      common.invokeAPI(
        _this.data.giftAPIDomain + 'giftmanager/GetGiftOrderList',
        postData,
        {
          successCallback: function(res) {
            wx.hideLoading()
            var recordList = res.d
            let list = _this.data.listdata
            _this.data.dataNone = 'none'
            if (recordList == null || recordList.length == 0) {
              //没有数据的时候
              if (first) {
                _this.data.loadText = ''
                _this.data.dataNone = 'display'
              } else {
                _this.data.loadText = '以上为全部'
              }
              _this.data.over = true
            } else {
              for (var index in recordList) {
                let item = recordList[index]
                var imgSrc = '' //Logo
                if (!common.isNullOrEmpty(item.Thumbnail)) {
                  imgSrc = common.formatImgUrl(item.Thumbnail, 750, 375, 4)
                } else {
                  imgSrc = common.formatImgUrl(item.Photo, 750, 375, 4)
                }
                item.imgSrc = imgSrc
                item.recordOrderDate = formatGiftRecordDate(item.CreateTime)
                item.orderDetailUrl = _this.data.giftWebDomain + getApp().globalData.mallId + '/recorddetail?rid=' + item.ID
                if (item.Status == 2 && item.PayStatus == 1 && item.CountdownSeconds > 0) {
                  let time = {
                    minute: Math.floor(item.CountdownSeconds / 60).toFixed(0),
                    second: item.CountdownSeconds % 60,
                  }
                  item.time = time
                }
                item.RealFeeOrg = item.RealFee
                item.PayMoneyOrg = item.PayMoney
                item.RealFee = common.numSeparateFormat(item.RealFee)
                item.PayMoney = common.numSeparateFormat(formatNonZeroMoney(item.PayMoney))
                if (item.Status == 1 && item.IsHasRefund) {
                  let refundOrderInfo = item.RefundOrderInfo
                  let refundCount = 0 //申请退款数量
                  let isHasRefunded = false //是否有已退款
                  let isAllRefunded = true //是否全部已退款
                  refundOrderInfo?.forEach(ele => {
                    refundCount += ele.Count
                    isHasRefunded = ele.Status == 60 ? true : isHasRefunded
                    isAllRefunded = ele.Status != 60 ? false : isAllRefunded
                  })
                  if (refundCount < item.RealCount || refundOrderInfo.length > 1) {
                    item.isPartRefund = true
                    item.statusName = '兑换成功'
                    if (isHasRefunded) {
                      item.statusName += '(有退款)'
                    }
                    if (refundCount == item.RealCount && isAllRefunded) {
                      item.statusName = '已退款'
                    }
                  }
                }
                list.push(item)
              }
              _this.data.loadText = ''
              if (recordList.length < _this.data.pageSize) {
                _this.data.loadText = '以上为全部'
                _this.data.over = true
              }
            }
            _this.setData({
              pageIndex: _this.data.pageIndex + 1,
              over: _this.data.over,
              loadText: _this.data.loadText,
              loading: false, giftListRefreshing: false,
              listdata: list,
              dataNone: _this.data.dataNone,
            })
            _this.handleInterval()
          },
          errorCallback: function(res) {
            wx.hideLoading()
            _this.setData({
              loading: false, giftListRefreshing: false,
              loadText: '',
            })
            if (res.Code == 320) {
              let pageUrl = _this.pageUrl
              common.goAuthPage(pageUrl)
              return false
            }
            common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
          },
        },
        1
      )
    },
    /**
     *
     */
    countdown: function() {
      let list = this.data.listdata
      let _this = this
      if (list.length == 0) return
      let num = 0
      for (var i in list) {
        var order = list[i]
        if (order.Status == 2 && order.PayStatus == 1 && order.CountdownSeconds > 0) {
          order.CountdownSeconds--
          if (order.CountdownSeconds > 0) {
            let time = {
              minute: Math.floor(order.CountdownSeconds / 60).toFixed(0),
              second: order.CountdownSeconds % 60,
            }
            order.time = time
            list[i] = order
            num++
          } else {
            if (_this.data.currentTab == '2') {
              list.splice(order, 1)
            } else {
              order.Status = -1
              list[i] = order
            }
          }
        }
      }
      if (num <= 0) {
        this.setData({
          intervalStarted: false,
        })
        clearInterval(this.data.setTimeInterval)
      }
      this.setData({
        listdata: list,
      })
    },
    /**
     *  //处理定时器
     */
    handleInterval: function() {
      if (this.data.listdata == null || this.data.listdata.length == 0) {
        return
      }
      if (this.data.intervalStarted) {
        return
      }
      this.setData({
        intervalStarted: true,
      })
      //todo 开启定时器
      this.timeInterval()
    },
    /**
     * 开启定时器
     */
    timeInterval: function() {
      var self = this
      var setTimeInterval = setInterval(function() {
        self.countdown()
      }, 1000)
      self.setData({
        setTimeInterval: setTimeInterval,
      })
    },
    /**
     * 加载更多
     */
    loadMore: function() {
      this.getGiftOrderList(false)
    },
    refundDetail(e) {
      let index = e.currentTarget.dataset.index
      let refundOrderInfo = this.data.listdata[index].RefundOrderInfo
      // refundOrderInfo.forEach(element => {
      //   element.imgSrc = this.data.listdata[index].imgSrc
      //   element.GiftName = this.data.listdata[index].GiftName
      // })
      // this.setData({
      //   refundOrderInfo,
      //   isFadeIn: refundOrderInfo.length > 1
      // })
      if (refundOrderInfo.length == 1) {
        var url = getApp().globalData.domain + 'a/gift/' + getApp().globalData.mallId + '/refund/detail?id=' + refundOrderInfo[0].ID + '&oid=' + encodeURIComponent(this.data.listdata[index].ID)
        common.goRoutePage(url)
        return
      }
      var url = getApp().globalData.domain + 'a/gift/' + getApp().globalData.mallId + '/giftlist/index?oid=' + this.data.listdata[index].ID
      common.goRoutePage(url)
    },
    gotoRefundDetail(e) {
      let id = e.currentTarget.dataset.rid
      const order = this.data.listdata.find(item => (item.RefundOrderInfo || []).some(refund => refund.ID == id))
      var url = getApp().globalData.domain + 'a/gift/' + getApp().globalData.mallId + '/refund/detail?id=' + id + (order ? '&oid=' + encodeURIComponent(order.ID) : '')
      common.goRoutePage(url)
    },
    refundDetailClose() {
      this.setData({
        isFadeIn: false,
      })
    },
  })
)
