// components/mc-swiper/mc-swiper.js
import common from '../../../utils/common.js'
const add_mini_cookie = '_add_mini'

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    type: {
      type: String,
      value: '',
      observer(newVal) {
        this.data.CategoryId = newVal
        this.tabChange(newVal)
      }
    },
    subId: {
      type: String,
      value: "",
      observer(newVal) {
        // this.data.categoryID = newVal
        if(newVal == 1) {
          this.data.tuanType = 1
        }else if(newVal == 6){
          this.data.tuanType = 3
        }
      }
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    top: getApp().globalData.statusBarHeight,
    items: [], //；列表数据
    count: 5, //团购查询数量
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
    recommendDisplay: "none",
    resUrl: "",
    categories: [{
      Id: 0,
      Name: "全部",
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
    domain: getApp().globalData.domain,
    tuanType: ''
  },

  /**
   * 组件的方法列表
   */
  methods: {
    gotoPage(e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
    getList: function(first) { //first:是否初次加载
      let self = this;
      let loading = this.data.loading;
      if (!this.data._loadTuan || loading) {
        return
      }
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
        tuanType: this.data.tuanType
      }
      if (first) { //初次加载
        postData.QueryCategory = true;
        postData.QueryListType = true;
      }
      // 加载中
      this.setData({
        loading: true
      })
      common.invokeAPI(getApp().globalData.ApiRootUrl_Tuan + 'Tuan/List', postData, {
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
              loadmsg = "暂无数据";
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
              if (tuanListType == 0) {
                //大图模式
                bigImg = common.formatImgUrl(result.Tuans[i].BigImage, 738, 410, 1, 100, '_raw');
                result.Tuans[i].bigImg = bigImg;
              } else {
                //小图模式
                if (!common.isNullOrEmpty(result.Tuans[i].SmallImage)) {
                  smallImg = common.formatImgUrl(result.Tuans[i].SmallImage, 360, 360, 1, 100, '_raw');
                } else {
                  smallImg = common.formatImgUrl(result.Tuans[i].BigImage, 360, 360, 1, 100, '_raw');
                }
                result.Tuans[i].smallImg = smallImg;
              }
              result.Tuans[i].href = getApp().globalData.domain + "a/tuan/" + getApp().globalData.mallId + "/tuan/detail?tid=" + result.Tuans[i].Id; //跳转链接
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
              list.push(result.Tuans[i]);
            }
            //console.log(JSON.stringify(list))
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
    getRecommend: function() {
      this.setData({
        recommendDisplay: "none",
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
      common.invokeAPI(self.domain + 'api/content/Recommend/GetRecommend', postData, {
        successCallback: function(res) {
          console.log("successCallback = " + JSON.stringify(res));
          if (res.d != null && res.d.Photo != null) {
            let currentCategoryImage = common.formatImgUrl(res.d.Photo, 750, 160, 4, 100, '_raw');
            self.setData({
              currentCategoryImage: currentCategoryImage,
              recommendDisplay: "display"
            })
            if (res.d.ResUrl != null) {
              self.setData({
                resUrl: res.d.ResUrl
              });
            }
          }
        },
        errorCallback: function(res) {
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
      //console.log("countDown")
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
      // var navigitionIndex = e != undefined ? e.currentTarget.dataset.index : self.data.indexNum;
      // let categorie = this.data.categories[navigitionIndex].Id;
      var navigitionIndex = e;
      let categorie = e;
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
      // if (navigitionIndex >= 3) {
      //   this.setData({
      //     scrollLeft: 300
      //   })
      // } else {
      //   this.setData({
      //     scrollLeft: 0
      //   })
      // }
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
  },

  ready() {
    this.getList(true)
  },
})
