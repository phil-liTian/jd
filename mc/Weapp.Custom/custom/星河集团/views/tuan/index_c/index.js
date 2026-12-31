const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    count: 100, //团购查询数量
    categoryID: 0, //分类编号
    lasttuanID: 0, //最后一个团购编号
    loading: false, //加载状态
    tuanListType: 0, //0精选模式  1小图模式
    _loadTuan: true, //是否加载团购，如果团购列表已到达尾部，不需要再加载
    _showSoldout: false, //显示已售馨
    dateNow: 0, //服务器当前时间
    timeDiff: 0, //服务器当前时间与手机当前时间差
    intervalStarted: false, //定时器是否开启
    setTimeInterval: "",
    list: [],
    indexNum: 0,
    idx: 0,
    isShow: true,
    scrollLeft: 0,
    currentCategoryImage: "",
    currentCategoryImageName: "",
    resUrl: "",
    wechatAdID: '',
    WechatAdType: '',
    categories: [{
      Id: 0,
      Name: "全部商品",
      Weight: 0
    }],
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),
    loadmsg: "加载中",
    dataNone: "none",
    tuanUrl: "",
    orderUrl: "",
    quanUrl: "",
    shareData: {},
    sortdata:[{
      name:'销量排序',
      isup:false,
    },{
      name:'推荐排序',
      isup:false,
    }],
    isshowarw:false,//是否排序
    msort:0,//销量排序
    rsort:0,//推荐排序
  },

  //排序
  sorttap(e){
    let idx = e.currentTarget.dataset.index
    let sortdata= this.data.sortdata
    let rsort = this.data.rsort
    let msort = this.data.msort
    if(idx==1){
      //推荐排序  0默认不排序，1为降序，2为升序
      rsort=rsort==1?2:1
      sortdata[idx].isshowarw=true
      sortdata[0].isshowarw = false
      sortdata[idx].isup = rsort==1?false:true
    }else{
      //销量排序
      msort=msort==1?2:1
      sortdata[idx].isshowarw=true
      sortdata[1].isshowarw = false
      sortdata[idx].isup = msort==1?false:true
      if(msort==1){
        //升序
        this.salesort(1)
      }else{
        //降序
        this.salesort(2)
      }
      this.setData({
        msort,
        sortdata
      })
      return
    }
    this.setData({
      rsort,
      msort,
      sortdata,
      PageIndex:0,
      lasttuanID:0,
      _loadTuan: true,
      dataNone: "none",
      loadmsg: "",
      list: [] //清空列表
    })
    this.getList(true)
  },

  getList: function(first) { //first:是否初次加载
    let self = this;
    let loading = this.data.loading;
    if (!this.data._loadTuan || loading) {
      return
    }
    wx.showLoading({
      mask: true,
      title: '加载中...',
    })
    //查询推荐位（占位）
    this.getRecommend();

    var postData = {
      MallId: getApp().globalData.mallId,
      CategoryId: this.data.categoryID,
      PageIndex: this.data.lasttuanID,
      Count: this.data.count,
      DataSource: 10,
      QueryCategory: false,
      QueryListType: false,
      SortType:this.data.rsort, 
    }
    if (first) { //初次加载
      postData.QueryCategory = true;
      postData.QueryListType = true;
    }
    wx.showLoading({
      mask: true,
      title: '加载中...',
    })
    // 加载中
    this.setData({
      loading: true
    })
    common.invokeAPI(api.ApiRootUrl_Tuan  + 'Tuan/List', postData, {
      successCallback: function(res) {
        let result = res.d;
        let showSoldout = result.ShowSoldout;
        let tuanListType;
        let lasttuanID = self.data.lasttuanID;
        let dateNow = +new Date(result.ServerTime * 1000);
        let timeDiff = Date.now() - dateNow;
        //console.log(JSON.stringify(result));
        self.setData({
          timeDiff: timeDiff,
          dateNow: dateNow
        })
        if (result.TuanListType != null) {
          tuanListType = result.TuanListType;
        }
        // 只展示拼团和普通团购
        result.Tuans = result.Tuans.filter(item => item.Type === 1 || item.Type === 2)

        if (self.data.categories.length == 1 && result.Categories != null && result.Categories.length > 0) {
          let cateforyId = self.data.categoryID;
          var categories = self.data.categories;
          let indexNum = 0;
          for (let i = 0; i < result.Categories.length; i++) {
            categories.push(result.Categories[i]);
            if (cateforyId == result.Categories[i].Id) {
              indexNum = i + 1;
            }
          }
          self.setData({
            categories: categories,
            indexNum: indexNum
          })
          self.tabChange();
        }
        if (result.Tuans == null || result.Tuans.length == 0) {
          let loadmsg;
          let dataNone = "none";
          if (first) {
            loadmsg = "";
            dataNone = "display";
          } else {
            loadmsg = "以上为全部";
          }
          self.setData({
            _loadTuan: false,
            loadmsg: loadmsg,
            dataNone: dataNone
          })
        } else {
          lasttuanID += 1;
          if (result.Tuans.length < self.data.count) {
            self.setData({
              _loadTuan: false,
              loadmsg: "以上为全部",
            })
          }

          var list = self.data.list;
          
          for (let i = 0; i < result.Tuans.length; i++) {
            let bigImg;
            let smallImg;
            let start = +new Date(result.Tuans[i].BeginTime * 1000); //团购开始时间
            let end = +new Date(result.Tuans[i].EndTime * 1000); //团购结束时间
            let type = result.Tuans[i].Type; //团购类型
            // result.Tuans[i].typeClass = ""
            // if (type != 3) {
            //   result.Tuans[i].typeClass = "group-nitem";
            // }
            //小图模式
            if (!common.isNullOrEmpty(result.Tuans[i].SmallImage)) {
              smallImg = common.formatImgUrl(result.Tuans[i].SmallImage, 360, 360, 1, 100, '_raw');
            } else {
              smallImg = common.formatImgUrl(result.Tuans[i].BigImage, 360, 360, 1, 100, '_raw');
            }
            result.Tuans[i].smallImg = smallImg;
            result.Tuans[i].href = self.domain + "a/tuan/" + getApp().globalData.mallId + "/tuan/detail?tid=" + result.Tuans[i].Id; //跳转链接
            result.Tuans[i].start = start;
            result.Tuans[i].end = end;
            //拼团头像
            if (type == 2 && result.Tuans[i].GroupMasterInfos.length>0){
              for (var n in result.Tuans[i].GroupMasterInfos) {
                if (common.isNullOrEmpty(result.Tuans[i].GroupMasterInfos)) {
                  result.Tuans[i].GroupMasterInfos[n] = "https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png"
                } else {
                  if (result.Tuans[i].GroupMasterInfos[n].indexOf("http") == -1) {
                    result.Tuans[i].GroupMasterInfos[n] = common.formatImgUrl(result.Tuans[i].GroupMasterInfos[n], 40, 40, 1, 80);
                  }
                }
              }
            }
            result.Tuans[i].showPriceOnly = true;
            if(result.Tuans[i].IsAllowScoreDeduct){
              let json = {};
              json.Text = "支持" + self.data.jifen + "抵扣";
              json.Order = 0;
              json.Color = null
              result.Tuans[i].Remarks.push(json);
            }
            if(result.Tuans[i].IsCompatFullScore){
              result.Tuans[i].showPriceOnly = false;
              if(result.Tuans[i].Type == 2){
                if(!result.Tuans[i].IsAllowScoreDeduct){
                  result.Tuans[i].payAmount = result.Tuans[i].GroupPrice;
                }else{
                  result.Tuans[i].payScore = result.Tuans[i].GroupPayScore;
                  result.Tuans[i].payAmount = result.Tuans[i].GroupPayAmount;
                  if(result.Tuans[i].IsAllowDynamicDeduct){
                    result.Tuans[i].payAmount = result.Tuans[i].GroupPrice;
                    result.Tuans[i].payScore = 0;
                  } 
                }      
              }else{
                if(!result.Tuans[i].IsAllowDynamicDeduct && result.Tuans[i].IsAllowScoreDeduct){
                  result.Tuans[i].payScore = result.Tuans[i].TuanPayScore;
                  result.Tuans[i].payAmount = result.Tuans[i].TuanPayAmount;
                }else{
                  result.Tuans[i].showPriceOnly = true;
                }              
              }
              if(result.Tuans[i].payAmount > 0){
                result.Tuans[i].payment = "￥" + result.Tuans[i].payAmount;
                if(result.Tuans[i].payScore > 0) {
                  result.Tuans[i].payment += "+" + result.Tuans[i].payScore + self.data.jifen
                }
              }else{
                if(result.Tuans[i].payScore > 0) {
                  result.Tuans[i].payment = result.Tuans[i].payScore + self.data.jifen
                }
              }
            }
            let activityDetails = result.Tuans[i].ActivityInfo.activityDetails
            if(activityDetails.length > 0) {
              activityDetails.forEach(element => {
                if(element.ActivityTagName.length > 5) {
                  element.ActivityTagName = element.ActivityTagName.substring(0, 5)
                }
              });
            }
            list.push(result.Tuans[i]);
          }
          //计算折扣
          list.map(item => {
            if(item.showPriceOnly){
              if(item.Type==2){
                item.discountrate =((item.GroupPrice/item.MarketPrice)*10).toFixed(1)
              }else{
              item.discountrate =item.MarketPrice?((item.Price/item.MarketPrice)*10).toFixed(1):0
              } 
            }else{
              item.discountrate = item.MarketPrice?((item.payAmount/item.MarketPrice)*10).toFixed(1):0
            } 
          })
          self.setData({
            _showSoldout: showSoldout,
            tuanListType: tuanListType,
            lasttuanID: lasttuanID,
            list: list
          });
        }
        self.handleInterval();
        self.setData({
          loading: false
        })
        wx.hideLoading();
      },
      errorCallback: function(res) {
        console.log("errorCallback = " + JSON.stringify(res));
        wx.hideLoading();
        self.setData({
          loading: false
        })
      }
    });
  },
  //销量排序，前端排序
  salesort(num){
    let arr = this.data.list
    if(num==1){
      arr.sort((a, b) => b.TotalSaled - a.TotalSaled)
    }else{
      arr.sort((a, b) => a.TotalSaled - b.TotalSaled)
    }
    this.setData({
      list:arr
    })
  },
  getRecommend: function() {
    this.setData({
      resUrl: ""
    })
    let self = this;
    let categoryID = this.data.categoryID;
    if (categoryID == null || categoryID == 0)
      return;
    var postData = {
      RefID: categoryID,
      MallID: getApp().globalData.mallId,
      ModuleID: 3,
      SubModuleID: 31,
      photoHeight: 460,
      photoWidth: 750
    };
    common.invokeAPI(api.ApiRootUrl_Content + 'Recommend/GetRecommend', postData, {
      successCallback: function(res) {
        console.log("successCallback = " + JSON.stringify(res));
        if (res.d != null && res.d.Photo != null) {
          let currentCategoryImage = res.d.ShowType?res.d.ResUrlModelList: common.formatImgUrl(res.d.Photo, 750, 160, 4, 100, '_raw')
          res.d?.ResUrlModelList.map((item)=>{
            item.Photo = common.formatImgUrl(item.Photo, 750, 160, 4, 100, '_raw')
          })
          self.setData({
            ShowType:res.d.ShowType,
            currentCategoryImage,
            currentCategoryImageName: res.d.Title,
            wechatAdID: res.d.WechatAdID,
            WechatAdType: res.d.WechatAdType,
          })
          if (res.d.ResUrl != null) {
            self.setData({
              resUrl: res.d.ResUrl
            });
          }
        }else{
          self.setData({
            currentCategoryImage:[],
          })
        }
      },
      errorCallback:(res)=> {
        console.log("errorCallback = " + JSON.stringify(res));
      }
    });
  },
  //处理定时器
  handleInterval: function() {
    if (this.data.list == null || this.data.list.length == 0) {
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

  wen: function(leftTime) {
    let s = leftTime % 60;
    let m = parseInt(leftTime / 60 % 60);
    let h = parseInt(leftTime / 3600 % 24);

    let ss = s < 10 ? ('0' + s) : s;
    let mm = m < 10 ? ('0' + m) : m;
    let hh = h < 10 ? ('0' + h) : h;

    let time = {
      hour: hh,
      minute: mm,
      second: ss
    };

    return time;
  },

  countDown: function() {
    console.log("countDown")
    let list = this.data.list;
    let dateNow = this.data.dateNow;
    if (list.length == 0)
      return;
    for (var i in list) {
      var tuan = list[i];
      if (dateNow < tuan.start) { //团购未开始
        var leftTime = parseInt((tuan.start - dateNow) / 1000);
        var day = parseInt(leftTime / 3600 / 24);
        console.log("day = " + day)
        if (day == 0) { //团购开始倒计时
          tuan.time = this.wen(leftTime);
        }
        tuan.day = day;
      } else if (dateNow < tuan.end) { //团购进行中
        var endTime = parseInt((tuan.end - dateNow) / 1000);
        var endday = parseInt(endTime / 3600 / 24);
        if (endday == 0) { //团购开始倒计时
          tuan.time = this.wen(endTime);
        }
        tuan.endday = endday;
      }
      list[i] = tuan;
    }
    dateNow += 1000;
    this.setData({
      list: list,
      dateNow: dateNow
    });
  },

  timeInterval: function() {
    var self = this;

    var setTimeInterval = setInterval(function() {
      self.countDown();
    }, 1000);
    self.setData({
      setTimeInterval: setTimeInterval
    });
  },

  //导航栏点击事件
  tabChange: function(e) {
    var self = this;
    var navigitionIndex = e != undefined ? e.currentTarget.dataset.index : self.data.indexNum;
    let categorie = this.data.categories[navigitionIndex].Id;
    this.setData({
      indexNum: navigitionIndex,
      categoryID: categorie,
      lasttuanID: 0,
      _loadTuan: true,
      dataNone: "none",
      loadmsg: "",
      list: [] //清空列表
    })
    if (e != undefined) {
      this.getList(true);
    }
    if (navigitionIndex >= 3) {
      this.setData({
        scrollLeft: 300
      })
    } else {
      this.setData({
        scrollLeft: 0
      })
    }
  },
  //展开导航菜单
  toggletab: function(e) {
    this.setData({
      isShow: !this.data.isShow,
    });
  },
  //选项卡
  checkviolation: function(e) {
    var that = this;
    var index = e.currentTarget.dataset.index;
    let categorie = this.data.categories[index].Id;
    that.setData({
      indexNum: index,
      categoryID: categorie,
      lasttuanID: 0,
      _loadTuan: true,
      dataNone: "none",
      loadmsg: "",
      list: [] //清空列表
    });
    this.getList(true);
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

  maskTap: function() {
    this.setData({
      isShow: true
    })
  },

  /**
   * 生命周期函数--监听页面加载
   */

  onLoad: function(options) {
    let title = options.title?decodeURIComponent(options.title):'团购列表';
    let categorie = options.cid;
    categorie && this.setData({
      categoryID: categorie,
    })
    title && this.setData({
      title
    })
    this.setData({
      tuanUrl: this.domain + "a/tuan/" + getApp().globalData.mallId + "/tuan/index",
      orderUrl: this.domain + "a/tuan/" + getApp().globalData.mallId + "/order/index",
      quanUrl: this.domain + "a/coupon/" + getApp().globalData.mallId,
      jifen: getApp().globalData.jifen
    })
    this.getShareData();
  },

  loadMore: function() {
    console.log("loadMore");
    this.getList(false);
  },

  //获取分享数据
  getShareData: function () {
    let self = this;
    var postData = {
      MallId: getApp().globalData.mallId,
    };
    common.invokeAPI(api.ApiRootUrl_Tuan  + 'Tuan/TuanHomeShare', postData, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          var data = res.d;
          if (data.Picture) {
            data.Picture = common.formatImgUrl(data.Picture, 300, 240, 1, 100, '_raw');
          } else {
            data.Picture = "";
          }

          self.setData({
            shareData: data,
          });
        }
      },
      errorCallback: function () {

      },
    });

  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function() {
    console.log("onReady");
    this.getList(true);
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function(options) {
    console.log("onShow");
    if (this.data.list != null && this.data.list.length > 0) {
      let timeDiff = this.data.timeDiff;
      let dateNow = Date.now() - timeDiff;
      this.setData({
        dateNow: dateNow
      })
      this.handleInterval();
    }
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function() {
    console.log("onHide");
    this.setData({
      intervalStarted: false,
    })
    clearInterval(this.data.setTimeInterval);
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function() {
    console.log("onUnload");
    this.setData({
      intervalStarted: false
    })
    clearInterval(this.data.setTimeInterval);
  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function() {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function() {

  },

  gotoOrder: function () {
    let url = this.data.orderUrl
    common.goRoutePage(url, "redirectTo");
  },

  /**
  * 用户点击右上角分享
  */
  onShareAppMessage: function () {
    let shareUrl = this.shareUrl;
    console.log(shareUrl)
    let title = this.data.shareData.Title;
    if (!title || common.isNullOrEmpty(title)) {
      title = "团购";
    }
    return {
      title: title,
      path: shareUrl,
      imageUrl: this.data.shareData.Picture,
    }
  },
  onShareTimeline: function () {
    let title = this.data.shareData.Title;
    if (!title || common.isNullOrEmpty(title)) {
      title = "团购";
    }
    return {
      title: title,
    }
  },

}))