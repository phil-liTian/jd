// views/general/liveRoomList/liveRoomList.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js');


var leftHeight = 0,
  rightHeight = 0,
  recommendHeight = 0

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    liveData: [],
    leftData: [],
    rightData: [],
    coverImg: '',
    intervalStarted: false, //定时器是否开启
    setTimeInterval: "",
    loading: false, //加载中
    over: false,
    pageIndex: 1,
    pageSize: 10,
    noData: false,
    loadmsg: '',
    bodyHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
    loading: false, //上拉加载更多的loading
    refreshLoading: false, //下拉刷新页面的loading
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function(options) {
    leftHeight = 0
    rightHeight = 0
    // this.getList();
    this.getRecommend()
  },

  initList: function () {
    this.setData({
      refreshLoading: true,
    })
    this.onPullDownRefresh();
    setTimeout(() => {
      this.setData({
        //list: [],
        refreshLoading: false,
      })
      //this.getlist()
    }, 1000)
  },

  gotoLiveLeft:function(e){
    let roomid = e.currentTarget.dataset.roomid;
    this.gotoLive(this.data.leftData, roomid);
  },
  gotoLiveRight: function (e) {
    let roomid = e.currentTarget.dataset.roomid;
    this.gotoLive(this.data.rightData, roomid);
  },

  gotoLive: function (list, roomid){
    list.forEach(function (item) {
      if (roomid == item.RoomId) {
        if (item.LiveSatus == 101 || item.LiveSatus == 105 || item.LiveSatus == 106) {
          console.log(item.liveUrl)
          common.goRoutePage(item.liveUrl)
          // wx.navigateTo({
          //   url: item.liveUrl,
          // })
        } else if (item.LiveSatus == 102) {
          common.goRoutePage(item.liveUrl)
          // wx.navigateTo({
          //   url: item.liveUrl,
          // })
        } else if (item.LiveSatus == 103 || item.LiveSatus == 107) {//回放
          common.goRoutePage(item.liveUrl)
          // if (item.LiveReplay && item.LiveReplay.length > 0){
          //   let mediaUrl = ""
          //   for (var i in item.LiveReplay) {
          //     mediaUrl += item.LiveReplay[i].MediaUrl + "&"
          //   }
          //   mediaUrl = mediaUrl.replace(/(.*)&/, '$1')
          //   //console.log(mediaUrl)
          //   wx.navigateTo({
          //     url: '../liveRoomReplay/liveRoomReplay?url=' + encodeURIComponent(mediaUrl),
          //   })
          // }         
        }
        return;
      }
    })
  },

  getRecommend: function () {

    let self = this;
    var postData = {
      RefID: "",
      MallID: getApp().globalData.mallId,
      ModuleID: 9,
      SubModuleID: 91,
       AppId: getApp().globalData.appId
      // ModuleName: "直播间",
      // SubModuleName: "直播间列表",
      // title:"直播推荐位",
      // desc1: "描述1",
      // desc2: "描述2",
      // desc3: "描述3"
      //HasPrivateModule: true
    };
    common.invokeAPI(api.ApiRootUrl_Content + 'Recommend/GetRecommend', postData, {
      successCallback: function (res) {
       // console.log("successCallback = " + JSON.stringify(res));
        if (res.d != null && res.d.Photo != null) {
          let currentCategoryImage = common.formatImgUrl(res.d.Photo, 460, 750, 0, 100, '_raw');
          self.setData({
            coverImg: currentCategoryImage,         
          })
          if (res.d.ResUrl != null) {
            self.setData({
              resUrl: res.d.ResUrl
            });
          }
        }else {
          self.getList();
        }
      },
      errorCallback: function (res) {
        console.log("errorCallback = " + JSON.stringify(res));
      }
    });
  },

    //处理定时器
    handleInterval: function () {
      if (this.data.leftData.length == 0 && this.data.rightData.length == 0) {
        return;
      }
      if (this.data.intervalStarted) {
        return;
      }
      this.setData({
        intervalStarted: true,
      });
      //todo 开启定时器
      this.timeInterval();
    },

    timeInterval: function () {
      var self = this;
      var setTimeInterval = setInterval(function () {
        self.checkState();
      }, 60000);//一分钟查一次状态
      self.setData({
        setTimeInterval: setTimeInterval
      });
    },

    checkState: function(){
      // for (var i in this.data.leftData){
      //   this.getState(this.data.leftData[i].RoomId, true)
      // }
      // for (var i in this.data.rightData) {
      //   this.getState(this.data.rightData[i].RoomId, false)
      // }
      let promiseArray = [];
      let self = this;
      for(var i in this.data.liveData){
        promiseArray.push(this.getState(this.data.liveData[i].RoomId))
      }
      Promise.all(promiseArray).then(function (res) {
        leftHeight = 0;
        rightHeight = recommendHeight;
        self.setData({
          leftData: [],
          rightData: []
        })
        self.getLiveData(self.data.liveData);
      })
    },

    getStateOne:function(id){
      var self = this;
      let livePlayer = requirePlugin('live-player-plugin') // 引入获取直播状态接口
      // 首次获取立马返回直播状态，往后间隔1分钟或更慢的频率去轮询获取直播状态
      livePlayer.getLiveStatus({ room_id: id }).then(res => {
        // 101: 直播中, 102: 未开始, 103: 已结束, 104: 禁播, 105: 暂停中, 106: 异常, 107：已过期
        let liveStatus = res.liveStatus
        console.log("liveStatus = " + liveStatus)
       
      }).catch(err => {
        console.log(err)
      })
    },

    getState: function(roomid){
      let item = new Promise((resolve, reject) => {
        var self = this;
        let livePlayer = requirePlugin('live-player-plugin') // 引入获取直播状态接口
        // 首次获取立马返回直播状态，往后间隔1分钟或更慢的频率去轮询获取直播状态
        console.log("getState")
        livePlayer.getLiveStatus({ room_id: roomid }).then(res => {
          // 101: 直播中, 102: 未开始, 103: 已结束, 104: 禁播, 105: 暂停中, 106: 异常, 107：已过期
          let liveStatus = res.liveStatus
          console.log("liveStatus = " + liveStatus)
          let liveData = self.data.liveData;
          for (var i in liveData) {
            if (roomid == liveData[i].RoomId) {
              liveData[i].LiveSatus = liveStatus;
            }
          }
          self.setData({
            liveData: liveData
          });
          resolve();
        }).catch(err => {
          console.log(err)
          resolve();
        })
      })
      return item;
    },

  getList: function (callback) {
    let self = this
    if (this.data.over) {
      return
    }
    let liveData = this.data.liveData;
    var postData = {
      MallID: getApp().globalData.mallId,
      PageIndex: this.data.pageIndex,
      PageSize: this.data.pageSize,
      AppId: getApp().globalData.appId
    }
    wx.showLoading({
      mask: true,
      title: '加载中...',
    })
    // 加载中
    this.setData({
      loading: true,
    })
    common.invokeAPI(api.ApiRootUrl_LiteApp + 'LiveInfo/PageList', postData, {
      successCallback: function (res) {
        if (callback) {
          callback.callback();
        }
        let result = res.d
        if (result == null) {
          wx.hideLoading()
          return
        }
        if (result.TotalCount <= 0) {
          self.setData({
            noData: true,
          })
          wx.hideLoading()
          return false
        }
        if (res.m == 1) {
          if(!common.isNullOrEmpty(result.Data)){
            if (result.Data.length) {
              for(var i in result.Data){
                //let liveUrl = "plugin-private://wx2b03c6e691cd7370/pages/live-player-plugin?room_id=" + result.Data[i].RoomId;
                let liveUrl = self.domain + "a/liteapp/" + getApp().globalData.mallId + "/live?roomId=" + result.Data[i].RoomId;
                result.Data[i].liveUrl = liveUrl;
                let date = common.judgeDate(common.dateFormat(result.Data[i].StartTime, "yyyy/MM/dd HH:mm:ss"));
                result.Data[i].StartTime = date + " " + common.dateFormat(result.Data[i].StartTime, "HH:mm");
                if (result.Data[i].Goods && result.Data[i].Goods.length > 0){
                  for (var n in result.Data[i].Goods){
                    let price = result.Data[i].Goods[n].Price;
                    price = price * 0.01;//分到元
                    price += '';//转成字符串
                    var reg = price.indexOf('.') > -1 ? /(\d{1,3})(?=(?:\d{3})+\.)/g : /(\d{1,3})(?=(?:\d{3})+$)/g;//千分符的正则
                    price = price.replace(reg, '$1,');//千分位格式化
                    result.Data[i].Goods[n].Price = price
                  }
                }
                liveData.push(result.Data[i]);
              }
              self.getLiveData(result.Data);
              var pageIndex = ++self.data.pageIndex
              self.setData({
                pageIndex: pageIndex,
                liveData: liveData
              })
            } 
            // 当前页条数小于单页条数，说明加载完毕
            if (result.Data.length < self.data.pageSize) {
              self.setData({
                over: true,
              })
              // 有数据且加载完毕时
              if (self.data.noData == false) {
                self.setData({
                  loadmsg: '以上为全部',
                })
              }
            }       
            // 加载结束
            self.setData({
              loading: false,
            })
            wx.hideLoading()
          }else{
            self.setData({
              over: true,
              loadmsg: '以上为全部',
              loading: false,
            })
            wx.hideLoading()
          }
        }
      },
      errorCallback: function (res) {
        console.log('errorCallback = ' + JSON.stringify(res))
        wx.hideLoading()
        if (callback) {
          callback.callback();
        }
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
      //this.handleInterval();
    },

  /**
    * 生命周期函数--监听页面隐藏
    */
  onHide: function () {
    this.setData({
      intervalStarted: false,
    })
    clearInterval(this.data.setTimeInterval);
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {
    this.setData({
      intervalStarted: false
    })
    clearInterval(this.data.setTimeInterval);
  },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
  onPullDownRefresh: function () {
    leftHeight = 0;
    rightHeight = 0;
    this.setData({
      loading: false, //加载中
      over: false,
      noData: false,
      pageIndex: 1,
      loadmsg: '',
      leftData: [],
      rightData: [],
      coverImg: '',
    },function(){
      Promise.all([this.getRecommend()]).then(()=>{
        wx.stopPullDownRefresh();
      })
    })
    // this.getList({
    //   callback: function () {
    //     wx.stopPullDownRefresh();
    //   }
    // })
  },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {
      this.getList()
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {},
    onShareTimeline: function () {
      return {
        title: "直播",
      }
    },
  
    bannerImgLoad: function(e) {
      var gper = 750 / getApp().globalData.windowWidth
      var itemWidth =
        (getApp().globalData.windowWidth - (32 * 2 + 20) / gper) / 2
      var bannerHeight = (e.detail.height / (e.detail.width / itemWidth)) * 2
      rightHeight += bannerHeight + 20
      recommendHeight = rightHeight;
      this.getList()
    },
  
    getLiveData: function(list) {
      var that = this
      var leftData = this.data.leftData
      var rightData = this.data.rightData
      list.forEach(function(item,index) {
        //item.start_time = that.timeFormat(item.start_time)
        if (item.LiveSatus != 104){
          item.className = `live-item-${index}`;
          item.cover_height = 592
          var goods_cover_height = 0       
          if (item.Goods) {
            var len = item.Goods.length
            if (len <= 3) {
              goods_cover_height = 20 * 2 + 84
            } else {
              goods_cover_height = 20 * 3 + 84 * 2
            }
          }
          item.itemHeight = item.cover_height + goods_cover_height + 20
          if (leftHeight <= rightHeight) {
            leftData.push(item)
            leftHeight += item.itemHeight
          } else {
            rightData.push(item)
            rightHeight += item.itemHeight
          }
        }
      
      })
      this.setData({
        leftData,
        rightData,
      })
      //this.handleInterval();
    },
  })
)
