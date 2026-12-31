//const { lastRun } = require('gulp');
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight,
      pageIndex: 1,
      pageSize: 10,
      list: [],
      btnType: 1, //1 购卡 2 充值 3 待付款订单
      isShowPay: false, //支付组件
      mycard: '', //我的卡包地址
      intervalStarted: false,
      setTimeInterval: '',
      dateNow: 0, //服务器当前时间
      timeDiff: 0, //服务器当前时间与手机当前时间差
      showView: false,
      isshowAuth: false, //授权弹框
      authdata: '',
      baseInfo: {}, //基础信息
      agreeUrl: `${getApp().globalData.domain}a/storedCard/${getApp().globalData.mallId}/agreement`,
    },
    buyagain(e) {
      this.curid = e.currentTarget.dataset.id;
      this.orderid = e.currentTarget.dataset.orderid;
      this.checkorder()
    },
    //关闭支付弹框
    closepal() {
      this.setData({
        isShowPay: false,
      })
    },
    //取消订单
    cancleOrder(e) {
      let curid = e.currentTarget.dataset.id
      let self = this
      self.pullDownComponent?.loadingStatus(1)
      var postData = {
        mallId: getApp().globalData.mallId,
        orderId: curid,
      }
      wx.showLoading({
        title: '加载中...',
      })
      clearInterval(self.data.setTimeInterval)
      // wx.showLoading()
      var url = `${api.ApiRootUrl_storedCard}order/cancelOrder`
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          wx.hideLoading()
          if (res?.d?.bizCode == 1) {
            common.showToast('取消成功')
            self.setData({
              pageIndex: 1,
              list: [],
              timeDiff: 0,
              dateNow: 0,
              intervalStarted: false,
              showView: false,
            })

            self.getList()
          } else {
            common.showToast(res?.d?.msg ? res?.d?.msg : '取消失败请重试')
          }
        },
        errorCallback: function(err) {
          wx.hideLoading()
          common.showToast(err?.d?.e ? err.d.e : '取消失败请重试')
        },
      })
    },
    HandTypeClick: common.throttle(function(e) {
      clearInterval(this.data.setTimeInterval)
      let cur = e.currentTarget.dataset.index
      this.setData({
        btnType: e.currentTarget.dataset.index,
        pageIndex: 1,
        list: [],
        timeDiff: 0,
        dateNow: 0,
        setTimeInterval: false,
        intervalStarted: '',
        showView: false,
      })
      this.getList()
    }, 500),
    handleRefresh() {
      this.setData({
        list: [],
        pageIndex: 1,
        showView: false,
      })
      this.getList()
    },

    handleLoadMore() {
      this.getList()
    },
    getscrollHeight() {
      let self = this
      wx.createSelectorQuery()
        .in(self)
        .select('#top')
        .boundingClientRect(rect => {
          if (rect?.height) {
            self.setData({
              windowHeight: self.data.windowHeight - rect.height - rect.top,
            })
          }
        })
        .exec()
    },
    checkauth() {
      let self = this
      let baseInfo = self.data.baseInfo
      let authdata = self.data.authdata
      if (baseInfo.grantNeed && (authdata == null || authdata.grant == false)) {
        //出授权弹框
        self.setData({
          isshowAuth: true,
        })
      }
    },
    //获取海报
    getbaseinfo() {
      let postData = { mallId: getApp().globalData.mallId }
      let self = this
      common.invokeAPI(api.ApiRootUrl_storedCard + 'baseConfig/get', postData, {
        successCallback: function(res) {
          let result = res.d.data
          if (!common.isNullOrEmpty(result)) {
            result.cardStorePostPic = common.formatImgUrl(result.cardStorePostPic, 686, 320)
          }
          self.setData({
            baseInfo: result,
          })
          self.checkauth()
        },
      })
    },
    //判断是否授权 一次性授权当点击授权后再进入就不会再弹框
    getAuthState() {
      let postData = {
        mallId: getApp().globalData.mallId,
      }
      let self = this
      common.invokeAPI(api.ApiRootUrl_storedCard + 'grantRecord/getByUser', postData, {
        successCallback: function(res) {
          self.data.authdata = res.d.data
          self.checkauth()
        },
      })
    },

    //关闭授权弹框
    closepop() {
      this.setData({
        isshowAuth: false,
      })
      //强制返回
      this.cancelAuth()
    },

    //不同意授权
    cancelAuth() {
      if (getCurrentPages().length == 1) {
        //说明当前是第一页
        common.goRoutePage(this.data.homeUrl, 'reLaunch')
      } else {
        //返回上一页
        wx.navigateBack({
          delta: 1,
        })
      }
    },

    //同意授权
    confirmAuth() {
      let postData = {
        mallId: getApp().globalData.mallId,
      }
      let self = this
      common.invokeAPI(api.ApiRootUrl_storedCard + 'GrantRecord/Confirm', postData, {
        successCallback: function(res) {
          if (!(res.m == 1 && res.d.bizCode == 1)) {
            self.cancelAuth()
          }
        },
      })
    },

    //订单检查
    checkorder() {
      let postData = {
        mallId: getApp().globalData.mallId,
        orderId: this.orderid,
      }
      common.invokeAPI(api.ApiRootUrl_storedCard + "order/check", postData, {
        successCallback: (res)=> {
          if (res.m == 1 && res.d.bizCode == 1) {
            //可以去支付
            this.checkamount = true
          }else{
            this.checkamount = false
          }

          if(this.checkamount){
            this.popPay.accquireOrderInfo(this.curid)
            this.setData({
              isShowPay: true,
            })
          }else{
            //金额超额提示
            common.showToast('抱歉储值卡总余额不能超过1W元');
          }
        }
      })
    },
    
    onLoad: function (options) {
      this.setData({
        btnType: options?.orderType ? options.orderType : 1,
        mycard: `${this.domain}a/storedCard/${getApp().globalData.mallId}/storedlist`,
      })

      // this.pullDownComponent = this.selectComponent('#pulldown');
      this.getList()
      this.getbaseinfo()
      this.getAuthState()
      this.getscrollHeight()
    },
    getList: function() {
      //first:是否初次加载
      let self = this
      // self.pullDownComponent?.loadingStatus(1)
      var postData = {
        mallId: getApp().globalData.mallId,
        pageIndex: self.data.pageIndex,
        pageSize: self.data.pageSize,
        orderType: self.data.btnType,
      }
      wx.showLoading({
        title: '加载中...',
      })
      var url = `${api.ApiRootUrl_storedCard}order/getList`
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          wx.hideLoading()
          if (res?.d?.data?.orderList?.length > 0) {
            let result = res.d.data.orderList
            self.handelResult(result)
            self.setData({
              showView: true,
            })
            self.data.pageIndex += 1
            self.selectComponent('#pulldown')?.loadingStatus(2, result.length === self.data.pageSize)
            self.setData({
              pageIndex: self.data.pageIndex,
            })
          } else {
            if (self.data.pageIndex === 1) {
              self.setData({
                list: [],
              })
            }
            self.setData({
              showView: true,
            })

            self.selectComponent('#pulldown')?.loadingStatus(0, self.data.pageIndex === 1)
          }
        },
        errorCallback: function(err) {
          wx.hideLoading()
          self.setData({
            showView: true,
          })
          common.showToast(err?.e)
          self.selectComponent('#pulldown')?.loadingStatus(-1)
        },
      })
    },

    handelResult(listdata) {
      listdata.forEach(item => {
        item.createTime = item?.createTime ? common.dateFormat(item.createTime, 'yyyy/MM/dd HH:mm:ss') : ''
        item.serverTime = common.dateFormat(item.serverTime ? item.serverTime : new Date(), 'yyyy/MM/dd HH:mm:ss')
        item.exprieTime = new Date(item.createTime).getTime() + 15 * 60 * 1000
        item.serverTime1 = new Date(item.serverTime).getTime()
        item.cardNo = common.isNullOrEmpty(item.cardNo) ? '' : item.cardNo
        switch (item.orderDetailStatus) {
          // case 1://待支付
          //   item.status = item.orderType == 2 ? "待充值" : "待支付"
          //   item.statusCalss = "ritext_ye border"
          //   break;
          case 2: //已支付
            if (item.thirdStatus == 1) {
              item.status = item.orderType == 2 ? '充值中' : '发卡中'
              item.statusCalss = 'ritext_ye border'
            }
            break
          case 8: //交易成功
            item.status = item.orderType == 2 ? '充值成功' : '交易成功'
            item.statusCalss = 'ritext_green border'
            break
          case 9: //交易失败
            item.status = item.orderType == 2 ? '充值失败' : '交易失败'
            item.statusCalss = 'ritext_gray border'
            break
          case 10: //已取消
            item.status = '已取消'
            item.statusCalss = 'ritext_gray border'
            break
          case 11: //系统关闭
            item.status = '系统关闭'
            item.statusCalss = 'ritext_gray border'
            break
        }
        if (item.orderStatus == 1) {
          item.status = item.orderType == 2 ? '待充值' : '待支付'
          item.statusCalss = 'ritext_ye border'
        }
      })

      this.setData({
        list: this.data.list.concat(listdata),
      })
      //只要有一个未支付的就去调用
      let hasNeedPay = this.data.list.some(item => {
        return item.orderStatus == 1
      })
      if (hasNeedPay) {
        let dateNow = this.data.list[0].serverTime1
        let timeDiff = Date.now() - dateNow
        //console.log(JSON.stringify(result));
        this.setData({
          timeDiff: timeDiff,
          dateNow: dateNow,
        })
        this.handleInterval()
      }
    },
    handleInterval() {
      if (this.data.list == null || this.data.list.length == 0) {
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
    timeInterval: function() {
      var self = this

      var setTimeInterval = setInterval(function() {
        self.countDown()
      }, 1000)
      self.setData({
        setTimeInterval: setTimeInterval,
      })
    },
    countDown: function() {
      let list = this.data.list
      let dateNow = this.data.dateNow
      if (list.length == 0) return
      list.forEach(item => {
        if (item.orderStatus == 1) {
          if (item.exprieTime > dateNow) {
            item.countdownTime = `请于${this.wen(parseInt((item.exprieTime - dateNow) / 1000))}内完成${item.orderType == 1 ? '支付' : '充值'}`
          } else {
            item.orderDetailStatus = 10
            item.orderStatus = 10
            item.status = '已取消'
            item.statusCalss = 'ritext_gray border'
          }
        }
      })
      dateNow += 1000
      this.setData({
        list: list,
        dateNow: dateNow,
      })
    },
    wen: function(leftTime) {
      let s = leftTime % 60
      let m = parseInt((leftTime / 60) % 60)
      let h = parseInt((leftTime / 3600) % 24)
      let ss = s < 10 ? '0' + s : s
      let mm = m < 10 ? '0' + m : m
      let hh = h < 10 ? '0' + h : h
      return `${mm}分${ss}秒`
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.pullDownComponent?.pullDownScrollTop()
      if (this.data.list != null && this.data.list.length > 0) {
        let timeDiff = this.data.timeDiff
        let dateNow = Date.now() - timeDiff
        this.setData({
          dateNow: dateNow,
        })
        this.handleInterval()
      }
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      //this.getdata();
      this.popPay = this.selectComponent('#popPay')
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      this.setData({
        intervalStarted: false,
      })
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
  })
)
