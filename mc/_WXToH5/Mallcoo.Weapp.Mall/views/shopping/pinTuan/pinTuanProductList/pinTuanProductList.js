// views/shopping/pinTuan/pinTuanActiveList/pinTuanActiveList.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      activiList: [],
      intervalStarted: false, //定时器是否开启
      setTimeInterval: '',
      timer: 0,
      serverTime: '',
      pi: 0,
      ps: 10,
      loading: false,
      isOver: false,
      loadmsg: '',
      gaid: 0,
      timestr: {},
      list: [],
      windowScrollHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 164,
      pageType: '',
      titleTop: 40,
    },
    getTittop() {
      let self = this
      wx.createSelectorQuery()
        .in(self)
        .select('#toptit')
        .boundingClientRect(rect => {
          if (rect.height > 20) {
            self.setData({
              titleTop: 20,
            })
          }
        })
        .exec()
    },
    handleRefresh() {
      this.setData({
        pi: 0,
        list: [],
      })
      this.getPinTuanAcitveList()
    },

    handleLoadMore() {
      this.getPinTuanAcitveList()
    },
    //获取拼团活动详情
    getPinTuanAcitveList: function() {
      let self = this
      self.pullDownComponent.loadingStatus(1)
      let pi = this.data.pi + 1
      this.setData({
        pi: pi,
      })
      let list = this.data.list
      let urltype = self.data.pageType == 1 ? 'Distribution/GetDAByID' : 'Group/GetGAByID'
      let url = api.ApiRootUrl_Shopping + urltype + '?_mid=' + getApp().globalData.mallId + '&pi=' + pi + '&ps=' + self.data.ps + '&id=' + self.data.gaid
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            let data = res.d
            if (res.m == 1) {
              if (res != null && res.d != null) {
                self.setData({
                  activiList: self.data.pageType == 1 ? res.d.DA : res.d.GA,
                })
                self.getTittop()
                self.getServerTime()
                let comdata = self.data.pageType == 1 ? res.d.DA.DisItems.length : res.d.GA.GroupItems.length
                if (comdata > 0) {
                  if (self.data.pageType == 1) {
                    self.handleDisData(res)
                  } else {
                    self.handlePintuanData(res)
                  }
                  self.pullDownComponent.loadingStatus(2, comdata === self.data.ps)
                } else {
                  if (self.data.pi === 1) {
                    self.setData({
                      activiList: [],
                    })
                  }
                  self.pullDownComponent.loadingStatus(0, self.data.pi === 1)
                }
              }
            }
          },
          errorCallback: function(res) {
            self.pullDownComponent.loadingStatus(-1)
          },
        }
      )
    },

    handleDisData(res) {
      let self = this
      var urlold = 'i1.mallcoo.cn/'
      let pi = this.data.pi
      let list = this.data.list
      let goodsIds = []
      for (var i in res.d.DA.DisItems) {
        let item = res.d.DA.DisItems[i]
        goodsIds.push(item.ProductID)
        item.ProductId = item.ProductID
        var goUrl =
          self.domain +
          'a/shopping/' +
          getApp().globalData.mallId +
          '/product/detail?id=' +
          item.ProductID +
          '&DAID=' +
          item.DAID +
          '&propertyValueIds=' +
          item.PropertyValueIds
        var url = item.PhotoUrl
        if (url.indexOf(urlold) != -1) {
          url = url.substring(url.indexOf(urlold) + urlold.length)
        }
        item.url = goUrl
        item.PhotoDefault = common.formatImgUrl(url, 330, 330, 0, 80, 'jpg', 1)
        var defaultimg = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'

        list.push(item)
      }
      common.handleOrignalData({ goodsMark: 'imageLabal', goodsIds: goodsIds, dataType: '' }, res.d.DA.DisItems).then(result => {
        self.setData({
          list: list,
          pi: pi,
          activiList: res.d.DA,
        })
      })
    },
    handlePintuanData(res) {
      let self = this
      let pi = this.data.pi
      let list = this.data.list
      var urlold = 'i1.mallcoo.cn/'
      let goodsIds = []
      for (var i in res.d.GA.GroupItems) {
        let item = res.d.GA.GroupItems[i]
        goodsIds.push(item.ProductID)
        item.ProductId = item.ProductID
        var goUrl =
          self.domain +
          'a/shopping/' +
          getApp().globalData.mallId +
          '/product/detail?id=' +
          item.ProductID +
          '&GAID=' +
          item.GAID +
          '&propertyValueIds=' +
          item.PropertyValueIds
        var url = item.PhotoDefault
        if (url.indexOf(urlold) != -1) {
          url = url.substring(url.indexOf(urlold) + urlold.length)
        }
        item.url = goUrl
        item.PhotoDefault = common.formatImgUrl(url, 330, 330, 0, 80, 'jpg', 1)
        var defaultimg = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
        for (var j in item.JoinAvatars) {
          var itemjdata = item.JoinAvatars[j]
          item.JoinAvatars[j] = common.isNullOrEmpty(itemjdata) ? defaultimg : common.formatImgUrl(itemjdata, 48, 48, 1, 80, 'jpg')
        }
        item.JoinCountStr = item.JoinCount
        if (item.JoinCount > 9999 && item.JoinCount < 100000) {
          item.JoinCountStr = parseInt(item.JoinCount / 10000) + 'W+'
        } else if (item.JoinCount > 99999 && item.JoinCount < 1000000) {
          item.JoinCountStr = parseInt(item.JoinCount / 10000) + 'W+'
        } else if (item.JoinCount > 999999 && item.JoinCount < 10000000) {
          item.JoinCountStr = parseInt(item.JoinCount / 10000) + 'W+'
        }

        list.push(item)
      }
      common.handleOrignalData({ goodsMark: 'imageLabal', goodsIds: goodsIds, dataType: '' }, res.d.GA.GroupItems).then(result => {
        self.setData({
          list: list,
          pi: pi,
          activiList: res.d.GA,
        })
      })
    },
    //处理定时器
    handleInterval: function() {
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
        self.countdown()
      }, 1000)
      self.setData({
        setTimeInterval: setTimeInterval,
      })
    },

    //列表倒计时
    countdown: function() {
      let self = this
      let listtime = self.data.activiList
      let timer = this.data.timer
      let serverTime = this.data.serverTime
      let timestr = {}
      let expire = +new Date(common.dateFormat(listtime.ETime, 'yyyy/MM/dd HH:mm:ss'))
      let starttime = +new Date(common.dateFormat(listtime.STime, 'yyyy/MM/dd HH:mm:ss'))
      if (!common.isNullOrEmpty(expire) || !common.isNullOrEmpty(starttime)) {
        let timeDifference
        let lastTimestr = ''
        let lefttimetype = 0
        if (starttime > serverTime) {
          //未开始
          timeDifference = starttime - serverTime - timer //时间差的毫秒数
          lastTimestr = '距开始还剩：'
          lefttimetype = 1 //距离开始
        } else {
          if (expire > serverTime) {
            //未结束
            timeDifference = expire - serverTime - timer //时间差的毫秒数
            lastTimestr = '距结束还剩：'
            lefttimetype = 2 //距离结束
          }
        }

        //console.log("timeDifference = " + timeDifference)
        if (timeDifference > 0) {
          var ms = Math.floor((timeDifference % 1000) / 100)
          var sec = Math.floor((timeDifference / 1000) % 60)
          var min = Math.floor((timeDifference / 1000 / 60) % 60)
          var hour = Math.floor((timeDifference / 1000 / 60 / 60) % 24)
          var days = Math.floor(timeDifference / 1000 / 60 / 60 / 24)
          if (sec < 10) {
            sec = '0' + sec
          }
          if (min < 10) {
            min = '0' + min
          }
          if (hour < 10) {
            hour = '0' + hour
          }
          // var day = "";
          // if (days > 0) {
          //   day = days + "天";
          // }

          timestr = {
            str: lastTimestr,
            day: days,
            hour: hour,
            min: min,
            sec: sec,
            lefttimetype: lefttimetype,
          }
          //console.log(list[i].lastTime)
        } else if (timeDifference == 0) {
          this.getLadderOrderList()
        }
      }

      timer += 1000
      this.setData({
        timer: timer,
        timestr: timestr,
      })
    },
    //获取服务器时间
    getServerTime: function() {
      if (this.data.intervalStarted) {
        return
      }
      let self = this
      let url = api.ApiRootUrl_Shopping + 'seckill/getservertime'
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            if (res.d != null) {
              let time = res.d
              let serverTime = +new Date(common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss'))
              self.setData({
                serverTime: serverTime,
              })
              self.handleInterval()
            }
          },
          errorCallback: function(res) {},
        }
      )
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.pullDownComponent = this.selectComponent('#pulldown')
      this.setData({
        gaid: options.GAID || 0,
        jifen: getApp().globalData.jifen,
        pageType: common.isNullOrEmpty(options.pageType) ? '' : options.pageType,
      })
      this.getPinTuanAcitveList()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      if (this.data.activiList != null && !!this.data.activiList.GA) {
        this.getServerTime()
      }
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
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      return {
        title: this.data.activiList.Name,
        path: this.shareUrl,
      }
    },
  })
)
