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
      pi: 1,
      ps: 10,
      timer: 0,
      windowScrollHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - (getApp().globalData.isIos ? 144 : 154),
      pageType: '', //拼团 以及个人分销1
      disPageBack: 'background-image:url(https://i1.mallcoo.cn/sp_mall/67rag16d-5f4b-4479-9b33-5734bea86320.png)',
      isIOS: getApp().globalData.isIos,
    },
    //获取拼团列表
    getPinTuanAcitveList: function() {
      let self = this
      let urltype = self.data.pageType == 1 ? 'Distribution/GetList' : 'Group/GetList'
      let url = api.ApiRootUrl_Shopping + urltype + '?_mid=' + getApp().globalData.mallId + `&pageSize=6&pi=${self.data.pi}&ps=10`
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            if (self.data.pageType == 1) {
              self.handleDisData(res)
            } else {
              self.handlePintuanData(res)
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
      let data = res.d
      let pi = this.data.pi
      let list = this.data.activiList
      if (!!data && !!data.DAList && data.DAList.length > 0) {
        data.DAList.forEach(items => {
          var urlold = 'i1.mallcoo.cn/'
          let itemdata = items.DisItems
          items.ItemTotalCounts = items.ItemsCount
          items.gomoreurl = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/pintuan/activity?pageType=1&GAID=' + items.DAID
          for (let i in itemdata) {
            let item = itemdata[i]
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
            item.goUrl = goUrl
            item.PhotoDefault = common.formatImgUrl(url, 192, 192, 0, 80, 'jpg', 1)
          }
          items.GroupItems = itemdata
          list.push(items)
        })
        pi++
        self.setData({
          pi: pi,
          activiList: list,
        })
        self.getServerTime()
        self.pullDownComponent.loadingStatus(2, data.DAList.length === self.data.ps)
      } else {
        if (self.data.pi === 1) {
          this.setData({
            activiList: [],
          })
        }
        self.pullDownComponent.loadingStatus(0, self.data.pi === 1)
      }
    },
    handlePintuanData(res) {
      let self = this
      let data = res.d
      let pi = this.data.pi
      let list = this.data.activiList
      if (data != null && !!data.GAList) {
        if (data.GAList.length > 0) {
          for (var j in data.GAList) {
            var urlold = 'i1.mallcoo.cn/'
            let itemdata = data.GAList[j].GroupItems
            data.GAList[j].gomoreurl = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/pintuan/activity?GAID=' + data.GAList[j].GAID
            for (let i in itemdata) {
              let item = itemdata[i]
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
              item.goUrl = goUrl
              item.PhotoDefault = common.formatImgUrl(url, 192, 192, 0, 80, 'jpg', 1)
              item.JoinCountStr = item.JoinCount
              if (item.JoinCount > 9999 && item.JoinCount < 100000) {
                item.JoinCountStr = parseInt(item.JoinCount / 10000) + 'W+'
              } else if (item.JoinCount > 99999 && item.JoinCount < 1000000) {
                item.JoinCountStr = parseInt(item.JoinCount / 10000) + 'W+'
              } else if (item.JoinCount > 999999 && item.JoinCount < 10000000) {
                item.JoinCountStr = parseInt(item.JoinCount / 10000) + 'W+'
              }
            }
            list.push(data.GAList[j])
          }
          pi++
          self.setData({
            pi: pi,
            activiList: list,
          })
          self.getServerTime()
          self.pullDownComponent.loadingStatus(2, data.GAList.length === self.data.ps)
        }
      } else {
        if (self.data.pi === 1) {
          this.setData({
            activiList: [],
          })
        }
        self.pullDownComponent.loadingStatus(0, self.data.pi === 1)
      }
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
      let list = self.data.activiList
      let timer = this.data.timer
      let serverTime = this.data.serverTime
      for (var i in list) {
        let expire = +new Date(common.dateFormat(list[i].ETime, 'yyyy/MM/dd HH:mm:ss'))
        let starttime = +new Date(common.dateFormat(list[i].STime, 'yyyy/MM/dd HH:mm:ss'))
        if (!common.isNullOrEmpty(expire) || !common.isNullOrEmpty(starttime)) {
          let timeDifference
          let lastTimestr = ''
          if (starttime > serverTime) {
            //未开始
            timeDifference = starttime - serverTime - timer //时间差的毫秒数
            lastTimestr = '距开始还剩：'
          } else {
            if (expire > serverTime) {
              //未结束
              timeDifference = expire - serverTime - timer //时间差的毫秒数
              lastTimestr = '距结束还剩：'
            }
          }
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

            list[i].timestr = {
              str: lastTimestr,
              day: days,
              hour: hour,
              min: min,
              sec: sec,
            }
            //console.log(list[i].lastTime)
          } else if (timeDifference == 0) {
            self.setData({
              pi: 1,
              activiList: [],
            })
            this.getPinTuanAcitveList()
            return
          }
        }
      }
      timer += 1000
      this.setData({
        timer: timer,
        activiList: list,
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
        jifen: getApp().globalData.jifen,
        title: options.title,
        pageType: common.isNullOrEmpty(options.pageType) ? '' : options.pageType,
      })
      this.getPinTuanAcitveList()
    },
    handleRefresh() {
      this.setData({
        pi: 1,
        activiList: [],
      })
      this.getPinTuanAcitveList()
    },

    handleLoadMore() {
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
      if (this.data.activiList != null && this.data.activiList.length > 0) {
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
    onShareAppMessage: function() {
      return {
        title: this.data.title,
        path: this.shareUrl,
      }
    },
  })
)
