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
      pi: 1,
      ps:10,
      period: -1,
      surTime: {}, //倒计时消息
      intervalStarted: false, //定时器是否开启
      setTimeInterval: "",
      seckillTimeList: [],//时间段
      list: [],
      clickState: -1, //选择了 0,已结束；1，抢购中；2，即将开始；3，预告
      windowScrollHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44 ,
       isOver: false,
      loadmsgCustome:'',
      loadmsg: "",
      skillType: 1,//1 限时秒杀 2 普通秒杀
      skillTypeArray: [],
      dateNow: 0, //服务器当前时间
      timeDiff: 0, //服务器当前时间与手机当前时间差
      jifen: '积分',
      customeList:[],
      statusBarHeight: getApp().globalData.statusBarHeight,
      hasSkill: false,
      hasCustomeSkill:false
    },
    handleRefresh() {
      let self = this;
     this.setData({
       pi: 1,
       list: [],
       isOver: false,
       loading: false
     })
      if (self.data.skillType == 1) {
       
        self.getPreGoodsList();
      } else {
        self.getList({}, 2);
      }
      self.getServerTime();
    
   },

   handleLoadMore() {
     this.onReachBottom();
   },
    onLoad: function (option) {   
      this.pullDownComponent = this.selectComponent('#pulldown')
      this.setData({
        jifen: getApp().globalData.jifen,
        clickState: option.clickState ? option.clickState : -1,
        period: option.period ? option.period : -1,
        skillType: common.isNullOrEmpty(option.skillType) ? 0 : option.skillType,
        skillTypeArray: common.isNullOrEmpty(option.skillTypeArray) ? this.data.skillTypeArray : JSON.parse(option.skillTypeArray) ,
      })
      this.data.skillTypeArray.forEach((item, index) => {
        if (this.data.skillType == item.type) {
          item.selected = true
        } else {
          item.selected = false
        }
      })
      this.setData({
        skillTypeArray: this.data.skillTypeArray
      });
      let self = this;
      Promise.all([self.getPreGoodsList(true), self.getListCustome(),]).then(function () {
        self.dealTitArray()
      })
      
      
    },
    checkSkillType: function (e) {
      let self = this;
      let index = e.currentTarget.dataset.index;
      self.data.skillTypeArray.forEach((item, idx) => {
        if (idx == index) {
          item.selected = true;
        } else {
          item.selected = false
        }
      })
      self.setData({
        skillTypeArray: self.data.skillTypeArray,
        skillType: index + 1,
        intervalStarted: false,
        dateNow: 0,
        timeDiff: 0,
        period: -1,
        list: [],
        pi: 1,
        isOver: false,
        loading: false,
      })
      if (index + 1 == 1) {
        self.getPreGoodsList();
      } else {
        self.getList({},2);
      }
      clearInterval(self.data.setTimeInterval);
      self.getServerTime();
    },

    getPeriodList: function () {
      let self = this;
      let date = common.dateFormat(new Date(), 'yyyy-MM-dd')
      var postData = { activityDate: date };
      common.invokeAPI(api.ApiRootUrl_Shopping + 'seckill/GetPeriodList?mid=' + getApp().globalData.mallId + '&activityDate=' + date, postData, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            self.getSeckillTimelist(res.d)
          } 
        },
        errorCallback: function (res) {

        }
      })
    },

    getSeckillTimelist: function (list) {
      clearInterval(this.data.setTimeInterval);
      this.setData({
        intervalStarted: false,
      });
      //let list = [10, 14, 16, 20, 22];
      let seckillTimeList = [];
      let today = common.dateFormat(new Date(), 'yyyy-MM-dd')
      let isHaveBuying = false;
      let isHaveBeginSoon = false;
      let clickState = this.data.clickState;
      let period = this.data.period;
      for (var i in list) {
        let d = common.getTimePeriod(list[i]);
        let data = {};
        data.stateClass = "time";
        data.startTime = today + " " + d.start;
        data.endTime = today + " " + d.end;
        data.showTime = common.dateFormat(data.startTime, 'HH:mm');
        data.period = d.period;
        if (period == data.period) {
          data.itemCur = "cur";
          data.bold = "f-bold";
        } else {
          data.itemCur = "";
          data.bold = ""
        }
        //console.log("period = " + period)
        let startT = +new Date(common.dateFormat(data.startTime, 'yyyy/MM/dd HH:mm:ss'));
        let endT = +new Date(common.dateFormat(data.endTime, 'yyyy/MM/dd HH:mm:ss'));
        let now = +new Date();
        if (now >= startT && now <= endT) {
          data.state = "抢购中";
          isHaveBuying = true
          if (period == -1) {
            data.itemCur = "cur";
            data.bold = "f-bold";
            clickState = 1
          }
        } else {
          if (now > endT) {
            data.state = "已结束";
          }
          if (now < startT) {
            data.state = "即将开始";
            isHaveBeginSoon = true
          }
        }
        seckillTimeList.push(data);
      }
      if (!isHaveBuying && period == -1) {
        for (var i in seckillTimeList) {
          if (seckillTimeList[i].state == '即将开始') {
            seckillTimeList[i].itemCur = 'cur'
            seckillTimeList[i].bold = 'f-bold'
            clickState = 2
            break
          }
        }
      }

      let isHavePre = this.data.isHavePre;
      if (isHavePre) {
        let data = {
          itemCur: '',
          stateClass: 'iconfont iconmiaosha',
          startTime: common.getDay(1, '-'),
          endTime: common.getDay(300, '-'),
          state: '秒杀预告',
        }
        if (!isHaveBeginSoon && !isHaveBuying && period == -1) {
          data.itemCur = 'cur'
          data.bold = "f-bold";
          clickState = 3
        }
        if (clickState == 3) {
          data.itemCur = 'cur'
          data.bold = "f-bold";
        } else {
          data.itemCur = ''
          data.bold = "";
        }
        seckillTimeList.push(data)
      } else {
        if (!isHaveBeginSoon && !isHaveBuying && period == -1) {
          //没有抢购中、即将开始、秒杀预告时默认选中最后一个已结束
          for (var i in seckillTimeList) {
            if (i == seckillTimeList.length - 1) {
              seckillTimeList[i].itemCur = 'cur'
              seckillTimeList[i].bold = 'f-bold'
              clickState = 0
            }
          }
        }
      }
      //seckillTimeList.push(data);
      // console.log(JSON.stringify(seckillTimeList))
      this.setData({
        seckillTimeList: seckillTimeList,
        clickState: clickState
      })
      for (var i in seckillTimeList) {
        if (seckillTimeList[i].itemCur == "cur") {
          this.getList(seckillTimeList[i],1)
          if (i >= 3) {
            this.setData({
              scrollLeft: 300
            })
          } else {
            this.setData({
              scrollLeft: 0
            })
          }
          break;
        }
      }
      if (clickState == 1 || clickState == 2) {
        this.handleInterval();
      }
    },

    checkviolation: function (e) {
      this.setData({
        intervalStarted: false,
      });
      let clickState = this.data.clickState;
      clearInterval(this.data.setTimeInterval)
      let seckillTimeList = this.data.seckillTimeList;
      let index = e.currentTarget.dataset.index;
      //let period = 
      for (var i in seckillTimeList) {
        seckillTimeList[i].itemCur = "";
        seckillTimeList[i].bold = "";
        if (index == i) {
          seckillTimeList[i].itemCur = "cur";
          seckillTimeList[i].bold = "f-bold";
          if (seckillTimeList[i].state == "已结束") {
            clickState = 0;
          } else if (seckillTimeList[i].state == "抢购中") {
            clickState = 1;
          } else if (seckillTimeList[i].state == "即将开始") {
            clickState = 2;
          } else if (seckillTimeList[i].state == "秒杀预告") {
            clickState = 3;
          }
        }
      }
      this.setData({
        seckillTimeList: seckillTimeList,
        clickState: clickState,
        list: [],
        pi: 1,
        period: seckillTimeList[index].period,
        isOver: false,
        loading: false
      })
      this.getList(seckillTimeList[index],1);
      if (clickState == 1 || clickState == 2) {
        this.handleInterval();
      }
      if (index >= 3) {
        this.setData({
          scrollLeft: 300
        })
      } else {
        this.setData({
          scrollLeft: 0
        })
      }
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
      var setTimeInterval = setInterval(function () {
        self.countdown();
      }, 1000);
      self.setData({
        setTimeInterval: setTimeInterval
      });

    },
    wen: function (leftTime) {
     
      var s = Math.floor(leftTime  % 60);
      var m = Math.floor(leftTime  / 60 % 60);
      var h = Math.floor(leftTime  / 60 / 60 % 24);
      var d = Math.floor(leftTime  / 60 / 60 / 24);
      let ss = s < 10 ? ('0' + s) : s;
      let mm = m < 10 ? ('0' + m) : m;
      let hh = h < 10 ? ('0' + h) : h;
      let time = {
        hour: hh,
        min: mm,
        sec: ss,
        day:d
      };
      return time;
    },

    countdown: function () {
      let self = this;
      console.log("countDown")
      let list = this.data.list;
      let dateNow = this.data.dateNow;
      if (list.length == 0)
        return;
      for (var i in list) {
        var item = list[i];
        var end = +new Date(common.dateFormat(item.ActivityTime, 'yyyy/MM/dd HH:mm:ss'))
        //var now = +new Date();
        var now = self.data.dateNow;
        if (now < end) {
          var leftTime = parseInt((end - now) / 1000);
          item.surTime = self.wen(leftTime);
          list[i] = item;
        } else {
          if (item.clickState == 2) {
            item.clickState = 1
            item.ActivityTime = item.endTime 
          } else if (item.clickState == 1) {
            item.clickState = 0;
          }
        }
      }
      dateNow += 1000;
      this.setData({
        list: list,
        dateNow: dateNow
      });
     
    },

    //倒计时处理
    countdown1: function (time) { //obj:dom对象 end:过期时间

      let self = this;
      var end = +new Date(common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss'))
      //var now = +new Date();
      var now = self.data.dateNow;

      if (now < end) {
        var leftTime = parseInt((end - now) / 1000);
        let times = self.wen(leftTime)
        now += 1000;
        self.setData({
          surTime: times,
          dataNow: now
        })
      } else {
        clearInterval(self.data.setTimeInterval);
        this.setData({
          period: -1,
          list: [],
          pi: 1,
          isOver: false,
          loading: false,
          intervalStarted: false,
          surTime: {
            hour: "00",
            min: "00",
            sec: "00"
          }
        });
        this.getPreGoodsList();
      }
    },

    //获取服务器时间
    getServerTime: function () {
      let self = this
      let url = api.ApiRootUrl_Shopping + 'seckill/getservertime';
      common.invokeAPI(url, {}, {
        successCallback: function (res) {
          if (res.d != null) {
            let time = res.d
            let serverTime = +new Date(common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss'))
            let dateNow = +new Date(common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss'));
            let timeDiff = Date.now() - dateNow;
            self.setData({
              timeDiff: timeDiff,
              dateNow: dateNow,
              serverTime: serverTime
            })
            self.handleInterval()
          }

        },
        errorCallback: function (res) {

        },
      }
      )
    },

    //获取是否有预告
    getPreGoodsList: function (onlyCheck) {
      let self = this;
      if (!onlyCheck) {
        wx.showLoading({
          mask: true,
          title: '加载中...',
        })
        // 加载中
        this.setData({
          loading: true
        })
      }
     
      let pi = this.data.pi;
      return new Promise(function (resolve, reject) {
        let beginDate = common.dateFormat(common.getDay(1, '-'), 'yyyy-MM-dd')
        if (onlyCheck) {
          beginDate = common.dateFormat(common.getDay(0, '-'), 'yyyy-MM-dd')
        }
        
        let url = api.ApiRootUrl_Shopping + 'seckill/GetList?mid=' + getApp().globalData.mallId + "&beginDate=" + beginDate + "&endDate=" + common.dateFormat(common.getDay(300, '-'), 'yyyy-MM-dd') + "&pi=" + pi + "&ps=10" ;
        if (self.data.period != -1) {
          url += "&period=" + self.data.period
        }
        common.invokeAPI(url, {}, {
          successCallback: function (res) {
            wx.hideLoading();
           
            if (res != null && res.d != null) {
              if (res.d.length > 0 && onlyCheck) {
                self.setData({
                  hasSkill: true
                })
                resolve()
                return
              }
              let isHavePre = true;
              if (res.d.length == 0) {
                isHavePre = false;
              }
              self.setData({
                isHavePre: isHavePre,
              })
              
              self.getPeriodList();
            }
            self.setData({
              loading: false
            })
            resolve()
           
          },
          errorCallback: function (res) {
            wx.hideLoading()
            self.setData({
              loading: false
            })
            wx.hideLoading();
            resolve()
          },
        })
      })
      },
    getListCustome() {
      let self = this;
      return new Promise(function (resolve, reject) {
        let url = url = `${api.ApiRootUrl_Shopping}Seckill/GetActiviyList?mid=${getApp().globalData.mallId}&pi=1&ps=10`;
        common.invokeAPI(url, {}, {
          successCallback: function (res) {
            if (res.m == 1 && res != null && res.d != null && res.d.length > 0) {
              self.setData({
                hasCustomeSkill: true
              })
            }
            resolve()
          }
        })
      })
  },
    getList: function (data,type) {
      let self = this;
       self.pullDownComponent.loadingStatus(1)
      let pi = self.data.pi;
      let url = '';
      var postData = {};
      if (type == 2) {
        url = `${api.ApiRootUrl_Shopping}Seckill/GetActiviyList?mid=${getApp().globalData.mallId}&pi=${pi}&ps=10`
       
      } else {
         url = api.ApiRootUrl_Shopping + 'seckill/GetList?mid=' + getApp().globalData.mallId + "&beginDate=" + common.dateFormat(data.startTime, 'yyyy-MM-dd') + "&endDate=" + common.dateFormat(data.endTime, 'yyyy-MM-dd') + "&pi=" + pi + "&ps=10";
         postData = {
          mid: getApp().globalData.mallId,
          beginDate: common.dateFormat(data.startTime, 'yyyy-MM-dd'),
          endDate: common.dateFormat(data.endTime, 'yyyy-MM-dd'),
          pi: pi,
          ps: 10
        };
        if (self.data.clickState != 3) {
          postData.period = data.period
          url = url + "&period=" + data.period
        }
      }
      let list = self.data.list;
      common.invokeAPI(url, postData, {
        successCallback: function (res) {
          if (res != null && res.d != null && res.d.length > 0) {
                for (var i in res.d) {
                  let item = res.d[i];
                  for (var n in item.Products) {
                    var products = item.Products[n];
                    var urlold = 'i1.mallcoo.cn/'
                    var url = products.PhotoDefault
                    if (url && url.indexOf(urlold) != -1) {
                      url = url.substring(url.indexOf(urlold) + urlold.length)
                    }
                    products.PhotoDefault = common.formatImgUrl(url, 192, 192, 4, 80, 'jpg')
                    var goUrl = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/detail?id=' + products.ProductID + "&seckillID=" + products.SeckillID + "&propertyValueIds=" + products.PropertyValueIds;
                    products.goUrl = goUrl;
                    
                  }
                  let activeTime = '';
                  if (self.data.skillType == 1) {
                    if (self.data.clickState == 1) {
                      activeTime = data.endTime;
                    } else {
                      activeTime = data.startTime;
                    }
                  }
                  let clickState = self.data.clickState;
                  if (self.data.skillType == 2) {
                    activeTime = item.ActivityTime;
                    switch (item.TimeType){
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

                  }
                  item.ID = self.data.skillType == 1 ? item.ID : item.Id;
                  item.ActivityTime = activeTime
                  item.clickState = clickState; 
                  list.push(item);
                }
                pi++;
                self.setData({
                  list: list,
                  pi: pi
                })
              self.pullDownComponent.loadingStatus(2, res.d.length === self.data.ps)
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
          self.pullDownComponent.loadingStatus(-1)
        }
      })
    },
    dealTitArray() {
      let titarr = [];
      let self = this;
      let skillType = 0;// self.data.skillType;
      if (self.data.hasSkill) {
        titarr.push(
          {
            tit: '限时秒杀',
            type: 1,
            selected: self.data.skillType == 1 ? true : false
          })
        skillType = 1
      }
      if (self.data.hasCustomeSkill) {
        titarr.push(
          {
            tit: '普通秒杀',
            type: 2,
            selected: self.data.skillType == 2 ? true : false
          })
        skillType = 2
      }
      let skillType1 = self.data.skillType == 0 ? (titarr.length < 2 ? skillType : 1) : self.data.skillType
      titarr.forEach((item) => {
        if (item.type == skillType1) {
          item.selected = true
        } else {
          item.selected = false
        }
      })
      self.setData({
        skillTypeArray: titarr,
        skillType: skillType1
      })
      if (self.data.skillType == 1) {
        self.getPreGoodsList();
      } else {
        self.getList({},2);
      }
      self.getServerTime();
    },
    gotoShop: function (e) {
      let id = e.currentTarget.dataset.id;
      let period = e.currentTarget.dataset.period;
      // wx.navigateTo({
      //   url: '../shoplist/index?id=' + id + "&period=" + period + "&state=" + this.data.clickState,
      // })
      let url = this.domain + 'a/shopping/' + getApp().globalData.mallId + '/seckill/activity?id=' + id + "&skillType=" + this.data.skillType;
      common.goRoutePage(url)
    },
    /**
    * 页面上拉触底事件的处理函数
    */
    onReachBottom: function () {
      let loading = this.data.loading;
      console.log(loading)
      if (!loading) {
        if (this.data.skillType == 1) {
          let seckillTimeList = this.data.seckillTimeList
          for (var i in seckillTimeList) {
            if (seckillTimeList[i].itemCur == "cur") {
              this.getList(seckillTimeList[i],1)
              break;
            }
          }
        } else {
          this.getList({},2);
        }
       
      }
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      if (this.data.list.length >0 ||(this.data.seckillTimeList != null && this.data.seckillTimeList.length > 0 && (this.data.clickState == 1 || this.data.clickState == 2))) {
      
          let timeDiff = this.data.timeDiff;
          let dateNow = Date.now() - timeDiff;
          this.setData({
            dateNow: dateNow,
            intervalStarted: false,
          })
          this.handleInterval();
        
      }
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
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      return {
        title: "限时秒杀",
        path: this.shareUrl,
      }
    },
  })
)
