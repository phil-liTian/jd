const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js');
const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      seckillId: 0,
      period: 0,
      time: "", //截止时间
      title: "",
      pi: 1,
      ps: 10,
      surTime: {}, //倒计时消息
      intervalStarted: false, //定时器是否开启
      setTimeInterval: "",
      list: [],
      clickState: -1, //选择了 0,已结束；1，抢购中；2，即将开始；3，预告
      windowScrollHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
      skillType: 1,//秒杀类型1 限时秒杀 2 普通秒杀
      jifen: '积分',
      isLoading:true,
    },
    handleRefresh() {
      this.setData({
        pi: 1,
        list: []
      })
      this.getList();
    },

    handleLoadMore() {
      console.log('dddd' + this.data.isLoading)
      if (!this.data.isLoading) {
        this.setData({
          isLoading: true
        })
        this.getList();
      }
    },
    onLoad: function (option) {
      this.pullDownComponent = this.selectComponent('#pulldown')
      this.setData({
        jifen: getApp().globalData.jifen,
        seckillId: option.id,
        skillType: common.isNullOrEmpty(option.skillType) ? 1 : option.skillType
      })
      this.getList();
    },
    //处理定时器
    handleInterval: function () {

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
      let time = '';
      if (self.data.skillType == 1) {
        let period = this.data.period;
        let data = common.getTimePeriod(period);
        time = this.data.time;
        let today = common.dateFormat(new Date(), 'yyyy/MM/dd')
        let activityDate = common.dateFormat(this.data.activityDate, 'yyyy/MM/dd')
        let clickState = 0;
        if (today != activityDate) {
          clickState = 3
        } else {
          let startTime = today + " " + data.start;
          let endTime = today + " " + data.end;
          let serverTime = this.data.serverTime;
          if (serverTime > +new Date(endTime)) {
            clickState = 0;
          } else if (serverTime < +new Date(endTime) && serverTime >= +new Date(startTime)) {
            clickState = 1;
          } else if (serverTime < +new Date(startTime)) {
            clickState = 2;
          }
        }
        if (clickState == 1) {
          time = today + " " + data.end;
        } else {
          time = today + " " + data.start;
        }
        this.setData({
          clickState: clickState
        })


      } else if (self.data.skillType == 2) {
        time = self.data.activityDate
      }
      if (self.data.clickState == 1 || self.data.clickState == 2) {
        var setTimeInterval = setInterval(function () {
          self.countdown(time);
        }, 1000);
        self.setData({
          setTimeInterval: setTimeInterval
        });
      }
    },
    //倒计时处理
    countdown: function (time) { //obj:dom对象 end:过期时间

      let self = this;
      var end = +new Date(common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss'))
      //var now = +new Date()
      var now = self.data.serverTime;

      if (now < end) {
        var leftTime = parseInt((end - now) / 1000);
        var s = Math.floor(leftTime % 60);
        var m = Math.floor(leftTime / 60 % 60);
        var h = Math.floor(leftTime / 60 / 60 % 24);
        var d = Math.floor(leftTime / 60 / 60 / 24);
        if (h < 10) {
          h = '0' + h
        }
        if (s < 10) {
          s = "0" + s;
        }
        if (m < 10) {
          m = "0" + m;
        }
        now += 1000;
        self.setData({
          surTime: {
            hour: h,
            min: m,
            sec: s,
            day: d
          },
          serverTime: now
        })
      } else {
        clearInterval(self.data.setTimeInterval);
        this.setData({
          intervalStarted: false,
          isOver: false,
          loading: false,
          list: [],
          pi: 1,
          surTime: {
            hour: "00",
            min: "00",
            sec: "00",
            day: 0
          }
        });
        this.getList();
      }
    },
    //获取服务器时间
    getServerTime: function () {
      if (this.data.intervalStarted) {
        return;
      }
      let self = this
      let url = api.ApiRootUrl_Shopping + 'seckill/getservertime';
      common.invokeAPI(url, {}, {
        successCallback: function (res) {
          if (res.d != null) {
            let time = res.d
            let serverTime = +new Date(common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss'))
            self.setData({
              serverTime: serverTime
            })
            self.handleInterval()
          }

        },
        errorCallback: function (res) {

        },
      })
    },
    getList: function () {
      wx.showLoading({
        title: '加载中...',
        mask: true,
      })
      let self = this;
      self.pullDownComponent.loadingStatus(1)
      let pi = self.data.pi;
      let url = '';
      var postData = {};
      if (self.data.skillType == 2) {
        url = `${api.ApiRootUrl_Shopping}Seckill/GetActiviy?mid=${getApp().globalData.mallId}&seckillId=${this.data.seckillId}&pi=${pi}&ps=10`;
      } else {
        url = api.ApiRootUrl_Shopping + 'seckill/GetProductListBySeckillID?mid=' + getApp().globalData.mallId + "&seckillID=" + this.data.seckillId + "&pi=" + pi + "&ps=10";
        postData = {
          mid: getApp().globalData.mallId,
          seckillID: self.data.seckillId,
          pi: pi,
          ps: 10
        };
      }
      let list = self.data.list;
      common.invokeAPI(url, postData, {
        successCallback: function (res) {
          wx.hideLoading()
        
          if (res.m == 1 && res != null && res.d != null && res.d.Products.length > 0) {
            let title = res.d.Name;
            if (self.data.skillType == 1) {
              let period = res.d.Period;
              self.setData({
                title: common.isNullOrEmpty(title) ? "" : title,
                period: period,
                activityDate: res.d.ActivityDate
              })
            } else {
              self.setData({
                activityDate: res.d.ActivityTime
              })
            }
            self.setData({
              title: title,
            })
            self.getServerTime();
            let goodsIds = [];
            for (var i in res.d.Products) {
              var products = res.d.Products[i];
              var urlold = 'i1.mallcoo.cn/'
              var url = products.PhotoDefault
              goodsIds.push(products.ProductID)
              products.ProductId = products.ProductID;
              if (url && url.indexOf(urlold) != -1) {
                url = url.substring(url.indexOf(urlold) + urlold.length)
              }
              products.PhotoDefault = common.formatImgUrl(url, 298, 298, 4, 80, 'jpg')
              var goUrl = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/detail?id=' + products.ProductID + "&seckillID=" + products.SeckillID + "&propertyValueIds=" + products.PropertyValueIds;
              products.url = goUrl;
              list.push(res.d.Products[i]);
            }
            if (self.data.skillType == 2) {
              let clickState = 0;
              switch (res.d.TimeType) {
                case 2:
                  clickState = 1;
                  break;
                case 1:
                case 3:
                  clickState = 2;
                  break;
                case 4:
                  clickState = 0;
                  break;
              }
              self.setData({
                clickState: clickState
              })
            }
            pi++;
            res.d.Products[0].showExtantMark =  false
            common.handleOrignalData({ goodsMark: 'imageLabal', goodsIds: goodsIds, dataType: '' }, res.d.Products).then((res) => {
              self.setData({
                list: list,
                pi: pi,
                isLoading: false
              })
            });
            self.pullDownComponent.loadingStatus(2, res.d.Products.length === self.data.ps)
            //console.log(JSON.stringify(list))
          } else {
            if (self.data.pi === 1) {
              self.setData({
                list: []
              })
            }
            self.pullDownComponent.loadingStatus(0, self.data.pi === 1)
          }
        },
        errorCallback: function (res) {
          self.setData({
            isLoading: false
          })
          wx.hideLoading()
          self.pullDownComponent.loadingStatus(-1)
        }
      })
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      console.log("onShow");
      if (this.data.clickState == 1 || this.data.clickState == 2) {
        this.getServerTime();
      }
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      return {
        title: this.data.title,
        path: this.shareUrl,
      }
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    // onReachBottom: function () {
    //   let loading = this.data.loading;
    //   console.log(loading)
    //   if (!loading) {
    //     this.getList();
    //   }
    // },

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
  })
)