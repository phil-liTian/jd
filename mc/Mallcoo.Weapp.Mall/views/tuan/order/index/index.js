const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      loading: false, //加载状态
      count: 5, //订单查询数量
      dataSource: 10,
      last: '', //最后一条记录ID
      pi: 1,
      orderStatus: '',
      loadmsg: '加载中',
      dataNone: 'none',
      _loadlist: true, //是否加载列表，如果列表已到达尾部，不需要再加载
      listdata: [], //列表数据
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),
      dateNow: '', //服务器时间，
      expriemData: '',
      time: {}, //倒计时时间
      statusText: '', //订单状态
      statusClass: '', //订单状态颜色
      intervalStarted: false, //定时器是否开启
      setTimeInterval: '',
      categories: [
        {
          Id: '',
          Name: '全部',
        },
        {
          Id: '0-10',
          Name: '待支付',
        },
        {
          Id: '40-50-60-61',
          Name: '已支付',
        },
        {
          Id: '20-30-70-80',
          Name: '订单关闭',
        },
      ],
      indexNum: 0,
    },
    getList: function(first) {
      //first:是否初次加载
      let self = this
      if (!this.data._loadlist) {
        return
      }

      var postData = {
        MallId: getApp().globalData.mallId,
        Count: self.data.count,
        CutId: self.data.last,
        OrderStatus: self.data.orderStatus,
        DataSource: self.data.dataSource,
        PageIndex: self.data.pi,
      }
      this.setData({
        loading: true,
      })
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      common.invokeAPI(api.ApiRootUrl_Tuan + 'Order/ListById2', postData, {
        successCallback: function(res) {
          var list = null //订单List
          wx.hideLoading()

          if (res != null && res.d != null) list = res.d.Orders
          if (list == null) {
            let loadmsg
            let dataNone = 'none'
            if (first) {
              loadmsg = ''
              dataNone = 'display'
            } else {
              loadmsg = '以上为全部'
            }
            self.setData({
              _loadlist: false,
              loadmsg: loadmsg,
              dataNone: dataNone,
            })
          } else {
            let loadmsg
            let dataNone = 'none'
            if (list.length == 0) {
              if (first) {
                loadmsg = ''
                dataNone = 'display'
              } else {
                loadmsg = '以上为全部'
              }
              self.setData({
                loadmsg: loadmsg,
                dataNone: dataNone,
              })
            } else {
              if (list.length < self.data.count) {
                self.setData({
                  _loadlist: false,
                  loadmsg: '以上为全部',
                })
              }
            self.handel(list, res.d.NewPay);
          } 
        }

        self.handleInterval();
        self.setData({
          loading: false
        })
       
      },

      })
    
  },
    handel: function(data, newPay) {
      let self = this
      var bindButton = false
      var list = self.data.listdata
      var pi = self.data.pi
      var lastID = ''
      if (data.length > 0) {
        pi++
      }
      for (var i in data) {
        lastID = data[i].Id
        var imgSrc = '' //Logo

        if (!common.isNullOrEmpty(data[i].TuanSmallImage)) imgSrc = common.formatImgUrl(data[i].TuanSmallImage, 160, 160)
        else imgSrc = common.formatImgUrl(data[i].TuanBigImage, 750, 750, 1)
        data[i].imgSrc = imgSrc
        data[i].TuanPrice = self.ShowMoney(data[i].TuanPrice)
        data[i].type = data[i].TuanType == 1 ? '普通团购' : data[i].TuanType == 3 ? '秒杀' : '多人拼团'
        data[i].c_time = common.dateFormat(new Date(data[i].CreateTimestamp * 1000), 'yyyy-MM-dd HH:mm:ss')
        data[i].timeCounter = common.dateFormat(new Date(data[i].CreateTimestamp * 1000), 'yyyy-MM-dd HH:mm:ss')
        if (data[i].PayCash > 0) {
          data[i].payInfo = '￥' + data[i].PayCash
          if (data[i].UsedScore > 0) {
            data[i].payInfo += '+' + data[i].UsedScore + getApp().globalData.jifen
          }
        } else if (data[i].UsedScore > 0) {
          data[i].payInfo = data[i].UsedScore + getApp().globalData.jifen
        }

        var orderRedirect = ''
        var orderClass = ''
        var oldPayUri = self.domain + 'a/pay/' + getApp().globalData.mallId + '/Order/Payment?oid=' + data[i].Id
        //var newPayUri = '';//GetNewPayUri(data[i].Id);
        var orderDetailUri = self.domain + 'a/tuan/' + getApp().globalData.mallId + '/order/detail?oid=' + data[i].Id
        switch (data[i].OrderStatus) {
          case 0: //初始化
          case 10: //待支付
            // self.data.statusText = '待支付';
            // self.data.statusClass = 'cor-blue';
            if (newPay) {
              if (data[i].PayOrderCreated) orderRedirect = orderDetailUri
              //   newPayUri;
              else {
                bindButton = true
                orderClass = 'createpayorderbtn'
              }
            } else {
              orderRedirect = oldPayUri
            }
            //timeCounter = '倒计时：<em class="m"></em>分<em class="s"></em>秒';
            //self.countdown(data[i], +new Date(data[i].ExpireTimestamp * 1000));
            break
          case 20: //已取消
          case 30: //已过期
            self.data.statusText = '订单关闭'
            self.data.statusClass = 'f_color999'
            orderRedirect = orderDetailUri
            break
          case 40: //已支付
          case 50: //等待发货
          case 60: //已完成
          case 61: //发货失败
            self.data.statusText = '已支付'
            self.data.statusClass = 'f-green'
            orderRedirect = orderDetailUri
            break
          case 70: //订单关闭
          case 80: //订单关闭
            self.data.statusText = '订单关闭'
            self.data.statusClass = 'f_color999'
            orderRedirect = orderDetailUri
            break
        }
        if (data[i].TuanType == 2) {
          switch (data[i].GroupStatus) {
            case 0: //初始化
              break
            case 10: //待开团
              self.data.statusText = '待支付'
              self.data.statusClass = 'cor-blue'
              break
            case 20: //拼团中
              self.data.statusText = '已支付，待拼单'
              self.data.statusClass = 'fc_default'
              //data[i].showbt = true;
              //data[i].btText = "邀请好友";
              break
            case 30: //拼团失败
              self.data.statusText = '拼单失败'
              self.data.statusClass = 'f_tipcolor'
              data[i].showbt = true
              data[i].btText = '重新发起'
              break
            case 40: //拼团成功
              self.data.statusText = '拼团成功'
              self.data.statusClass = 'f-green'
              break
          }
          if (data[i].OrderStatus == 30) {
            self.data.statusText = '订单关闭'
          }
        }
        data[i].statusText = self.data.statusText
        data[i].statusClass = self.data.statusClass
        data[i].orderRedirect = orderDetailUri
        list.push(data[i])
      }
      self.setData({
        listdata: list,
        last: lastID,
        pi: pi,
      })
      if (bindButton) {
      }
    },
    reGroup: function(e) {
      let tid = e.currentTarget.dataset.tid
      let url = this.domain + 'a/tuan/' + getApp().globalData.mallId + '/tuan/detail?tid=' + tid //跳转链接;
      common.goRoutePage(url)
    },
    ShowMoney: function(money) {
      return money.toFixed(2)
    },
    //处理定时器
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
    timeInterval: function() {
      var self = this
      self.countdown()
      var setTimeInterval = setInterval(function() {
        self.countdown()
      }, 1000)
      self.setData({
        setTimeInterval: setTimeInterval,
      })
    },
    countdown: function() {
      let list = this.data.listdata
      let self = this
      var now = +new Date()
      let dateNow = +new Date() // +new Date(order.ServiceTimestamp * 1000);//ServiceTimestamp +new Date();
      if (list.length == 0) return
      for (var i in list) {
        var order = list[i]
        switch (order.OrderStatus) {
          case 10: //待支付
            var exprimdata = +new Date(order.ExpireTimestamp * 1000)
            order.exprimdata = +new Date(order.ExpireTimestamp * 1000)
            if (dateNow < +new Date(order.ExpireTimestamp * 1000)) {
              order.statusText = '待支付'
              order.statusClass = 'cor-blue'
              var leftTime = parseInt((+new Date(order.ExpireTimestamp * 1000) - now) / 1000)
              var s = leftTime % 60 //秒
              var m = parseInt((leftTime / 60) % 60) //分
              let time = {
                minute: m,
                second: s,
              }
              order.time = time
            } else {
              //clearInterval(self.data.setTimeInterval)
              //list.splice(i,1);
              ;(order.statusText = '订单关闭'), (order.statusClass = 'f_color999')
            }
        }
        list[i] = order
      }
      //dateNow += 1000;
      if (list.length > 0) {
        this.setData({
          listdata: list,
          dateNow: dateNow,
        })
      } else {
        this.setData({
          loadmsg: '',
          dataNone: 'display',
        })
      }
    },

    //订单状态按钮点击

    orderstateBtnClicked: common.throttle(function(e) {
      var self = this
      var navigitionIndex = e != undefined ? e.currentTarget.dataset.index : self.data.indexNum
      var status = self.data.categories[navigitionIndex].Id
      this.setData({
        indexNum: navigitionIndex,
        orderStatus: status,
        _loadlist: true,
        dataNone: 'none',
        last: '',
        loadmsg: '',
        pi: 1,
        listdata: [], //清空列表
      })
      if (e != undefined) {
        this.getList(true)
      }
    }, 300),

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        tuanUrl: this.domain + 'a/tuan/' + getApp().globalData.mallId + '/tuan/index',
        orderUrl: this.domain + 'a/tuan/' + getApp().globalData.mallId + '/order/index',
        quanUrl: this.domain + 'a/coupon/' + getApp().globalData.mallId,
      })
    },
    loadMore: function() {
      //console.log("loadMore");
      this.getList(false)
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      this.getList(true)
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      console.log('onShow')
      if (this.data.listdata != null && this.data.listdata.length > 0) {
        let timeDiff = this.data.timeDiff
        let dateNow = Date.now() - timeDiff
        this.setData({
          dateNow: dateNow,
        })
        this.handleInterval()
      }
      //this.getList(true);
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

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    gotoTuan: function() {
      let url = this.data.tuanUrl
      common.goRoutePage(url, 'redirectTo')
    },
    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},
  })
)
